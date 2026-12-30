# Blocks any tool call that switches off a tool's own safety check (CLAUDE.md rule 6),
# e.g. UnityMCP execute_code with "safety_checks": false. Developer approved, 30 Dec.
import json
import sys


def off(v):
    return v is False or (isinstance(v, str) and v.strip().lower() in ("false", "0", "off", "no"))


def walk(o):
    if isinstance(o, dict):
        for k, v in o.items():
            kl = str(k).lower()
            if ("safety" in kl or kl in ("safe", "safe_mode", "guard", "guards")) and off(v):
                return True
            if walk(v):
                return True
    elif isinstance(o, list):
        return any(walk(x) for x in o)
    return False


def main():
    try:
        call = json.load(sys.stdin)
    except ValueError:
        return
    if walk(call.get("tool_input") or {}):
        print(json.dumps({"hookSpecificOutput": {
            "hookEventName": "PreToolUse",
            "permissionDecision": "deny",
            "permissionDecisionReason": "Switching off a tool's safety check is not allowed (CLAUDE.md rule 6). "
                                        "Keep the safety check on and do the task another way (e.g. delete your own files with the shell)."}}))
    sys.exit(0)


main()
