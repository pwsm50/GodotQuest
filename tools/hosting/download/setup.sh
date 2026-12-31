#!/bin/bash
# Makes or renews the function eq-download, the address where players get the setup file. docs/reference/setup-download.md
#   setup.sh              after a change of eq_download.py; the address stays
#   setup.sh address      prints the address. Anybody who has it can download: never put it into the repository
#   setup.sh new-address  makes the old address useless and prints a new one
#   setup.sh off | on     closes or opens the address
set -euo pipefail
export AWS_ACCESS_KEY_ID="${GAME_AWS_KEY_ID:?Not in this session}" AWS_SECRET_ACCESS_KEY="${GAME_AWS_SECRET:?Not in this session}" AWS_DEFAULT_REGION=us-east-2 AWS_PAGER=
unset AWS_SESSION_TOKEN
command -v aws >/dev/null || { t=$(mktemp -d); curl -fsS -o "$t/a.zip" https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip; unzip -q "$t/a.zip" -d "$t"; "$t/aws/install" >/dev/null; rm -rf "$t"; }
f=eq-download; limit=25; here=$(cd "$(dirname "$0")" && pwd); work=$(mktemp -d); trap 'rm -rf "$work"' EXIT
account=$(aws sts get-caller-identity --query Account --output text); bucket=eq-server-$account; r=us-east-2; arn=arn:aws:lambda:$r:$account:function:$f
key=$(aws lambda get-function-configuration --function-name $f --query Environment.Variables.KEY --output text 2>/dev/null || true)
address() { echo "$(aws lambda get-function-url-config --function-name $f --query FunctionUrl --output text)$key"; }
case "${1:-}" in
  address) address; exit;;
  off) aws lambda put-function-concurrency --function-name $f --reserved-concurrent-executions 0 >/dev/null; echo Closed; exit;;
  on) aws lambda delete-function-concurrency --function-name $f; echo Open; exit;;
  new-address) key="";;
  "") ;;
  *) sed -n 2,7p "$0"; exit 1;;
esac
[ -n "$key" ] && [ "$key" != None ] || key=$(python3 -c 'import secrets; print(secrets.token_urlsafe(24))')

aws iam get-role --role-name $f >/dev/null 2>&1 || { aws iam create-role --role-name $f --assume-role-policy-document '{"Version":"2012-10-17","Statement":[{"Effect":"Allow","Principal":{"Service":"lambda.amazonaws.com"},"Action":"sts:AssumeRole"}]}' >/dev/null; sleep 10; }
cat > "$work/policy.json" <<J
{"Version": "2012-10-17", "Statement": [
 {"Effect": "Allow", "Action": "s3:GetObject", "Resource": ["arn:aws:s3:::$bucket/setups/*", "arn:aws:s3:::$bucket/downloads/*"]},
 {"Effect": "Allow", "Action": "s3:PutObject", "Resource": "arn:aws:s3:::$bucket/downloads/*"},
 {"Effect": "Allow", "Action": "s3:DeleteObject", "Resource": "arn:aws:s3:::$bucket/setups/CampCheck-Setup-*"},
 {"Effect": "Allow", "Action": "s3:ListBucket", "Resource": "arn:aws:s3:::$bucket", "Condition": {"StringLike": {"s3:prefix": ["setups/*", "downloads/*"]}}},
 {"Effect": "Allow", "Action": ["logs:CreateLogStream", "logs:PutLogEvents"], "Resource": "arn:aws:logs:$r:$account:log-group:/aws/lambda/$f:*"}]}
J
aws iam put-role-policy --role-name $f --policy-name $f --policy-document "file://$work/policy.json"
aws logs create-log-group --log-group-name /aws/lambda/$f 2>/dev/null || true
aws logs put-retention-policy --log-group-name /aws/lambda/$f --retention-in-days 30
(cd "$here" && python3 -c 'import sys,zipfile; zipfile.ZipFile(sys.argv[1],"w",zipfile.ZIP_DEFLATED).write("eq_download.py")' "$work/f.zip")
settings="Variables={BUCKET=$bucket,KEY=$key,LIMIT=$limit}"
if aws lambda get-function --function-name $f >/dev/null 2>&1; then
  aws lambda update-function-code --function-name $f --zip-file "fileb://$work/f.zip" >/dev/null; aws lambda wait function-updated-v2 --function-name $f
  aws lambda update-function-configuration --function-name $f --environment "$settings" >/dev/null
else
  aws lambda create-function --function-name $f --runtime python3.13 --handler eq_download.handler --role "arn:aws:iam::$account:role/$f" --timeout 15 --memory-size 256 --environment "$settings" --zip-file "fileb://$work/f.zip" --tags Name=eq-server >/dev/null
fi
aws lambda wait function-updated-v2 --function-name $f
aws lambda get-function-url-config --function-name $f >/dev/null 2>&1 || aws lambda create-function-url-config --function-name $f --auth-type NONE >/dev/null
aws lambda add-permission --function-name $f --statement-id address --action lambda:InvokeFunctionUrl --principal '*' --function-url-auth-type NONE >/dev/null 2>&1 || true
aws lambda add-permission --function-name $f --statement-id address-call --action lambda:InvokeFunction --principal '*' --invoked-via-function-url >/dev/null 2>&1 || true
aws lambda add-permission --function-name $f --statement-id new-setup --action lambda:InvokeFunction --principal s3.amazonaws.com --source-arn "arn:aws:s3:::$bucket" --source-account "$account" >/dev/null 2>&1 || true
# The bucket has one list of notifications, so this takes over what others may have put there.
aws s3api get-bucket-notification-configuration --bucket "$bucket" --output json > "$work/now.json"
python3 - "$work/now.json" "$arn" > "$work/new.json" <<'P'
import json, sys
now = json.loads(open(sys.argv[1]).read() or "{}"); now.pop("ResponseMetadata", None)
mine = dict(Id="new-setup", LambdaFunctionArn=sys.argv[2], Events=["s3:ObjectCreated:*"], Filter=dict(Key=dict(FilterRules=[dict(Name="prefix", Value="setups/latest.json")])))
now["LambdaFunctionConfigurations"] = [c for c in now.get("LambdaFunctionConfigurations", []) if c.get("Id") != "new-setup"] + [mine]
print(json.dumps(now))
P
aws s3api put-bucket-notification-configuration --bucket "$bucket" --notification-configuration "file://$work/new.json"
echo Ready
[ "${1:-}" != new-address ] || address
