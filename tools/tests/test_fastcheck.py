"""Tests of tools/kit_lint.py, tools/token_lint.py and tools/theme_values.py: each turns red on a planted bad line (in memory or in a temp copy; nothing under
TileStories/Assets is ever written).

Run: python -m unittest discover -s tools/tests -v    (Python 3 standard library only)
"""

import io
import os
import re
import sys
import tempfile
import unittest
from contextlib import redirect_stdout
from pathlib import Path

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import compile as compile_check  # noqa: E402
import round_check  # noqa: E402
import kit_lint  # noqa: E402
import theme_values  # noqa: E402
import token_lint  # noqa: E402

KIT = kit_lint.KIT
MEDIA_PAGE = "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs"


def quiet(fn, *args):
    with redirect_stdout(io.StringIO()) as out:
        code = fn(*args)
    return code, out.getvalue()


class KitLintTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.lint = kit_lint.Lint()

    def planted(self, guard, path, line):
        text = self.lint.read(path)
        self.assertIsNotNone(text, path)
        return self.lint.count(guard, path, text), self.lint.count(guard, path, text + "\n" + line + "\n")

    def test_the_guards_regexes_are_read_from_the_csharp_owner(self):
        self.assertGreater(len(self.lint.rx), 25)
        self.assertGreater(len(self.lint.face_owners), 5)
        self.assertGreater(len(self.lint.component_owners), 20)
        self.assertGreater(len(self.lint.ui_allow), 30)

    def test_a_planted_line_turns_each_guard_red(self):
        for guard, path, line in [
            ("G-L", MEDIA_PAGE, 'var x = new Label("a");'),
            ("G-C", MEDIA_PAGE, "x.style.backgroundColor = c;"),
            ("G-C", MEDIA_PAGE, 'string s = "<color=#FFF>";'),
            ("G-P", MEDIA_PAGE, "x.generateVisualContent += Draw;"),
            ("G-K", KIT + "Buttons/TsButton.cs", "_words.style.color = ink;"),
            ("G-T", KIT + "Buttons/TsButton.cs", "private const float Gap = 6f;"),
            ("G-T", KIT + "Surfaces/TsHalo.cs", "private const float GlowAlpha = 0.3f;"),
            ("G-T", KIT + "Surfaces/TsHalo.cs", "var c = new Color(1f, 0.8f, 0.2f);"),
        ]:
            before, after = self.planted(guard, path, line)
            self.assertEqual(before + 1, after, f"{guard} {line}")

    def test_an_allowed_line_leaves_a_guard_green(self):
        for guard, path, line in [
            ("G-C", MEDIA_PAGE, "x.style.width = w;"),
            ("G-C", MEDIA_PAGE, "// x.style.color = c;"),
            ("G-T", KIT + "Surfaces/TsHalo.cs", "// private const float Gap = 6f;"),
            ("G-T", KIT + "Surfaces/TsHalo.cs", 'private const string Token = "--ts-glow-drop-1";'),
        ]:
            before, after = self.planted(guard, path, line)
            self.assertEqual(before, after, f"{guard} {line}")

    def test_a_planted_literal_turns_the_literal_ratchet_red(self):
        sheet = self.lint.read(KIT + "Buttons/Buttons.uss")
        self.assertEqual(0, len(kit_lint.literal_hits(sheet, False)), "the kit's sheet holds none")
        for literal in ("    color: #FF0000;", "    margin-top: 7px;", "    background-color: rgba(0,0,0,.5);", "    color: red;"):
            self.assertEqual(1, len(kit_lint.literal_hits(sheet + "\n.x {\n" + literal + "\n}\n", False)), literal)
        view = self.lint.read(MEDIA_PAGE)
        before = len(kit_lint.literal_hits(view, True))
        for line in ("var c = new Color(1f, 1f, 1f, .5f);", "var c = Color.white;", "x.style.opacity = 0.5f;"):
            self.assertEqual(before + 1, len(kit_lint.literal_hits(view + "\n" + line + "\n", True)), line)

    def test_a_planted_face_or_line_literal_turns_the_painters_red(self):
        path = self.lint.face_owners[2]
        text = self.lint.read(path)
        base = len(self.lint.face_literals(path, text))
        for line in ("var c = new Color(0.96f, 0.94f, 0.91f, 0.66f);", "private const float FaceAlpha = 0.66f;",
                     'const string Face = "rgba(244,240,232,.66)";', "box.style.opacity = 0.9f;"):
            self.assertEqual(base + 1, len(self.lint.face_literals(path, text + "\n" + line + "\n")), line)
        path = self.lint.line_owners[2]
        text = self.lint.read(path)
        base = len(self.lint.line_literals(path, text))
        for line in ("private const float OutlineWidth = 1.5f;", "private static readonly float HaloAlpha = .42f;", "p.lineWidth = 2f;"):
            self.assertEqual(base + 1, len(self.lint.line_literals(path, text + "\n" + line + "\n")), line)

    def test_a_planted_element_or_component_look_turns_its_owner_red(self):
        sheet = next(p for p in self.lint.element_owners if p.endswith("Chips.uss"))
        text = self.lint.read(sheet)
        base = len(self.lint.element_looks(sheet, text))
        for rule in (".ts-chip--on { background-color: var(--ts-accent); }", ".ts-switch:checked > .unity-toggle__input { border-left-color: #F2B544; }"):
            self.assertEqual(base + 1, len(self.lint.element_looks(sheet, text + "\n" + rule + "\n")), rule)
        self.assertEqual(base, len(self.lint.element_looks(sheet, text + "\n.ts-chip--on { background-color: var(--ts-clear); }\n")))
        sheet = next(p for p in self.lint.component_owners if p.endswith("Nav.uss"))
        text = self.lint.read(sheet)
        base = len(self.lint.component_looks(sheet, text))
        for rule in (".ts-topbar { background-color: #F2B544; }", ".ts-subrow__mist { opacity: 0.6; }", ".ts-filters__inner { border-width: 2px; }"):
            self.assertEqual(base + 1, len(self.lint.component_looks(sheet, text + "\n" + rule + "\n")), rule)
        self.assertEqual(base, len(self.lint.component_looks(sheet, text + "\n.ts-navbar__item:hover { background-color: var(--ts-clear); }\n")))
        path = self.lint.component_owners[0]
        text = self.lint.read(path)
        base = len(self.lint.component_looks(path, text))
        for line in ("_band.style.backgroundColor = face;", "var c = new Color(0.2f, 0.2f, 0.2f, 1f);", "_title.style.opacity = 0.6f;"):
            self.assertEqual(base + 1, len(self.lint.component_looks(path, text + "\n" + line + "\n")), line)

    def test_a_planted_kitpaint_face_or_demo_look_turns_red(self):
        out = kit_lint.Problems()
        files = [(KIT + "Messages/TsNotice.cs", "class A { void M() { KitPaint.Face(this, face); } }")]
        self.lint.check_kitpaint(out, files)
        self.assertEqual(1, len(out))
        real = kit_lint.Lint.read
        planted = kit_lint.DEMO_DIR + "/ComponentGalleryPages.cs"

        def read(lint, path):
            text = real(lint, path)
            return text + "\nx.style.backgroundColor = c;\n" if path == planted and text is not None else text
        real_rglob = Path.read_text

        def read_text(self_path, *a, **k):
            text = real_rglob(self_path, *a, **k)
            return text + "\nx.style.backgroundColor = c;\n" if self_path.as_posix().endswith("ComponentGallery/ComponentGalleryPages.cs") else text
        out = kit_lint.Problems()
        Path.read_text = read_text
        try:
            self.lint.check_demo(out)
        finally:
            Path.read_text = real_rglob
        self.assertTrue(any("demo page sets a look inline" in m for _, m in out), out)

    def test_main_is_green_at_the_base_and_red_on_a_plant(self):
        code, text = quiet(kit_lint.main)
        self.assertEqual(0, code, text)
        real = kit_lint.Lint.read
        path = KIT + "Buttons/TsButton.cs"
        kit_lint.Lint.read = lambda lint, p: (real(lint, p) + "\nprivate const float Gap = 6f;\n") if p == path else real(lint, p)
        try:
            code, text = quiet(kit_lint.main)
        finally:
            kit_lint.Lint.read = real
        self.assertEqual(1, code, text)
        self.assertIn("TsButton.cs", text)


