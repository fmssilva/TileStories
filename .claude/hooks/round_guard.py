# SubagentStop guard for the builder: a round in Stage build cannot end while tools/round_check.py has open rows.
import json
import os
import re
import subprocess
import sys
import tempfile

LIMIT = 4


def main():
    try:
        call = json.load(sys.stdin)
    except ValueError:
        return 0
    root = os.environ.get("CLAUDE_PROJECT_DIR") or call.get("cwd") or "."
    agent = re.sub(r"\W", "", str(call.get("agent_id", "x")))
    count = os.path.join(tempfile.gettempdir(), f"ts_round_guard_{agent}.txt")
    used = int(open(count).read() or 0) if os.path.isfile(count) else 0
    if used >= LIMIT:
        return 0
    why = problem(root, str(call.get("last_assistant_message", "")))
    if not why:
        return 0
    with open(count, "w") as f:
        f.write(str(used + 1))
    print(why, file=sys.stderr)
    return 2


def problem(root, message):
    m = re.search(r"^\W*Round:\W*([\w.\-]+)", message, re.M)
    if not m:
        return "Start the report with `Round: <id>` (the file name in proj_guides/rounds/)."
    path = os.path.join(root, "proj_guides", "rounds", m.group(1) + ".md")
    if not os.path.isfile(path):
        return f"No round file {m.group(1)}.md in proj_guides/rounds/. Use its exact name."
    with open(path, encoding="utf-8") as f:
        if not re.search(r"^Stage:\s*build\b", f.read(), re.M):
            return ""
    out = subprocess.run([sys.executable, os.path.join(root, "tools", "round_check.py"), m.group(1)], cwd=root,
                         capture_output=True, text=True, encoding="utf-8", errors="replace")
    if out.returncode == 0:
        return ""
    return ("round_check is not green. Fix the OPEN rows, or write `blocked: <why>` in the State of a row you cannot "
            "prove, then report again.\n" + (out.stdout + out.stderr)[-2500:])


if __name__ == "__main__":
    sys.exit(main())
