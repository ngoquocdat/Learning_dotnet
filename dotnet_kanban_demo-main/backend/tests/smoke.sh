#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
tmp=$(mktemp -d)
ASPNETCORE_ENVIRONMENT=Development ConnectionStrings__Kanban="Data Source=$tmp/test.db" \
  dotnet src/Web/bin/Debug/net10.0/Web.dll --urls http://127.0.0.1:0 >"$tmp/log" 2>&1 &
pid=$!
trap 'status=$?; kill "$pid" 2>/dev/null || true; wait "$pid" || true; if ((status)); then tail -60 "$tmp/log"; fi; rm -rf "$tmp"' EXIT
for i in {1..100}; do
    grep -q 'Now listening on' "$tmp/log" && break
    kill -0 "$pid"
    sleep .1
done
url=$(awk '/Now listening on/ {print $NF; exit}' "$tmp/log")
test -n "$url"
python3 - "$url" <<'PY'
import json, sys, urllib.request, urllib.error

def call(method, path, status, body=None, key=None):
    headers = {"Content-Type": "application/json"}
    if key:
        headers["Idempotency-Key"] = key
    data = json.dumps(body).encode() if body is not None else None
    req = urllib.request.Request(sys.argv[1]+path, data, headers, method=method)
    try:
        res = urllib.request.urlopen(req, timeout=10)
    except urllib.error.HTTPError as error:
        res = error
    with res:
        raw = res.read()
        assert res.status == status, (method, path, res.status, raw[:300])
        if status == 200 or status == 201:
            return json.loads(raw)

assert len(call("GET", "/openapi/v1.json", 200)["paths"]) >= 6
boards = "/api/boards"
assert call("GET", boards, 200)["items"]
call("GET", boards+"?page=0", 400)
body = {"name":"CI board"}
call("POST", boards, 400, body)
board = call("POST", boards, 201, body, "board")
assert board == call("POST", boards, 201, body, "board")
call("POST", boards, 409, {"name":"Different"}, "board")
url = boards+"/"+board["id"]
task = call("POST", url+"/tasks", 201, {"title":"New"}, "task")
assert call("GET", url, 200)["tasks"][0]["id"] == task["id"]
path = "/api/tasks/"+task["id"]
call("PATCH", path+"/status", 400, {})
call("PATCH", path+"/title", 400, {"title":" "})
call("PATCH", path+"/title", 204, {"title":"Updated"})
call("PATCH", path+"/status", 204, {"status":"InProgress"})
assert call("GET", path, 200) == dict(task, title="Updated", status="InProgress")
call("GET", "/api/tasks/11111111-1111-1111-1111-111111111111", 404)
print("All seven routes passed")
PY
