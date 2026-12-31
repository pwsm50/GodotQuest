"""The only way to rent or give up a server without Claude. Runs at Amazon as the function eq-servers. docs/reference/hosted-server.md

It answers {"verb": "list"}, {"verb": "create", "id": "beta", "name": "Beta"} with "from" for the backup of a removed one, and
{"verb": "remove", "id": "beta", "confirm": "beta"}. Creating and removing go on after the answer: "list" says how far they are.
The limits are here and in the function's role, so whoever steals the panel's key cannot get past them. The budget's topic calls it too:
then it turns every server off.
"""
import base64, json, math, os, re, time
from datetime import datetime, timedelta, timezone
import boto3
from botocore.exceptions import ClientError

MOST, TYPE, DISK = 3, "t3.small", 24
# Dollars a month in Ohio, December 2026: the machine day and night, and what its disk and address cost even while it is off.
MONTHLY = {"t3.small": 15.2, "t3.medium": 30.4, "t3.large": 60.7, "c7i-flex.large": 61.9, "m7i-flex.large": 69.9}
KEEPING = 5.6
# Everything is turned off at this many dollars a month, or at a third more than all servers should cost.
LEAST = 40
REGION, ACCOUNT, BUCKET = os.environ["AWS_REGION"], os.environ["ACCOUNT"], os.environ["BUCKET"]
GROUP, SUBNET, NEWS = os.environ["GROUP"], os.environ["SUBNET"], os.environ["NEWS"]
ID = re.compile(r"[a-z][a-z0-9-]{0,14}[a-z0-9]")
# It goes into a script, so only signs that mean nothing there.
NAME = re.compile(r"[A-Za-z0-9][A-Za-z0-9 ().,!'&:+\-]{0,39}")
ec2, ssm, watch, s3 = (boto3.client(x, region_name=REGION) for x in ("ec2", "ssm", "cloudwatch", "s3"))
budgets = boto3.client("budgets", region_name="us-east-1")

BOOT = """#!/bin/bash
exec > /var/log/eq-boot.log 2>&1
set -x
fallocate -l 4G /swapfile && chmod 600 /swapfile && mkswap /swapfile && swapon /swapfile && echo '/swapfile none swap sw 0 0' >> /etc/fstab
echo 'vm.swappiness=10' > /etc/sysctl.d/90-swap.conf; sysctl --system
systemctl disable --now ssh.socket ssh
printf 'BUCKET=%s\\nSERVER=%s\\n' '{bucket}' '{id}' > /etc/eq-server.env; chmod 600 /etc/eq-server.env
useradd --system --home-dir /srv/eq --shell /usr/sbin/nologin eq
for n in 1 2 3 4 5; do snap install aws-cli --classic && break; sleep 10; done
machine=$(cat /var/lib/cloud/data/instance-id)
report() {{ echo "{{\\"machine\\": \\"$machine\\", \\"state\\": \\"$1\\", \\"text\\": \\"$2\\", \\"at\\": \\"$(date -u +%FT%T+00:00)\\"}}" | /snap/bin/aws s3 cp - s3://{bucket}/status/{id}.json; }}
trap 'report failed "Setting it up stopped at line $LINENO."' ERR
set -eE -o pipefail
mkdir -p /srv/eq/builds/.new /srv/eq/data; cd /srv/eq
version=$(/snap/bin/aws s3 cp s3://{bucket}/base/version -)
/snap/bin/aws s3 cp --only-show-errors s3://{bucket}/base/game.tar.gz - | tar -xz -C builds/.new
mv builds/.new builds/$version
/snap/bin/aws s3 cp --only-show-errors s3://{bucket}/world/world.tar.gz - | tar -xz --no-same-owner -C data
chown -R root:root data/world; chmod -R a+rX,go-w data/world
chown eq:eq data; chmod 755 /srv/eq
old='{old}'
if [ -n "$old" ]; then
  /snap/bin/aws s3 cp --only-show-errors "s3://{bucket}/removed/$old.zip" /tmp/old.zip; chmod 644 /tmp/old.zip
  runuser -u eq -- python3 -I -c 'import zipfile; zipfile.ZipFile("/tmp/old.zip").extractall("/srv/eq/data")'; rm /tmp/old.zip
fi
# The public key of the shared login, if there is one.
/snap/bin/aws s3 cp --only-show-errors s3://{bucket}/base/login.json /tmp/login.json || echo '{{}}' > /tmp/login.json
chmod 644 /tmp/login.json
runuser -u eq -- python3 -I - <<'P'
import json, pathlib
file = pathlib.Path("/srv/eq/data/server.json")
now = json.loads(file.read_text()) if file.exists() else {{}}
now["Name"] = "{name}"
key = json.loads(pathlib.Path("/tmp/login.json").read_text()).get("LoginKey")
if key:
    now["LoginKey"] = key
file.write_text(json.dumps(now))
P
bash builds/$version/hosting/install.sh $version
report ready ""
"""

