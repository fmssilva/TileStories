"""Tests of tools/ctx.py and tools/ctx_migration_check.py on a small fixture repo built in a temp folder.

Run: python -m unittest discover -s tools/tests -v    (Python 3 standard library only)
"""

import json
import os
import shutil
import subprocess
import sys
import tempfile
import unittest

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import ctx  # noqa: E402
import ctx_migration_check  # noqa: E402

GUIDS = {"services": "a" * 32, "ui": "b" * 32, "wall": "c" * 32, "data": "d" * 32, "walltime": "e" * 32,
         "card": "f" * 32, "edtests": "1" * 32, "editor": "2" * 32}

DOMAINS_MD = """# DOMAINS.md (fixture)

## Settings
- EditorIndex: proj_guides/_6.1_Editor_Index/EditorIndex.json
- EditorIndexHead: proj_guides/EDITOR_INDEX.md
- Notes: tools/notes.tsv
- STRICT: off
- Caps: ctx 70k; bigpicture 4k; worker 66k; architect 86k; claude 2k
- Big: Card
- Collapsed: Plugins

## Domains
| Domain | Folder | Level | Status | Editor owners | Guide | Kit | Sheet | Lab files | Token sheets |
|---|---|---|---|---|---|---|---|---|---|
| Services | Framework/Services | 0-2 | built | services | _guide_services.md | - | 1 | src/core/* | Services/Runtime/Ui/Theme/Generated/Theme.default.uss |
| Wall | Framework/Wall | 4 | built | wall | - | - | 2 | - | - |
| WallTime | Framework/WallTime | 5 | built | time; node:2.6 | _guide_time.md | _kit_time | 3 | src/world/time-* | - |
| Card | Framework/Card | 8 | built | card | - | - | 5 | - | Card/Runtime/Sheet/CardTokens.uss |
| TestKit | Framework/TestKit | above | built | - | - | - | - | - | - |
| Geo | Framework/Geo | 6 | planned | map | - | - | 4 | - | - |
"""

THEME_USS = """/* GENERATED from the theme asset -- do not edit. */

.ts-app.ts-theme-default.ts-mode-light {
    /* Surfaces (measured). The second sentence is not the role. */
    --ts-bg: rgb(244, 240, 232);
    /* A block: the opaque surface inside its rim */
    --ts-surface: rgb(255, 255, 255);
    --ts-surface-2: rgb(244, 240, 232);
    /* The scrim under a menu over the card, chosen against the worst pixel any picture can have, which is pure white, so a long role line is cut */
    --ts-scrim: rgba(0, 0, 0, 0.7);
}

.ts-app.ts-theme-default.ts-mode-dark {
    /* Dark surfaces (a different comment, same names) */
    --ts-bg: rgb(20, 18, 16);
    --ts-surface: rgb(30, 28, 26);
}

.ts-app.ts-theme-default {
    /* The base spacing step */
    --ts-space-4: 16px;
}
"""

CARD_TOKENS = """/* The card's OWN tokens: its sizes. Colours are the theme's. */
.ts-card.ts-theme-default {
    /* The gap between blocks */
    --ts-block-gap: 24px;
}
"""

TIME_STATE = """using System;

namespace TileStories.WallTime
{
    // A move of the wall's time, told to every reader
    public readonly struct TimeMoved
    {
        public readonly string Axis;
    }

    // The one clock of the wall's time (one per wall, runtime only). It is written only through SetTime.
    public sealed class TimeState
    {
        public void SetTime(string axis, double v) { }
        internal static int Count(int x) => x;
    }
}
"""

INDEX = {
    "tabs": [
        {"id": "tools", "number": "0", "name": "Editor tools", "line": "Outside the tabs: Undo and Redo.", "nodes": [
            {"id": "tools.scope", "number": "0.2", "name": "The scope bar", "owner": "editor", "status": "decided",
             "sub": "the editing scope", "help": "Five dimensions.", "rows": [
                 {"id": "tools.scope.style", "name": "Style", "kind": "row", "status": "decided", "part": "tools:scope",
                  "help": "Premium and Playful."}]}]},
        {"id": "markers", "number": "2", "name": "Marker Config", "line": "How every marker looks.", "nodes": [
            {"id": "markers.search", "number": "2.6", "name": "Select, Filter & Search", "owner": "routes",
             "status": "decided", "rows": [
                 {"id": "markers.search.bar", "name": "Search bar", "kind": "row", "status": "decided", "part": "g:6",
                  "help": "The bar."}]}]},
        {"id": "places", "number": "3", "name": "Places", "line": "The wall, its zones and its POIs.", "nodes": [
            {"id": "places.wall", "number": "3.1", "name": "The wall", "owner": "wall", "status": "decided", "role": "[I]",
             "rows": [], "nodes": [
                 {"id": "places.wall.time", "number": "3.1.4", "name": "The wall's time", "owner": "time",
                  "status": "decided", "role": "[I]", "block": "M4-M7", "sub": "the axes and their stops",
                  "help": "One clock per wall.", "data": ["D.wall.time"], "unity": "TimeState",
                  "parts": [{"id": "wall:time", "name": "The wall's time", "status": "decided"}],
                  "rows": [
                      {"id": "places.wall.time.axes", "name": "The axes", "kind": "row", "status": "decided",
                       "data": "D.wall.time.axes", "part": "wall:time", "help": "Through the years and The day."},
                      {"id": "places.wall.time.loupe", "name": "The time loupe", "kind": "group", "status": "later",
                       "block": "M5", "part": "wall:time", "help": "Another age over the tiles.",
                       "rows": [{"id": "places.wall.time.loupe.on", "name": "On", "kind": "row", "status": "later",
                                 "part": "wall:time", "help": "Shows the loupe."}]}]}]},
            {"id": "places.poi", "number": "3.3", "name": "A POI", "owner": "wall", "status": "decided", "rows": [
                {"id": "places.poi.built", "name": "Built", "kind": "row", "status": "decided", "owner": "time",
                 "part": "poi:id", "help": "The years it was built."},
                {"id": "places.poi.name", "name": "Name", "kind": "row", "status": "decided", "part": "poi:id",
                 "help": "Its name."}]}]},
    ]
}

HEAD_MD = """# The Editor index (fixture)

**Before you add an Editor row:**
1. **Lowest owner, one home.** A thing lives at the lowest common owner → a reference row.
2. **Define, assign, place.**
7. **A new row goes into `EditorIndex.json` first.**

**Marks used in S4:** not part of the rules.

---

## 1 . The rules

### 1.4 · The cell model

The rule for every value that varies by the visitor's options.

**Five dimensions, fixed.** Style, Mode, Language, Audience, Depth.

---

<!-- BEGIN GENERATED -->
## 4 . The tree
"""

OLD_TREE = """# Structure

## 5. Complete project file structure

- Assets/
  - Framework/  -- code that behaves the same for every wall
    - WallTime/  -- the wall's time
      - Runtime/  -- assembly TileStories.WallTime
        - State/TimeState.cs  -- the one clock of the wall's time, one per wall
        - Gone.cs  -- a file that was deleted long ago
      - Tests/
        - EditMode/
          - WallTime.Tests.EditMode.asmref  -- joins this folder to TileStories.Editor.Tests (by GUID)
  - Plugins/  -- third-party plugins
    - Android/
      - SecureKeyStore.java  -- the device's secret store in the Android Keystore

## 6. Notes
"""


def write(root, rel, text):
    path = os.path.join(root, *rel.split("/"))
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)


def asmdef(root, rel, name, refs, guid, defines=None):
    write(root, rel, json.dumps({"name": name, "references": refs, "defineConstraints": defines or []}, indent=2))
    write(root, rel + ".meta", "fileFormatVersion: 2\nguid: %s\n" % guid)


