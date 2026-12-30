"""theme_values (U-LIFE-KIT-1): an asset-level row is found in its look's set or in the asset's shared set; missing in both stays red.

Run: python tools/tests/test_theme_values.py    (Python 3 standard library only; nothing is written)
"""

import os
import sys
import unittest

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import theme_values  # noqa: E402

LOOK = ("glass", "light")
SHARED = {"numbers": [{"name": "--ts-mat-life-x", "value": 0.6}], "colours": []}


def cell(token, text, level):
    return theme_values.Cell(token, LOOK, text, "number", "valores.md:1", level)


class SharedLookupTests(unittest.TestCase):
    def test_an_asset_row_in_the_shared_set_is_green(self):
        self.assertEqual("", theme_values.compare_cell(cell("--ts-mat-life-x", "0.6", "asset"), {}, SHARED))

    def test_an_asset_row_in_the_shared_set_with_another_value_is_red(self):
        self.assertIn("valores 0.7", theme_values.compare_cell(cell("--ts-mat-life-x", "0.7", "asset"), {}, SHARED))

    def test_an_asset_row_missing_from_the_look_and_shared_is_still_red(self):
        self.assertEqual("asset missing", theme_values.compare_cell(cell("--ts-mat-life-y", "0.6", "asset"), {}, SHARED))

    def test_a_level_row_never_reads_the_shared_set(self):
        self.assertEqual("asset missing", theme_values.compare_cell(cell("--ts-mat-life-x", "0.6", "1"), {}, SHARED))

    def test_the_look_set_wins_over_shared(self):
        look = {"numbers": [{"name": "--ts-mat-life-x", "value": 0.9}]}
        self.assertIn("asset 0.9", theme_values.compare_cell(cell("--ts-mat-life-x", "0.6", "asset"), look, SHARED))

    def test_valores_rows_carry_their_level(self):
        text = "| `--ts-mat-life-x` | asset | why | `0.6` | `0.6` | `0.6` | `0.6` |\n" * 1
        cells = theme_values.read_valores(text)
        self.assertEqual({"asset"}, {c.level for c in cells})


if __name__ == "__main__":
    unittest.main()
