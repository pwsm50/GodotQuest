#!/bin/bash
# Copies the newest backup of the login to the private storage, apart from those of the game. The login makes one every hour by itself.
# This machine may put them there but not read them back (install-login.sh and docs/reference/login-server.md).
set -euo pipefail
. /etc/eq-server.env
# As the login's own user, so a file that the login could have prepared leads nowhere.
as() { runuser -u eq-login -- "$@"; }
folder=/srv/eq-login/data/backups
newest=$(as ls -1 "$folder" | grep -E '^login-[0-9]{4}-[0-9-]+\.zip$' | tail -1)
[ -n "$newest" ] || { echo "The login has made no backup yet."; exit 1; }
[ "$newest" != "$(cat /srv/eq-login/copied 2>/dev/null)" ] || exit 0
draft=$(mktemp); trap 'rm -f "$draft"' EXIT
as cat "$folder/$newest" > "$draft"
python3 -I -c 'import sys, zipfile; z = zipfile.ZipFile(sys.argv[1]); assert z.testzip() is None and {"accounts.json", "ticket.key", "server.key"} <= set(z.namelist())' "$draft"
/snap/bin/aws s3 cp --only-show-errors "$draft" "s3://$BUCKET/backups/login/$newest"
# Those with a date go after 30 days. This one stays, also when the login has been off for longer.
/snap/bin/aws s3 cp --only-show-errors "$draft" "s3://$BUCKET/login/latest.zip"
echo "$newest" > /srv/eq-login/copied