def build_fixture(root):
    fw = "TileStories/Assets/Framework/"
    write(root, "DOMAINS.md", DOMAINS_MD)
    write(root, "tools/notes.tsv", "\n".join([
        "# fixture notes",
        "tools\trepo tools",
        "proj_guides\tthe design docs",
        "TileStories/Assets\tthe Unity project's assets",
        "TileStories/Assets/Framework\tcode that behaves the same for every wall",
        "TileStories/Assets/Framework/Services\tthe shared ground every domain reads",
        "TileStories/Assets/Framework/WallTime\tthe wall's time: one clock per wall",
        "TileStories/Assets/Framework/WallTime/Runtime\tassembly TileStories.WallTime",
        "TileStories/Assets/Framework/WallTime/Runtime/State\tthe wall's one clock",
        "TileStories/Assets/Framework/Card/Runtime/Blocks\tthe block system",
        "TileStories/Assets/Framework/Card/Runtime/Blocks/Media.json\ta media sample (a JSON file)",
        "TileStories/Assets/Plugins\tthird-party plugins",
        "TileStories/Assets/Plugins/Android/SecureKeyStore.java\tthe device's secret store in the Android Keystore",
        "TileStories/Assets/Framework/Gone\ta folder that no longer exists",
        "TileStories/Assets/Framework/Card/Runtime/Blocks/*.png\tthe block icons",
    ]) + "\n")
    # Services
    asmdef(root, fw + "Services/Runtime/TileStories.Services.asmdef", "TileStories.Services", [], GUIDS["services"])
    asmdef(root, fw + "Services/Runtime/Ui/TileStories.Services.Ui.asmdef", "TileStories.Services.Ui",
           ["TileStories.Services"], GUIDS["ui"])
    write(root, fw + "Services/Runtime/Words/CardStrings.cs",
          "namespace TileStories.Services\n{\n    // Pure: the card's UI texts, e.g. the close label. Looked up by key.\n"
          "    public static class CardStrings\n    {\n        public static string Get(string key) => key;\n    }\n}\n")
    write(root, fw + "Services/Runtime/Ui/Theme/Generated/Theme.default.uss", THEME_USS)
    # Wall (+ Data)
    asmdef(root, fw + "Wall/Runtime/TileStories.Wall.asmdef", "TileStories.Wall",
           ["TileStories.Data", "TileStories.Services", "Unity.InputSystem"], GUIDS["wall"])
    asmdef(root, fw + "Wall/Runtime/Data/TileStories.Data.asmdef", "TileStories.Data", ["TileStories.Services"], GUIDS["data"])
    write(root, fw + "Wall/Runtime/Session/WallSession.cs",
          "namespace TileStories.Wall\n{\n    // Boots one wall: load, spawn, apply edits.\n    public class WallSession { }\n"
          "    public class WallZoom { }\n}\n")
    write(root, fw + "Wall/Runtime/Data/WallConfigData.cs",
          "namespace TileStories.Data\n{\n    // The wall's object model.\n    public class WallConfigData { }\n}\n")
    # WallTime
    asmdef(root, fw + "WallTime/Runtime/TileStories.WallTime.asmdef", "TileStories.WallTime",
           ["TileStories.Wall", "TileStories.Data", "TileStories.Services", "TileStories.Services.Ui"], GUIDS["walltime"])
    write(root, fw + "WallTime/Runtime/State/TimeState.cs", TIME_STATE)
    write(root, fw + "WallTime/Runtime/Rules/Axes/TimeRule.cs",
          "namespace TileStories.WallTime\n{\n    // The rules every surface reads about the wall's axes.\n"
          "    public static class TimeRule { }\n}\n")
    write(root, fw + "WallTime/Runtime/Undescribed.cs", "namespace TileStories.WallTime\n{\n    public class Undescribed { }\n}\n")
    write(root, fw + "WallTime/Tests/EditMode/WallTime.Tests.EditMode.asmref",
          json.dumps({"reference": "GUID:" + GUIDS["edtests"]}))
    write(root, fw + "WallTime/Tests/EditMode/WallTimeStateTests.cs",
          "namespace TileStories.Editor.Tests\n{\n    // The one clock (TimeState).\n    public class WallTimeStateTests { }\n}\n")
    # Card: a big domain
    asmdef(root, fw + "Card/Runtime/TileStories.Card.asmdef", "TileStories.Card",
           ["TileStories.WallTime", "TileStories.Wall", "TileStories.Data", "TileStories.Services"], GUIDS["card"])
    write(root, fw + "Card/Runtime/Blocks/BlockRegistry.cs",
          "namespace TileStories.Card\n{\n    // Every block kind the card can show, with the view that draws it.\n"
          "    public sealed class BlockRegistry { }\n}\n")
    write(root, fw + "Card/Runtime/Blocks/Media.json", "{}")
    write(root, fw + "Card/Runtime/Blocks/icon.png", "png")
    write(root, fw + "Card/Runtime/Sheet/PoiCardHost.cs",
          "namespace TileStories.Card\n{\n    // Opens the card when a marker is selected.\n    public class PoiCardHost { }\n"
          "    public class CardDemoHook { }\n}\n")
    write(root, fw + "Card/Runtime/Sheet/CardTokens.uss", CARD_TOKENS)
    # TestKit
    asmdef(root, fw + "TestKit/EditMode/TileStories.Editor.Tests.asmdef", "TileStories.Editor.Tests",
           ["TileStories.WallTime", "TileStories.Card"], GUIDS["edtests"], ["UNITY_INCLUDE_TESTS"])
    write(root, fw + "TestKit/EditMode/AssemblyLevelTests.cs",
          "namespace TileStories.Editor.Tests\n{\n    // The assembly graph: each runtime assembly has a level.\n"
          "    public class AssemblyLevelTests\n    {\n"
          "        static readonly System.Collections.Generic.Dictionary<string, int> Levels = new()\n        {\n"
          '            ["TileStories.LookKit"] = 0, ["TileStories.Services"] = 1, ["TileStories.Services.Ui"] = 2,\n'
          '            ["TileStories.Data"] = 3, ["TileStories.Wall"] = 4, ["TileStories.WallTime"] = 5,\n'
          '            ["TileStories.Geo"] = 6, ["TileStories.Card"] = 8,\n        };\n    }\n}\n')
    # third-party
    write(root, "TileStories/Assets/Plugins/Android/SecureKeyStore.java", "// secret store\nclass SecureKeyStore {}\n")
    write(root, "TileStories/Assets/Plugins/Android/AndroidManifest.xml", "<manifest/>")
    # guides and the Editor index
    write(root, "proj_guides/_6.1_Editor_Index/EditorIndex.json", json.dumps(INDEX))
    write(root, "proj_guides/EDITOR_INDEX.md", HEAD_MD)
    write(root, "proj_guides/_4.12_Decision_Sheets.md",
          "# Sheets\n\n## 1 · Serviços\n\ntext\n\n## 3 · Tempo\n\n### O caminho Unity\nTimeState\n")
    write(root, "proj_guides/_guide_time.md", "# The timeline study\n\n## 2. The clock\n\n### 2.1 Tokens of time\n")
    write(root, "proj_guides/_guide_services.md", "# Services guide\n\n## 1. Words\n")
    os.makedirs(os.path.join(root, "proj_guides", "_kit_time"), exist_ok=True)
    write(root, "proj_guides/_4.2_TileStories_Lab/lab_src/src/world/time-plan.js", "// the time plan\n")
    write(root, "proj_guides/_4.2_TileStories_Lab/lab_src/src/core/state.js", "// state\n")
    # rules for --budget
    write(root, "CLAUDE.md", "# TileStories\n" + "x" * 100 + "\n")
    write(root, ".clinerules/00-process.md", "# 00\n" + "p" * 300 + "\n")
    write(root, ".clinerules/10-structure.md", "# 10\n## 2. Levels\n- Planned: Geo 6, Guide 9.\n")
    write(root, "proj_guides/__AI_worker.md", "# Worker\n## 1. Read\n" + "a" * 50 + "\n## 2. Other\n" + "b" * 500 +
          "\n## 8. Close\n" + "c" * 40 + "\n")
    write(root, "proj_guides/__AI_Architect.md", "# Architect\n" + "z" * 200 + "\n")