# The game is closed before the last backup, so nothing comes after it.
LAST = """set -e -o pipefail
. /etc/eq-server.env
systemctl stop eq-server.socket eq-server
file=$(mktemp); runuser -u eq -- /usr/local/sbin/eq-control _pack > "$file"
python3 -I -c 'import sys, zipfile; z = zipfile.ZipFile(sys.argv[1]); assert z.testzip() is None and "server.json" in z.namelist()' "$file"
/snap/bin/aws s3 cp --only-show-errors "$file" "s3://$BUCKET/removed/{key}.zip"
echo KEPT
"""


class Problem(Exception):
    pass


def read(key):
    try:
        return json.loads(s3.get_object(Bucket=BUCKET, Key=key)["Body"].read())
    except ClientError as error:
        if error.response["Error"]["Code"] in ("NoSuchKey", "404"):
            return None
        raise


def write(key, value):
    s3.put_object(Bucket=BUCKET, Key=key, Body=json.dumps(value).encode(), ContentType="application/json")


def now():
    return datetime.now(timezone.utc)


def report(id, machine, state, text=""):
    write(f"status/{id}.json", dict(machine=machine, state=state, text=text, at=now().isoformat()))


STATES = {"pending": "starting", "running": "on", "stopping": "stopping", "stopped": "off"}


def servers():
    found = []
    answer = ec2.describe_instances(Filters=[{"Name": "tag:eq", "Values": ["server"]}, {"Name": "instance-state-name", "Values": list(STATES)}])
    for group in answer["Reservations"]:
        for m in group["Instances"]:
            tags = {t["Key"]: t["Value"] for t in m["Tags"]}
            id, state, text = tags.get("eq-id", ""), STATES[m["State"]["Name"]], ""
            # What the machine or this function last said about it. Nothing about the first one, which was made by hand.
            said = read(f"status/{id}.json")
            if said and said["machine"] == m["InstanceId"] and said["state"] != "ready":
                state, text = said["state"], said["text"]
                if state in ("creating", "removing") and now() - datetime.fromisoformat(said["at"]) > timedelta(minutes=20):
                    state, text = "failed", "That took too long. " + ("Remove the server and make it again." if state == "creating" else "Try to remove it again.")
            # The shared login lives on a machine with the label eq-login.
            found.append(dict(id=id, login="eq-login" in tags, name=tags.get("eq-name", ""), machine=m["InstanceId"], state=state, text=text, address=m.get("PublicIpAddress", ""), type=m["InstanceType"],
                              since=m["LaunchTime"].isoformat(), monthlyOn=round(MONTHLY.get(m["InstanceType"], 0) + KEEPING, 1), monthlyOff=KEEPING))
    return sorted(found, key=lambda s: (s["id"] != "main", s["id"]))


def later(**order):
    """Goes on in a second call, because the panel cannot wait for minutes."""
    boto3.client("lambda", region_name=REGION).invoke(FunctionName=os.environ["AWS_LAMBDA_FUNCTION_NAME"], InvocationType="Event", Payload=json.dumps(order).encode())


def tags(id, name):
    return [{"Key": "eq", "Value": "server"}, {"Key": "eq-id", "Value": id}, {"Key": "eq-name", "Value": name}, {"Key": "Name", "Value": "eq-server-" + id}]


def allow():
    """Fits the budget that turns everything off to the servers that there are."""
    limit = max(LEAST, math.ceil(sum(s["monthlyOn"] for s in servers()) * 1.33 / 10) * 10)
    budgets.update_budget(AccountId=ACCOUNT, NewBudget={
        "BudgetName": "eq-server", "BudgetLimit": {"Amount": str(limit), "Unit": "USD"},
        "TimeUnit": "MONTHLY", "BudgetType": "COST", "CostTypes": {"IncludeCredit": False, "IncludeRefund": False}})
    return limit


