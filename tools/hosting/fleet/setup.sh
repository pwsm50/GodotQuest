#!/bin/bash
# Makes or renews the function eq-servers with its role. Run it again after every change of eq_servers.py.
set -euo pipefail
export AWS_ACCESS_KEY_ID="${GAME_AWS_KEY_ID:?Not in this session}" AWS_SECRET_ACCESS_KEY="${GAME_AWS_SECRET:?Not in this session}" AWS_DEFAULT_REGION=us-east-2 AWS_PAGER=
unset AWS_SESSION_TOKEN
here=$(cd "$(dirname "$0")" && pwd); work=$(mktemp -d); trap 'rm -rf "$work"' EXIT
account=$(aws sts get-caller-identity --query Account --output text); bucket=eq-server-$account; r=us-east-2
group=$(aws ec2 describe-security-groups --filters Name=group-name,Values=eq-server --query 'SecurityGroups[0].GroupId' --output text)
subnet=$(aws ec2 describe-subnets --filters Name=availability-zone,Values=${r}a --query 'Subnets[0].SubnetId' --output text)
news=arn:aws:sns:$r:$account:eq-server-news; costs=arn:aws:sns:$r:$account:eq-server-budget
aws iam get-role --role-name eq-servers >/dev/null 2>&1 || { aws iam create-role --role-name eq-servers --assume-role-policy-document '{"Version":"2012-10-17","Statement":[{"Effect":"Allow","Principal":{"Service":"lambda.amazonaws.com"},"Action":"sts:AssumeRole"}]}' >/dev/null; sleep 10; }
cat > "$work/policy.json" <<J
{"Version": "2012-10-17", "Statement": [
 {"Effect": "Allow", "Action": ["ec2:DescribeInstances", "ec2:DescribeAddresses", "ssm:GetCommandInvocation"], "Resource": "*"},
 {"Effect": "Allow", "Action": "ssm:GetParameter", "Resource": "arn:aws:ssm:$r::parameter/aws/service/canonical/*"},
 {"Effect": "Allow", "Action": "ec2:RunInstances", "Resource": "arn:aws:ec2:$r:$account:instance/*", "Condition": {"StringEquals": {"ec2:InstanceType": "t3.small", "aws:RequestTag/eq": "server"}}},
 {"Effect": "Allow", "Action": "ec2:RunInstances", "Resource": "arn:aws:ec2:$r:$account:volume/*", "Condition": {"NumericLessThanEquals": {"ec2:VolumeSize": "24"}}},
 {"Effect": "Allow", "Action": "ec2:RunInstances", "Resource": ["arn:aws:ec2:$r::image/*", "arn:aws:ec2:$r:$account:network-interface/*", "arn:aws:ec2:$r:$account:subnet/$subnet", "arn:aws:ec2:$r:$account:security-group/$group"]},
 {"Effect": "Allow", "Action": "ec2:CreateTags", "Resource": "arn:aws:ec2:$r:$account:*/*", "Condition": {"StringEquals": {"ec2:CreateAction": ["RunInstances", "AllocateAddress"]}}},
 {"Effect": "Allow", "Action": "iam:PassRole", "Resource": "arn:aws:iam::$account:role/eq-server"},
 {"Effect": "Allow", "Action": ["ec2:AllocateAddress"], "Resource": "arn:aws:ec2:$r:$account:elastic-ip/*", "Condition": {"StringEquals": {"aws:RequestTag/eq": "server"}}},
 {"Effect": "Allow", "Action": ["ec2:ReleaseAddress", "ec2:AssociateAddress", "ec2:DisassociateAddress", "ec2:TerminateInstances", "ec2:StopInstances", "ec2:ModifyInstanceAttribute"], "Resource": "arn:aws:ec2:$r:$account:*/*", "Condition": {"StringEquals": {"ec2:ResourceTag/eq": "server"}}},
 {"Effect": "Allow", "Action": ["ec2:AssociateAddress", "ec2:DisassociateAddress"], "Resource": "arn:aws:ec2:$r:$account:network-interface/*"},
 {"Effect": "Allow", "Action": "ssm:SendCommand", "Resource": "arn:aws:ec2:$r:$account:instance/*", "Condition": {"StringEquals": {"ssm:resourceTag/eq": "server"}}},
 {"Effect": "Allow", "Action": "ssm:SendCommand", "Resource": "arn:aws:ssm:$r::document/AWS-RunShellScript"},
 {"Effect": "Allow", "Action": ["cloudwatch:PutMetricAlarm", "cloudwatch:DeleteAlarms"], "Resource": "arn:aws:cloudwatch:$r:$account:alarm:eq-server-*"},
 {"Effect": "Allow", "Action": ["budgets:ViewBudget", "budgets:ModifyBudget"], "Resource": "arn:aws:budgets::$account:budget/eq-server"},
 {"Effect": "Allow", "Action": ["s3:GetObject", "s3:PutObject"], "Resource": ["arn:aws:s3:::$bucket/status/*", "arn:aws:s3:::$bucket/removed/*"]},
 {"Effect": "Allow", "Action": "s3:ListBucket", "Resource": "arn:aws:s3:::$bucket"},
 {"Effect": "Allow", "Action": "lambda:InvokeFunction", "Resource": "arn:aws:lambda:$r:$account:function:eq-servers"},
 {"Effect": "Allow", "Action": "sns:Publish", "Resource": "$news"},
 {"Effect": "Allow", "Action": ["logs:CreateLogGroup", "logs:CreateLogStream", "logs:PutLogEvents"], "Resource": "arn:aws:logs:$r:$account:*"}]}
J
aws iam put-role-policy --role-name eq-servers --policy-name eq-servers --policy-document "file://$work/policy.json"
(cd "$here" && python3 -c 'import sys,zipfile; zipfile.ZipFile(sys.argv[1],"w",zipfile.ZIP_DEFLATED).write("eq_servers.py")' "$work/f.zip")
settings="Variables={ACCOUNT=$account,BUCKET=$bucket,GROUP=$group,SUBNET=$subnet,NEWS=$news}"
if aws lambda get-function --function-name eq-servers >/dev/null 2>&1; then
  aws lambda update-function-code --function-name eq-servers --zip-file "fileb://$work/f.zip" >/dev/null; aws lambda wait function-updated-v2 --function-name eq-servers
  aws lambda update-function-configuration --function-name eq-servers --timeout 300 --environment "$settings" >/dev/null
else
  aws lambda create-function --function-name eq-servers --runtime python3.13 --handler eq_servers.handler --role "arn:aws:iam::$account:role/eq-servers" --timeout 300 --memory-size 256 --environment "$settings" --zip-file "fileb://$work/f.zip" >/dev/null
fi
aws lambda wait function-updated-v2 --function-name eq-servers
# A second try could make a second server.
aws lambda put-function-event-invoke-config --function-name eq-servers --maximum-retry-attempts 0 >/dev/null
# The budget tells the function, which then turns all servers off.
aws lambda add-permission --function-name eq-servers --statement-id costs --action lambda:InvokeFunction --principal sns.amazonaws.com --source-arn "$costs" >/dev/null 2>&1 || true
aws sns subscribe --topic-arn "$costs" --protocol lambda --notification-endpoint "arn:aws:lambda:$r:$account:function:eq-servers" >/dev/null
aws logs create-log-group --log-group-name /aws/lambda/eq-servers 2>/dev/null || true
aws logs put-retention-policy --log-group-name /aws/lambda/eq-servers --retention-in-days 30
echo Ready