class FixtureCase(unittest.TestCase):
    def setUp(self):
        self.root = tempfile.mkdtemp(prefix="ctx_fixture_")
        build_fixture(self.root)

    def tearDown(self):
        shutil.rmtree(self.root, ignore_errors=True)

    def run_ctx(self, *argv):
        return ctx.run(list(argv) + ["--root", self.root])

    def set_setting(self, key, value):
        p = os.path.join(self.root, "DOMAINS.md")
        with open(p, encoding="utf-8") as f:
            text = f.read()
        lines = [("- %s: %s" % (key, value)) if l.startswith("- %s:" % key) else l for l in text.split("\n")]
        with open(p, "w", encoding="utf-8", newline="\n") as f:
            f.write("\n".join(lines))


class HeaderAndTokenParsing(FixtureCase):
    def test_the_files_own_type_speaks_for_a_cs_file(self):
        block, line, types, itypes, members = ctx.parse_cs(TIME_STATE, "TimeState")
        self.assertTrue(block.startswith("The one clock of the wall's time"), block)
        self.assertEqual(line, 11)
        self.assertEqual([t[0] for t in types], ["TimeMoved", "TimeState"])
        self.assertIn("Count", [m[0] for m in members])  # internal members are searchable
        self.assertIn("SetTime", [m[0] for m in members])

    def test_without_a_matching_type_the_comment_before_the_first_type_is_the_header(self):
        block, _, _, _, _ = ctx.parse_cs(TIME_STATE, "Other")
        self.assertTrue(block.startswith("A move of the wall's time"))

    def test_description_is_the_first_sentence_and_abbreviations_do_not_end_it(self):
        self.assertEqual(ctx.first_sentence("Pure: the card's UI texts, e.g. the close label. Looked up by key."),
                         "Pure: the card's UI texts, e.g. the close label.")
        self.assertLessEqual(len(ctx.first_sentence("word " * 100, 160)), 160)

    def test_other_code_files_use_their_first_comment(self):
        tree = ctx.Tree(ctx.Repo(self.root))
        uss = tree.find("TileStories/Assets/Framework/Card/Runtime/Sheet/CardTokens.uss")
        self.assertEqual(uss.desc, "The card's OWN tokens: its sizes.")
        asmref = tree.find("TileStories/Assets/Framework/WallTime/Tests/EditMode/WallTime.Tests.EditMode.asmref")
        self.assertIn("TileStories.Editor.Tests", asmref.desc)  # resolved from the asmdef's GUID

    def test_tokens_first_definition_wins_and_role_is_the_first_sentence_capped(self):
        toks = ctx.parse_tokens(os.path.join(self.root, "TileStories/Assets/Framework/" + ctx.THEME_USS))
        names = [t[0] for t in toks]
        self.assertEqual(names, ["--ts-bg", "--ts-surface", "--ts-surface-2", "--ts-scrim", "--ts-space-4"])
        roles = dict((t[0], t[1]) for t in toks)
        self.assertEqual(roles["--ts-bg"], "Surfaces (measured).")
        self.assertEqual(roles["--ts-surface-2"], "A block: the opaque surface inside its rim")  # shares the comment
        self.assertLessEqual(len(roles["--ts-scrim"]), 100)
        self.assertEqual(roles["--ts-space-4"], "The base spacing step")

    def test_notes_glob_rows_describe_matching_files(self):
        tree = ctx.Tree(ctx.Repo(self.root))
        self.assertEqual(tree.find("TileStories/Assets/Framework/Card/Runtime/Blocks/icon.png").note, "the block icons")


class OwnerMapping(FixtureCase):
    def test_owner_keys_and_explicit_nodes_and_rows_naming_the_domain(self):
        repo = ctx.Repo(self.root)
        c = ctx.Context(repo, ctx.Tree(repo), ctx.EditorIndex(repo), repo.domain("WallTime"), [], [])
        owners, own, named, extra = c.domain_nodes()
        self.assertEqual([n["number"] for n in own], ["2.6", "3.1.4"])
        self.assertEqual([(n["number"], [r["name"] for r, _ in rows]) for n, rows in named], [("3.3", ["Built"])])
        self.assertEqual(owners, ["time", "node:2.6"])

    def test_domain_lookup_by_name_or_folder_any_case(self):
        repo = ctx.Repo(self.root)
        self.assertEqual(repo.domain("walltime").name, "WallTime")
        self.assertEqual(repo.domain("Framework/Card").name, "Card")
        self.assertIsNone(repo.domain("Nope"))


class DomainMode(FixtureCase):
    def test_every_section_in_order_ascii_and_under_the_cap(self):
        text, code = self.run_ctx("WallTime")
        self.assertEqual(code, 0)
        self.assertTrue(text.isascii())
        heads = [l for l in text.split("\n") if l.startswith("## ")]
        self.assertEqual([h.split(" ")[1] for h in heads], ["1", "2", "3", "4", "5", "6", "7", "8", "9"])
        self.assertLessEqual(len(text), 70000)
        # 1: big picture, project + Editor
        self.assertIn("- 3 Places -- The wall, its zones and its POIs.:", text)
        self.assertIn("3.1 The wall [3.1.1", text.replace("3.1.4 The wall's time", "3.1.1"))
        # 2: the domain's subtree, every file with its description
        self.assertIn("TimeState.cs -- The one clock of the wall's time (one per wall, runtime only).", text)
        self.assertIn("    - Undescribed.cs\n", text)
        self.assertIn("WARNING: 1 file(s) without a description in WallTime", text)
        # 3: shared ground with descriptions; 4: lower domains from the asmdef
        self.assertIn("CardStrings.cs -- Pure: the card's UI texts, e.g. the close label.", text)
        self.assertIn("### TileStories.Wall", text)
        self.assertIn("WallSession.cs (WallZoom)", text)
        self.assertIn("### TileStories.Data", text)
        # 5: levels from the asmdefs + the level table (planned domains included; no hand line in the rules)
        self.assertIn("- L5 WallTime (`Framework/WallTime/Runtime`) -> Wall, Data, Services, Services.Ui", text)
        self.assertIn("Planned (in the level table, no asmdef yet): LookKit 0, Geo 6", text)
        self.assertNotIn("10-structure: Planned", text)
        # 6: the head verbatim (ASCII), then the nodes and every row
        self.assertIn("1. **Lowest owner, one home.** A thing lives at the lowest common owner -> a reference row.", text)
        self.assertIn("#### 1.4 . The cell model", text)
        self.assertNotIn("Marks used in S4", text)
        self.assertIn("- The axes [row, decided, part `wall:time`, data `D.wall.time.axes`] -- Through the years", text)
        self.assertIn("  - On [row, later, part `wall:time`] -- Shows the loupe.", text)
        self.assertIn("(1 of 2 rows; --node 3.3 for all)", text)
        # 7: tokens grouped by prefix with role lines; component sheets
        self.assertIn("- **surface**:", text)
        self.assertIn("--ts-surface, --ts-surface-2 -- A block: the opaque surface inside its rim", text)
        self.assertIn("`Framework/Card/Runtime/Sheet/CardTokens.uss` (1 tokens)", text)
        # 8: material
        self.assertIn("`proj_guides/_4.12_Decision_Sheets.md:7` ## 3 . Tempo", text)
        self.assertIn("src/world/time-*", text)
        # 9: footer
        self.assertIn("- Chars per section: 1 ", text)
        self.assertIn("- Total: ", text)

    def test_big_domain_describes_only_its_focus_folders(self):
        text, _ = self.run_ctx("Card", "--focus", "Runtime/Blocks")
        self.assertIn("BlockRegistry.cs -- Every block kind the card can show, with the view that draws it.", text)
        self.assertIn("      - CardTokens.uss, PoiCardHost.cs (CardDemoHook)", text)  # outside the focus: names + types
        self.assertNotIn("Opens the card when a marker is selected", text)

    def test_unknown_focus_and_node_are_warnings(self):
        text, code = self.run_ctx("WallTime", "--focus", "Runtime/Nope", "--node", "9.9")
        self.assertEqual(code, 0)
        self.assertIn("WARNING: --focus Runtime/Nope: no such folder", text)
        self.assertIn("WARNING: --node 9.9: no such node", text)

    def test_node_option_adds_a_node(self):
        text, _ = self.run_ctx("WallTime", "--node", "0.2")
        self.assertIn("#### 0.2 The scope bar", text)
        self.assertIn("- Style [row, decided, part `tools:scope`]", text)

    def test_planned_domain(self):
        text, code = self.run_ctx("Geo")
        self.assertEqual(code, 0)
        self.assertIn("Not born yet: `TileStories/Assets/Framework/Geo/`", text)
        self.assertIn("No asmdef yet; by level it may reference: Services, Wall, WallTime", text)


