"""wall_sources.py: the hash index, its diff and the root rule (U-DATA-LFS)."""
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import wall_sources as ws  # noqa: E402


class WallSourcesTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name)
        (self.root / "Panorama" / "wall").mkdir(parents=True)
        (self.root / "Panorama" / "wall" / "a.png").write_bytes(b"one")

    def tearDown(self):
        self.tmp.cleanup()

    def test_scan_keys_are_posix_paths_with_size_and_hash(self):
        files = ws.scan(self.root)
        self.assertEqual(list(files), ["Panorama/wall/a.png"])
        self.assertEqual(files["Panorama/wall/a.png"]["bytes"], 3)
        self.assertEqual(len(files["Panorama/wall/a.png"]["sha256"]), 64)

    def test_same_files_give_no_diff(self):
        self.assertEqual(ws.diff(ws.scan(self.root), ws.scan(self.root)), [])

    def test_changed_missing_and_new_files_are_named(self):
        index = ws.scan(self.root)
        (self.root / "Panorama" / "wall" / "a.png").write_bytes(b"two")
        (self.root / "Panorama" / "wall" / "b.png").write_bytes(b"new")
        self.assertEqual(ws.diff(index, ws.scan(self.root)), ["changed: Panorama/wall/a.png", "not indexed: Panorama/wall/b.png"])
        (self.root / "Panorama" / "wall" / "a.png").unlink()
        self.assertIn("missing: Panorama/wall/a.png", ws.diff(index, ws.scan(self.root)))

    def test_a_second_root_is_reported(self):
        self.assertFalse(ws.stray_root(self.root / "SourceMedia"))
        (self.root / "SourceMedia").mkdir()
        self.assertTrue(ws.stray_root(self.root / "SourceMedia"))

    def test_the_repo_sends_the_dh18_kinds_to_lfs(self):
        self.assertEqual(ws.lfs_missing(ws.ROOT), [])


if __name__ == "__main__":
    unittest.main()
