#!/bin/bash
# Runs on the server as root. install.sh <version>: takes that build from the private storage and starts it.
set -euo pipefail
version=$1; . /etc/eq-server.env
cd /srv/eq; mkdir -p builds data
if [ ! -d "builds/$version" ]; then
  rm -rf builds/.new; mkdir builds/.new
  /snap/bin/aws s3 cp --only-show-errors "s3://$BUCKET/builds/$version.tar.gz" - | tar -xz -C builds/.new
  mv builds/.new "builds/$version"
fi
chown -R root:root builds; chmod -R go-w builds; chown eq:eq data
rm -rf hosting; cp -r "builds/$version/hosting" hosting; chmod 755 hosting/*.sh
cp hosting/*.service hosting/*.socket hosting/*.timer /etc/systemd/system/
# Rules that do not parse stop everything here, and the running server stays as it is.
nft -c -f hosting/nftables.conf; cp hosting/nftables.conf /etc/nftables.conf; nft -f /etc/nftables.conf
systemctl daemon-reload
systemctl enable -q nftables eq-shape eq-server.socket eq-server eq-backup.timer
systemctl restart eq-shape; systemctl start eq-backup.timer
systemctl stop eq-server; ln -sfn "builds/$version" current
systemctl start eq-server.socket eq-server
# The last three builds stay, for going back.
ls -1dt builds/*/ | tail -n +4 | xargs -r rm -rf
for _ in $(seq 60); do sleep 1; journalctl -u eq-server --since -70s -o cat | grep -q 'is open on UDP port' && { echo "Running $version"; exit 0; }; done
echo "The server did not start:"; journalctl -u eq-server -n 40 -o cat; exit 1