class BudgetCapAndTruncation(FixtureCase):
    def sizes(self, domain, *focus):
        repo = ctx.Repo(self.root)
        tree, eidx = ctx.Tree(repo), ctx.EditorIndex(repo)
        return repo, tree, eidx, repo.domain(domain)

    def full_size(self, domain, focus):
        repo, tree, eidx, dom = self.sizes(domain)
        c = ctx.Context(repo, tree, eidx, dom, focus, [])
        c._bp, c._s5, c._s8 = ctx.big_picture(repo, tree, eidx), ctx.assembly_levels(repo, tree), c.step8()
        return len(c.compose("# ctx %s%s" % (domain, " --focus " + " ".join(focus) if focus else ""), c.sections(0), 0, []))

    def test_the_default_cap_is_70k(self):
        self.assertEqual(ctx.Repo(self.root).caps["ctx"], 70000)
        self.set_setting("Caps", "bigpicture 4k")  # no ctx cap written: the default
        self.assertEqual(ctx.Repo(self.root).caps["ctx"], 70000)

    def test_the_lower_domains_and_shared_ground_are_cut_first_and_the_domain_stays_whole(self):
        for i in range(30):
            write(self.root, "TileStories/Assets/Framework/Card/Runtime/Sheet/SheetPart%02d.cs" % i,
                  "namespace TileStories.Card\n{\n    // A sheet part.\n    public class SheetPart%02d { }\n}\n" % i)
        full = self.full_size("Card", ["Runtime/Blocks"])
        cap = full + 10  # just over at full detail (the "Built in" line)
        self.set_setting("Caps", "ctx %d; bigpicture 4k" % cap)
        text, _ = self.run_ctx("Card", "--focus", "Runtime/Blocks")
        self.assertLessEqual(len(text), cap)
        self.assertRegex(text, r"compression level \d+ of \d+: (\d+ earlier cuts \(Context.LEVELS in ctx.py\), the first: )?step 4: public type names dropped")
        self.assertNotIn("TimeState.cs (", text)  # the lower domain lost its type names
        self.assertIn("SheetPart29.cs", text)  # the domain's undescribed names stay listed
        self.assertIn("BlockRegistry.cs -- Every block kind the card can show, with the view that draws it.", text)

    def test_token_roles_then_editor_help_then_domain_descriptions_shortened_never_removed(self):
        order = [lbl for lbl, _ in ctx.Context.LEVELS[1:]]
        first = lambda prefix: next(i for i, l in enumerate(order) if l.startswith(prefix))
        last = lambda prefix: max(i for i, l in enumerate(order) if l.startswith(prefix))
        self.assertLess(max(last("step 3"), last("step 4")), first("step 7"))
        self.assertLess(last("step 7"), first("step 6"))
        self.assertLess(last("step 6"), first("step 2"))
        caps = [p["s2_cap"] for _, p in ctx.Context.LEVELS if "s2_cap" in p]
        self.assertTrue(caps and min(caps) >= 60)  # shortened, never dropped
        self.assertFalse(any(p.get("s2_counts") or p.get("s2_tests_names") for _, p in ctx.Context.LEVELS))

    def test_a_tiny_cap_cuts_the_listings_but_never_the_domain_nor_the_editor_rules(self):
        self.set_setting("Caps", "ctx 3000; bigpicture 4k")
        text, code = self.run_ctx("WallTime")
        self.assertEqual(code, 0)
        order = [l.split("section ")[1].split(" ")[0] for l in text.split("\n") if l.startswith("- Budget: section")]
        self.assertEqual(order[0], "3")  # the shared ground goes first
        self.assertNotIn("2", order)
        self.assertIn("TimeState.cs -- The one clock of the wall's time", text)  # shortened at most to 60 chars
        self.assertIn("WallTimeStateTests.cs -- The one clock (TimeState).", text)
        self.assertIn("1. **Lowest owner, one home.** A thing lives at the lowest common owner -> a reference row.", text)
        self.assertIn("**Five dimensions, fixed.** Style, Mode, Language, Audience, Depth.", text)
        self.assertIn("still over the cap: the domain's subtree and the Editor rules are never cut", text)

    def test_any_compression_or_cut_raises_an_alert_at_the_top_never_silent(self):
        text, _ = self.run_ctx("WallTime")
        self.assertFalse(text.startswith("> CTX ALERT"))  # under the cap: no alert
        self.set_setting("Caps", "ctx 3000; bigpicture 4k")
        text, _ = self.run_ctx("WallTime")
        self.assertTrue(text.startswith("> CTX ALERT (SEVERE): WallTime over its 3000-char cap"))
        self.assertIn("copy this alert into your final report", text)

    def test_big_picture_stays_under_its_own_cap(self):
        repo, tree, eidx, dom = self.sizes("WallTime")
        self.assertLessEqual(len(ctx.big_picture(repo, tree, eidx)), 4000)

    def test_budget_mode_sums_the_roles_and_only_warns(self):
        text, code = self.run_ctx("--budget")
        self.assertEqual(code, 0)
        size = lambda rel: len(ctx._read(os.path.join(self.root, rel)))
        rules = size(".clinerules/00-process.md") + size(".clinerules/10-structure.md")
        claude, worker = size("CLAUDE.md"), size("proj_guides/__AI_worker.md")
        self.assertIn("| worker = CLAUDE.md + worker packet + .clinerules/* | %d | 66000 | ok |" % (claude + worker + rules), text)
        self.set_setting("Caps", "worker 10")
        text, code = self.run_ctx("--budget")
        self.assertEqual(code, 0)
        self.assertIn("| 10 | over |", text)


class FindMode(FixtureCase):
    def test_name_hits_rank_above_description_hits_and_all_words_must_match(self):
        text, _ = self.run_ctx("--find", "time state", "--in", "code")
        lines = [l for l in text.split("\n") if l.startswith("- ")]
        self.assertTrue(lines[0].startswith("- TileStories/Assets/Framework/WallTime/Runtime/State/TimeState.cs:11 --"), lines[0])
        self.assertNotIn("TimeRule.cs", text)  # "state" is not in it: AND

    def test_sources_editor_tokens_guides(self):
        text, _ = self.run_ctx("--find", "loupe")
        self.assertIn("## editor", text)
        self.assertIn("- node 3.1.4 > The time loupe -- Another age over the tiles.", text)
        text, _ = self.run_ctx("--find", "surface", "--in", "tokens")
        self.assertIn("Theme.default.uss:7 -- --ts-surface -- A block: the opaque surface inside its rim", text)
        text, _ = self.run_ctx("--find", "tokens of time", "--in", "guides")
        self.assertIn("proj_guides/_guide_time.md:5 -- ### 2.1 Tokens of time", text)

    def test_notes_and_collapsed_paths_and_members_are_searched(self):
        text, _ = self.run_ctx("--find", "keystore")
        self.assertIn("TileStories/Assets/Plugins/Android/SecureKeyStore.java", text)
        text, _ = self.run_ctx("--find", "SetTime")
        self.assertIn("public void SetTime(string axis, double v)", text)

    def test_limit_caps_the_results(self):
        text, _ = self.run_ctx("--find", "the", "--limit", "3")
        self.assertEqual(len([l for l in text.split("\n") if l.startswith("- ")]), 3)
        self.assertIn("the best 3 shown", text)

    def test_unknown_source_is_an_error(self):
        with self.assertRaises(ctx.CtxError):
            self.run_ctx("--find", "x", "--in", "nope")


