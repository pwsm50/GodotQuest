#!/bin/bash
# Manages the hosted server from a cloud session. docs/reference/hosted-server.md
set -euo pipefail
export AWS_ACCESS_KEY_ID="${GAME_AWS_KEY_ID:?Not in this session}" AWS_SECRET_ACCESS_KEY="${GAME_AWS_SECRET:?Not in this session}" AWS_DEFAULT_REGION=us-east-2 AWS_PAGER=
unset AWS_SESSION_TOKEN
here=$(cd "$(dirname "$0")" && pwd); root=$(cd "$here/../.." && pwd)
command -v aws >/dev/null || { t=$(mktemp -d); curl -fsS -o "$t/a.zip" https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip; unzip -q "$t/a.zip" -d "$t"; "$t/aws/install" >/dev/null; rm -rf "$t"; }
bucket=eq-server-$(aws sts get-caller-identity --query Account --output text)
# Which server is meant: EQ_SERVER=beta server.sh status. Without it, the first one.
which=${EQ_SERVER:-main}
machine() { aws ec2 describe-instances --filters Name=tag:eq,Values=server Name=tag:eq-id,Values="$which" Name=instance-state-name,Values=pending,running,stopping,stopped --query "Reservations[0].Instances[0].$1" --output text; }

# Runs shell commands on the machine as root and prints what they say.
on() {
  local id call state=""; id=$(machine InstanceId); [ "$id" != None ] || { echo "There is no server $which"; return 1; }
  call=$(aws ssm send-command --instance-ids "$id" --document-name AWS-RunShellScript --query Command.CommandId --output text \
    --parameters "$(python3 -c 'import base64,json,sys;print(json.dumps({"commands":["echo "+base64.b64encode(sys.argv[1].encode()).decode()+" | base64 -d | bash"],"executionTimeout":["900"]}))' "$1")")
  while :; do
    sleep 1.5; state=$(aws ssm get-command-invocation --command-id "$call" --instance-id "$id" --query Status --output text 2>/dev/null || true)
    case "$state" in ""|Pending|InProgress|Delayed) ;; *) break ;; esac
  done
  aws ssm get-command-invocation --command-id "$call" --instance-id "$id" --query '[StandardOutputContent,StandardErrorContent]' --output text
  [ "$state" = Success ]
}

# Types a line into the server's window and prints the answer.
say() { on "t=\$(date +%s); echo $(printf %q "$1") > /run/eq-console; sleep 2; journalctl -u eq-server --since @\$t -o cat"; }

# The same for the login, which is on the first machine.
login() { which=main on "t=\$(date +%s); echo $(printf %q "$1") > /run/eq-login-console; sleep 2; journalctl -u eq-login --since @\$t -o cat"; }

# The function that knows all servers. docs/reference/hosted-server.md
fleet() { local out; out=$(mktemp); aws lambda invoke --function-name eq-servers --cli-binary-format raw-in-base64-out --payload "$1" "$out" >/dev/null; python3 -m json.tool "$out"; rm "$out"; }

# People play on the first server, and their game fits its version. So only its host decides when it changes.
released() {
  [ "$which" != main ] || [ "${EQ_RELEASE:-}" = "the host asked for it" ] && return 0
  echo "The first server is only updated when its host asks for it, usually with the panel's button, because the players need the same version."
  echo "If the host has asked for this one, put EQ_RELEASE=\"the host asked for it\" before the command. For a test, make a server with: server.sh create"; exit 3
}

nobody() {
  local playing; playing=$(say who | grep -oE '^[0-9]+ playing' || true)
  [ -z "$playing" ] || [ "$playing" = "0 playing" ] && return 0
  echo "$playing. Tell them first with: server.sh say \"say We restart in 5 minutes\", then: server.sh deploy --now"; exit 2
}

build() {
  local godot=${GODOT:-} data=~/.local/share/godot/export_templates/4.8.stable.mono work version
  version=$(date -u +%Y%m%d-%H%M)-$(git -C "$root" rev-parse --short HEAD)
  if ! command -v dotnet >/dev/null; then (apt-get update && apt-get install -y dotnet-sdk-10.0) >/dev/null 2>&1; fi
  if [ -z "$godot" ]; then
    godot=$(ls ~/.cache/eq-godot/*/Godot_v4.8-stable_mono_linux.x86_64 2>/dev/null || true)
    if [ -z "$godot" ]; then
      mkdir -p ~/.cache/eq-godot; curl -fsSL -o /tmp/godot.zip https://github.com/godotengine/godot-builds/releases/download/4.8-stable/Godot_v4.8-stable_mono_linux_x86_64.zip
      unzip -q /tmp/godot.zip -d ~/.cache/eq-godot; rm /tmp/godot.zip; godot=$(ls ~/.cache/eq-godot/*/Godot_v4.8-stable_mono_linux.x86_64)
    fi
  fi
  if [ ! -f "$data/linux_release.x86_64" ]; then
    mkdir -p "$data"; curl -fsSL -o /tmp/tpl.zip https://github.com/godotengine/godot-builds/releases/download/4.8-stable/Godot_v4.8-stable_mono_export_templates.tpz
    unzip -qoj /tmp/tpl.zip templates/linux_release.x86_64 templates/version.txt -d "$data"; rm /tmp/tpl.zip
  fi
  # What is committed, not what lies around in the folder.
  work=$(mktemp -d); git -C "$root" archive HEAD | tar -x -C "$work"; mkdir "$work/out"; touch "$work/out/.gdignore"
  "$godot" --headless --path "$work" --export-release "Linux server" "$work/out/eq-server" > /tmp/eq-export.log 2>&1 || { grep -E 'ERROR|error CS' /tmp/eq-export.log | sort -u | head; exit 1; }
  [ -f "$work/out/data_CampCheckGodot_linuxbsd_x86_64/CampCheckGodot.dll" ] || { echo "The export has no game code, see /tmp/eq-export.log"; exit 1; }
  # Without it the engine keeps its lines back until many have gathered, and the log and the answers to commands come late.
  printf '[application]\nrun/flush_stdout_on_print=true\n' > "$work/out/override.cfg"
  cp -r "$work/tools/hosting" "$work/out/hosting"; rm "$work/out/.gdignore"
  tar -cz -C "$work/out" . | aws s3 cp --only-show-errors - "s3://$bucket/builds/$version.tar.gz"
  # What a new server begins with.
  aws s3 cp --only-show-errors "s3://$bucket/builds/$version.tar.gz" "s3://$bucket/base/game.tar.gz"
  printf %s "$version" | aws s3 cp --only-show-errors - "s3://$bucket/base/version"
  rm -rf "$work"; echo "$version"
}

