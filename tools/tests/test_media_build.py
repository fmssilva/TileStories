"""media_build.py: SourceMedia + READY.json -> app-ready files + record drafts (U-WL-MEDIA-BUILD)."""
import hashlib
import io
import json
import math
import struct
import subprocess
import sys
import tempfile
import unittest
import wave
import zipfile
from pathlib import Path

import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from wall_content import media_build as mb  # noqa: E402

FIXTURE = Path(__file__).resolve().parent / "fixtures" / "media_build" / "READY.json"


def png(img):
    buf = io.BytesIO()
    img.save(buf, "PNG")
    return buf.getvalue()


def jpg(img):
    buf = io.BytesIO()
    img.save(buf, "JPEG", quality=95)
    return buf.getvalue()


def glb(nodes):
    doc = json.dumps({"asset": {"version": "2.0"}, "nodes": [{} for _ in range(nodes)]}).encode()
    doc += b" " * (-len(doc) % 4)
    return b"glTF" + struct.pack("<II", 2, 20 + len(doc)) + struct.pack("<I4s", len(doc), b"JSON") + doc


def frames_zip():
    buf = io.BytesIO()
    with zipfile.ZipFile(buf, "w") as z:
        for s in ("fire_b", "fire_f"):
            for i in range(1, 6):
                z.writestr(f"set/{s}_{i}.png", png(Image.new("RGBA", (10, 20), (i * 40, 0, 0, 255))))
        z.writestr("set/readme.txt", "free")
    return buf.getvalue()