class EditorIndexMissing(FixtureCase):
    def setUp(self):
        super().setUp()
        os.remove(os.path.join(self.root, "proj_guides/_6.1_Editor_Index/EditorIndex.json"))

    def test_domain_mode_falls_back_and_says_so(self):
        text, code = self.run_ctx("WallTime")
        self.assertEqual(code, 0)
        self.assertIn("WARNING: EditorIndex.json not found (looked in:", text)
        self.assertIn("No EditorIndex.json: the domain's nodes and rows are left out", text)
        self.assertIn("### Before you add an Editor row", text)  # the hand-written head still prints
        self.assertIn("(no EditorIndex.json: see the footer)", text)

    def test_index_found_in_the_later_poieditor_home(self):
        write(self.root, "TileStories/Assets/Framework/PoiEditor/EditorIndex.json", json.dumps(INDEX))
        text, _ = self.run_ctx("WallTime")
        self.assertIn("source `TileStories/Assets/Framework/PoiEditor/EditorIndex.json`", text)

    def test_find_and_check_report_it(self):
        text, _ = self.run_ctx("--find", "loupe")
        self.assertIn("WARNING: EditorIndex.json not found", text)
        text, code = self.run_ctx("--check")
        self.assertEqual(code, 0)
        self.assertIn("- EditorIndex.json (none of:", text)


class CheckAndTreeModes(FixtureCase):
    def test_check_warns_until_strict(self):
        text, code = self.run_ctx("--check")
        self.assertEqual(code, 0)
        self.assertIn("- TileStories/Assets/Framework/WallTime/Runtime/Undescribed.cs", text)
        self.assertIn("TileStories/Assets/Framework/Gone", text)  # a notes row whose path is gone
        self.assertIn("Result: WARN", text)
        self.set_setting("STRICT", "on")
        text, code = self.run_ctx("--check")
        self.assertEqual(code, 1)
        self.assertIn("Result: FAIL", text)

    def test_check_lists_descriptions_over_the_word_limit(self):
        write(self.root, "TileStories/Assets/Framework/WallTime/Runtime/Wordy.cs",
              "// " + " ".join(["word"] * (ctx.LEAF_WORDS + 1)) + ".\nnamespace TileStories.WallTime { }\n")
        text, _ = self.run_ctx("--check")
        self.assertIn("- TileStories/Assets/Framework/WallTime/Runtime/Wordy.cs (%d words)" % (ctx.LEAF_WORDS + 1), text)
        self.assertNotIn("TimeState.cs (", text)

    def test_check_reports_missing_domains_paths(self):
        os.remove(os.path.join(self.root, "proj_guides/_guide_time.md"))
        text, _ = self.run_ctx("--check")
        self.assertIn("- WallTime: proj_guides/_guide_time.md", text)

    def test_tree_whole_and_subtree_and_collapsed_folders(self):
        text, code = self.run_ctx("--tree")
        self.assertEqual(code, 0)
        self.assertIn("- tools/ -- repo tools", text)
        self.assertIn("- Plugins/ [third-party: folder level only]", text)
        self.assertIn("  - Android/SecureKeyStore.java -- the device's secret store", text)
        self.assertNotIn("AndroidManifest", text)  # never expanded
        text, _ = self.run_ctx("--tree", "WallTime/Runtime/State")
        self.assertTrue(text.startswith("# ctx --tree TileStories/Assets/Framework/WallTime/Runtime/State"))
        with self.assertRaises(ctx.CtxError):
            self.run_ctx("--tree", "Nope/Nothing")

    def test_domains_mode(self):
        text, code = self.run_ctx("--domains")
        self.assertEqual(code, 0)
        self.assertIn("## Geo", text)
        self.assertIn("- Folder: `TileStories/Assets/Framework/Geo/` (not born yet); level 6; status planned", text)


class ExitCodes(FixtureCase):
    def call(self, *argv):
        p = subprocess.run([sys.executable, os.path.join(TOOLS, "ctx.py")] + list(argv) + ["--root", self.root],
                           capture_output=True)
        return p.returncode, p.stdout.decode("ascii")

    def test_errors_exit_2_with_a_message(self):
        code, out = self.call("Nope")
        self.assertEqual(code, 2)
        self.assertIn("ctx.py ERROR: unknown domain 'Nope'", out)

    def test_an_unreadable_asmdef_is_a_warning(self):
        broken = os.path.join(self.root, "TileStories/Assets/Framework/WallTime/Runtime/TileStories.WallTime.asmdef")
        with open(broken, "w") as f:
            f.write("{ not json")
        code, out = self.call("--check")
        self.assertEqual(code, 0)
        self.assertIn("WARNING: unreadable asmdef: TileStories/Assets/Framework/WallTime/Runtime/TileStories.WallTime.asmdef", out)

    def test_a_crash_is_exit_2_never_a_silent_pass(self):
        script = ("import sys; sys.path.insert(0, %r); import ctx\n"
                  "def boom(*a): raise RuntimeError('planted')\n"
                  "ctx.Tree = boom\n"
                  "sys.exit(ctx.main(['--check', '--root', %r]))\n" % (TOOLS, self.root))
        p = subprocess.run([sys.executable, "-c", script], capture_output=True)
        self.assertEqual(p.returncode, 2)
        self.assertIn(b"ctx.py ERROR (a GATE item", p.stdout)
        self.assertIn(b"RuntimeError: planted", p.stdout)

    def test_output_is_lf_and_ascii(self):
        code, out = self.call("WallTime")
        self.assertEqual(code, 0)
        self.assertNotIn("\r", out)


class MigrationCheck(FixtureCase):
    def run_check(self):
        write(self.root, "old_tree.md", OLD_TREE)
        import io
        from contextlib import redirect_stdout
        buf = io.StringIO()
        with redirect_stdout(buf):
            code = ctx_migration_check.main(["--old", os.path.join(self.root, "old_tree.md"), "--root", self.root])
        return code, buf.getvalue()

    def test_a_loss_is_reported_until_explained(self):
        code, out = self.run_check()
        self.assertEqual(code, 1)
        self.assertIn("Gone.cs (path not on disk and not in DROPPED)", out)
        self.assertNotIn("TimeState.cs (", out.split("## UNEXPLAINED")[1].split("## Files on disk")[0])
        ctx_migration_check.DROPPED["TileStories/Assets/Framework/WallTime/Runtime/Gone.cs"] = "deleted in the fixture"
        try:
            code, out = self.run_check()
        finally:
            del ctx_migration_check.DROPPED["TileStories/Assets/Framework/WallTime/Runtime/Gone.cs"]
        self.assertIn("- UNEXPLAINED: 0", out)
        self.assertEqual(code, 0)
        self.assertIn("- auto: 1", out)  # the .asmref line
        self.assertIn("Gone.cs: deleted in the fixture", out)

    def test_names_expand_and_cut_off_lines_are_spotted(self):
        self.assertEqual(ctx_migration_check.expand_names("a.mp3 / .vtt, b.wav"), ["a.mp3", "a.vtt", "b.wav"])
        self.assertTrue(ctx_migration_check.is_cut_off("loaded and released by"))
        self.assertTrue(ctx_migration_check.is_cut_off("/ Release(path); null for a missing file"))
        self.assertFalse(ctx_migration_check.is_cut_off("the one clock of the wall's time."))


