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
       "| 4 | data | d | n/a: no data touched | - | open |\n| 5 | settings | s | n/a: no visitor choice | - | open |\n" \
       "| 6 | navigation | n | n/a: no path touched | - | open |\n" \
       "| 6b | time | t | n/a: no year shown | - | open |\n"


class RoundCheck(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name)
        self.sh("init", "-q")
        self.put("TileStories/Assets/F/A.cs", "// A: the fixture's one class.\nclass A {}\n")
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
        for name in ("ctx.py", "ctx_levels.py", "round_check.py", "comments_check.py"):  # ctx reads the rules of these two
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

    def with_ctx(self, pack="- Only this line.", rows=""):
        """The fixture with this repo's ctx.py, a registry and a fresh context.md; returns run() -> (code, out)."""
        import shutil
        for name in ("ctx.py", "ctx_levels.py", "round_check.py", "comments_check.py"):  # ctx reads the rules of these two
            shutil.copy(HERE.parent.parent / name, self.root / "tools" / name)
        self.put("tools/notes/_project.tsv", "# registry\nTileStories/Assets/F\tthe fixture's code. Nothing else\n" + rows)
        self.put("p.jpg", "x")
        text = (f"# R1\nStage: build\nBase: {self.base}\nPaths: TileStories/Assets/F/*\n\n## Pack\n{pack}\n\n"
                f"## Acceptance\n{HEAD}{self.row('file: p.jpg')}\n{REST}")

        def run(regen=True):
            self.put("proj_guides/rounds/R1.md", text)
            if regen:
                subprocess.run([sys.executable, str(self.root / "tools" / "ctx.py"), "--round", "R1"], cwd=self.root,
                               check=True, capture_output=True)
            out = io.StringIO()
            with contextlib.redirect_stdout(out):
                code = rc.main(["R1", "--no-write"], root=self.root)
            return code, out.getvalue()
        return run

    def test_header_lines_of_added_or_changed_files_planted_red_clean_green(self):
        run = self.with_ctx()
        code, out = run()
        self.assertEqual(code, 0, out)
        self.put("TileStories/Assets/F/A.cs", "// " + " ".join(["word"] * 13) + "\nclass A { int x; }\n")
        code, out = run()
        self.assertEqual(code, 1, out)
        self.assertIn("header line 1 over 12 words (13): TileStories/Assets/F/A.cs", out)
        self.put("TileStories/Assets/F/A.cs", "class A { int x; }\n")  # an older file whose header was emptied
        code, out = run()
        self.assertEqual(code, 1, out)
        self.assertIn("new or changed file without its header line: TileStories/Assets/F/A.cs", out)
        self.put("TileStories/Assets/F/A.cs", "// A: the fixture's one class, now with a field.\nclass A { int x; }\n")
        self.put("TileStories/Assets/F/B.uss", ".b { }\n")  # a new file without its header
        code, out = run()
        self.assertEqual(code, 1, out)
        self.assertIn("without its header line: TileStories/Assets/F/B.uss", out)
        self.put("TileStories/Assets/F/B.uss", "/* B: the fixture's look. */\n.b { }\n")
        code, out = run()
        self.assertEqual(code, 0, out)

    def test_a_registry_row_over_its_limit_is_red(self):
        long_row = "TileStories/Assets/F/Sub\t" + " ".join(["word"] * 41) + "\n"
        self.put("TileStories/Assets/F/Sub/C.cs", "// C: a sub folder's class.\nclass C {}\n")
        code, out = self.with_ctx(rows=long_row)()
        self.assertEqual(code, 1, out)
        self.assertIn("registry row over 40 words (41)", out)
        code, out = self.with_ctx(rows="TileStories/Assets/F/Sub\tthe sub folder. Nothing else\n")()
        self.assertEqual(code, 0, out)

    def test_an_owner_the_pack_names_that_resolves_to_nothing_is_red_and_shown(self):
        self.put("proj_guides/domains/x/_x.md", "# X\n\n## 1. One\n\n- **Pe\u00e7as:** `TsGhost`.\n")
        run = self.with_ctx(pack="- Sections: `proj_guides/domains/x/_x.md` \u00a71.")
        code, out = run()
        self.assertEqual(code, 1, out)
        self.assertIn("context red", out)
        self.assertIn("resolve to nothing", out)
        self.assertIn("links red", out)
        self.assertIn("proj_guides/domains/x/_x.md S1 kit `TsGhost`", out)

    def test_ctx_missing_in_the_real_root_is_red_and_skipped_elsewhere(self):
        self.assertEqual(rc.structure_checks(self.root, "R1", self.base), [])
        real = rc.ROOT
        try:
            rc.ROOT = self.root
            self.assertEqual(rc.structure_checks(self.root, "R1", self.base), [rc.Result("structure", "tools/ctx.py is missing")])
        finally:
            rc.ROOT = real

    def test_a_python_test_file_is_a_test_proof(self):
        self.put("tools/tests/test_ok.py", "import unittest\nclass T(unittest.TestCase):\n    def test_x(self): pass\n"
                 "unittest.main()\n")
        self.put("tools/tests/test_bad.py", "import unittest\nclass T(unittest.TestCase):\n"
                 "    def test_x(self): self.fail()\nunittest.main()\n")
        self.assertEqual(self.round(self.row("test: tools/tests/test_ok.py"))[0], 0)
        self.assertIn("test_bad.py: exit 1", self.round(self.row("test: tools/tests/test_bad.py"))[1])
        self.assertIn("not a test file", self.round(self.row("test: tools/ok.py"))[1])

    def test_a_fast_check_red_only_from_another_open_rounds_files_is_a_note_and_red_from_own_files(self):
        import shutil
        shutil.copy(HERE.parent.parent / "comments_check.py", self.root / "tools" / "comments_check.py")
        self.put("tools/kit_lint.py", "import pathlib, sys\nbad = [p for p in pathlib.Path('TileStories').rglob('*.cs') "
                 "if 'BAD' in p.read_text()]\nprint('\\n'.join(map(str, bad)))\nsys.exit(1 if bad else 0)\n")
        self.put("proj_guides/rounds/R2.md", "# R2\nStage: build\nPaths: TileStories/Assets/G/*\n")
        self.put("TileStories/Assets/G/B.cs", "// B: the other round's class.\nclass B { int BAD; // a stray note\n}\n")
        self.sh("add", "TileStories/Assets/G/B.cs")  # comments_check reads git diff: a new file counts once added
        self.put("p.jpg", "x")
        code, out, _ = self.round(self.row("file: p.jpg"))
        self.assertEqual(code, 0, out)
        self.assertIn("fast check kit_lint  <- other round: R2", out)
        self.assertIn("comments_check: 1 stray comment line(s) in files of other round: R2", out)
        self.put("TileStories/Assets/F/A.cs", "// A: the fixture's one class.\nclass A { int BAD; // mine\n}\n")
        code, out, _ = self.round(self.row("file: p.jpg"))
        self.assertEqual(code, 1, out)
        self.assertIn("OPEN         fast check kit_lint", out)
        self.assertIn("comments_check: 1 stray comment line(s), first: TileStories/Assets/F/A.cs", out)

    def test_a_touched_file_still_in_a_baseline_is_open_unless_the_round_keeps_it(self):
        self.put("tools/kit_lint.baseline", "# head\n\n## 11 raw controls · x\n"
                 "Assets/F/A.cs: new Button( x1 (raw control) | why: finding 6\nAssets/G/Z.cs: new Button( x1 (raw control) | why: y\n")
        self.put("tools/token_lint.baseline", "# names\n--ts-old-name\n")
        self.put("TileStories/Assets/F/A.cs", "// A: the fixture's one class.\nclass A { int touched; }\n")
        self.put("TileStories/Assets/F/C.uss", ".c { width: var(--ts-old-name); height: var(--ts-old-name-2x); }\n")
        self.put("p.jpg", "x")
        code, out, _ = self.round(self.row("file: p.jpg"))
        self.assertEqual(code, 1, out)
        self.assertIn("baseline: TileStories/Assets/F/A.cs is touched and still owes 1 kit_lint.baseline line(s)", out)
        self.assertIn("baseline: TileStories/Assets/F/C.uss is touched and still owes 1 token_lint.baseline name(s): --ts-old-name", out)
        self.assertNotIn("Z.cs", out)
        self.put("proj_guides/rounds/U-CL-CARD-2.md", "# U-CL-CARD-2\nStage: plan\n")
        kept = REST + "\nBaseline: kept TileStories/Assets/F/A.cs — the button moves in U-CL-CARD-2\nBaseline: kept Assets/F/C.uss -- renamed per AT-275\n"
        code, out, _ = self.round(self.row("file: p.jpg"), rest=kept)
        self.assertEqual(code, 0, out)
        self.assertIn("note         baseline kept: TileStories/Assets/F/A.cs — the button moves in U-CL-CARD-2", out)

    def test_states_are_written_into_the_file_as_it_is_now(self):
        self.put("p.jpg", "x")
        self.round(self.row("file: p.jpg"))
        path = self.root / "proj_guides/rounds/R1.md"
        text = path.read_text(encoding="utf-8")
        rows = rc.judge(self.root, "R1", text, [])
        path.write_text(text.replace("| 4 | data", "| 9 | code | added meanwhile | n/a: a later row | - | open |\n| 4 | data"),
                        encoding="utf-8")
        rc.write_states(path, rows)
        after = path.read_text(encoding="utf-8")
        self.assertIn("| 9 | code | added meanwhile | n/a: a later row | - | open |", after)
        self.assertIn("| same | done |", after)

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

    def test_settings_and_navigation_rows_are_required(self):
        self.put("p.jpg", "x")
        for dim in ("settings", "navigation", "time"):
            rest = "".join(x + "\n" for x in REST.splitlines() if f"| {dim} |" not in x)
            code, out, _ = self.round(self.row("file: p.jpg"), rest=rest)
            self.assertEqual(code, 1, out)
            self.assertIn(f"OPEN         no row for {dim} (use n/a: reason)", out)
        self.assertEqual(self.round(self.row("file: p.jpg"))[0], 0)

    def test_checks_run_at_once_in_their_order_each_with_its_time(self):
        for name in ("kit_lint", "token_lint", "theme_values", "kit_catalog"):
            self.put(f"tools/{name}.py", "import time\ntime.sleep(1.5)\n")
        self.put("p.jpg", "x")
        began = time.monotonic()
        code, out, _ = self.round(self.row("file: p.jpg"))
        took = time.monotonic() - began
        self.assertEqual(code, 0, out)
        self.assertLess(took, 4.5, "four 1.5 s checks one after another take 6 s")
        lines = [x for x in out.splitlines() if "fast check" in x]
        self.assertEqual([x.split("fast check ")[1].split()[0] for x in lines], ["kit_lint", "token_lint", "theme_values", "kit_catalog"])
        for x in lines:
            self.assertRegex(x, r"  \[1\.\d s\]$")
        self.assertRegex(out.splitlines()[-1], r"^round_check R1: 7 done, 0 open.*  \[\d+\.\d s\]$")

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
