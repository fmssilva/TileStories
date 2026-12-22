# Lists comment lines other than the file header in C# files changed since a git base.
import re
import subprocess
import sys

HEADER_LINES = 3  # comment lines a file header may have before its first type (round_check's rules block reads it)


def changed_files(base):
    out = subprocess.run(["git", "diff", "--name-only", "--diff-filter=AMR", base, "--", "*.cs"],
                         capture_output=True, text=True, check=True).stdout
    return [p for p in out.splitlines() if p.strip()]


def stray_comments(path):
    try:
        lines = open(path, encoding="utf-8-sig").read().splitlines()
    except FileNotFoundError:
        return []
    found, header_left, header_done = [], HEADER_LINES, False
    decl = re.compile(r"\b(class|struct|interface|enum|record)\b")
    for n, line in enumerate(lines, 1):
        s = line.strip()
        is_comment = s.startswith("//") or s.startswith("/*") or s.startswith("*")
        if not header_done:
            if is_comment and header_left > 0:
                header_left -= 1
                continue
            if header_left < HEADER_LINES or decl.search(s):
                header_done = True
        if s.startswith("// EXTERNAL:"):
            continue
        if is_comment or re.search(r"[;{}),]\s*//", line):
            found.append((n, s[:100]))
    return found


def main():
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    base = sys.argv[1] if len(sys.argv) > 1 else "HEAD"
    total = 0
    for path in changed_files(base):
        hits = stray_comments(path)
        total += len(hits)
        for n, text in hits:
            print(f"{path}:{n}: {text}")
    print(f"[comments_check] {total} stray comment lines since {base}")
    sys.exit(1 if total else 0)


if __name__ == "__main__":
    main()