case "${1:-}" in
  deploy)
    released
    # Players are asked to wait or to leave, never thrown out by accident. Somebody may have come while it was built, so it looks twice.
    [ "${2:-}" = --now ] || nobody
    version=$(build | tail -1); echo "Built $version"
    [ "${2:-}" = --now ] || nobody
    on "set -e; . /etc/eq-server.env; /snap/bin/aws s3 cp --only-show-errors s3://\$BUCKET/builds/$version.tar.gz - | tar -xzO ./hosting/install.sh > /tmp/install.sh; bash /tmp/install.sh $version" ;;
  say) say "${2:?say what}" ;;
  on) on "${2:?which command}" ;;
  login) login "${2:?say what}" ;;
  # With the build that the game on the first machine runs. Whoever plays goes on, and logging in waits a few seconds.
  login-update) which=main; released; on 'v=$(basename "$(readlink /srv/eq/current)"); bash "/srv/eq/builds/$v/hosting/install-login.sh" "$v" again' ;;
  # Rights of the machines: they may put the login's backups away but never read them, because its key is in them.
  login-fence)
    aws iam put-role-policy --role-name eq-server --policy-name eq-login-backups --policy-document '{"Version":"2012-10-17","Statement":[{"Effect":"Deny","Action":["s3:GetObject","s3:GetObjectVersion"],"Resource":["arn:aws:s3:::'"$bucket"'/backups/login/*","arn:aws:s3:::'"$bucket"'/login/*"]}]}' && echo Fenced ;;
  status)
    echo "Machine: $(machine State.Name), $(machine InstanceType), $(machine PublicIpAddress)"
    aws cloudwatch describe-alarms --alarm-name-prefix eq-server --query 'MetricAlarms[].[AlarmName,StateValue]' --output text
    aws freetier get-account-plan-state --region us-east-1 --query '[accountPlanType,accountPlanStatus,accountPlanRemainingCredits.amount,accountPlanExpirationDate]' --output text
    on 'readlink /srv/eq/current; systemctl is-active eq-server; free -m | sed -n 2,3p; df -h / | tail -1; uptime; nft list chain inet everquest game | grep counter'
    say who; say load ;;
  start) aws ec2 start-instances --instance-ids "$(machine InstanceId)" --query 'StartingInstances[].CurrentState.Name' --output text ;;
  stop) released; on 'systemctl stop eq-server' || true; aws ec2 stop-instances --instance-ids "$(machine InstanceId)" --query 'StoppingInstances[].CurrentState.Name' --output text ;;
  servers) fleet '{"verb": "list"}' ;;
  create) fleet "$(python3 -c 'import json,sys; print(json.dumps(dict(zip(("verb","id","name","from"),sys.argv[1:]))))' create "${2:?short name}" "${3:?name}" "${4:-}")" ;;
  remove) fleet "$(python3 -c 'import json,sys; print(json.dumps(dict(verb="remove",id=sys.argv[1],confirm=sys.argv[2])))' "${2:?short name}" "${3:?the short name once more}")" ;;
  resize)
    released
    type=${2:?machine type, such as m7i-flex.large}; id=$(machine InstanceId); before=$(machine InstanceType)
    on 'systemctl stop eq-server.socket eq-server'
    aws ec2 stop-instances --instance-ids "$id" >/dev/null; aws ec2 wait instance-stopped --instance-ids "$id"
    aws ec2 modify-instance-attribute --instance-id "$id" --instance-type "Value=$type" || echo "Amazon refused, it stays $before"
    aws ec2 start-instances --instance-ids "$id" >/dev/null || { aws ec2 modify-instance-attribute --instance-id "$id" --instance-type "Value=$before"; aws ec2 start-instances --instance-ids "$id" >/dev/null; echo "$type did not start, back to $before"; }
    aws ec2 wait instance-running --instance-ids "$id"; machine InstanceType; fleet '{"verb": "recount"}' ;;
  backup) on '/usr/local/sbin/eq-control hourly' ;;
  *) echo "server.sh deploy [--now] | login \"<login command>\" | login-update | login-fence | status | say \"<server command>\" | on \"<shell command>\" | backup | start | stop | resize <type> | servers | create <short name> <name> [<backup of a removed one>] | remove <short name> <short name>"; echo "EQ_SERVER=<short name> before it picks another server than main."; exit 1 ;;
esac
