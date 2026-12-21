"""Tests for tools/round_check.py and .claude/hooks/round_guard.py on a small throwaway repo."""
import contextlib
import io
import json
import os
import subprocess
import sys
import tempfile
import time
import unittest
from pathlib import Path

HERE = Path(__file__).resolve()
sys.path.insert(0, str(HERE.parent.parent))
import round_check as rc  # noqa: E402

GUARD = HERE.parents[2] / ".claude" / "hooks" / "round_guard.py"
HEAD = "| # | Dimension | Acceptance | Proof | Expected | State |\n|---|---|---|---|---|---|\n"
REST = "| 2 | code | c | n/a: nothing changed here | - | open |\n| 3 | editor | e | n/a: no Editor row touched | - | open |\n" \
       "| 4 | data | d | n/a: no data touched | - | open |\n"


class RoundCheck(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name)
        self.sh("init", "-q")
        self.put("TileStories/Assets/F/A.cs", "class A {}\n")
        self.put("tools/ok.py", "print('fine')\n")
        self.put("tools/bad.py", "print('broken'); raise SystemExit(3)\n")
        self.sh("add", "-A")
        self.sh("-c", "user.name=t", "-c", "user.email=t@t", "commit", "-qm", "base")
        self.base = subprocess.run(["git", "rev-parse", "HEAD"], cwd=self.root, capture_output=True, text=True).stdout.strip()

    def tearDown(self):
        self.tmp.cleanup()

    def sh(self, *a):
        subprocess.run(["git", *a], cwd=self.root, check=True, capture_output=True)

    def put(self, rel, text, age=0):
        p = self.root / rel
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text, encoding="utf-8")
        t = time.time() - age
        os.utime(p, (t, t))

    def round(self, row, paths="TileStories/Assets/F/*", stage="build", rest=REST):
        self.put("proj_guides/rounds/R1.md", f"# R1\nStage: {stage}\nBase: {self.base}\nPaths: {paths}\n\n{HEAD}{row}\n{rest}")
        out = io.StringIO()
        with contextlib.redirect_stdout(out):
            code = rc.main(["R1"], root=self.root)
        return code, out.getvalue(), (self.root / "proj_guides/rounds/R1.md").read_text(encoding="utf-8")

    def row(self, proof, state="open"):
        return f"| 1 | design | looks right | {proof} | same | {state} |"

    def test_a_file_of_another_open_round_is_a_note_and_a_stray_one_is_open(self):
        self.put("TileStories/Assets/G/B.cs", "class B {}\n", age=60)
        self.put("p.jpg", "x")
        self.assertEqual(self.round(self.row("img: p.jpg"))[0], 1)
        self.put("proj_guides/rounds/R2.md", "# R2\nStage: build\nPaths: TileStories/Assets/G/*\n")
        code, out, _ = self.round(self.row("img: p.jpg"))
        self.assertEqual(code, 0, out)
        self.assertIn("belongs to R2", out)

    def test_a_missing_or_stale_context_and_a_folder_without_a_registry_row_are_open(self):
        import shutil
        for name in ("ctx.py", "ctx_levels.py"):
            shutil.copy(HERE.parent.parent / name, self.root / "tools" / name)
        self.put("tools/notes/_project.tsv", "# registry\nTileStories/Assets/F\tthe fixture's code. Nothing else\n")
        self.put("p.jpg", "x")
        rest = REST.replace("| 4 | data", "| 4 | data")
        pack = "\n## Pack\n- Only this line.\n\n"
        def run():
            self.put("proj_guides/rounds/R1.md", f"# R1\nStage: build\nBase: {self.base}\nPaths: TileStories/Assets/F/*\n"
                     f"{pack}## Acceptance\n{HEAD}{self.row('img: p.jpg')}\n{rest}")
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = rc.main(["R1"], root=self.root)
            return code, out.getvalue()
        code, out = run()
        self.assertEqual(code, 1, out)
        self.assertIn("context red", out)
        subprocess.run([sys.executable, str(self.root / "tools" / "ctx.py"), "--round", "R1"], cwd=self.root, check=True,
                       capture_output=True)
        code, out = run()
        self.assertEqual(code, 0, out)
        pack = "\n## Pack\n- Only this line, changed.\n\n"  # the Architect edits the pack: the context is stale
        code, out = run()
        self.assertEqual(code, 1)
        self.assertIn("context.md is stale (pack changed)", out)
        pack = "\n## Pack\n- Only this line.\n\n"
        self.put("TileStories/Assets/F/New/B.cs", "// B: a new folder's file.\nclass B {}\n")
        code, out = run()
        self.assertEqual(code, 1)
        self.assertIn("folder without a registry row: TileStories/Assets/F/New", out)

    def test_a_fresh_print_is_done_and_the_state_is_written(self):
        self.put("TileStories/Assets/F/A.cs", "class A { }\n", age=60)
        self.put("p.jpg", "x")
        code, _, text = self.round(self.row("img: p.jpg"))
        self.assertEqual(code, 0)
        self.assertIn("| same | done |", text)

    def test_a_print_older_than_the_code_stays_open_even_if_marked_done(self):
        self.put("p.jpg", "x", age=600)
        self.put("TileStories/Assets/F/A.cs", "class A { }\n", age=5)
        code, out, text = self.round(self.row("img: p.jpg", "done"))
        self.assertEqual(code, 1)
        self.assertIn("older than the code", out)
        self.assertNotIn("| same | done |", text)

    def test_a_missing_print_is_open(self):
        self.assertEqual(self.round(self.row("img: nope.jpg"))[0], 1)

    def xml(self, *cases, age=0):
        body = "".join(f'<test-case fullname="{n}" result="{r}"/>' for n, r in cases)
        self.put("TestEvidence/rounds/R1/a.xml", f"<test-run>{body}</test-run>", age)

    def test_named_fixture_passed(self):
        self.xml(("N.BarTests.One", "Passed"), ("N.OtherTests.Two", "Failed"))
        self.assertEqual(self.round(self.row("test: BarTests"))[0], 0)

    def test_failed_missing_or_lookalike_fixture_is_open(self):
        self.xml(("N.BarTests.One", "Failed"), ("N.NavBarTests.One", "Passed"))
        self.assertIn("1 failed", self.round(self.row("test: BarTests"))[1])
        self.assertIn("did not run", self.round(self.row("test: GoneTests"))[1])
        self.xml(("N.NavBarTests.One", "Passed"))
        self.assertIn("did not run", self.round(self.row("test: BarTests"))[1])

    def test_old_results_do_not_count(self):
        self.xml(("N.BarTests.One", "Passed"), age=600)
        self.put("TileStories/Assets/F/A.cs", "class A { }\n", age=5)
        self.assertIn("no results newer", self.round(self.row("test: BarTests"))[1])

    def test_run_uses_the_exit_code_and_only_repo_scripts(self):
        self.assertEqual(self.round(self.row("run: python tools/ok.py"))[0], 0)
        self.assertIn("exit 3", self.round(self.row("run: python tools/bad.py"))[1])
        self.assertIn("only `python", self.round(self.row("run: rm x"))[1])
        self.assertIn("not a script", self.round(self.row("run: python ../x.py"))[1])

    def test_scope_dimensions_and_reason(self):
        self.put("TileStories/Assets/Z/B.cs", "class B {}\n")
        self.put("p.jpg", "x")
        self.assertIn("outside Paths", self.round(self.row("img: p.jpg"))[1])
        self.assertIn("no row for data", self.round(self.row("img: p.jpg"), rest=REST.rsplit("| 4", 1)[0])[1])
        self.assertIn("needs a reason", self.round(self.row("n/a: no"))[1])

    def test_blocked_is_reported_and_does_not_hold_the_round(self):
        code, out, _ = self.round(self.row("img: p.jpg", "blocked: the camera cannot be captured here"))
        self.assertEqual(code, 0)
        self.assertIn("NOT VERIFIED", out)

    def test_words_are_not_a_proof(self):
        self.assertEqual(self.round(self.row("I checked it"))[0], 1)

    def guard(self, message, agent):
        (self.root / "tools" / "round_check.py").write_bytes((HERE.parent.parent / "round_check.py").read_bytes())
        return subprocess.run([sys.executable, str(GUARD)], input=json.dumps({"last_assistant_message": message, "agent_id": agent}),
                              env={**os.environ, "CLAUDE_PROJECT_DIR": str(self.root)}, capture_output=True, text=True)

    @unittest.skipUnless(GUARD.is_file(), "hook not installed")
    def test_the_guard_blocks_red_lets_a_plan_through_and_gives_up_after_its_limit(self):
        agent = f"t{time.time_ns()}"
        self.round(self.row("img: nope.jpg"), stage="plan")
        self.assertEqual(self.guard("Round: R1\nplan", agent).returncode, 0)
        self.round(self.row("img: nope.jpg"))
        self.assertEqual(self.guard("all done", agent).returncode, 2)
        red = self.guard("**Round: R1**\nall done", agent)
        self.assertEqual(red.returncode, 2)
        self.assertIn("missing nope.jpg", red.stderr)
        self.guard("Round: R1", agent), self.guard("Round: R1", agent)
        self.assertEqual(self.guard("Round: R1", agent).returncode, 0)


if __name__ == "__main__":
    unittest.main()