def alarms(id, machine):
    for span, seconds, gigabytes in ("hour", 3600, 5), ("day", 86400, 25):
        watch.put_metric_alarm(AlarmName=f"eq-server-{id}-stop-{span}", AlarmDescription=f"Your CampCheck server {id} sent more than {gigabytes} GB in one {span}, so it was turned off to protect your money.",
            Namespace="AWS/EC2", MetricName="NetworkOut", Dimensions=[{"Name": "InstanceId", "Value": machine}], Statistic="Sum", Period=seconds, EvaluationPeriods=1,
            Threshold=gigabytes * 1e9, ComparisonOperator="GreaterThanThreshold", TreatMissingData="notBreaching", AlarmActions=[f"arn:aws:automate:{REGION}:ec2:stop", NEWS])
    watch.put_metric_alarm(AlarmName=f"eq-server-{id}-needs-bigger", AlarmDescription=f"Your CampCheck server {id} has been close to its limits and needs a bigger machine. Ask Claude to upgrade it.",
        Namespace="EverQuest", MetricName="NeedsBigger", Dimensions=[{"Name": "Server", "Value": id}], Statistic="Maximum", Period=300, EvaluationPeriods=1,
        Threshold=.5, ComparisonOperator="GreaterThanThreshold", TreatMissingData="ignore", AlarmActions=[NEWS])


def create(id, name, old):
    if not isinstance(id, str) or not ID.fullmatch(id):
        raise Problem("The short name needs 2 to 16 lowercase letters, digits or hyphens, and begins with a letter.")
    if not isinstance(name, str) or not NAME.fullmatch(name):
        raise Problem("The name may have up to 40 letters, digits, spaces and simple punctuation, and begins with a letter or digit.")
    if old and not any(r["key"] == old for r in read("removed/index.json") or []):
        raise Problem("That backup of a removed server is not there.")
    there = servers()
    if any(s["id"] == id for s in there):
        raise Problem(f"There is a server {id} already.")
    if len(there) >= MOST:
        raise Problem(f"There are {len(there)} servers, and {MOST} is the most.")
    image = ssm.get_parameter(Name="/aws/service/canonical/ubuntu/server/24.04/stable/current/amd64/hvm/ebs-gp3/ami-id")["Parameter"]["Value"]
    machine = ec2.run_instances(ImageId=image, InstanceType=TYPE, MinCount=1, MaxCount=1, SubnetId=SUBNET, SecurityGroupIds=[GROUP], IamInstanceProfile={"Name": "eq-server"},
        MetadataOptions={"HttpTokens": "required", "HttpPutResponseHopLimit": 1}, CreditSpecification={"CpuCredits": "standard"}, DisableApiTermination=True,
        BlockDeviceMappings=[{"DeviceName": "/dev/sda1", "Ebs": {"VolumeSize": DISK, "VolumeType": "gp3", "Encrypted": True, "DeleteOnTermination": True}}],
        UserData=BOOT.format(bucket=BUCKET, id=id, name=name, old=old or ""), TagSpecifications=[{"ResourceType": "instance", "Tags": tags(id, name)}])["Instances"][0]["InstanceId"]
    report(id, machine, "creating")
    later(go_on="create", id=id, name=name, machine=machine)
    return dict(id=id, machine=machine, text="The server is being set up. That takes some minutes.")


def finish_create(id, name, machine):
    try:
        # Two requests at the same moment could both have seen room.
        time.sleep(3)
        there = servers()
        if len(there) > MOST or sum(s["id"] == id for s in there) > 1:
            raise Problem("Another server was made at the same time.")
        alarms(id, machine)
        allow()
        ec2.get_waiter("instance_running").wait(InstanceIds=[machine], WaiterConfig={"Delay": 5, "MaxAttempts": 24})
        address = ec2.allocate_address(Domain="vpc", TagSpecifications=[{"ResourceType": "elastic-ip", "Tags": tags(id, name)}])
        ec2.associate_address(AllocationId=address["AllocationId"], InstanceId=machine)
    except Exception as error:
        print(repr(error))
        give_up(id, machine)
        raise


def give_up(id, machine):
    """Ends the machine and everything that costs money with it."""
    ec2.modify_instance_attribute(InstanceId=machine, DisableApiTermination={"Value": False})
    ec2.terminate_instances(InstanceIds=[machine])
    for address in ec2.describe_addresses(Filters=[{"Name": "tag:eq-id", "Values": [id]}, {"Name": "tag:eq", "Values": ["server"]}])["Addresses"]:
        # One with the same short name that belongs to another machine stays.
        if address.get("InstanceId", machine) != machine:
            continue
        if "AssociationId" in address:
            ec2.disassociate_address(AssociationId=address["AssociationId"])
        ec2.release_address(AllocationId=address["AllocationId"])
    if not any(s["id"] == id and s["machine"] != machine for s in servers()):
        watch.delete_alarms(AlarmNames=[f"eq-server-{id}-{x}" for x in ("stop-hour", "stop-day", "needs-bigger")])
    allow()


