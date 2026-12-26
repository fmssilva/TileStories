"""sheet.py --skin (U-WC2-7b): options whose close-ups look the same are red; options that differ are green; a print it expects and cannot find is red; the sheets are written.

Run: python tools/tests/test_sheet_skin.py    (needs Pillow; writes only in a temporary folder)
"""

import json
import os
import sys
import tempfile
import unittest
from pathlib import Path

from PIL import Image

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import sheet  # noqa: E402


def shots(raw, part, colours):
    for name, colour in colours.items():
        for look in sheet.LOOKS:
            Image.new("RGB", (39, 84), colour).save(raw / f"{part}_{name}__{look}.png")
            Image.new("RGB", (30, 30), colour).save(raw / f"{part}_{name}__{look}.zoom.png")


class SkinSheetTests(unittest.TestCase):
    def run_spec(self, colours):
        with tempfile.TemporaryDirectory() as tmp:
            raw = Path(tmp) / "raw"
            raw.mkdir()
            shots(raw, "ghost", colours)
            spec = Path(tmp) / "skin.json"
            spec.write_text(json.dumps({"raw": str(raw), "out": tmp, "parts": [{"id": "ghost", "options": list(colours)}]}), encoding="utf-8")
            code = sheet.skin(str(spec))
            written = sorted(p.name for p in Path(tmp).iterdir() if p.is_file())
            return code, written

    def test_options_that_look_the_same_are_red(self):
        code, _ = self.run_spec({"today": (120, 120, 120), "o020": (121, 120, 120)})
        self.assertEqual(1, code)

    def test_options_that_differ_are_green_and_the_sheets_are_written(self):
        code, written = self.run_spec({"today": (120, 120, 120), "o075": (200, 160, 90)})
        self.assertEqual(0, code)
        for name in ("skin_ghost.jpg", "skin.jpg", "index.html"):
            self.assertIn(name, written)

    def test_a_missing_close_up_is_red(self):
        with tempfile.TemporaryDirectory() as tmp:
            raw = Path(tmp) / "raw"
            raw.mkdir()
            shots(raw, "ghost", {"today": (120, 120, 120), "o075": (200, 160, 90)})
            (raw / f"ghost_o075__{sheet.LOOKS[0]}.zoom.png").unlink()
            spec = Path(tmp) / "skin.json"
            spec.write_text(json.dumps({"raw": str(raw), "out": tmp, "parts": [{"id": "ghost", "options": ["today", "o075"]}]}), encoding="utf-8")
            self.assertEqual(1, sheet.skin(str(spec)))


if __name__ == "__main__":
    unittest.main()