class ThemeValuesTests(unittest.TestCase):
    def run_with(self, valores=None, asset=None):
        old = theme_values.VALORES, theme_values.ASSET
        with tempfile.TemporaryDirectory() as d:
            if valores is not None:
                theme_values.VALORES = Path(d) / "valores.md"
                theme_values.VALORES.write_text(valores, encoding="utf-8")
            if asset is not None:
                theme_values.ASSET = Path(d) / "Theme.asset"
                theme_values.ASSET.write_text(asset, encoding="utf-8")
            try:
                return quiet(theme_values.main)
            finally:
                theme_values.VALORES, theme_values.ASSET = old

    def test_green_at_the_base(self):
        code, text = quiet(theme_values.main)
        self.assertEqual(0, code, text)
        self.assertIn("0 differences", text)

    def test_one_changed_cell_in_valores_is_a_difference(self):
        original = theme_values.VALORES.read_text(encoding="utf-8")
        for old, new, token in [
            ("`rgba(244,240,232,.62)`", "`rgba(244,240,232,.63)`", "--ts-surf-raised-n1-face"),
            ("`22px`", "`23px`", "--ts-surf-blur"),
            ("`raised n2 +cta`", "`raised n3 +cta`", "--ts-el-disc-cta"),
            ("`#e6dfd3`", "`#e6dfd4`", "--ts-ink-2"),
            ("`#574012`", "`#574013`", "--ts-guide-label"),
            ("`0 0, 0.22 1, 0.78 1, 1 0`", "`0 0, 0.22 1, 0.78 1, 1 1`", "--ts-glint-fade"),
        ]:
            self.assertIn(old, original, old)
            code, text = self.run_with(valores=original.replace(old, new, 1))
            self.assertEqual(1, code, old)
            self.assertIn(token, text, old)

    def test_one_changed_asset_value_is_a_difference(self):
        asset = theme_values.ASSET.read_text(encoding="utf-8")
        self.assertIn("{r: 0.9019608, g: 0.8745098, b: 0.827451, a: 1}", asset)
        code, text = self.run_with(asset=asset.replace("{r: 0.9019608, g: 0.8745098, b: 0.827451, a: 1}", "{r: 0.9019608, g: 0.8745098, b: 0.9, a: 1}"))
        self.assertEqual(1, code)
        self.assertIn("--ts-ink-2", text)


