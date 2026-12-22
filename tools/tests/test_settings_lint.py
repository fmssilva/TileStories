"""settings_lint (U-SET1): red on a visitor value stored outside its owner, an undeclared id or a stale keys.md; keys.md generated; ctx reads it.
U-KIT-GUARD2: PlayerPrefs by hand is red; each MEMORY_OWNERS line says why, a visitor choice names its round.

Run: python tools/tests/test_settings_lint.py    (Python 3 standard library only; nothing under TileStories/Assets is written)
"""

import os
import sys
import unittest

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import settings_catalog  # noqa: E402
import settings_lint  # noqa: E402

KEYS = """namespace TileStories.Media
{
    public static class MediaSettings
    {
        private const string Owner = "Media";
        public const string Columns = "media.columns", Gyro = "media.gyro";
        public static void Register(SettingsRegistry keys)
        {
            keys.Declare(new SettingKey(Columns, Owner, SettingArea.Media, SettingKind.Int, "0", range: "0..6", editorRow: "1.2.9"));
            keys.Declare(new SettingKey(Gyro, Owner, SettingArea.Media, SettingKind.Bool, "off", oldKeys: "ts.media.gyro"));
        }
    }
}
"""
READER = """namespace TileStories.Media
{
    public sealed class Page
    {
        public void Open() { var n = AppSettings.Service.Int("media.columns"); MediaSettings.Keys.Set("media.gyro", true); }
    }
}
"""


class SettingsLintTests(unittest.TestCase):
    def run_lint(self, extra):
        files = {"Media/Runtime/Service/MediaSettings.cs": KEYS, "Media/Runtime/Page/Page.cs": READER}
        files.update(extra)
        return settings_lint.lint(files, check_catalog=False)

    def test_the_owners_and_declared_reads_are_green(self):
        files = {"Services/Runtime/Settings/SettingsService.cs": 'var k = "ts.prefs." + id; DeviceStateStore.Current.Set(k, v);',
                 "Find/Runtime/Query/RecentSearchesManager.cs": "DeviceStateStore.Current.Set(Key, json);"}
        self.assertEqual([], [r for r in self.run_lint(files) if "MEMORY_OWNERS" not in r])

    def test_a_domain_storing_a_visitors_value_is_red(self):
        red = self.run_lint({"Media/Runtime/Page/Pieces/GyroPiece.cs": 'DeviceStateStore.Current.Set("ts.media.gyro", "on");'})
        self.assertTrue(any("GyroPiece.cs: names DeviceStateStore" in r for r in red), red)

    def test_a_store_key_literal_outside_settings_is_red(self):
        red = self.run_lint({"Media/Runtime/Page/Other.cs": 'string k = "ts.prefs.media.columns"; string o = "visitor.sounds";'})
        self.assertEqual(2, sum("store key literal" in r for r in red), red)

    def test_an_undeclared_id_is_red(self):
        red = self.run_lint({"Media/Runtime/Page/Other.cs": 'bool b = AppSettings.Service.Bool("media.wobble");'})
        self.assertTrue(any('"media.wobble"' in r for r in red), red)

    def test_a_memory_owner_that_stopped_naming_the_store_must_leave_the_list(self):
        red = self.run_lint({"Find/Runtime/Query/RecentSearchesManager.cs": "class RecentSearchesManager { }"})
        self.assertTrue(any("RecentSearchesManager.cs: no longer names" in r for r in red), red)

    def test_planted_player_prefs_outside_the_store_owner_is_red_inside_not(self):
        red = self.run_lint({"Media/Runtime/Page/Other.cs": 'int n = PlayerPrefs.GetInt("k");',
                             "Services/Runtime/Saves/DeviceStateStore.cs": 'PlayerPrefs.SetString(k, v); PlayerPrefs . Save();'})
        self.assertEqual(["Media/Runtime/Page/Other.cs"], [r.split(":")[0] for r in red if "PlayerPrefs" in r])

    def test_a_memory_owner_says_why_and_a_visitor_choice_names_its_round(self):
        self.assertEqual([], settings_lint.owner_reasons({"A.cs": "memory: the recent searches", "B.cs": "visitor choice: the view → U-SET2"}))
        red = settings_lint.owner_reasons({"A.cs": "", "B.cs": "visitor choice: the view, later"})
        self.assertEqual(2, len(red), red)
        self.assertIn("names the round", red[1])

    def test_the_repos_visitor_choices_name_u_set2(self):
        choices = {k: v for k, v in settings_lint.MEMORY_OWNERS.items() if v.startswith("visitor choice")}
        self.assertEqual({"Find/Runtime/Screen/Search/ViewModeControl.cs", "Guide/Runtime/Mascot/MascotProfile.cs"}, set(choices))
        self.assertTrue(all("U-SET2" in v for v in choices.values()), choices)

    def test_the_catalogue_reads_ids_through_consts_and_named_arguments(self):
        keys = {k["id"]: k for k in settings_catalog.declarations([settings_catalog.strip_comments(KEYS)])}
        self.assertEqual({"media.columns", "media.gyro"}, set(keys))
        self.assertEqual(("Media", "0..6", "1.2.9"), (keys["media.columns"]["owner"], keys["media.columns"]["range"], keys["media.columns"]["editorRow"]))
        md = settings_catalog.render(list(keys.values()))
        self.assertIn("## 5 · Media", md)
        self.assertIn("| media.gyro | bool | — | off | visitor | R | — | — | ts.media.gyro | yes |", md)

    def test_the_repos_keys_md_is_fresh_and_the_lint_green(self):
        self.assertEqual([], settings_lint.lint())

    def test_ctx_reads_the_registrys_keys_md(self):
        import ctx_levels
        self.assertTrue(ctx_levels.ONTOLOGY.endswith("settings/keys.md"), ctx_levels.ONTOLOGY)


if __name__ == "__main__":
    unittest.main()
