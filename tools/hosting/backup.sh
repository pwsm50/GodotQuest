#!/bin/bash
# Makes a backup with the server's own command and copies it out of the machine.
set -euo pipefail
. /etc/eq-server.env
systemctl is-active -q eq-server || exit 0
mark=$(mktemp); echo backup > /run/eq-console
for _ in $(seq 60); do
  sleep 1; file=$(find /srv/eq/data/backups -name 'server-*.zip' -newer "$mark" | sort | tail -1)
  [ -n "$file" ] && break
done
rm -f "$mark"; [ -n "$file" ] || { echo "No backup was made"; exit 1; }
/snap/bin/aws s3 cp --only-show-errors "$file" "s3://$BUCKET/backups/$(basename "$file")"
echo "Saved $(basename "$file")"