KIT_MD = """# kit (fixture)

## L5 page skeletons (1)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| TsScreen | .ts-screen | `Ui/TsScreen.cs` | The page frame: one full screen. | Form | Pages |

## L4 components (1)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| TsPanel | .ts-panel | `Ui/TsPanel.cs` | The Panel: the container that wears a surface kind. | Kind | Pages |
"""

TIME_DOC = """# Time (fixture domain doc)

## 1. The clock

| Funcionalidade | Unity | Prova | Id |
|---|---|---|---|
| one clock | ok | `TimeState` | T-1 |

- **Peças:** `TsPanel`, `TsGhost`.
- **Código:** `Framework/WallTime/Runtime/State/` (`TimeState`), `TimeRule`.
- **Editor:** 3.1.4 › Stops
- **Dados:** `time.json`
- **Settings:** `visitor.time.speed`

## 2. Another section

- **Código:** `TimeRule`.
"""

CLEAN_DOC = TIME_DOC.replace("`TsPanel`, `TsGhost`", "`TsPanel`").replace("- **Dados:** `time.json`\n", "")

ROUND = """# U-T · time
Size: S
Stage: build
Base: 0000000
Paths: TileStories/Assets/Framework/WallTime/*
Look: `proj_guides/domains/time/_time.md`

## Pack
- Sections: `_time.md` §1.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | x | n/a: fixture only | - | open |
"""


