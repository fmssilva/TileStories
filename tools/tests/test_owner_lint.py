"""owner_lint: today's copies pass only through the baseline, a new copy is red, --who names the owner, round_check runs it."""
import io
import json
import shutil
import sys
import tempfile
import unittest
from contextlib import redirect_stdout
from pathlib import Path

TOOLS = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(TOOLS))
import owner_lint  # noqa: E402
import round_check  # noqa: E402

ROOT = TOOLS.parent
PANEL = "Assets/Framework/Card/Runtime/Panel.cs"
FN = "video / audio player and controls"


class Fixture(unittest.TestCase):
    """A root with this repo's owners.json and no code."""

    def setUp(self):
        self.root = Path(tempfile.mkdtemp())
        self.addCleanup(shutil.rmtree, self.root)
        self.put("tools/owners.json", (TOOLS / "owners.json").read_text(encoding="utf-8"))

    def put(self, path, text):
        (self.root / path).parent.mkdir(parents=True, exist_ok=True)
        (self.root / path).write_text(text, encoding="utf-8")

    def run_lint(self, *args):
        out = io.StringIO()
        with redirect_stdout(out):
            code = owner_lint.main(list(args), self.root)
        return code, out.getvalue()


class NewCopies(Fixture):
    def test_a_new_copy_is_red_with_its_line_and_owner(self):
        self.put("TileStories/" + PANEL, "class Panel {\n  void Go() => _v.Seek(1);\n}\n")
        code, out = self.run_lint()
        self.assertEqual(code, 1)
        self.assertIn(f"owner_lint: TileStories/{PANEL}:2 re-implements «{FN}»; owner TileStories/", out)

    def test_the_baseline_holds_its_count_and_no_more(self):
        self.put("tools/owner_lint.baseline", f"# head\n{PANEL}: {FN} = 1 | M1\n")
        self.put("TileStories/" + PANEL, "_v.Seek(1);\n")
        code, out = self.run_lint()
        self.assertEqual((code, "M1 1" in out), (0, True), out)
        self.put("TileStories/" + PANEL, "_v.Seek(1);\n_v.SetSpeed(2);\n")
        code, out = self.run_lint()
        self.assertEqual(code, 1)
        self.assertIn("(2 hits, baseline 1)", out)

    def test_a_removed_copy_takes_its_line_with_it(self):
        self.put("tools/owner_lint.baseline", f"{PANEL}: {FN} = 1 | M1\n")
        code, out = self.run_lint()
        self.assertEqual(code, 1)
        self.assertIn("stale baseline", out)

    def test_a_line_without_its_round_is_red(self):
        self.put("tools/owner_lint.baseline", f"{PANEL}: {FN} = 1\n")
        self.assertIn("does not read", self.run_lint()[1])

    def test_comments_owner_tests_and_dev_demos_are_no_copy(self):
        self.put("TileStories/" + PANEL, "// _v.Seek(1) lives in Média\nvar url = \"http://x\"; // VideoPanel\n")
        for path in ("Assets/Framework/Media/Runtime/A.cs", "Assets/Framework/Card/Tests/B.cs", "Assets/Framework/Card/Dev/C.cs"):
            self.put("TileStories/" + path, "_v.Seek(1);\n")
        code, out = self.run_lint()
        self.assertEqual(code, 0, out)


class Who(Fixture):
    def test_video_player_names_the_video_piece(self):
        code, out = self.run_lint("--who", "video player")
        self.assertEqual(code, 0)
        self.assertIn("TileStories/Assets/Framework/Media/Runtime/Page/Pieces/VideoPiece.cs", out)

    def test_an_unknown_function_says_so(self):
        code, out = self.run_lint("--who", "teleport")
        self.assertEqual(code, 1)
        self.assertIn("none listed", out)


class ThisRepo(unittest.TestCase):
    def test_every_owner_file_exists(self):
        for entry in json.loads((TOOLS / "owners.json").read_text(encoding="utf-8"))["owners"]:
            for path in entry["owner"]:
                self.assertTrue((ROOT / "TileStories" / path).is_file(), path)

    def test_round_check_runs_it_and_it_is_green(self):
        self.assertIn("owner_lint", round_check.FAST_CHECKS)
        result = round_check.fast_check(ROOT, "owner_lint")
        self.assertIsNone(result.why)
        self.assertLess(result.secs, 5)

    def test_a_touched_file_still_in_the_baseline_is_owed_unless_kept_for_a_named_decision(self):
        fixture = Fixture()
        fixture.setUp()
        self.addCleanup(fixture.doCleanups)
        fixture.put("tools/owner_lint.baseline", f"{PANEL}: {FN} = 1 | M1\n")
        own = ["TileStories/" + PANEL]
        owed, _ = round_check.baseline_debt(fixture.root, own, "")
        self.assertIn("owner_lint.baseline line(s)", owed[0][1])
        owed, noted = round_check.baseline_debt(fixture.root, own, f"Baseline: kept {PANEL} — waits on MD-123\n")
        self.assertEqual((owed, len(noted)), ([], 1))


if __name__ == "__main__":
    unittest.main()