class TokenLintTests(unittest.TestCase):
    def scan_in(self, files, asset=None):
        saved = token_lint.ASSETS, token_lint.ROOT, theme_values.ASSET
        with tempfile.TemporaryDirectory() as d:
            for name, text in files.items():
                (Path(d) / name).write_text(text, encoding="utf-8")
            copy = Path(d) / "Theme.asset"
            copy.write_text(asset if asset is not None else saved[2].read_text(encoding="utf-8"), encoding="utf-8")
            token_lint.ASSETS, token_lint.ROOT, theme_values.ASSET = Path(d), Path(d), copy
            try:
                problems = []
                token_lint.scan(problems)
                return problems
            finally:
                token_lint.ASSETS, token_lint.ROOT, theme_values.ASSET = saved

    def test_green_at_the_base(self):
        code, text = quiet(token_lint.main)
        self.assertEqual(0, code, text)

    def test_a_token_declared_twice_in_one_rule_or_in_two_sheets_is_red(self):
        twice = self.scan_in({"a.uss": ".x { --ts-surf-foo: 1px; --ts-surf-foo: 2px; }"})
        self.assertTrue(any("declared twice" in p for p in twice), twice)
        two = self.scan_in({"a.uss": ".x { --ts-surf-foo: 1px; }", "b.uss": ".x { --ts-surf-foo: 2px; }"})
        self.assertTrue(any("2 times" in p for p in two), two)
        scoped = self.scan_in({"a.uss": ".x { --ts-surf-foo: 1px; }", "b.uss": ".y { --ts-surf-foo: 2px; }"})
        self.assertEqual([], scoped, "a scoped override is not a duplicate")

    def test_a_token_defined_twice_in_one_asset_set_is_red(self):
        asset = theme_values.ASSET.read_text(encoding="utf-8")
        block = "    - name: --ts-progress-track\n      value: {r: 0, g: 0, b: 0, a: 0}\n      role: --ts-hair\n      state: 1\n      note: \n"
        self.assertIn(block, asset)
        problems = self.scan_in({}, asset=asset.replace(block, block + block, 1))
        self.assertTrue(any("--ts-progress-track defined twice" in p for p in problems), problems)

    def test_the_prefixes(self):
        for name in ("--ts-mat-glass", "--ts-surf-raised-n1-face", "--ts-line-outline", "--ts-el-disc-cta", "--ts-cmp-navbar-body", "--ts-family-about", "--ts-ink-2"):
            self.assertTrue(token_lint.allowed(name), name)
        for name in ("--ts-foo-bar", "--ts-glass-panel", "--ts-navbar-height"):
            self.assertFalse(token_lint.allowed(name), name)

    def test_the_old_names_are_read_from_valores(self):
        old = token_lint.old_names()
        self.assertIn("--ts-glass-panel", old)
        self.assertIn("--ts-hand-bold", old)
        self.assertNotIn("--ts-surf-raised-n1-face", old)


