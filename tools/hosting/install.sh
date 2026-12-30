#!/bin/bash
# Runs on the server as root. install.sh <version>: takes that build from the private storage and starts it.
set -euo pipefail
version=$1; . /etc/eq-server.env
cd /srv/eq; mkdir -p builds data home /run/eq-control
# The game may write to its data and its home only. Otherwise a break-in could put its own files where root takes them from.
chown root:eq . && chmod 750 . && chown eq:eq home
# Never while the control panel puts a backup back or changes the version.
exec 9> /run/eq-control/lock; flock -w 900 9
if [ ! -d "builds/$version" ]; then
  rm -rf builds/.new; mkdir builds/.new
  /snap/bin/aws s3 cp --only-show-errors "s3://$BUCKET/builds/$version.tar.gz" - | tar -xz -C builds/.new
  mv builds/.new "builds/$version"
fi
chown -R root:root builds; chmod -R go-w builds; chown eq:eq data
rm -rf hosting; cp -r "builds/$version/hosting" hosting; chmod 755 hosting/*.sh
# What the control panel and the hourly backup run. The panel's own updates never bring a new one.
install -m 755 hosting/eq-control.py /usr/local/sbin/eq-control
cp $(ls hosting/*.service hosting/*.socket hosting/*.timer | grep -v eq-login) /etc/systemd/system/
# The firewall names this user, so it has to exist everywhere, also where no login runs.
id -u eq-login >/dev/null 2>&1 || useradd --system --home-dir /srv/eq-login --shell /usr/sbin/nologin eq-login
# Rules that do not parse stop everything here, and the running server stays as it is.
nft -c -f hosting/nftables.conf; cp hosting/nftables.conf /etc/nftables.conf; nft -f /etc/nftables.conf
systemctl daemon-reload
systemctl enable -q nftables eq-shape eq-server.socket eq-server eq-backup.timer eq-watch.timer
systemctl restart eq-shape; systemctl restart eq-backup.timer eq-watch.timer
# Starts a build and waits until it is open.
run() {
  local since; since=$(date +%s)
  systemctl stop eq-server.socket eq-server; ln -sfn "$1" current; systemctl reset-failed eq-server || true
  systemctl start eq-server.socket eq-server
  for _ in $(seq 90); do sleep 1; journalctl -u eq-server --since "@$since" -o cat | grep -q 'is open on UDP port' && return 0; done
  return 1
}
before=$(readlink current || true)
if run "builds/$version"; then
  echo "Running $version"
  # The login for all servers lives on the first machine. Once there, only "server.sh login-update" changes or restarts it.
  if [ "${SERVER:-main}" = main ]; then mkdir -p /srv/eq-login; bash "builds/$version/hosting/install-login.sh" "$version" || echo "The login needs a look."; fi
  # The last three builds stay, for going back.
  ls -1dt builds/*/ | tail -n +4 | grep -v "/$version/" | xargs -r rm -rf || true
  exit 0
fi
echo "$version did not start:"; journalctl -u eq-server -n 40 -o cat
if [ -n "$before" ] && [ "$before" != "builds/$version" ]; then run "$before" && echo "Went back to $before"; fi
exit 1
