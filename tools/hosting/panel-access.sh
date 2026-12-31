#!/bin/bash
# Makes or renews what the control panel needs at Amazon: the order "eq-control" and the user "eq-panel", who may give it to every machine with
# the tag eq=server and little else. New servers come from the function eq-servers, which keeps limits of its own.
# The key of that user is made by the host alone, on Amazon's page. docs/reference/control-panel.md
set -euo pipefail
export AWS_ACCESS_KEY_ID="${GAME_AWS_KEY_ID:?Not in this session}" AWS_SECRET_ACCESS_KEY="${GAME_AWS_SECRET:?Not in this session}" AWS_DEFAULT_REGION=us-east-2 AWS_PAGER=
unset AWS_SESSION_TOKEN
command -v aws >/dev/null || { t=$(mktemp -d); curl -fsS -o "$t/a.zip" https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip; unzip -q "$t/a.zip" -d "$t"; "$t/aws/install" >/dev/null; rm -rf "$t"; }
account=$(aws sts get-caller-identity --query Account --output text); bucket=eq-server-$account
work=$(mktemp -d); trap 'rm -rf "$work"' EXIT

# The verb comes from a list and the data has no character that a shell would act on.
cat > "$work/document.json" <<'J'
{"schemaVersion": "2.2", "description": "The orders of the EverQuest server's control panel",
 "parameters": {
  "verb": {"type": "String", "allowedValues": ["look", "login", "history", "part", "page", "command", "character", "people", "cancel", "start", "stop", "restart", "reboot", "backup", "restore", "reset", "update"]},
  "data": {"type": "String", "default": "", "allowedPattern": "^[A-Za-z0-9+/=]*$"}},
 "mainSteps": [{"action": "aws:runShellScript", "name": "order", "inputs": {"timeoutSeconds": "60", "runCommand": ["/usr/local/sbin/eq-control '{{ verb }}' '{{ data }}'"]}}]}
J
if aws ssm describe-document --name eq-control >/dev/null 2>&1; then
  new=$(aws ssm update-document --name eq-control --content "file://$work/document.json" --document-version '$LATEST' --query DocumentDescription.DocumentVersion --output text 2>"$work/said") || { grep -q DuplicateDocumentContent "$work/said" || { cat "$work/said"; exit 1; }; new=""; }
  [ -z "$new" ] || aws ssm update-document-default-version --name eq-control --document-version "$new" >/dev/null
else aws ssm create-document --name eq-control --document-type Command --target-type /AWS::EC2::Instance --content "file://$work/document.json" --tags Key=Name,Value=eq-server >/dev/null; fi

cat > "$work/policy.json" <<J
{"Version": "2012-10-17", "Statement": [
 {"Effect": "Allow", "Action": "ssm:SendCommand", "Resource": "arn:aws:ssm:us-east-2:$account:document/eq-control"},
 {"Effect": "Allow", "Action": "ssm:SendCommand", "Resource": "arn:aws:ec2:us-east-2:$account:instance/*", "Condition": {"StringEquals": {"ssm:resourceTag/eq": "server"}}},
 {"Effect": "Allow", "Action": ["ssm:GetCommandInvocation", "ec2:DescribeInstances", "freetier:GetAccountPlanState"], "Resource": "*"},
 {"Effect": "Allow", "Action": ["ec2:StartInstances", "ec2:StopInstances"], "Resource": "arn:aws:ec2:us-east-2:$account:instance/*", "Condition": {"StringEquals": {"ec2:ResourceTag/eq": "server"}}},
 {"Effect": "Allow", "Action": "lambda:InvokeFunction", "Resource": "arn:aws:lambda:us-east-2:$account:function:eq-servers"},
 {"Effect": "Allow", "Action": ["s3:PutObject", "s3:AbortMultipartUpload"], "Resource": ["arn:aws:s3:::$bucket/panel-builds/*", "arn:aws:s3:::$bucket/setups/*"]}]}
J
aws iam get-user --user-name eq-panel >/dev/null 2>&1 || aws iam create-user --user-name eq-panel --tags Key=Name,Value=eq-server >/dev/null
aws iam put-user-policy --user-name eq-panel --policy-name eq-panel --policy-document "file://$work/policy.json"
echo "Ready. Keys of eq-panel: $(aws iam list-access-keys --user-name eq-panel --query 'length(AccessKeyMetadata)' --output text)"
aws s3api get-bucket-lifecycle-configuration --bucket "$bucket" --output json
