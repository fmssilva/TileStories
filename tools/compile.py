#!/usr/bin/env python3
"""Compile the project's C# without Unity: `dotnet build` on the .csproj files Unity writes. Prints errors only.

python tools/compile.py [asm ...]       asm = TileStories.Media, Media, or a .csproj path; none = every TileStories.*.csproj
python tools/compile.py --out FILE      also write the report to FILE
python tools/compile.py --strict        a stale .csproj (a named source file is gone from disk) is red too

Exit 0 = 0 errors, 1 = errors (or dotnet missing / a csproj missing). Never touches the Editor; do not run it while Unity compiles or
imports (both write Temp/obj). The csproj files are Unity's: if one is missing or stale, a Unity round must refresh them.
"""
import re
import shutil
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PROJECT = ROOT / "TileStories"
STALE = re.compile(r"^(?:CSC|csc) : error CS2001: Source file '(?P<file>[^']+)' could not be found")
ERROR = re.compile(r"^(?P<file>.+?)\((?P<line>\d+),(?P<col>\d+)\): error (?P<code>\w+): (?P<msg>.*?)(?: \[(?P<proj>[^\]]+)\])?$")


def pick(names):
    if not names:
        return sorted(p for p in PROJECT.glob("TileStories.*.csproj"))
    out = []
    for n in names:
        p = Path(n)
        if p.suffix != ".csproj":
            p = PROJECT / (n if n.startswith("TileStories.") else "TileStories." + n)
            p = p.with_name(p.name + ".csproj")
        elif not p.is_absolute():
            p = ROOT / p if (ROOT / p).exists() else PROJECT / p
        out.append(p)
    return out


def build(csproj):
    t = time.time()
    run = subprocess.run(["dotnet", "build", str(csproj), "-nologo", "-v", "q", "-clp:NoSummary", "-p:GenerateFullPaths=true"],
                         capture_output=True, text=True, encoding="utf-8", errors="replace")
    errors, stale = {}, set()
    for line in (run.stdout + "\n" + run.stderr).splitlines():
        st = STALE.match(line.strip())
        if st:
            stale.add(Path(st.group("file")).as_posix())
            continue
        m = ERROR.match(line.strip())
        if m:
            f = m.group("file").replace("\\", "/")
            try:
                f = Path(f).resolve().relative_to(ROOT).as_posix()
            except ValueError:
                pass
            errors[(f, m.group("line"), m.group("code"), m.group("msg"))] = f"{f}:{m.group('line')}: error {m.group('code')}: {m.group('msg')}"
    other = [l for l in (run.stdout + run.stderr).splitlines() if run.returncode and not errors and not stale and l.strip()][:8]
    return time.time() - t, errors, stale, other, run.returncode


def main(argv=None):
    argv = list(sys.argv[1:] if argv is None else argv)
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    report = None
    strict = "--strict" in argv
    argv = [a for a in argv if a != "--strict"]
    if "--out" in argv:
        i = argv.index("--out")
        report, argv = Path(argv[i + 1]), argv[:i] + argv[i + 2:]
    lines = []
    if not shutil.which("dotnet"):
        lines.append("compile: dotnet is not installed (.NET SDK 8)")
        code = 1
    else:
        projects = pick(argv)
        missing = [p for p in projects if not p.is_file()]
        for p in missing:
            lines.append(f"compile: {p.relative_to(ROOT).as_posix() if ROOT in p.parents else p} does not exist (Unity writes the .csproj files)")
        seen, total, start, stale_all = {}, 0, time.time(), set()
        for p in [p for p in projects if p.is_file()]:
            secs, errors, stale, other, rc = build(p)
            new = {k: v for k, v in errors.items() if k not in seen}
            seen.update(errors)
            fresh_stale = stale - stale_all
            stale_all |= stale
            lines.append(f"{p.stem}: {len(errors)} errors, {secs:.1f} s" + (f", {len(stale)} source files missing (stale csproj)" if stale else ""))
            lines += ["  " + v for v in new.values()]
            lines += ["  stale csproj, file not on disk: " + f for f in sorted(fresh_stale)]
            if rc and not errors and not stale:
                lines.append(f"  dotnet exit {rc}, no C# error line read:")
                lines += ["    " + o for o in other]
                total += 1
        lines.append(f"compile: {len(seen)} errors in {len(projects) - len(missing)} projects, {time.time() - start:.1f} s")
        if stale_all:
            lines.append(f"compile: STALE csproj: {len(stale_all)} source files named by Unity's .csproj are gone from disk (deleted or moved since Unity last wrote them); "
                         "those projects were built without them. A Unity refresh rewrites the files; --strict makes this red.")
        code = 1 if seen or missing or total or (strict and stale_all) else 0
    text = "\n".join(lines)
    print(text)
    if report:
        report.parent.mkdir(parents=True, exist_ok=True)
        report.write_text(text + "\n", encoding="utf-8")
    return code


if __name__ == "__main__":
    sys.exit(main())
