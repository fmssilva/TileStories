#!/usr/bin/env python3
"""Compile the project's C# without Unity: `dotnet build` on the .csproj files Unity writes. Prints errors only.

python tools/compile.py [asm ...]       asm = TileStories.Media, Media, or a .csproj path; none = every TileStories.*.csproj
python tools/compile.py --out FILE      also write the report to FILE
python tools/compile.py --strict        a stale .csproj (a named source file is gone from disk) is red too

Exit 0 = 0 errors, 1 = errors (or dotnet missing / a csproj missing). Never touches the Editor; do not run it while Unity compiles or
imports (both write Temp/obj). The csproj files are Unity's: if one is missing, a Unity round must refresh them.
A csproj only lists the sources Unity saw last: a .cs added since (or deleted since) is caught by an overlay. Per assembly whose
folders (its .asmdef/.asmref folders, minus sub-folders another .asmdef/.asmref owns) hold an unlisted .cs or whose csproj lists a
gone one, `<name>.compilepy.csproj` = the csproj + the new files - the gone ones, its references pointed at the other overlays;
that is built instead, then deleted.
"""
import json
import os
import re
import shutil
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PROJECT = ROOT / "TileStories"
STALE = re.compile(r"^(?:CSC|csc) : error CS2001: Source file '(?P<file>[^']+)' could not be found")
COMPILE = re.compile(r'^[ \t]*<Compile Include="([^"]+)"[ \t]*/>[ \t]*\r?\n', re.M)
PROJREF = re.compile(r'(<ProjectReference Include=")([^"]+\.csproj)(")')
OVERLAY = ".compilepy.csproj"
ERROR = re.compile(r"^(?P<file>.+?)\((?P<line>\d+),(?P<col>\d+)\): error (?P<code>\w+): (?P<msg>.*?)(?: \[(?P<proj>[^\]]+)\])?$")


def pick(names, root=ROOT, project=PROJECT):
    if not names:
        return sorted(p for p in project.glob("TileStories.*.csproj") if not p.name.endswith(OVERLAY))
    out = []
    for n in names:
        p = Path(n)
        if p.suffix != ".csproj":
            p = project / (n if n.startswith("TileStories.") else "TileStories." + n)
            p = p.with_name(p.name + ".csproj")
        elif not p.is_absolute():
            p = root / p if (root / p).exists() else project / p
        out.append(p)
    return out


def owned_sources(project):
    """{assembly name: {key: csproj-relative path}} of every .cs on disk under project/Assets, by Unity's rule: a script belongs to
    the .asmdef or .asmref (resolved by name or GUID) of its nearest folder; scripts of no such folder are left out."""
    assets, guids, marks = project / "Assets", {}, {}
    for d, dirs, files in os.walk(assets):
        dirs[:] = [x for x in dirs if not x.startswith(".") and not x.endswith("~")]
        for f in files:
            path = os.path.join(d, f)
            try:
                if f.endswith(".asmdef"):
                    name = json.loads(Path(path).read_text(encoding="utf-8-sig")).get("name")
                    marks[d] = name
                    meta = Path(path + ".meta")
                    g = re.search(r"^guid:\s*(\w+)", meta.read_text(encoding="utf-8"), re.M) if meta.is_file() else None
                    if g:
                        guids[g.group(1)] = name
                elif f.endswith(".asmref"):
                    marks[d] = json.loads(Path(path).read_text(encoding="utf-8-sig")).get("reference", "")
            except (OSError, ValueError):
                marks[d] = None
    for d, ref in marks.items():
        if isinstance(ref, str) and ref.startswith("GUID:"):
            marks[d] = guids.get(ref[5:])
    out = {}
    for d, dirs, files in os.walk(assets):
        dirs[:] = [x for x in dirs if not x.startswith(".") and not x.endswith("~")]
        owner, up = None, d
        while owner is None and len(up) >= len(str(assets)):
            if up in marks:
                owner = marks[up] or ""
            up = os.path.dirname(up)
        if owner:
            out.setdefault(owner, {}).update({key(os.path.join(d, f)): os.path.relpath(os.path.join(d, f), project)
                                              for f in files if f.endswith(".cs") and not f.startswith(".")})
    return out


def key(path):
    return os.path.normcase(os.path.abspath(path))


def drift(csproj, owned):
    """(listed sources gone from disk, on-disk .cs of its assembly the csproj does not list), as csproj-relative paths."""
    base, text = csproj.parent, csproj.read_text(encoding="utf-8-sig")
    listed = {key(base / f.replace("\\", "/")): f for f in COMPILE.findall(text)}
    gone = sorted(f for k, f in listed.items() if not os.path.isfile(k))
    name = re.search(r"<AssemblyName>([^<]+)</AssemblyName>", text)
    disk = owned.get(name.group(1), {}) if name else {}
    added = sorted(disk[k] for k in set(disk) - set(listed))
    return gone, added


