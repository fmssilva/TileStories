#!/usr/bin/env python3
"""Wall sources: the hash index of the source media (TileStories/SourceMedia, git-ignored, backup only; DH-18, U-DATA-LFS).

python tools/wall_sources.py hash     write tools/wall_content/sources.json: one row per source file (path, bytes, sha256)
python tools/wall_sources.py check    exit 0 when every indexed file is there and unchanged, no file is unindexed,
                                      the LFS rules of DH-18 are active and there is one source root
Backup (P6, `domains/media/_media.md`): after new media, a manual `robocopy /E` of TileStories/SourceMedia to OneDrive >
TileStories_backup/SourceMedia, then `check`; never the project folder in OneDrive. Writes only sources.json.
"""
import hashlib
import json
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SOURCES = ROOT / "TileStories" / "SourceMedia"
INDEX = ROOT / "tools" / "wall_content" / "sources.json"
STRAY = ROOT / "SourceMedia"
LFS_PROBES = ["TileStories/Assets/x.glb", "TileStories/Assets/x.gltf", "TileStories/Assets/x.ktx2", "TileStories/Assets/x.webm",
              "TileStories/Assets/x.m4a", "TileStories/Assets/Apps/W/Content/Tracking/x.bytes"]


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for block in iter(lambda: f.read(1 << 20), b""):
            h.update(block)
    return h.hexdigest()


def scan(root):
    """{relative posix path: {bytes, sha256}} of every file under root."""
    return {p.relative_to(root).as_posix(): {"bytes": p.stat().st_size, "sha256": sha256(p)}
            for p in sorted(root.rglob("*")) if p.is_file()}


def diff(index, now):
    """Lines saying what changed between the stored index and the files now (empty = same)."""
    out = [f"missing: {k}" for k in index if k not in now]
    out += [f"changed: {k}" for k in index if k in now and now[k]["sha256"] != index[k]["sha256"]]
    out += [f"not indexed: {k}" for k in now if k not in index]
    return out


def lfs_missing(root):
    """The DH-18 probe paths git does not send to LFS."""
    res = subprocess.run(["git", "check-attr", "filter", "--", *LFS_PROBES], cwd=root, capture_output=True, text=True)
    return [line.split(":")[0] for line in res.stdout.splitlines() if not line.rstrip().endswith("filter: lfs")]


def stray_root(stray):
    """A second source root holding files (an empty leftover folder is reported too)."""
    return stray.exists()


def main(argv):
    cmd = argv[1] if len(argv) > 1 else ""
    if cmd == "hash":
        INDEX.parent.mkdir(parents=True, exist_ok=True)
        files = scan(SOURCES)
        INDEX.write_text(json.dumps({"root": "TileStories/SourceMedia", "files": files}, indent=1) + "\n", encoding="utf-8")
        print(f"wall_sources: {len(files)} files indexed")
        return 0
    if cmd == "check":
        problems = []
        if not INDEX.exists():
            problems.append("no index: run hash")
        else:
            problems += diff(json.loads(INDEX.read_text(encoding="utf-8"))["files"], scan(SOURCES))
        problems += [f"not LFS: {p}" for p in lfs_missing(ROOT)]
        if stray_root(STRAY):
            problems.append(f"second source root: {STRAY.relative_to(ROOT).as_posix()}")
        for p in problems:
            print(p)
        print(f"wall_sources: {'ok' if not problems else str(len(problems)) + ' problems'}")
        return 1 if problems else 0
    print(__doc__)
    return 2


if __name__ == "__main__":
    sys.exit(main(sys.argv))
