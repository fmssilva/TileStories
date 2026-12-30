"""round_check: `Baseline: kept <file> — <reason>` keeps a touched baseline file only when the reason names another round
(a file in proj_guides/rounds/ or a row in a domain plan) or a decision id."""
import contextlib
import io
import os
import subprocess
import sys
import tempfile
import time
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import round_check as rc  # noqa: E402

HEAD = "| # | Dimension | Acceptance | Proof | Expected | State |\n|---|---|---|---|---|---|\n"
ROWS = HEAD + "| 1 | design | d | file: p.jpg | - | open |\n| 2 | code | c | n/a: nothing changed here | - | open |\n" \
       "| 3 | editor | e | n/a: nothing changed here | - | open |\n| 4 | data | d | n/a: nothing changed here | - | open |\n" \
       "| 5 | settings | s | n/a: nothing changed here | - | open |\n| 6 | navigation | n | n/a: nothing changed here | - | open |\n| 6b | time | t | n/a: nothing changed here | - | open |\n"
FILE = "TileStories/Assets/F/A.cs"


class Kept(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name)
        self.git("init", "-q")
        self.put(FILE, "// A: the fixture's one class.\nclass A {}\n")
        self.git("add", "-A")
        self.git("-c", "user.name=t", "-c", "user.email=t@t", "commit", "-qm", "base")
        self.base = subprocess.run(["git", "rev-parse", "HEAD"], cwd=self.root, capture_output=True, text=True).stdout.strip()
        self.put("tools/kit_lint.baseline", "# head\n\nAssets/F/A.cs: new Button( x1 (raw control) | why: finding 6\n")
        self.put(FILE, "// A: the fixture's one class.\nclass A { int touched; }\n")
        self.put("p.jpg", "x")
        self.put("proj_guides/rounds/U-ICONS-2.md", "# U-ICONS-2\nStage: plan\n")
        self.put("proj_guides/domains/navbar/_navbar.md", "# plan\n\n| U-NAV-9 (next) | the bar | S |\n\nprose U-PROSE-1 only\n")

    def tearDown(self):
        self.tmp.cleanup()

    def git(self, *a):
        subprocess.run(["git", *a], cwd=self.root, check=True, capture_output=True)

    def put(self, rel, text):
        p = self.root / rel
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text, encoding="utf-8")
        t = time.time()
        os.utime(p, (t, t))

    def run_kept(self, reason, rid="R1"):
        self.put(f"proj_guides/rounds/{rid}.md", f"# {rid}\nStage: build\nBase: {self.base}\nPaths: TileStories/Assets/F/*\n\n{ROWS}"
                 + (f"\nBaseline: kept {FILE} — {reason}\n" if reason else ""))
        out = io.StringIO()
        with contextlib.redirect_stdout(out):
            code = rc.main([rid, "--no-write"], root=self.root)
        return code, out.getvalue()

    def assertKept(self, reason, rid="R1"):
        code, out = self.run_kept(reason, rid)
        self.assertIn(f"note         baseline kept: {FILE} — {reason}", out)
        self.assertNotIn(f"baseline: {FILE}", out)
        self.assertEqual(code, 0, out)

    def assertOwed(self, reason, rid="R1"):
        code, out = self.run_kept(reason, rid)
        self.assertEqual(code, 1, out)
        self.assertIn(f"OPEN         baseline: {FILE} is touched and still owes 1 kit_lint.baseline line(s)", out)
        if reason:
            self.assertIn("reason names no other round", out)
            self.assertNotIn("note         baseline kept", out)

    def test_no_kept_line_is_open(self):
        self.assertOwed(None)

    def test_a_reason_naming_a_round_with_a_file_keeps_it(self):
        self.assertKept("the icon swap of this file is U-ICONS-2's")

    def test_a_round_id_with_a_trailing_word_is_found_by_its_prefix(self):
        self.assertKept("waits for U-ICONS-2-followup")

    def test_a_reason_naming_a_round_in_a_domain_plan_row_keeps_it(self):
        self.assertKept("the bar's rename is U-NAV-9 (navbar plan)")

    def test_a_round_named_only_in_prose_or_nowhere_is_open(self):
        self.assertOwed("cleanup belongs to U-PROSE-1")
        self.assertOwed("cleanup belongs to U-NOWHERE-7")

    def test_a_decision_id_keeps_it(self):
        self.assertKept("waits for the developer's AT-275 rename")
        self.assertKept("MD-123 is still open")

    def test_a_reason_without_an_owner_is_open_even_if_long(self):
        self.assertOwed("too much work for this round, later")

    def test_the_rounds_own_id_does_not_count(self):
        self.put("proj_guides/rounds/U-SELF.md", "x")
        self.assertOwed("U-SELF does it later", rid="U-SELF")


if __name__ == "__main__":
    unittest.main()
