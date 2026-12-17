# Blocks get_test_job calls that would raise Unity (the MCP server's focus nudge fires on any call while a run goes).
# Denies: a wait_timeout, or a call while Editor.log shows a [TestRun] started without its [TestRun] ended.
import json
import os
import sys

TAIL_BYTES = 16 * 1024 * 1024
STARTED = b"[TestRun] started"
ENDED = b"[TestRun] ended"


def deny(reason):
    try:
        import time
        with open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "test_job_guard.log"), "a", encoding="utf-8") as f:
            f.write(time.strftime("%Y-%m-%d %H:%M:%S") + "\tdenied\t" + reason[:60] + "\n")
    except OSError:
        pass
    print(json.dumps({"hookSpecificOutput": {
        "hookEventName": "PreToolUse",
        "permissionDecision": "deny",
        "permissionDecisionReason": reason}}))
    sys.exit(0)


def run_open():
    path = os.path.join(os.environ.get("LOCALAPPDATA", ""), "Unity", "Editor", "Editor.log")
    try:
        with open(path, "rb") as f:
            f.seek(0, os.SEEK_END)
            size = f.tell()
            f.seek(max(0, size - TAIL_BYTES))
            data = f.read()
    except OSError:
        return False
    depth = 0
    for line in data.splitlines():
        if line.startswith(STARTED):
            depth += 1
        elif line.startswith(ENDED):
            depth = max(0, depth - 1)
    return depth > 0


def main():
    try:
        call = json.load(sys.stdin)
    except ValueError:
        return
    args = call.get("tool_input") or {}
    if args.get("wait_timeout"):
        deny("get_test_job with wait_timeout raises Unity (focus nudge). Wait with the background Editor.log watcher "
             "for the run's final [TestRun] ended, then call get_test_job once without wait_timeout (40-testing §4).")
    if run_open():
        deny("A test run is still going (Editor.log: [TestRun] started without its ended). get_test_job now raises Unity. "
             "Sleep on the background watcher until the final [TestRun] ended, then call once (40-testing §4).")


main()