class CompileTests(unittest.TestCase):
    CSPROJ = '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems></PropertyGroup>' \
             '<ItemGroup><Compile Include="A.cs" /><Compile Include="Gone.cs" /></ItemGroup></Project>'

    def build(self, source, csproj=None):
        with tempfile.TemporaryDirectory() as d:
            (Path(d) / "A.cs").write_text(source, encoding="utf-8")
            proj = Path(d) / "Plant.csproj"
            proj.write_text(csproj or self.CSPROJ.replace('<Compile Include="Gone.cs" />', ""), encoding="utf-8")
            return quiet(compile_check.main, [str(proj)])

    def test_clean_source_is_green_and_a_planted_error_is_red(self):
        code, text = self.build("class A { int x = 1; }")
        self.assertEqual(0, code, text)
        code, text = self.build('class A { int x = "s"; }')
        self.assertEqual(1, code, text)
        self.assertIn("error CS0029", text)

    def test_a_stale_csproj_is_named_and_red_only_when_strict(self):
        with tempfile.TemporaryDirectory() as d:
            (Path(d) / "A.cs").write_text("class A { }", encoding="utf-8")
            proj = Path(d) / "Plant.csproj"
            proj.write_text(self.CSPROJ, encoding="utf-8")
            code, text = quiet(compile_check.main, [str(proj)])
            self.assertEqual(0, code, text)
            self.assertIn("STALE csproj", text)
            code, text = quiet(compile_check.main, [str(proj), "--strict"])
            self.assertEqual(1, code, text)


class RoundCheckRunsTheFastChecks(unittest.TestCase):
    def test_a_red_fast_check_is_a_problem_and_a_missing_script_is_skipped(self):
        with tempfile.TemporaryDirectory() as d:
            tools = Path(d) / "tools"
            tools.mkdir()
            (tools / "kit_lint.py").write_text("import sys\nprint('a.cs:3: a literal')\nprint('kit_lint: 1 problems')\nsys.exit(1)\n", encoding="utf-8")
            (tools / "token_lint.py").write_text("print('token_lint: 0 problems')\n", encoding="utf-8")
            results = dict(round_check.fast_checks(Path(d), False))
            self.assertEqual({"kit_lint", "token_lint"}, set(results))
            self.assertIn("a.cs:3: a literal", results["kit_lint"])
            self.assertIsNone(results["token_lint"])

    def test_the_real_checks_are_green_at_the_base(self):
        for name, why in round_check.fast_checks(Path(round_check.ROOT), False):
            self.assertIsNone(why, name)


if __name__ == "__main__":
    unittest.main()
