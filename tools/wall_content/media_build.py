#!/usr/bin/env python3
"""Media build: a wall's delivered art (SourceMedia/<Wall>/... + AppData/..., each folder's READY.json) -> the files the
app plays + one media record draft per file (`domains/media/record_contract.md`; U-WL-MEDIA-BUILD, wall life round 7).

python tools/wall_content/media_build.py --wall Panorama --check          list every output, write nothing
python tools/wall_content/media_build.py --wall Panorama --out <dir>      build into <dir> (its tree = TileStories/Assets)
python tools/wall_content/media_build.py --make-lut                       make tools/wall_content/cobalt_lut.png once

- Out tree (DH-16, DH-02/03): Apps/<Wall>/Content/Media/<owner>/<role>_<nn>.<ext> + Apps/<Wall>/Data/media/<owner>/
  m_<owner>_<role>_<nn>.json; AppData: Apps/AppData/Content/Media/app/... + Apps/AppData/Data/media/m_app_... .
- Owner from the source path: <Wall>/wall -> wall, <Wall>/zones/<id> -> zones/<id>, <Wall>/places/<id> -> places/<id>,
  AppData -> app. `takes/` folders are never read. nn = 01.. by natural sort of the source names in (owner, role).
- Gate (DH-18): each source's sha256 = its READY sha256 and its tools/wall_content/sources.json row, else exit 1.
- Same input twice = zero differences (fixed encoders, a file is written only when its bytes differ); never deletes
  (a file of ours not made this run is listed «stale, not deleted»). Warnings never fail the run.
- The player's format goes in the record under PLAY_KEY: the record's top-level "format" is its document family.
Time's U-TL-CONVERT imports this module for its media step (`from wall_content import media_build`).
"""
import argparse
import hashlib
import io
import json
import re
import shutil
import struct
import subprocess
import sys
import tempfile
import zipfile
from dataclasses import dataclass, field
from pathlib import Path

import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from wall_sources import sha256 as sha256_file  # noqa: E402  the one source hash (sources.json's)

ROOT = Path(__file__).resolve().parent.parent.parent
SOURCES = ROOT / "TileStories" / "SourceMedia"
INDEX = ROOT / "tools" / "wall_content" / "sources.json"
LUT = ROOT / "tools" / "wall_content" / "cobalt_lut.png"
PANEL = SOURCES / "Panorama" / "printed_faces" / "face_print_v2_a.png"

PLAY_KEY = "play"          # the contract's `format {frames, fps, ...}` (Architect, 30 Dez: "format" is the family)
LIMIT_PX = 2048            # long side of a picture, mask or atlas
MAX_NODES = 100            # nodes of a clip3d / model
MAX_CLIP_S = 8.0           # a clip's length
VIDEO_BOX = (1280, 720)    # the colour half of a stacked-alpha video
JPG_QUALITY = 90
IMAGE_EXT = {".png", ".jpg", ".jpeg"}
ALPHA_PIX = re.compile(r"^(yuva|rgba|bgra|argb|abgr|gbrap|ya)")
FRAME_SET = re.compile(r"^(.*?)_?(\d+)$")

# The record fields a READY entry carries, by the contract's names; sub-records keep only the contract's keys.
CONTRACT_SUBKEYS = {
    "inputRights": ("scope", "clean"),
    "evidence": ("kind", "sure", "how"),
    "make": ("route", "tool", "prompt_id", "takes", "picked"),
    "timing": ("in_s", "peak_s", "out_s", "loop"),
}
RECORD_ORDER = ("kind", "role", "file", "still", "when", "licence", "inputRights", "evidence", "fallback",
                "make", PLAY_KEY, "timing", "tier")


# ---------- small helpers ----------

def natural_key(name):
    return [int(t) if t.isdigit() else t.lower() for t in re.split(r"(\d+)", name)]


def sha256_bytes(data):
    return hashlib.sha256(data).hexdigest()


def empty(value):
    return value is None or value == "" or value == {} or value == []


