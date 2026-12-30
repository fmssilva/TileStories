# Blocks UnityMCP calls that bring Unity to the front while the developer works in other apps.
# Found in the MCP package (com.coplaydev.unity-mcp): every manage_camera / manage_scene screenshot opens the Game view
# (ExecuteMenuItem "Window/General/Game" + EditorWindow.GetWindow) or focuses the Scene view; GetWindow/Focus/Window menus
# in execute_code or execute_menu_item do the same. get_test_job is guarded by test_job_guard.py.
import json
import re
import sys
import time
import os

SHOT = ("Screenshots through the MCP open the Game/Scene view and bring Unity to the front. "
        "Take prints with the round's print-walk test instead (ScreenCapture inside the PlayMode test, "
        "run through run_tests; visual-check §4), or the POI Editor capture with GUIView.GrabPixels.")
WINDOW = ("This opens or focuses an Editor window and brings Unity to the front. "
          "Use TileStories.Editor.UnityBehind (OpenUtility / ShowUtility) to open windows unfocused, "
          "or work without the window.")
PLAY = ("manage_editor play enters Play Mode outside the test runner and brings Unity to the front. "
        "Take captures inside a PlayMode test run through run_tests (visual-check §4), which keeps the Game view Play Unfocused.")
CODE_PATTERNS = [
    r"\bGetWindow\s*[<(]", r"\.Focus\s*\(\s*\)", r"FocusWindowIfItsOpen", r"ExecuteMenuItem\s*\(\s*\"Window/",
    r"SetForegroundWindow", r"EditorApplication\.(EnterPlaymode\s*\(|isPlaying\s*=\s*true)", r"\.ShowModal\w*\s*\(", r"DisplayDialog\s*\(", r"ScreenCapture\.",
]


def deny(reason):
    try:
        with open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "unity_focus_guard.log"), "a", encoding="utf-8") as f:
            f.write(time.strftime("%Y-%m-%d %H:%M:%S") + "\tdenied\t" + reason[:70] + "\n")
    except OSError:
        pass
    print(json.dumps({"hookSpecificOutput": {
        "hookEventName": "PreToolUse",
        "permissionDecision": "deny",
        "permissionDecisionReason": reason}}))
    sys.exit(0)


def main():
    try:
        call = json.load(sys.stdin)
    except ValueError:
        return
    tool = call.get("tool_name") or ""
    args = call.get("tool_input") or {}
    action = str(args.get("action") or "").lower()
    if tool.endswith("manage_camera") or tool.endswith("manage_scene"):
        if action.startswith("screenshot"):
            deny(SHOT)
    elif tool.endswith("manage_editor") and action in ("play", "enter_play_mode", "enterplaymode"):
        deny(PLAY)
    elif tool.endswith("execute_menu_item"):
        path = str(args.get("menu_path") or args.get("menuPath") or "")
        if path.startswith("Window/"):
            deny(WINDOW)
    elif tool.endswith("execute_code"):
        code = str(args.get("code") or "")
        if "UnityBehind" in code:
            return
        for pat in CODE_PATTERNS:
            if re.search(pat, code):
                deny(WINDOW + " (matched: " + pat + ")")


main()