def remove(id, confirm):
    found = [s for s in servers() if s["id"] == id]
    if not found:
        raise Problem(f"There is no server {id}.")
    if confirm != id:
        raise Problem("Type the short name of the server to remove it.")
    server = found[0]
    if server["login"]:
        raise Problem("The shared login runs on this machine, and without it nobody could log in to any server. Ask Claude to move the login first.")
    if server["state"] in ("creating", "removing"):
        raise Problem("The server is still busy. Wait a moment.")
    if server["state"] in ("off", "starting", "stopping"):
        raise Problem("Turn the machine on first, so that a last backup can be made.")
    # One that was never finished may have nothing to keep.
    never = server["state"] == "failed" and ("Setting it up" in server["text"] or "make it again" in server["text"])
    report(id, server["machine"], "removing")
    later(go_on="remove", id=id, name=server["name"], machine=server["machine"], empty=never)
    return dict(id=id, text="The server makes its last backup and is then removed.")


def finish_remove(id, name, machine, empty):
    key = f"{id}-{now():%Y%m%d%H%M%S}"
    try:
        kept = True
        try:
            last_backup(key, machine)
        except (Problem, ClientError):
            # Only a server whose setup never ended may go without one. It is tried there too, in case somebody repaired it.
            if not empty:
                raise
            kept = False
        if kept:
            write("removed/index.json", (read("removed/index.json") or []) + [dict(key=key, id=id, name=name, when=now().isoformat())])
        give_up(id, machine)
    except Exception as error:
        print(repr(error))
        report(id, machine, "failed", str(error) if isinstance(error, Problem) else "Removing it did not work. Try again.")
        raise


def last_backup(key, machine):
    call = ssm.send_command(InstanceIds=[machine], DocumentName="AWS-RunShellScript", Parameters={"commands": ["echo " + base64.b64encode(LAST.format(key=key).encode()).decode() + " | base64 -d | bash"], "executionTimeout": ["150"]})["Command"]["CommandId"]
    said = {}
    for _ in range(90):
        time.sleep(2)
        try:
            said = ssm.get_command_invocation(CommandId=call, InstanceId=machine)
        except ClientError:
            continue
        if said["Status"] not in ("Pending", "InProgress", "Delayed"):
            break
    if said.get("Status") != "Success" or "KEPT" not in said.get("StandardOutputContent", ""):
        raise Problem("The last backup did not work, so the server stays. Its game is closed: restart it. " + (said.get("StandardErrorContent") or "").strip()[-300:])
    if s3.head_object(Bucket=BUCKET, Key=f"removed/{key}.zip")["ContentLength"] < 100:
        raise Problem("The last backup is empty, so the server stays. Its game is closed: restart it.")


def too_much():
    """The budget's topic has called. It also reports other things, so the figures decide."""
    now = budgets.describe_budget(AccountId=ACCOUNT, BudgetName="eq-server")["Budget"]
    spent, limit = float(now["CalculatedSpend"]["ActualSpend"]["Amount"]), float(now["BudgetLimit"]["Amount"])
    on = [s["machine"] for s in servers() if s["state"] != "off"]
    if spent < limit or not on:
        return dict(stopped=[], spent=spent, limit=limit)
    ec2.stop_instances(InstanceIds=on)
    boto3.client("sns", region_name=REGION).publish(TopicArn=NEWS, Subject="CampCheck servers turned off", Message=f"This month's costs reached ${spent:.0f}, over the limit of ${limit:.0f}. All servers were turned off. Nothing is lost.")
    return dict(stopped=on, spent=spent, limit=limit)


def handler(event, context):
    if "Records" in event:
        return too_much()
    if event.get("go_on") == "create":
        return finish_create(event["id"], event["name"], event["machine"])
    if event.get("go_on") == "remove":
        return finish_remove(event["id"], event["name"], event["machine"], event["empty"])
    try:
        verb = event.get("verb")
        if verb == "list":
            there = servers()
            return dict(ok=True, servers=there, removed=read("removed/index.json") or [], most=MOST, type=TYPE, newMonthlyOn=round(MONTHLY[TYPE] + KEEPING, 1), newMonthlyOff=KEEPING)
        if verb == "create":
            return dict(ok=True, **create(event.get("id"), event.get("name"), event.get("from")))
        if verb == "remove":
            return dict(ok=True, **remove(event.get("id"), event.get("confirm")))
        if verb == "recount":
            return dict(ok=True, limit=allow())
        raise Problem("There is no such order.")
    except Problem as problem:
        return dict(ok=False, text=str(problem))
    except ClientError as error:
        print(error)
        return dict(ok=False, text=f"Amazon refused: {error.response['Error']['Code']}")