def png_bytes(img):
    buf = io.BytesIO()
    img.save(buf, "PNG", optimize=False, compress_level=9)
    return buf.getvalue()


def jpg_bytes(img):
    buf = io.BytesIO()
    img.convert("RGB").save(buf, "JPEG", quality=JPG_QUALITY, optimize=False, progressive=False, subsampling=0)
    return buf.getvalue()


def has_alpha(img):
    return img.mode in ("RGBA", "LA") or (img.mode == "P" and "transparency" in img.info)


def fit_long_side(img, limit=LIMIT_PX):
    w, h = img.size
    if max(w, h) <= limit:
        return img
    s = limit / max(w, h)
    return img.resize((max(1, round(w * s)), max(1, round(h * s))), Image.LANCZOS)


def ffmpeg():
    """The imageio-ffmpeg binary (pip), or None."""
    try:
        import imageio_ffmpeg
        return imageio_ffmpeg.get_ffmpeg_exe()
    except Exception:  # not installed, or its binary missing
        return None


def run_ffmpeg(args, out_suffix):
    """Run ffmpeg writing one temp file; its bytes."""
    exe = ffmpeg()
    with tempfile.TemporaryDirectory() as tmp:
        out = Path(tmp) / ("out" + out_suffix)
        cmd = [exe, "-y", "-hide_banner", "-loglevel", "error", *args(out)]
        res = subprocess.run(cmd, capture_output=True, text=True)
        if res.returncode != 0 or not out.exists():
            raise RuntimeError(f"ffmpeg failed: {res.stderr.strip()[:300]}")
        return out.read_bytes()


def probe(path, decoder=()):
    """(seconds or None, video codec, pixel format) from ffmpeg's header lines."""
    res = subprocess.run([ffmpeg(), "-hide_banner", *decoder, "-i", str(path)], capture_output=True, text=True)
    m = re.search(r"Duration: (\d+):(\d+):(\d+(?:\.\d+)?)", res.stderr)
    secs = int(m.group(1)) * 3600 + int(m.group(2)) * 60 + float(m.group(3)) if m else None
    v = re.search(r"Video: (\w+)[^,]*, (\w+)", res.stderr)
    return secs, (v.group(1) if v else ""), (v.group(2) if v else "")


def video_decoder(path):
    """Input options that keep a source's alpha: VP9 alpha needs libvpx (ffmpeg's own vp9 decoder drops it)."""
    return ("-c:v", "libvpx-vp9") if probe(path)[1] == "vp9" else ()


# ---------- maths the tests pin ----------

