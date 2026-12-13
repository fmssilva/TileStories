#!/usr/bin/env python3
"""Rules check: banned phrases + dead backticked repo paths in the rule docs.

Scans CLAUDE.md, .clinerules/, .claude/skills/, proj_guides/__*.md.
Run: python tools/rules_check.py        exit 0 = clean, exit 1 = file:line list on stderr/stdout.
Phrases live in tools/rules_banned.txt (append-only; this code never changes).
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
BANNED = ROOT / "tools" / "rules_banned.txt"
EXTS = (".md", ".json", ".py", ".js", ".cs", ".html", ".txt", ".jpg", ".png", ".xml", ".slnx", ".asmdef", ".lock", ".tsv")
# A backticked token is a path to check only if it looks like one: no spaces/placeholders/wildcards.
SKIP = re.compile(r"[\s<>*{}%$|\\\"'()=;,:?!\[\]]|\.\.\.|^https?:|^-|^~|^\.\.?/?$")
# Bases tried in order (docs cite paths from the repo root, proj_guides/, or the Unity project).
BASES = ("", "proj_guides", "proj_guides/_4.2_TileStories_Lab", "proj_guides/_4.2_TileStories_Lab/design_review",
         "proj_guides/_6.15_Foundation_Review", "TileStories", "TileStories/Assets", ".claude/skills", "tools")
# Paths that exist only on a machine or at run time (git-ignored, generated, scratch).
RUNTIME = ("Builds/", "TestEvidence/", "Library/", "Temp/", "Logs/", "__pycache__", "node_modules", "%", "/tmp",
           ".secrets/", "owner.txt", "ts_heavy.lock", "index.lock", "TestResults.xml", "editor/state", "Window/Layouts")
# Abbreviations and bare extensions the docs use on purpose (not repo paths).
ALLOW = {"_6.15/plans", "Services/Ui", ".asmdef", "addon.py", "keys_local.py"}
# Working logs, not rule docs: they quote old paths on purpose.
NOT_RULES = {"__mixed_TODOs.md", "__learning_notes.md"}


def scan_files():
    files = [ROOT / "CLAUDE.md"]
    files += sorted((ROOT / ".clinerules").glob("*.md"))
    files += sorted((ROOT / ".claude" / "skills").rglob("*.md"))
    files += sorted((ROOT / "proj_guides").glob("__*.md"))
    return [f for f in files if f.is_file() and f.name not in NOT_RULES]


def load_banned():
    out = []
    for line in BANNED.read_text(encoding="utf-8").splitlines():
        line = line.strip()
        if line and not line.startswith("#"):
            out.append(line)
    return out


_INDEX = None


def repo_index():
    """Every repo path (files + folders) as a set of '/'-joined suffix-ready strings, via git ls-files."""
    global _INDEX
    if _INDEX is None:
        import subprocess
        out = subprocess.run(["git", "ls-files", "-co", "--exclude-standard"], cwd=ROOT, capture_output=True,
                             text=True, encoding="utf-8", errors="replace").stdout.splitlines()
        paths = set()
        for f in out:
            parts = f.strip('"').split("/")
            for i in range(1, len(parts) + 1):
                paths.add("/".join(parts[:i]))
        _INDEX = ["/" + p for p in paths]
    return _INDEX


def path_exists(tok, doc):
    t = tok.rstrip("/")
    if tok in ALLOW or t in ALLOW:
        return True
    if "/" not in t and (not t.lower().endswith(EXTS) or t.count(".") == 1 and t.startswith(".")):
        return True  # not path-like (or a bare extension such as `.cs`)
    if any(r in tok for r in RUNTIME):
        return True
    t = t.split("#")[0].split(":")[0] if not re.match(r"^[A-Za-z]:", t) else t
    if re.match(r"^[A-Za-z]:", t) or t.startswith("/"):
        return True  # absolute machine paths are facts, not repo links
    for b in BASES + (str(doc.parent.relative_to(ROOT)),):
        if (ROOT / b / t).exists():
            return True
    # A doc often cites a path from a sub-folder: accept any repo path that ends with it
    # (or starts with it, for prefixes like `.clinerules/00`).
    need = "/" + (t[2:] if t.startswith("./") else t)
    return any(need in p for p in repo_index())


def main():
    banned = [b.lower() for b in load_banned()]
    raw = load_banned()
    hits = []
    for f in scan_files():
        rel = f.relative_to(ROOT).as_posix()
        in_fence = False
        for n, line in enumerate(f.read_text(encoding="utf-8", errors="replace").splitlines(), 1):
            low = line.lower()
            for b, r in zip(banned, raw):
                if b in low:
                    hits.append(f"{rel}:{n}: banned phrase «{r}»")
            if line.lstrip().startswith("```"):
                in_fence = not in_fence
                continue
            if in_fence:
                continue
            for tok in re.findall(r"`([^`]+)`", line):
                if SKIP.search(tok):
                    continue
                if not path_exists(tok, f):
                    hits.append(f"{rel}:{n}: missing path `{tok}`")
    for h in hits:
        print(h)
    print(f"rules_check: {len(hits)} hit(s) in {len(scan_files())} files")
    return 1 if hits else 0


if __name__ == "__main__":
    sys.exit(main())
