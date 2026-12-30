#!/bin/bash
# Runs on the server as root. install-login.sh <version> [again]: the login server from a build that is already in /srv/eq/builds.
# Without "again" a login that is installed stays as it is, so an update of the game never touches it.
set -euo pipefail
version=$1; again=${2:-}; here=$(cd "$(dirname "$0")" && pwd)
. /etc/eq-server.env
cd /srv/eq-login
if [ -L current ] && [ "$again" != again ]; then exit 0; fi
mkdir -p builds data home; chown root:eq-login . builds; chmod 750 . builds; chown eq-login:eq-login data home; chmod 700 data home
rm -rf builds/.new; cp -r "/srv/eq/builds/$version" builds/.new; chown -R root:root builds/.new; chmod -R a+rX,go-w builds/.new
rm -rf "builds/$version.old"; [ ! -d "builds/$version" ] || mv "builds/$version" "builds/$version.old"; mv builds/.new "builds/$version"
install -m 700 "$here/login-backup.sh" backup.sh
cp "$here"/eq-login*.service "$here"/eq-login*.socket "$here"/eq-login*.timer /etc/systemd/system/; systemctl daemon-reload
# The first time it takes over the accounts of the game on this machine, with their passwords.
if [ ! -L current ] && [ -f /srv/eq/data/accounts.json ]; then
  runuser -u eq -- cat /srv/eq/data/accounts.json > /tmp/import.$$; install -o eq-login -g eq-login -m 600 /tmp/import.$$ data/import.json; rm /tmp/import.$$
fi
run() {
  local since; since=$(date +%s)
  systemctl stop eq-login.socket eq-login; ln -sfn "$1" current; systemctl reset-failed eq-login 2>/dev/null || true
  systemctl start eq-login.socket eq-login
  for _ in $(seq 40); do sleep 1; journalctl -u eq-login --since "@$since" -o cat | grep -q 'is open on UDP port' && return 0; done
  return 1
}
before=$(readlink current || true)
if run "builds/$version"; then
  systemctl enable -q eq-login.socket eq-login eq-login-backup.timer; systemctl restart eq-login-backup.timer
  echo "The login runs $version"
  for old in builds/*/; do case "$old" in "builds/$version/"|"$before/") ;; *) rm -rf "$old" ;; esac; done
  exit 0
fi
echo "The login $version did not start:"; journalctl -u eq-login -n 40 -o cat
if [ -n "$before" ] && [ "$before" != "builds/$version" ]; then run "$before" && echo "The login went back to $before"
elif [ -z "$before" ]; then systemctl stop eq-login.socket eq-login; rm current; fi
exit 1