def atlas_grid(n, w, h, limit=LIMIT_PX):
    """(cols, rows, width, height, fits) for n frames of w x h: the smallest area with the long side <= limit; ties go
    to the squarer sheet. None fits -> the smallest long side, fits False."""
    best = None
    for cols in range(1, n + 1):
        rows = -(-n // cols)
        W, H = cols * w, rows * h
        fits = max(W, H) <= limit
        key = (not fits, W * H if fits else max(W, H), abs(W - H), cols)
        if best is None or key < best[0]:
            best = (key, (cols, rows, W, H, fits))
    return best[1]


def make_lut(panel_img, size=256):
    """The cobalt ramp (size x 1 RGB) from the panel's own palette: its blue-dominant pixels sorted by luminance, 8
    quantile groups' median colours spread over the dark half to near-white, the top pinned to the glaze white (the
    brightest 2 % of all pixels). Monotone in luminance."""
    a = np.asarray(panel_img.convert("RGB"), dtype=np.float64)[::4, ::4].reshape(-1, 3)
    lum = a @ np.array([0.299, 0.587, 0.114])
    blue = a[(a[:, 2] > a[:, 0] + 20) & (a[:, 2] > a[:, 1])]
    if len(blue) < 8:
        raise ValueError("the panel has too few cobalt pixels for a LUT")
    blue = blue[np.argsort(blue @ np.array([0.299, 0.587, 0.114]), kind="stable")]
    anchors = [np.median(g, axis=0) for g in np.array_split(blue, 8)]
    white = np.median(a[lum >= np.percentile(lum, 98)], axis=0)
    anchors.append(white)
    anchors.sort(key=lambda c: float(c @ np.array([0.299, 0.587, 0.114])))
    pos = np.linspace(0, size - 1, len(anchors))
    ramp = np.stack([np.interp(np.arange(size), pos, [c[i] for c in anchors]) for i in range(3)], axis=1)
    return Image.fromarray(np.clip(np.rint(ramp), 0, 255).astype(np.uint8).reshape(1, size, 3), "RGB")


def apply_lut(img, lut):
    """Luminance -> the LUT's colour; alpha kept."""
    table = np.asarray(lut.convert("RGB"))[0]
    idx = np.rint(np.asarray(img.convert("L"), dtype=np.float64) * (len(table) - 1) / 255).astype(np.int64)
    out = Image.fromarray(table[idx].astype(np.uint8), "RGB")
    if has_alpha(img):
        out.putalpha(img.convert("RGBA").getchannel("A"))
    return out


def glb_nodes(data):
    """The node count of a GLB (its JSON chunk)."""
    if data[:4] != b"glTF":
        raise ValueError("not a GLB")
    length, ctype = struct.unpack_from("<I4s", data, 12)
    if ctype != b"JSON":
        raise ValueError("GLB without a JSON chunk first")
    return len(json.loads(data[20:20 + length].decode("utf-8")).get("nodes", []))


# ---------- discover and plan ----------

@dataclass
class Source:
    path: Path            # the file
    rel: str              # posix path under the source root (the sources.json key)
    owner: str            # wall · zones/<id> · places/<id> · app
    app: str              # the Apps/<app> folder: the wall's name or AppData
    entry: dict           # its READY.json entry


@dataclass
class Output:
    source: Source
    kind: str             # the READY kind
    how: str              # picture · mask · engraving · flipbook · clip3d · sound · video · not_yet
    role: str
    nn: int
    ext: str
    warnings: list = field(default_factory=list)

    @property
    def flat(self):
        return self.source.owner.split("/")[-1]

    @property
    def stem(self):
        return f"{self.role}_{self.nn:02d}"

    @property
    def content_rel(self):
        return f"Content/Media/{self.source.owner}/{self.stem}{self.ext}"

    @property
    def still_rel(self):
        if self.how in ("picture", "mask", "engraving"):
            return self.content_rel
        if self.how in ("flipbook", "video"):
            return f"Content/Media/{self.source.owner}/{self.stem}_still.png"
        return ""   # clip3d, sound: empty = the first frame (contract)

    @property
    def record_id(self):
        return f"m_{self.flat}_{self.stem}"

    @property
    def data_dir(self):
        return "Data/media" if self.source.owner == "app" else f"Data/media/{self.source.owner}"

    def out_path(self, rel):
        return f"Apps/{self.source.app}/{rel}"


def owner_of(rel_parts, wall):
    """(app folder, owner) of a READY folder's parts under the source root, or None."""
    if rel_parts[0] == "AppData":
        return "AppData", "app"
    if rel_parts[0] != wall or len(rel_parts) < 2:
        return None
    if rel_parts[1] == "wall":
        return wall, "wall"
    if rel_parts[1] in ("zones", "places") and len(rel_parts) >= 3:
        return wall, f"{rel_parts[1]}/{rel_parts[2]}"
    return None


def discover(wall, root=SOURCES):
    """Every READY entry of <wall> and AppData (never under takes/), with its owner."""
    found, notes = [], []
    for top in (root / wall, root / "AppData"):
        for ready in sorted(top.rglob("READY.json"), key=lambda p: natural_key(p.as_posix())):
            parts = ready.parent.relative_to(root).parts
            if "takes" in parts:
                continue
            home = owner_of(parts, wall)
            if home is None:
                notes.append(f"no owner folder: {ready.relative_to(root).as_posix()} (skipped)")
                continue
            entries = json.loads(ready.read_text(encoding="utf-8")).get("files", {})
            for name in sorted(entries, key=natural_key):
                p = ready.parent / name
                found.append(Source(p, p.relative_to(root).as_posix(), home[1], home[0], entries[name]))
    return found, notes


def gate(sources, index):
    """Lines naming each source missing or changed (vs READY and vs sources.json when given); empty = all good."""
    bad = []
    for s in sources:
        if not s.path.is_file():
            bad.append(f"missing source: {s.rel}")
            continue
        h = sha256_file(s.path)
        if s.entry.get("sha256") and s.entry["sha256"] != h:
            bad.append(f"changed since READY.json: {s.rel}")
        if index is not None:
            row = index.get("files", {}).get(s.rel)
            if row is None:
                bad.append(f"not in sources.json: {s.rel}")
            elif row.get("sha256") != h:
                bad.append(f"changed since sources.json: {s.rel}")
    return bad


def how_of(entry, path):
    kind = entry.get("kind", "")
    role = entry.get("role", "")
    if kind == "picture":
        return "mask" if role == "mask" else "engraving" if role == "engraving" else "picture"
    if kind in ("flipbook", "sound", "video"):
        return kind
    if kind in ("clip3d", "model"):
        return "clip3d" if path.suffix.lower() == ".glb" else "not_yet"
    return "not_yet"


def ext_of(how, path):
    suf = path.suffix.lower()
    if how == "picture":
        with Image.open(path) as im:
            return ".png" if has_alpha(im) else ".jpg"
    if how == "mask":
        return suf
    if how == "engraving":
        return ".jpg"
    if how == "flipbook":
        return ".png"
    if how == "clip3d":
        return ".glb"
    if how == "sound":
        return ".ogg" if ffmpeg() else suf
    if how == "video":
        return ".mp4"
    return suf


def plan(sources):
    """One Output per source, numbered within (app, owner, role); the warnings known before building."""
    outs, counters = [], {}
    for s in sources:
        how = how_of(s.entry, s.path)
        role = s.entry.get("role") or s.entry.get("kind") or "item"
        key = (s.app, s.owner, role)
        if how != "not_yet":
            counters[key] = counters.get(key, 0) + 1
        o = Output(s, s.entry.get("kind", ""), how, role, counters.get(key, 0),
                   ext_of(how, s.path) if how != "not_yet" and s.path.is_file() else s.path.suffix.lower())
        if how != "not_yet":
            if "when" not in s.entry:
                o.warnings.append("no `when`: written as `when: []`")
            if how in ("picture", "mask", "engraving") and s.path.is_file():
                with Image.open(s.path) as im:
                    if max(im.size) > LIMIT_PX:
                        o.warnings.append(f"{im.size[0]}x{im.size[1]} over {LIMIT_PX}: "
                                          + ("copied unchanged (a mask keeps its registration)" if how == "mask"
                                             else f"resized to {LIMIT_PX}"))
            out_s = (s.entry.get("timing") or {}).get("out_s")
            if how == "clip3d" and isinstance(out_s, (int, float)) and out_s > MAX_CLIP_S:
                o.warnings.append(f"clip {out_s} s over {MAX_CLIP_S:g} s")
        outs.append(o)
    return outs


# ---------- build ----------

def frames_of(path, fmt):
    """(set name, [frames], [other sets]) of a zip or folder of frames; the set READY names (`format.set`) or the first."""
    if path.is_dir():
        files = {p.name: p.read_bytes for p in path.iterdir() if p.suffix.lower() in IMAGE_EXT}
    else:
        with zipfile.ZipFile(path) as z:
            files = {n: (lambda d=z.read(n): d) for n in z.namelist() if Path(n).suffix.lower() in IMAGE_EXT}
    sets = {}
    for name in files:
        m = FRAME_SET.match(Path(name).stem)
        if m:
            sets.setdefault(m.group(1), []).append(name)
    if not sets:
        raise ValueError("no numbered frames")
    names = sorted(sets, key=natural_key)
    pick = fmt.get("set") if fmt.get("set") in sets else names[0]
    frames = [Image.open(io.BytesIO(files[n]())).convert("RGBA") for n in sorted(sets[pick], key=natural_key)]
    return pick, frames, [n for n in names if n != pick]


def build_flipbook(o):
    fmt = dict(o.source.entry.get("format") or {})
    p = o.source.path
    if p.suffix.lower() == ".png":   # already an atlas: checked and copied
        data = p.read_bytes()
        img = Image.open(io.BytesIO(data))
        cols, rows = fmt.get("cols"), fmt.get("rows")
        if not cols or not rows:
            raise ValueError("an atlas flipbook needs format.cols and format.rows")
        if img.size[0] % cols or img.size[1] % rows:
            o.warnings.append(f"atlas {img.size[0]}x{img.size[1]} not divisible by {cols}x{rows}")
        if max(img.size) > LIMIT_PX:
            o.warnings.append(f"atlas {img.size[0]}x{img.size[1]} over {LIMIT_PX}")
        cw, ch = img.size[0] // cols, img.size[1] // rows
        still = img.convert("RGBA").crop((0, 0, cw, ch))
        fmt.setdefault("frames", cols * rows)
        fmt.setdefault("alpha", "straight" if has_alpha(img) else "none")
        return data, png_bytes(still), fmt
    pick, frames, others = frames_of(p, fmt)
    if others:
        o.warnings.append(f"{len(others) + 1} frame sets, took `{pick}` (others: {', '.join(others)})")
    w, h = frames[0].size
    cols, rows, W, H, fits = atlas_grid(len(frames), w, h)
    if not fits:
        o.warnings.append(f"atlas {W}x{H} over {LIMIT_PX} (not shrunk)")
    sheet = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    for i, f in enumerate(frames):
        sheet.paste(f if f.size == (w, h) else f.resize((w, h), Image.LANCZOS), ((i % cols) * w, (i // cols) * h))
    fmt.update({"frames": len(frames), "cols": cols, "rows": rows, "alpha": "straight"})
    return png_bytes(sheet), png_bytes(frames[0]), fmt


def build_clip3d(o):
    data = o.source.path.read_bytes()
    nodes = glb_nodes(data)
    if nodes > MAX_NODES:
        o.warnings.append(f"{nodes} nodes over {MAX_NODES}")
    npx = shutil.which("npx")
    if npx:
        with tempfile.TemporaryDirectory() as tmp:
            out = Path(tmp) / "out.glb"
            res = subprocess.run([npx, "--no-install", "gltfpack", "-i", str(o.source.path), "-o", str(out), "-cc"],
                                 capture_output=True, text=True)
            if res.returncode == 0 and out.exists():
                return out.read_bytes(), nodes
    o.warnings.append("not optimised (gltfpack absent): copied")
    return data, nodes


def build_sound(o):
    if not ffmpeg():
        o.warnings.append("not converted (imageio-ffmpeg absent): copied")
        return o.source.path.read_bytes()
    src = str(o.source.path)
    return run_ffmpeg(lambda out: ["-i", src, "-map_metadata", "-1", "-vn", "-fflags", "+bitexact",
                                   "-flags:a", "+bitexact", "-c:a", "libvorbis", "-q:a", "4", str(out)], ".ogg")


def build_video(o):
    if not ffmpeg():
        raise RuntimeError("video needs imageio-ffmpeg (pip install --user imageio-ffmpeg)")
    src, dec = str(o.source.path), video_decoder(o.source.path)
    secs, _, pix = probe(o.source.path, dec)
    if secs is not None and secs > MAX_CLIP_S:
        o.warnings.append(f"clip {secs:.2f} s over {MAX_CLIP_S:g} s")
    if not ALPHA_PIX.search(pix):
        o.warnings.append(f"source has no alpha ({pix or 'unknown'}): the alpha half is solid")
    bw, bh = VIDEO_BOX
    box = f"scale=w='min({bw},iw)':h='min({bh},ih)':force_original_aspect_ratio=decrease:force_divisible_by=2"
    graph = (f"[0:v]{box},format=rgba,split[c][a];[a]alphaextract,format=yuv420p[al];"
             f"[c]format=yuv420p[co];[co][al]vstack[v]")
    exact = ["-map_metadata", "-1", "-fflags", "+bitexact", "-flags", "+bitexact", "-threads", "1"]
    data = run_ffmpeg(lambda out: [*dec, "-i", src, "-filter_complex", graph, "-map", "[v]", "-an", "-c:v", "libx264",
                                   "-crf", "23", "-pix_fmt", "yuv420p", *exact, str(out)], ".mp4")
    still = run_ffmpeg(lambda out: [*dec, "-i", src, "-vf", box, "-frames:v", "1", *exact, str(out)], ".png")
    return data, still


def build(o, lut=None):
    """{out-relative path: bytes} of one output (its file, its still when it has its own) and the play format."""
    p, files, play = o.source.path, {}, dict(o.source.entry.get("format") or {})
    if o.how == "mask":
        files[o.content_rel] = p.read_bytes()
    elif o.how == "picture":
        with Image.open(p) as img:
            if max(img.size) <= LIMIT_PX and p.suffix.lower().replace(".jpeg", ".jpg") == o.ext:
                files[o.content_rel] = p.read_bytes()
            else:
                img = fit_long_side(img)
                files[o.content_rel] = png_bytes(img.convert("RGBA")) if o.ext == ".png" else jpg_bytes(img)
    elif o.how == "engraving":
        if lut is None:
            raise RuntimeError(f"no cobalt LUT at {LUT}: run `media_build.py --make-lut` once")
        with Image.open(p) as img:
            files[o.content_rel] = jpg_bytes(apply_lut(fit_long_side(img), lut))
    elif o.how == "flipbook":
        atlas, still, play = build_flipbook(o)
        files[o.content_rel], files[o.still_rel] = atlas, still
    elif o.how == "clip3d":
        files[o.content_rel], nodes = build_clip3d(o)
        play["nodes"] = nodes
    elif o.how == "sound":
        files[o.content_rel] = build_sound(o)
    elif o.how == "video":
        files[o.content_rel], files[o.still_rel] = build_video(o)
    return {o.out_path(k): v for k, v in files.items()}, play


def record_draft(o, play):
    """The record draft of one output: the family header + the READY fields by the contract's names; empty fields
    never written, except `when` (the explicit empty list = always)."""
    e = o.source.entry
    fields = {
        "kind": e.get("kind"), "role": e.get("role"), "file": o.content_rel, "still": o.still_rel,
        "when": e.get("when", []), "licence": e.get("licence"), "fallback": e.get("fallback"), "tier": e.get("tier"),
        PLAY_KEY: play, "inputRights": e.get("inputRights"), "evidence": e.get("evidence"), 
        "make": e.get("make"), "timing": e.get("timing"),
    }
    for key, keep in CONTRACT_SUBKEYS.items():
        if isinstance(fields.get(key), dict):
            fields[key] = {k: v for k, v in fields[key].items() if k in keep and not empty(v)}
    rec = {"format": "media", "version": 1, "id": o.record_id}
    for key in RECORD_ORDER:
        v = fields.get(key)
        if key == "when" or not empty(v):
            rec[key] = v
    return rec


def merge(existing, draft):
    """A rerun over a record that exists: the converter's fields are refreshed, every other field (credit, review,
    caption, regions...) is kept, never removed; the existing key order stays, new keys go last."""
    out = dict(existing)
    out.update(draft)
    return out


def json_bytes(doc):
    return (json.dumps(doc, indent=2, ensure_ascii=False) + "\n").encode("utf-8")


def write_if_changed(path, data):
    """True when written (new or different bytes)."""
    if path.exists() and path.read_bytes() == data:
        return False
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_bytes(data)
    return True


def stale(outs, made, out):
    """Our files in the owner folders that this run did not make (never deleted)."""
    found = set()
    for o in outs:
        if o.how == "not_yet":
            continue
        content = out / o.out_path(f"Content/Media/{o.source.owner}")
        data = out / o.out_path(o.data_dir)
        if content.is_dir():
            found |= {p for p in content.iterdir() if p.is_file() and p.suffix != ".meta"}
        if data.is_dir():
            found |= {p for p in data.glob(f"m_{o.flat}_*.json")}
    return sorted(p.relative_to(out).as_posix() for p in found if p.relative_to(out).as_posix() not in made)


def run(wall, out=None, check=False, root=SOURCES, index_path=INDEX, lut_path=LUT, echo=print):
    """The whole build. Returns (exit code, result rows). `check` writes nothing."""
    sources, notes = discover(wall, root)
    index = json.loads(index_path.read_text(encoding="utf-8")) if index_path is not None else None
    bad = gate(sources, index)
    for n in notes:
        echo(f"note: {n}")
    if bad:
        for b in bad:
            echo(f"error: {b}")
        echo("error: a source is missing or changed: after a new source run `python tools/wall_sources.py hash`, "
             "and put its sha256 in its READY.json")
        return 1, []
    outs = plan(sources)
    lut = Image.open(lut_path).convert("RGB") if lut_path is not None and Path(lut_path).is_file() else None
    rows, made, wrote = [], set(), 0
    for o in outs:
        if o.how == "not_yet":
            echo(f"not yet: {o.source.rel} (kind `{o.kind or '?'}`)")
            continue
        rec_rel = o.out_path(f"{o.data_dir}/{o.record_id}.json")
        row = {"source": o.source.rel, "owner": o.source.owner, "kind": o.kind, "file": o.out_path(o.content_rel),
               "record": rec_rel, "when": o.source.entry.get("when"), "ready_has_when": "when" in o.source.entry}
        if check:
            echo(f"{o.source.owner:<12} {o.kind:<9} {o.source.rel} -> {row['file']} + {rec_rel}"
                 + "".join(f"  [warning: {w}]" for w in o.warnings))
            rows.append(row)
            continue
        files, play = build(o, lut)
        rec = record_draft(o, play)
        old = Path(out) / rec_rel
        if old.is_file():
            rec = merge(json.loads(old.read_text(encoding="utf-8")), rec)
        files[rec_rel] = json_bytes(rec)
        for rel, data in files.items():
            made.add(rel)
            wrote += write_if_changed(Path(out) / rel, data)
        row.update({"bytes": len(files[row["file"]]), "sha256": sha256_bytes(files[row["file"]]),
                    "all_bytes": sum(len(d) for d in files.values()), "record_when": rec["when"],
                    "warnings": list(o.warnings)})
        echo(f"{o.source.owner:<12} {o.kind:<9} {row['file']} {row['bytes']} B {row['sha256'][:12]}"
             + "".join(f"  [warning: {w}]" for w in o.warnings))
        rows.append(row)
    if not check:
        for s in stale(outs, made, Path(out)):
            echo(f"stale, not deleted: {s}")
        echo(f"{len(rows)} outputs, {len(made)} files, {wrote} written, {len(made) - wrote} unchanged")
    else:
        echo(f"{len(rows)} outputs (check: nothing written)")
    return 0, rows


def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("--wall", default="Panorama")
    ap.add_argument("--out")
    ap.add_argument("--check", action="store_true", help="list every output, write nothing")
    ap.add_argument("--make-lut", action="store_true", help=f"write {LUT.relative_to(ROOT).as_posix()} from the panel")
    ap.add_argument("--manifest", help="also write the result rows (sha256, bytes, warnings) as JSON here")
    a = ap.parse_args(argv)
    if a.make_lut:
        write_if_changed(LUT, png_bytes(make_lut(Image.open(PANEL))))
        print(f"wrote {LUT.relative_to(ROOT).as_posix()} from {PANEL.relative_to(ROOT).as_posix()}")
        return 0
    if not a.check and not a.out:
        ap.error("--out <dir> or --check")
    code, rows = run(a.wall, a.out, a.check)
    if a.manifest and code == 0:
        write_if_changed(Path(a.manifest), json_bytes({"wall": a.wall, "outputs": rows}))
    return code


if __name__ == "__main__":
    sys.exit(main())