class LevelsCase(FixtureCase):
    """--level, --links and --round (tools/ctx_levels.py) on the fixture, with a registry folder and a domain doc."""

    def setUp(self):
        super().setUp()
        with open(os.path.join(self.root, "tools", "notes.tsv"), encoding="utf-8") as f:
            rows = [l for l in f.read().split("\n") if "\t" in l and not l.startswith("#")]
        os.remove(os.path.join(self.root, "tools", "notes.tsv"))
        keep = [r for r in rows if "Framework/Gone" not in r]
        keep += ["TileStories/Assets/Framework/WallTime/Runtime/Rules\tthe wall's time rules, pure. Not views",
                 "TileStories/Assets/Framework/WallTime/Runtime/Rules/Axes\tthe axes' rules. Not the clock (State)",
                 "TileStories/Assets/Framework/WallTime/Tests\tWallTime's tests. Shared fixtures go in TestKit"]
        have = {r.split("\t")[0] for r in keep}
        for dirpath, _, _ in os.walk(os.path.join(self.root, "TileStories", "Assets", "Framework")):
            rel = os.path.relpath(dirpath, self.root).replace(os.sep, "/")
            if rel not in have:
                keep.append(rel + "\t" + "the fixture's %s folder. Nothing else goes here" % os.path.basename(rel))
        write(self.root, "tools/notes/_project.tsv", "# registry (fixture)\n" + "\n".join(keep) + "\n")
        write(self.root, "proj_guides/domains/app-tab/kit.md", KIT_MD)
        write(self.root, "proj_guides/domains/time/_time.md", TIME_DOC)
        write(self.root, "proj_guides/rounds/U-T.md", ROUND)
        self.set_setting("Notes", "tools/notes")

    def test_level_cards_carry_budgets_and_a_line_per_node(self):
        text, code = self.run_ctx("--level", "L0")
        self.assertEqual(code, 0, text)
        self.assertIn("- WallTime (", text)
        self.assertIn("- 3 Places:", text)
        self.assertIn("bytes (budget 6000)", text)
        text, code = self.run_ctx("--level", "L1", "WallTime")
        self.assertEqual(code, 0, text)
        self.assertIn("Runtime/State/ (1) the wall's one clock", text)
        self.assertIn("3.1.4 The wall's time", text)
        text, code = self.run_ctx("--level", "L2", "code:WallTime/Runtime/State")
        self.assertIn("- TimeState.cs -- ", text)
        text, code = self.run_ctx("--level", "L2", "kit:TsPanel")
        self.assertIn("The Panel: the container", text)
        text, code = self.run_ctx("--level", "L2", "ed:3.1.4")
        self.assertIn("# L2 editor: 3.1.4", text)
        with self.assertRaises(ctx.CtxError):
            self.run_ctx("--level", "L2", "kit:TsNothing")

    def test_an_l1_folder_without_a_registry_row_is_red(self):
        write(self.root, "TileStories/Assets/Framework/WallTime/Runtime/Show/WallTimeShow.cs",
              "namespace TileStories.WallTime\n{\n    // The wall's time shows.\n    public class WallTimeShow { }\n}\n")
        text, code = self.run_ctx("--level", "L1", "WallTime")
        self.assertEqual(code, 1)
        self.assertIn("folders without a registry row: TileStories/Assets/Framework/WallTime/Runtime/Show", text)

    def test_links_red_on_a_folder_without_a_row_a_gone_row_and_a_stale_editor_number(self):
        text, code = self.run_ctx("--links")
        self.assertEqual(code, 0, text)
        self.assertIn("proj_guides/domains/time/_time.md:9 kit `TsGhost` names nothing on disk", text)  # a warning
        with open(os.path.join(self.root, "tools/notes/_project.tsv"), "a", encoding="utf-8") as f:
            f.write("TileStories/Assets/Framework/Gone\tgone\n"
                    "TileStories/Assets/Framework/WallTime/Runtime\tassembly TileStories.WallTime; rows in 9.9.9\n")
        write(self.root, "TileStories/Assets/Framework/WallTime/Runtime/Show/WallTimeShow.cs", "// x\nclass A {}\n")
        text, code = self.run_ctx("--links")
        self.assertEqual(code, 1)
        self.assertIn("folder without a registry row: TileStories/Assets/Framework/WallTime/Runtime/Show", text)
        self.assertIn("registry row whose path is gone: tools/notes/_project.tsv:", text)
        self.assertIn("names Editor 9.9.9, which does not exist", text)

    def test_links_strict_domain_turns_unresolved_owners_red(self):
        self.set_setting("Notes", "tools/notes")
        p = os.path.join(self.root, "DOMAINS.md")
        with open(p, encoding="utf-8") as f:
            text = f.read().replace("| _guide_time.md |", "| _guide_time.md; domains/time/_time.md |")
        with open(p, "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
        write(self.root, "proj_guides/domains/time/_time.md", TIME_DOC)
        write(self.root, "tools/notes/WallTime.tsv", "# links: strict\n")
        text, code = self.run_ctx("--links")
        self.assertEqual(code, 1, text)
        self.assertIn("## Missing (an owner or a header that is not there) (2)", text)
        self.assertIn("_time.md:9 kit `TsGhost` names nothing on disk", text)

    def test_round_writes_the_context_and_verify_catches_a_stale_one(self):
        text, code = self.run_ctx("--round", "U-T")
        self.assertEqual(code, 0, text)
        path = os.path.join(self.root, "TestEvidence/rounds/U-T/context.md")
        with open(path, encoding="ascii") as f:
            ctx_md = f.read()
        for card in ("# L0 project", "# L1 WallTime", "# L2 code: Framework/WallTime/Runtime/State/",
                     "# L2 code: Framework/WallTime/Runtime/Rules/Axes/", "# L2 editor: 3.1.4", "- TsPanel: file",
                     "visitor.time.speed", "`TsGhost`", "# Kit card", "Total "):
            self.assertIn(card, ctx_md)
        text, code = self.run_ctx("--round", "U-T", "--verify")  # the pack names TsGhost and time.json: nothing on disk
        self.assertEqual(code, 1, text)
        self.assertIn("2 owner(s) that resolve to nothing", text)
        write(self.root, "proj_guides/domains/time/_time.md", CLEAN_DOC)
        self.run_ctx("--round", "U-T")
        self.assertEqual(self.run_ctx("--round", "U-T", "--verify")[1], 0)
        # the domain doc is inside the round's Paths? no: a change to its section 1 makes the context stale
        write(self.root, "proj_guides/domains/time/_time.md", CLEAN_DOC.replace("one clock", "one clock, two hands"))
        text, code = self.run_ctx("--round", "U-T", "--verify")
        self.assertEqual(code, 1)
        self.assertIn("_time.md#1", text)
        self.run_ctx("--round", "U-T")
        # a change to another section, or inside the round's Paths, keeps it fresh
        write(self.root, "proj_guides/domains/time/_time.md", CLEAN_DOC.replace("one clock", "one clock, two hands")
              .replace("## 2. Another section", "## 2. Another section, renamed"))
        self.assertEqual(self.run_ctx("--round", "U-T", "--verify")[1], 0)
        # the pack changes, or the file is planted by hand: stale
        with open(path, "w", encoding="ascii") as f:
            f.write(ctx_md.replace('"pack": "', '"pack": "x'))
        self.assertEqual(self.run_ctx("--round", "U-T", "--verify")[1], 1)
        os.remove(path)
        text, code = self.run_ctx("--round", "U-T", "--verify")
        self.assertEqual(code, 1)
        self.assertIn("no TestEvidence/rounds/U-T/context.md", text)

    def test_links_since_lists_new_code_files_without_their_header(self):
        def git(*a):
            subprocess.run(["git", *a], cwd=self.root, check=True, capture_output=True)
        git("init", "-q")
        git("-c", "user.email=t@t", "-c", "user.name=t", "add", "-A")
        git("-c", "user.email=t@t", "-c", "user.name=t", "commit", "-qm", "base")
        write(self.root, "TileStories/Assets/Framework/WallTime/Runtime/Rules/Axes/Bare.cs",
              "namespace TileStories.WallTime\n{\n    public static class Bare { }\n}\n")
        text, code = self.run_ctx("--links", "--since", "HEAD")
        self.assertEqual(code, 1, text)
        self.assertIn("new or changed file without its header line: TileStories/Assets/Framework/WallTime/Runtime/Rules/Axes/Bare.cs", text)

    def test_verify_goes_stale_when_an_owner_card_changes_outside_the_round(self):
        write(self.root, "proj_guides/domains/time/_time.md", CLEAN_DOC)
        write(self.root, "proj_guides/rounds/U-T2.md", ROUND.replace("# U-T ", "# U-T2 ").replace(
            "Paths: TileStories/Assets/Framework/WallTime/*", "Paths: tools/*"))
        fresh = lambda: self.run_ctx("--round", "U-T2")
        verify = lambda: self.run_ctx("--round", "U-T2", "--verify")
        fresh()
        self.assertEqual(verify()[1], 0, verify()[0])
        state = "TileStories/Assets/Framework/WallTime/Runtime/State/"
        os.rename(os.path.join(self.root, state + "TimeState.cs"), os.path.join(self.root, state + "TimeClock.cs"))
        text, code = verify()
        self.assertEqual(code, 1, text)
        self.assertIn("card:code:TileStories/Assets/Framework/WallTime/Runtime/State", text)
        fresh()
        idx = os.path.join(self.root, "proj_guides/_6.1_Editor_Index/EditorIndex.json")
        with open(idx, encoding="utf-8") as f:
            data = f.read()
        write(self.root, "proj_guides/_6.1_Editor_Index/EditorIndex.json", data.replace("The wall's time", "The wall's clock"))
        text, code = verify()
        self.assertEqual(code, 1, text)
        self.assertIn("card:ed:3.1.4", text)
        fresh()
        write(self.root, "proj_guides/domains/app-tab/kit.md", KIT_MD.replace("The Panel: the container", "The Panel: a box"))
        text, code = verify()
        self.assertEqual(code, 1, text)
        self.assertIn("card:kit parts", text)
        fresh()
        notes = os.path.join(self.root, "tools/notes/_project.tsv")
        with open(notes, encoding="utf-8") as f:
            rows = f.read()
        write(self.root, "tools/notes/_project.tsv", rows.replace("the wall's one clock", "the wall's one clock, renamed"))
        self.assertIn("card:code:", verify()[0])

    def test_links_red_on_an_auto_described_folder_a_long_row_and_the_round_pack_owners(self):
        write(self.root, "TileStories/Assets/Framework/WallTime/Runtime/Rules/Fresh/FreshRule.cs",
              "namespace TileStories.WallTime\n{\n    // A fresh rule.\n    public static class FreshRule { }\n}\n")
        text, code = self.run_ctx("--links")
        self.assertEqual(code, 1, text)
        self.assertIn("folder without a registry row: TileStories/Assets/Framework/WallTime/Runtime/Rules/Fresh", text)
        with open(os.path.join(self.root, "tools/notes/_project.tsv"), "a", encoding="utf-8") as f:
            f.write("TileStories/Assets/Framework/WallTime/Runtime/Rules/Fresh\t" + " ".join(["word"] * 41) + "\n")
        text, code = self.run_ctx("--links")
        self.assertIn("registry row over 40 words (41)", text)
        self.assertEqual(code, 1, text)
        self.assertEqual(ctx.word_limit("TileStories/Assets/Framework/WallTime", True), ctx.ROOT_WORDS)
        self.assertEqual(ctx.word_limit("TileStories/Assets/Apps/LivingRoom", True), ctx.ROOT_WORDS)
        self.assertEqual(ctx.word_limit("TileStories/Assets/Apps/LivingRoom/Data", True), ctx.FOLDER_WORDS)
        text, code = self.run_ctx("--links", "--round", "U-T")
        self.assertIn("the round's pack names an owner that resolves to nothing: proj_guides/domains/time/_time.md S1 kit `TsGhost`", text)


class RoundContextTune(LevelsCase):
    """U-CTX-TUNE: the rules block, the kit parts the Paths files use, the domain's test fixtures, the cut, `novo:`."""

    def read_context(self, rid="U-T"):
        with open(os.path.join(self.root, "TestEvidence/rounds/%s/context.md" % rid), encoding="ascii") as f:
            return f.read()

    def test_the_context_shows_the_rules_the_paths_kit_parts_and_the_fixtures(self):
        write(self.root, "proj_guides/domains/time/_time.md", CLEAN_DOC)
        write(self.root, "TileStories/Assets/Framework/WallTime/Runtime/State/TimeView.cs",
              "namespace TileStories.WallTime\n{\n    // The clock's page.\n    public class TimeView { TsScreen s; TsScreen t; }\n}\n")
        write(self.root, "TileStories/Assets/Framework/AppShell/Tests/PlayMode/WallTimePagePrints.cs",
              "namespace TileStories.Tests\n{\n    // One way to print a time page.\n    public static class WallTimePagePrints\n"
              "    {\n        public static void Shot(string run) { }\n    }\n}\n")
        write(self.root, "TileStories/Assets/Framework/WallTime/Tests/EditMode/TimeFixtures.cs",
              "namespace TileStories.Editor.Tests\n{\n    // The time tests' shared axes.\n    internal static class TimeFixtures\n"
              "    {\n        public static int Axes() => 2;\n    }\n}\n")
        write(self.root, "TileStories/Assets/Framework/WallTime/Tests/EditMode/TimeRuleTests.cs",
              "namespace TileStories.Editor.Tests\n{\n    // Tests.\n    public static class TimeRuleTests\n    {\n"
              "        [Test] public static void A() { }\n    }\n}\n")
        text, code = self.run_ctx("--round", "U-T")
        self.assertEqual(code, 0, text)
        got = self.read_context()
        for want in ("# Rules you will be checked on", "its line 1 at most %d words" % ctx.LEAF_WORDS,
                     "comments only in its header (at most 3 lines",
                     "# L2 design: kit parts the Paths files use (1,", "- TsScreen: file",
                     "# L2 test fixtures of WallTime", "WallTimePagePrints.cs (AppShell/Tests/PlayMode) -- One way to print a time page; members: Shot",
                     "members: Shot", "TimeFixtures.cs (WallTime/Tests/EditMode)"):
            self.assertIn(want, got)
        self.assertNotIn("TimeRuleTests.cs", got)  # a test class, not a fixture
        self.assertNotIn("- TsPanel: file ``Ui/TsPanel.cs`` . block .ts-panel\n- TsPanel", got)  # the pack's part: once
        # the numbers are the checks' own: change one and the rules block follows
        import comments_check
        old = comments_check.HEADER_LINES
        comments_check.HEADER_LINES = 5
        try:
            self.run_ctx("--round", "U-T")
            self.assertIn("comments only in its header (at most 5 lines", self.read_context())
        finally:
            comments_check.HEADER_LINES = old
        # a tools-only round: no code rules, no kit parts from Paths, no fixtures (no domain)
        write(self.root, "proj_guides/rounds/U-T2.md", ROUND.replace("# U-T ", "# U-T2 ").replace(
            "Paths: TileStories/Assets/Framework/WallTime/*", "Paths: tools/*").replace(
            "Look: `proj_guides/domains/time/_time.md`", "Look: n/a").replace("`_time.md` §1", "`tools/x.md`"))
        self.run_ctx("--round", "U-T2")
        got = self.read_context("U-T2")
        self.assertIn("- paths: every file changed", got)
        for absent in ("- links:", "- comments_check:", "kit parts the Paths", "# L2 test fixtures"):
            self.assertNotIn(absent, got)

    def test_the_rules_block_matches_what_round_check_and_comments_check_do(self):
        import round_check
        import comments_check
        runs = {"paths", "links", "comments_check", "img", "test"} | set(round_check.FAST_CHECKS)
        self.assertLessEqual({r[0] for r in round_check.TOUCHED_RULES}, runs)
        self.assertEqual({c for c, _ in round_check.touched_rules("tools/*")}, {"paths", "img", "test"})
        code = {c for c, _ in round_check.touched_rules("TileStories/Assets/Framework/Media/*")}
        self.assertLessEqual({"links", "comments_check", "kit_lint", "token_lint", "theme_values"}, code)
        self.assertNotIn("kit_catalog", code)
        self.assertIn("kit_catalog", {c for c, _ in round_check.touched_rules("TileStories/Assets/Framework/Services/*")})
        # the header limit the block states is the one comments_check enforces: one line more is a stray comment
        n = comments_check.HEADER_LINES
        path = os.path.join(self.root, "Planted.cs")
        for lines, stray in ((n, 0), (n + 1, 1)):
            write(self.root, "Planted.cs", "".join("// header %d\n" % i for i in range(lines)) + "public class A { }\n")
            self.assertEqual(len(comments_check.stray_comments(path)), stray, lines)

    def test_an_over_budget_card_is_cut_and_says_so_and_a_pack_still_over_exits_1(self):
        write(self.root, "proj_guides/domains/time/_time.md", CLEAN_DOC.replace("3.1.4 › Stops", "3.1.4"))
        import ctx_levels
        old = dict(ctx_levels.BUDGET)
        try:
            self.run_ctx("--round", "U-T")
            full = self.read_context()
            self.assertIn("- The time loupe [group, later] -- Another age", full)
            ctx_levels.BUDGET["L2"] = 150
            text, code = self.run_ctx("--round", "U-T")
            self.assertEqual(code, 0, text)
            got = self.read_context()
            self.assertRegex(got, r"ed:3\.1\.4 \d+ CUT from \d+")
            self.assertIn("more lines over this card's 150 bytes; in full: `ctx.py --level L2 ed:3.1.4`)", got)
            self.assertIn("card(s) cut to fit", got)
            # the cut card's print is the full card's: the cut alone never makes the context stale
            self.assertEqual(self.run_ctx("--round", "U-T", "--verify")[1], 0)
            # an Editor node folds to its groups first, each with the id that shows it in full
            index = json.loads(json.dumps(INDEX))
            loupe = index["tabs"][2]["nodes"][0]["nodes"][0]["rows"][1]
            loupe["rows"] += [{"id": "l%d" % i, "name": "Row %d" % i, "kind": "row", "status": "later",
                               "help": "A long help line that the fold hides from the card."} for i in range(6)]
            write(self.root, "proj_guides/_6.1_Editor_Index/EditorIndex.json", json.dumps(index))
            m = ctx_levels.Model(ctx.Repo(self.root), ctx.Tree(ctx.Repo(self.root)), ctx.EditorIndex(ctx.Repo(self.root)))
            folded = ctx_levels.card_editor(m, "3.1.4", None, top_only=True)
            self.assertEqual(ctx_levels.cut_card(m, "ed:3.1.4", ctx_levels.card_editor(m, "3.1.4"),
                                                 ctx_levels.nbytes(folded)), folded)
            self.assertIn("- The time loupe [group, later] -- 7 rows (`ctx.py --level L2 ed:3.1.4/The time loupe`)", folded)
            self.assertIn("cut to its groups: 7 rows not shown", folded)
            ctx_levels.BUDGET["L2"], ctx_levels.BUDGET["round"] = old["L2"], 3000
            text, code = self.run_ctx("--round", "U-T")
            self.assertEqual(code, 1, text)
            self.assertIn("OVER, the pack names too much", text)
            self.assertIn("OVER even with every card cut", self.read_context())
        finally:
            ctx_levels.BUDGET.clear()
            ctx_levels.BUDGET.update(old)

    def test_novo_names_a_planned_owner_listed_apart_never_red(self):
        p = os.path.join(self.root, "DOMAINS.md")
        with open(p, encoding="utf-8") as f:
            text = f.read().replace("| _guide_time.md |", "| _guide_time.md; domains/time/_time.md |")
        with open(p, "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
        write(self.root, "tools/notes/WallTime.tsv", "# links: strict\n")
        planned = TIME_DOC.replace("`TsGhost`", "`novo:TsGhost`").replace("`time.json`", "`novo:time.json`, `novo:TsScreen`")
        write(self.root, "proj_guides/domains/time/_time.md", planned)
        text, code = self.run_ctx("--links")
        self.assertEqual(code, 0, text)
        self.assertIn("## Planned (named `novo:<name>`: not built yet, not red) (3)", text)
        self.assertIn("_time.md:9 kit `TsGhost`\n", text)
        self.assertIn("data `TsScreen` exists now: drop the `novo:`", text)
        self.assertIn("3 planned)", text)
        text, code = self.run_ctx("--round", "U-T")
        self.assertEqual(code, 0, text)
        got = self.read_context()
        self.assertIn("# Planned, named by the pack", got)
        self.assertIn("novo:TsGhost", got)
        self.assertEqual(self.run_ctx("--round", "U-T", "--verify")[1], 0)
        # planted red: the same name without the marker, in a strict domain
        write(self.root, "proj_guides/domains/time/_time.md", planned.replace("`novo:TsGhost`", "`TsGhost`"))
        text, code = self.run_ctx("--links")
        self.assertEqual(code, 1, text)
        self.assertIn("_time.md:9 kit `TsGhost` names nothing on disk", text)


class LimitsTable(unittest.TestCase):
    """The limits are written once, in .clinerules/10-structure.md section 0; ctx.py's numbers are the same."""

    def test_the_rules_table_and_the_tool_agree(self):
        rules = os.path.join(TOOLS, "..", ".clinerules", "10-structure.md")
        with open(rules, encoding="utf-8") as f:
            text = f.read()
        sec = text.split("## 0.", 1)[1].split("\n## ", 1)[0]
        found = {}
        for line in sec.split("\n"):
            cells = [c.strip() for c in line.strip().strip("|").split("|")]
            if len(cells) >= 3 and cells[-1].isdigit():
                found[cells[0].strip("* ").lower()] = int(cells[-1])
        self.assertEqual(sorted(found.values()), sorted([ctx.LEAF_WORDS, ctx.FOLDER_WORDS, ctx.ROOT_WORDS]), found)
        self.assertEqual(text.count("words |"), 1, "one limits table")

if __name__ == "__main__":
    unittest.main()