def wav_bytes(seconds=1.0, rate=22050):
    buf = io.BytesIO()
    with wave.open(buf, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(rate)
        w.writeframes(b"".join(struct.pack("<h", int(8000 * math.sin(i / 10))) for i in range(int(rate * seconds))))
    return buf.getvalue()


FILES = {
    "crack_mask.png": lambda: png(Image.new("RGBA", (2400, 1140), (200, 30, 30, 128))),
    "big_plate.jpg": lambda: jpg(Image.new("RGB", (3000, 1000), (120, 100, 80))),
    "boat_cut2.png": lambda: png(Image.new("RGBA", (30, 20), (1, 2, 3, 200))),
    "boat_cut10.png": lambda: png(Image.new("RGBA", (40, 20), (4, 5, 6, 200))),
    "old_print.jpg": lambda: jpg(Image.linear_gradient("L").resize((64, 64)).convert("RGB")),
    "frames.zip": frames_zip,
    "atlas.png": lambda: png(Image.new("RGBA", (64, 32), (9, 9, 9, 255))),
    "roof.glb": lambda: glb(120),
    "notes.json": lambda: b"{}",
}


class MediaBuildTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        base = Path(self.tmp.name)
        self.root, self.out = base / "src", base / "out"
        self.lut = base / "lut.png"
        mb.make_lut(self.panel()).save(self.lut)
        ready = json.loads(FIXTURE.read_text(encoding="utf-8"))
        folder = self.root / "W" / "wall" / "quake"
        folder.mkdir(parents=True)
        for name, make in FILES.items():
            data = make()
            (folder / name).write_bytes(data)
            ready["files"][name]["sha256"] = hashlib.sha256(data).hexdigest()
        (folder / "READY.json").write_text(json.dumps(ready), encoding="utf-8")
        takes = self.root / "W" / "wall" / "quake" / "takes"
        takes.mkdir()
        (takes / "draft.png").write_bytes(png(Image.new("RGB", (4, 4))))
        (takes / "READY.json").write_text(json.dumps({"files": {"draft.png": {"kind": "picture", "role": "x"}}}))
        self.lines = []

    def tearDown(self):
        self.tmp.cleanup()

    @staticmethod
    def panel():
        """A tiny 'panel': a cobalt ramp over glaze white."""
        img = Image.new("RGB", (64, 64), (250, 248, 240))
        for x in range(64):
            for y in range(32):
                img.putpixel((x, y), (10 + x, 30 + x, 80 + 2 * x))
        return img

    def run_build(self, check=False):
        code, rows = mb.run("W", self.out, check, root=self.root, index_path=None, lut_path=self.lut,
                            echo=self.lines.append)
        self.assertEqual(0, code, "\n".join(self.lines))
        return {Path(r["source"]).name: r for r in rows}

    def record(self, rel):
        return json.loads((self.out / rel).read_text(encoding="utf-8"))

    # --- maths ---
    def test_atlas_grid_smallest_area_within_the_limit(self):
        self.assertEqual((8, 5, 648, 615, True), mb.atlas_grid(40, 81, 123))
        cols, rows, w, h, fits = mb.atlas_grid(32, 256, 256)
        self.assertTrue(fits)
        self.assertGreaterEqual(cols * rows, 32)
        self.assertLessEqual(max(w, h), 2048)
        self.assertFalse(mb.atlas_grid(100, 512, 512)[4], "100 cells of 512 cannot fit 2048")

    def test_lut_runs_cobalt_to_glaze_white_and_is_monotone(self):
        lut = Image.open(self.lut).convert("RGB")
        self.assertEqual((256, 1), lut.size)
        px = [lut.getpixel((i, 0)) for i in range(256)]
        lum = [0.299 * r + 0.587 * g + 0.114 * b for r, g, b in px]
        self.assertTrue(all(b >= a - 1e-9 for a, b in zip(lum, lum[1:])), "luminance never falls")
        self.assertGreater(px[0][2], px[0][0], "the dark end is blue")
        self.assertGreater(lum[255], 230, "the light end is the glaze white")
        out = mb.apply_lut(Image.new("L", (2, 1)), lut)
        self.assertEqual(px[0], out.getpixel((0, 0)))
        self.assertEqual(px[255], mb.apply_lut(Image.new("L", (1, 1), 255), lut).getpixel((0, 0)))

    def test_glb_node_count(self):
        self.assertEqual(3, mb.glb_nodes(glb(3)))

    # --- the run ---
    def test_record_draft_carries_the_ready_fields_by_the_contract_names(self):
        rows = self.run_build()
        rec = self.record(rows["crack_mask.png"]["record"])
        self.assertEqual(["format", "version", "id", "kind", "role", "file", "still", "when", "licence", "inputRights",
                          "evidence", "fallback", "make", mb.PLAY_KEY, "timing"], list(rec))
        self.assertEqual(("media", 1, "m_wall_mask_01"), (rec["format"], rec["version"], rec["id"]))
        self.assertEqual("Content/Media/wall/mask_01.png", rec["file"])
        self.assertEqual(rec["file"], rec["still"])
        self.assertEqual({"route": 1, "tool": "test", "takes": 1, "picked": 1}, rec["make"], "only contract keys")
        self.assertEqual("covers the whole face", rec[mb.PLAY_KEY]["registration"])
        for gone in ("act", "note", "size", "sha256"):
            self.assertNotIn(gone, rec)
        cut = self.record(rows["boat_cut2.png"]["record"])
        self.assertEqual({"route": 2, "tool": "test"}, cut["make"], "an empty field is never written")
        self.assertNotIn("still", self.record(rows["roof.glb"]["record"]), "clip3d: empty still = first frame")

    def test_owner_folders_names_and_natural_order(self):
        rows = self.run_build()
        self.assertEqual("Apps/W/Content/Media/wall/cutout_01.png", rows["boat_cut2.png"]["file"])
        self.assertEqual("Apps/W/Content/Media/wall/cutout_02.png", rows["boat_cut10.png"]["file"])
        self.assertEqual("Apps/W/Data/media/wall/m_wall_cutout_02.json", rows["boat_cut10.png"]["record"])
        self.assertNotIn("draft.png", rows, "takes/ is never converted")
        self.assertNotIn("notes.json", rows)
        self.assertTrue(any("not yet:" in l and "notes.json" in l for l in self.lines))

    def test_app_owner_has_no_app_prefix_in_data(self):
        app = self.root / "AppData" / "fx"
        app.mkdir(parents=True)
        data = png(Image.new("RGBA", (8, 8)))
        (app / "glow.png").write_bytes(data)
        (app / "READY.json").write_text(json.dumps({"files": {"glow.png": {
            "kind": "picture", "role": "light", "when": [], "sha256": hashlib.sha256(data).hexdigest()}}}))
        rows = self.run_build()
        self.assertEqual("Apps/AppData/Content/Media/app/light_01.png", rows["glow.png"]["file"])
        self.assertEqual("Apps/AppData/Data/media/m_app_light_01.json", rows["glow.png"]["record"])

    def test_picture_over_the_limit_is_resized_and_png_or_jpg_by_alpha(self):
        rows = self.run_build()
        plate = Image.open(self.out / rows["big_plate.jpg"]["file"])
        self.assertEqual((2048, 683), plate.size)
        self.assertTrue(rows["big_plate.jpg"]["file"].endswith(".jpg"))
        self.assertTrue(rows["boat_cut2.png"]["file"].endswith(".png"))

    def test_mask_over_the_limit_warns_and_is_never_resized(self):
        rows = self.run_build()
        r = rows["crack_mask.png"]
        self.assertTrue(any("over 2048" in w and "unchanged" in w for w in r["warnings"]))
        self.assertEqual((self.root / "W/wall/quake/crack_mask.png").read_bytes(), (self.out / r["file"]).read_bytes())

    def test_engraving_goes_cobalt_by_the_lut(self):
        rows = self.run_build()
        img = Image.open(self.out / rows["old_print.jpg"]["file"]).convert("RGB")
        r, g, b = img.getpixel((0, 32))   # the gradient's dark side
        self.assertGreater(b, r)

    def test_flipbook_from_frames_and_from_an_atlas(self):
        rows = self.run_build()
        fire = rows["frames.zip"]
        rec = self.record(fire["record"])
        play = rec[mb.PLAY_KEY]
        self.assertEqual((5, 12), (play["frames"], play["fps"]))
        atlas = Image.open(self.out / fire["file"])
        self.assertEqual((play["cols"] * 10, play["rows"] * 20), atlas.size)
        self.assertTrue(any("took `fire_b`" in w for w in fire["warnings"]))
        self.assertEqual((10, 20), Image.open(self.out / "Apps/W" / rec["still"]).size)
        smoke = self.record(rows["atlas.png"]["record"])
        self.assertEqual((4, 2, 8), (smoke[mb.PLAY_KEY]["cols"], smoke[mb.PLAY_KEY]["rows"], smoke[mb.PLAY_KEY]["frames"]))
        self.assertEqual((16, 16), Image.open(self.out / "Apps/W" / smoke["still"]).size)

    def test_clip3d_warns_over_nodes_and_length(self):
        rows = self.run_build()
        warns = " ".join(rows["roof.glb"]["warnings"])
        self.assertIn("120 nodes over 100", warns)
        self.assertIn("clip 9.5 s over 8 s", warns)
        self.assertEqual(120, self.record(rows["roof.glb"]["record"])[mb.PLAY_KEY]["nodes"])

    def test_no_when_warns_and_writes_the_empty_list(self):
        rows = self.run_build()
        self.assertTrue(any("no `when`" in w for w in rows["frames.zip"]["warnings"]))
        self.assertEqual([], self.record(rows["frames.zip"]["record"])["when"])
        self.assertEqual([], self.record(rows["atlas.png"]["record"])["when"], "an explicit [] stays")
        self.assertFalse(any("no `when`" in w for w in rows["atlas.png"]["warnings"]))

    def test_when_passes_unchanged(self):
        rows = self.run_build()
        for name, r in rows.items():
            self.assertEqual(r["when"] or [], r["record_when"], name)

    def test_second_run_writes_nothing_and_never_deletes(self):
        self.run_build()
        before = {p: p.read_bytes() for p in self.out.rglob("*") if p.is_file()}
        extra = self.out / "Apps/W/Content/Media/wall/old_99.png"
        extra.write_bytes(b"x")
        self.lines.clear()
        self.run_build()
        after = {p: p.read_bytes() for p in self.out.rglob("*") if p.is_file() and p != extra}
        self.assertEqual(before, after)
        self.assertTrue(extra.exists())
        self.assertTrue(any(l.endswith(" 0 written, 18 unchanged") for l in self.lines), self.lines[-1])
        self.assertTrue(any("stale, not deleted: Apps/W/Content/Media/wall/old_99.png" in l for l in self.lines))

    def test_a_rerun_keeps_the_fields_the_converter_does_not_write(self):
        rows = self.run_build()
        path = self.out / rows["crack_mask.png"]["record"]
        rec = json.loads(path.read_text(encoding="utf-8"))
        rec["credit"] = [{"key": "en|expert", "value": "Our team"}]
        rec["review"] = {"by": "dev", "on": "2026-12-30"}
        rec["licence"] = "edited by hand"
        path.write_text(json.dumps(rec, indent=2), encoding="utf-8")
        self.run_build()
        again = json.loads(path.read_text(encoding="utf-8"))
        self.assertEqual([{"key": "en|expert", "value": "Our team"}], again["credit"])
        self.assertEqual({"by": "dev", "on": "2026-12-30"}, again["review"])
        self.assertEqual("own", again["licence"], "a converter field is refreshed from READY")
        before = path.read_bytes()
        self.run_build()
        self.assertEqual(before, path.read_bytes(), "the merged record is stable")

    def test_check_writes_nothing_and_lists_each_output(self):
        rows = self.run_build(check=True)
        self.assertFalse(self.out.exists())
        self.assertEqual(8, len(rows))
        self.assertEqual(8, sum(1 for l in self.lines if " -> Apps/W/" in l))

    def test_a_changed_or_unindexed_source_fails_clearly(self):
        (self.root / "W/wall/quake/atlas.png").write_bytes(b"changed")
        code, _ = mb.run("W", self.out, True, root=self.root, index_path=None, lut_path=self.lut,
                         echo=self.lines.append)
        self.assertEqual(1, code)
        self.assertIn("error: changed since READY.json: W/wall/quake/atlas.png", self.lines)
        index = Path(self.tmp.name) / "sources.json"
        index.write_text(json.dumps({"files": {}}))
        self.lines.clear()
        code, _ = mb.run("W", self.out, True, root=self.root, index_path=index, lut_path=self.lut,
                         echo=self.lines.append)
        self.assertEqual(1, code)
        self.assertIn("error: not in sources.json: W/wall/quake/roof.glb", self.lines)


@unittest.skipUnless(mb.ffmpeg(), "imageio-ffmpeg not installed (pip install --user imageio-ffmpeg)")
class MediaBuildFfmpegTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.dir = Path(self.tmp.name)

    def tearDown(self):
        self.tmp.cleanup()

    def output(self, name, entry, data):
        p = self.dir / name
        p.write_bytes(data)
        s = mb.Source(p, name, "wall", "W", entry)
        return mb.plan([s])[0]

    def test_sound_goes_vorbis_and_is_the_same_twice(self):
        o = self.output("roar.wav", {"kind": "sound", "role": "bed", "when": []}, wav_bytes())
        self.assertEqual(".ogg", o.ext)
        a, _ = mb.build(o)
        b, _ = mb.build(o)
        self.assertEqual(a, b)
        data = a["Apps/W/Content/Media/wall/bed_01.ogg"]
        self.assertEqual(b"OggS", data[:4])

    def test_video_is_stacked_alpha_within_720p_from_a_1s_clip(self):
        src = self.dir / "clip.mp4"
        subprocess.run([mb.ffmpeg(), "-y", "-loglevel", "error", "-f", "lavfi", "-i",
                        "testsrc=size=1600x900:rate=10:duration=1", "-pix_fmt", "yuv420p", str(src)], check=True)
        o = self.output("clip.mp4", {"kind": "video", "role": "smoke", "when": []}, src.read_bytes())
        files, _ = mb.build(o)
        out = self.dir / "stacked.mp4"
        out.write_bytes(files["Apps/W/Content/Media/wall/smoke_01.mp4"])
        probe = subprocess.run([mb.ffmpeg(), "-hide_banner", "-i", str(out)], capture_output=True, text=True).stderr
        self.assertIn("1280x1440", probe, "colour 1280x720 over its alpha")
        self.assertEqual((1280, 720), Image.open(io.BytesIO(files["Apps/W/Content/Media/wall/smoke_01_still.png"])).size)
        self.assertEqual(files, mb.build(o)[0], "the same twice")
        self.assertTrue(any("no alpha" in w for w in o.warnings), "an opaque source is named")

    def test_vp9_alpha_is_decoded_by_libvpx_into_the_alpha_half(self):
        src = self.dir / "smoke.webm"
        subprocess.run([mb.ffmpeg(), "-y", "-loglevel", "error", "-f", "lavfi", "-i",
                        "color=c=red@0.25:s=64x48:d=1:r=10,format=yuva420p", "-c:v", "libvpx-vp9",
                        "-pix_fmt", "yuva420p", str(src)], check=True)
        o = self.output("smoke.webm", {"kind": "video", "role": "smoke", "when": []}, src.read_bytes())
        files, _ = mb.build(o)
        self.assertFalse(any("no alpha" in w for w in o.warnings), o.warnings)
        out = self.dir / "stacked.mp4"
        out.write_bytes(files["Apps/W/Content/Media/wall/smoke_01.mp4"])
        frame = self.dir / "f.png"
        subprocess.run([mb.ffmpeg(), "-y", "-loglevel", "error", "-i", str(out), "-frames:v", "1", str(frame)],
                       check=True)
        with Image.open(frame) as img:
            g = img.convert("L")
            alpha = g.crop((0, 48, 64, 96))
            mean = float(np.asarray(alpha).mean())
        self.assertLess(abs(mean - 64), 20, f"the alpha half carries the 0.25 alpha (mean {mean:.0f})")


if __name__ == "__main__":
    unittest.main()
