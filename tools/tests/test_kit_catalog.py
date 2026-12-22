"""kit_catalog --check (U-KIT-GUARD2): a level-5 skeleton composes PathPage or is on SKELETONS_WITHOUT_PATH with its round; the list shrinks.

Run: python tools/tests/test_kit_catalog.py    (Python 3 standard library only; nothing is written)
"""

import os
import sys
import unittest

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import kit_catalog  # noqa: E402

COMPOSES = "public sealed class PageView { public PathPage Path { get; } public PageView() { Path = new PathPage(\"x\", Root); } }"
BARE = "public class TsScreen : VisualElement { // a PathPage would go here\n }"


def part(name, text):
    return (name, "", f"Assets/Framework/Services/Runtime/Ui/{name}.cs", text, 0)


class SkeletonPathTests(unittest.TestCase):
    def test_a_skeleton_that_composes_pathpage_is_green(self):
        self.assertEqual([], kit_catalog.skeleton_problems([part("PageView", COMPOSES), part("PathPage", "class PathPage {}")], {}))

    def test_a_skeleton_without_pathpage_is_red_unless_listed_with_its_round(self):
        self.assertEqual(1, len(kit_catalog.skeleton_problems([part("TsScreen", BARE)], {})))
        self.assertEqual([], kit_catalog.skeleton_problems([part("TsScreen", BARE)], {"TsScreen": "U-KIT-SKEL"}))
        self.assertIn("names the round", kit_catalog.skeleton_problems([part("TsScreen", BARE)], {"TsScreen": "later"})[0])

    def test_a_listed_skeleton_that_composes_now_must_leave_the_list(self):
        red = kit_catalog.skeleton_problems([part("PageView", COMPOSES)], {"PageView": "U-KIT-SKEL"})
        self.assertIn("take it off", red[0])

    def test_the_repo_list_is_tsscreen_and_tsscrollpage_for_u_kit_skel_and_green(self):
        self.assertEqual({"TsScreen": "U-KIT-SKEL", "TsScrollPage": "U-KIT-SKEL"}, kit_catalog.SKELETONS_WITHOUT_PATH)
        self.assertEqual([], kit_catalog.skeleton_problems())


if __name__ == "__main__":
    unittest.main(verbosity=2)
