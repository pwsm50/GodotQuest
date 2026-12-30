#!/bin/bash
# The server's own name, which the host sets in the panel, decides. Amazon's label only follows it, never the other way round.
set -euo pipefail
name=$(python3 -I -c 'import json; print(" ".join(json.load(open("/srv/eq/data/server.json"))["Name"].split())[:100])')
[ -n "$name" ] || exit 0
[ "$(cat /run/eq-control/name 2>/dev/null)" != "$name" ] || exit 0
/snap/bin/aws ec2 create-tags --region us-east-2 --resources "$(cat /var/lib/cloud/data/instance-id)" --tags "$(python3 -I -c 'import json,sys; print(json.dumps([{"Key": "eq-name", "Value": sys.argv[1]}]))' "$name")"
mkdir -p /run/eq-control; printf %s "$name" > /run/eq-control/name