def overlays(project, wanted):
    """{csproj: (overlay path, gone, added)} for each wanted csproj, or one it references, that drifted from disk or references one
    that did; the overlay files are written (the caller deletes them)."""
    for stale in project.glob("*" + OVERLAY):
        stale.unlink()
    projects = sorted(p for p in project.glob("*.csproj") if not p.name.endswith(OVERLAY))
    texts = {p.name: p.read_text(encoding="utf-8-sig") for p in projects}
    owned = owned_sources(project)
    drifted = {p.name: drift(p, owned) for p in projects}
    need = {n for n, (gone, added) in drifted.items() if gone or added}
    refs = {n: set(m.group(2) for m in PROJREF.finditer(t)) for n, t in texts.items()}
    grew = True
    while grew:
        more = {n for n in texts if n not in need and refs[n] & need}
        need |= more
        grew = bool(more)
    reach, todo = set(), [p.name for p in wanted]
    while todo:
        n = todo.pop()
        if n in texts and n not in reach:
            reach.add(n)
            todo += refs[n]
    out = {}
    for p in projects:
        if p.name not in need or p.name not in reach:
            continue
        gone, added = drifted[p.name]
        text = texts[p.name]
        text = COMPILE.sub(lambda m: "" if m.group(1) in gone else m.group(0), text)
        text = PROJREF.sub(lambda m: m.group(1) + (m.group(2)[:-len(".csproj")] + OVERLAY if m.group(2) in need else m.group(2)) + m.group(3), text)
        if added:
            items = "  <ItemGroup>\n" + "".join(f'    <Compile Include="{f}" />\n' for f in added) + "  </ItemGroup>\n"
            at = text.rfind('  <Import Project="Sdk.targets"')
            at = at if at >= 0 else text.rfind("</Project>")
            text = text[:at] + items + text[at:]
        path = p.with_name(p.stem + OVERLAY)
        path.write_text(text, encoding="utf-8")
        out[p] = (path, gone, added)
    return out


def build(csproj, root=ROOT):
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
                f = Path(f).resolve().relative_to(root).as_posix()
            except ValueError:
                pass
            errors[(f, m.group("line"), m.group("code"), m.group("msg"))] = f"{f}:{m.group('line')}: error {m.group('code')}: {m.group('msg')}"
    other = [l for l in (run.stdout + run.stderr).splitlines() if run.returncode and not errors and not stale and l.strip()][:8]
    return time.time() - t, errors, stale, other, run.returncode


def one_at_a_time(project, wait=900, stale=1800):
    """Two compile.py runs share Temp/obj and delete each other's overlays: the second waits for the first (lock file, stale after 30 min)."""
    lock = project / "Temp" / "compilepy.lock"
    lock.parent.mkdir(parents=True, exist_ok=True)
    end = time.time() + wait
    while True:
        try:
            fd = os.open(lock, os.O_CREAT | os.O_EXCL | os.O_WRONLY)
            os.write(fd, str(os.getpid()).encode())
            os.close(fd)
            return lock
        except FileExistsError:
            try:
                if time.time() - lock.stat().st_mtime > stale:
                    lock.unlink(missing_ok=True)
                    continue
            except FileNotFoundError:
                continue
            if time.time() > end:
                raise SystemExit("compile: another compile.py has run for 15 min (Temp/compilepy.lock); try again")
            time.sleep(2)


def main(argv=None, root=ROOT):
    argv = list(sys.argv[1:] if argv is None else argv)
    project = root / "TileStories"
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
        projects = pick(argv, root, project)
        missing = [p for p in projects if not p.is_file()]
        for p in missing:
            lines.append(f"compile: {p.relative_to(root).as_posix() if root in p.parents else p} does not exist (Unity writes the .csproj files)")
        seen, total, start, stale_all, added_all = {}, 0, time.time(), set(), 0
        lock = one_at_a_time(project)
        made = {}
        try:
            made = overlays(project, [p for p in projects if p.is_file() and p.parent == project])
            for p in [p for p in projects if p.is_file()]:
                target, gone, added = made.get(p, (p, [], []))
                secs, errors, stale, other, rc = build(target, root)
                stale |= {Path(p.parent / g.replace("\\", "/")).as_posix() for g in gone}
                new = {k: v for k, v in errors.items() if k not in seen}
                seen.update(errors)
                fresh_stale = stale - stale_all
                stale_all |= stale
                added_all += len(added)
                lines.append(f"{p.stem}: {len(errors)} errors, {secs:.1f} s" + (f", {len(stale)} source files missing (stale csproj)" if stale else "")
                             + (f", {len(added)} new source files the csproj does not list yet (built from disk)" if added else ""))
                lines += ["  " + v for v in new.values()]
                lines += ["  stale csproj, file not on disk: " + f for f in sorted(fresh_stale)]
                lines += ["  new on disk, not in csproj: " + f.replace("\\", "/") for f in added]
                if rc and not errors and not stale:
                    lines.append(f"  dotnet exit {rc}, no C# error line read:")
                    lines += ["    " + o for o in other]
                    total += 1
        finally:
            for path, _, _ in made.values():
                path.unlink(missing_ok=True)
            lock.unlink(missing_ok=True)
        lines.append(f"compile: {len(seen)} errors in {len(projects) - len(missing)} projects, {time.time() - start:.1f} s")
        if stale_all:
            lines.append(f"compile: STALE csproj: {len(stale_all)} source files named by Unity's .csproj are gone from disk (deleted or moved since Unity last wrote them); "
                         "those projects were built without them. A Unity refresh rewrites the files; --strict makes this red.")
        if added_all:
            lines.append(f"compile: {added_all} new source files are not in Unity's .csproj yet; they were built from disk (an overlay csproj, deleted after).")
        code = 1 if seen or missing or total or (strict and stale_all) else 0
    text = "\n".join(lines)
    print(text)
    if report:
        report.parent.mkdir(parents=True, exist_ok=True)
        report.write_text(text + "\n", encoding="utf-8")
    return code


if __name__ == "__main__":
    sys.exit(main())
