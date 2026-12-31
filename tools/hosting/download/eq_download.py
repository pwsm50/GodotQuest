"""The function eq-download: one address for the players' setup file. See docs/reference/setup-download.md.

A visit shows a page with the newest version. Its button counts a download and leads to a link of Amazon's that is good for one minute, so
the storage stays private and nobody has to renew anything. The same function is called when a new setups/latest.json has arrived, and then
removes the setup files before the last two.
"""
import datetime, hmac, html, json, os, re
from zoneinfo import ZoneInfo
import boto3
from botocore.config import Config
from botocore.exceptions import ClientError

BUCKET, KEY, LIMIT = os.environ["BUCKET"], os.environ["KEY"], int(os.environ["LIMIT"])
NAME = re.compile(r"CampCheck-Setup-[0-9A-Za-z-]+(\.[0-9A-Za-z-]+)*\.exe")
RELEASE = re.compile(r"(beta-)?v\d+\.\d+\.\d+")
REGION = os.environ.get("AWS_REGION", "us-east-2")
s3 = boto3.client("s3", region_name=REGION, endpoint_url=f"https://s3.{REGION}.amazonaws.com", config=Config(signature_version="s3v4", s3={"addressing_style": "virtual"}))


def answer(code, body, **headers):
    page = f"""<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>CampCheck</title><style>
body{{margin:0;background:#14161c;color:#ddd8cc;font:17px/1.55 system-ui,sans-serif}}main{{max-width:620px;margin:auto;padding:56px 22px}}
h1{{color:#e6c878;font:600 38px Georgia,serif;margin:0 0 4px}}h2{{color:#e6c878;font-size:19px;margin:30px 0 6px}}h3{{font-size:17px;margin:18px 0 4px}}
p{{margin:6px 0}}ul{{margin:4px 0;padding-left:22px}}button{{margin:22px 0 4px;padding:13px 26px;font:600 18px system-ui,sans-serif;color:#14161c;background:#e6c878;border:0;border-radius:7px;cursor:pointer}}
button:hover,button:focus-visible{{background:#f5dc98}}small{{color:#a39e92}}</style></head><body><main><h1>CampCheck</h1>{body}</main></body></html>"""
    return dict(statusCode=code, body=page, headers={"Content-Type": "text/html; charset=utf-8", "Cache-Control": "no-store", "Referrer-Policy": "no-referrer",
        "X-Robots-Tag": "noindex, nofollow", "X-Content-Type-Options": "nosniff", "Content-Security-Policy": "default-src 'none'; style-src 'unsafe-inline'; frame-ancestors 'none'", **headers})


def newest():
    """What the last release says of itself, or None before the first one."""
    try:
        latest = json.loads(s3.get_object(Bucket=BUCKET, Key="setups/latest.json")["Body"].read())
        if not NAME.fullmatch(latest["setup"]): raise ValueError("odd file name")
        latest["bytes"] = s3.head_object(Bucket=BUCKET, Key="setups/" + latest["setup"])["ContentLength"]
        return latest
    except ClientError as e:
        if e.response["Error"]["Code"] in ("NoSuchKey", "404"): return None
        raise


def news(text):
    """Plain text with headings and lines that begin with "- "."""
    out, open_list = [], False
    for line in (l.strip() for l in str(text or "").splitlines()):
        if not line: continue
        item = line.startswith("- ")
        if item != open_list: out.append("<ul>" if item else "</ul>"); open_list = item
        out.append(f"<li>{html.escape(line[2:])}</li>" if item else f"<h3>{html.escape(line.lstrip('# '))}</h3>")
    return "".join(out) + ("</ul>" if open_list else "")


def count():
    """Adds one to today's downloads (UTC). False when the day is used up. A write only succeeds on what was read, so none gets lost."""
    where = f"downloads/{datetime.datetime.now(datetime.timezone.utc):%Y-%m-%d}.json"
    for _ in range(8):
        try:
            found = s3.get_object(Bucket=BUCKET, Key=where)
            n, only = json.loads(found["Body"].read())["n"], dict(IfMatch=found["ETag"])
        except ClientError as e:
            if e.response["Error"]["Code"] != "NoSuchKey": raise
            n, only = 0, dict(IfNoneMatch="*")
        if n >= LIMIT: return False
        try:
            s3.put_object(Bucket=BUCKET, Key=where, Body=json.dumps(dict(n=n + 1)), ContentType="application/json", **only)
            return True
        except ClientError as e:
            if e.response["ResponseMetadata"]["HTTPStatusCode"] not in (409, 412): raise
    return False


def tidy():
    latest = newest()
    if not latest: return
    files = [f for page in s3.get_paginator("list_objects_v2").paginate(Bucket=BUCKET, Prefix="setups/CampCheck-Setup-") for f in page.get("Contents", [])]
    files.sort(key=lambda f: f["LastModified"], reverse=True)
    for f in files[2:]:
        if f["Key"] != "setups/" + latest["setup"]: s3.delete_object(Bucket=BUCKET, Key=f["Key"]); print("removed", f["Key"])


def handler(event, context):
    if "Records" in event: return tidy()
    http = event["requestContext"]["http"]
    if not hmac.compare_digest(event.get("rawPath", "").strip("/").encode(), KEY.encode()): return answer(404, "<p>There is nothing here.</p>")
    latest = newest()
    if not latest: return answer(200, "<p>The first setup file is not here yet. Please come back later.</p>")
    if http["method"] == "POST":
        if not count(): return answer(429, "<p>There were too many downloads today. Please try again tomorrow, or ask Paul.</p>")
        link = s3.generate_presigned_url("get_object", Params=dict(Bucket=BUCKET, Key="setups/" + latest["setup"], ResponseContentDisposition=f'attachment; filename="{latest["setup"]}"'), ExpiresIn=60)
        return dict(statusCode=303, headers={"Location": link, "Cache-Control": "no-store", "Referrer-Policy": "no-referrer"}, body="")
    made = datetime.datetime.fromisoformat(str(latest["made"]).replace("Z", "+00:00"))
    if made.tzinfo is None: made = made.replace(tzinfo=datetime.timezone.utc)
    try: made = made.astimezone(ZoneInfo("America/New_York"))
    except Exception: pass
    fresh, day = news(latest.get("news")), f"{made:%B} {made.day}, {made.year}"
    release = str(latest.get("version", ""))
    return answer(200, (f"<p><b>{release}</b>, {day}</p>" if RELEASE.fullmatch(release) else f"<p>Version of {day}</p>")
        + ("<p><b>Everybody needs this version.</b> Older ones can't join the server any more.</p>" if latest.get("needed") else "")
        + f'<form method="post"><button>Download for Windows</button></form><small>{latest["bytes"] / 1e6:.0f} MB. The steps are in #how-to-install on Discord.</small>'
        + (f"<h2>What's new</h2>{fresh}" if fresh else ""))
