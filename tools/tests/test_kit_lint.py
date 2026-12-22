"""kit_lint section 10 «path by hand» (U-KIT-PAGE): a runtime file that calls the router's path by hand is red, PathPage and the router are not.

Run: python tools/tests/test_kit_lint.py    (Python 3 standard library only; nothing under TileStories/Assets is written)
"""

import io
import os
import sys
import unittest
from contextlib import redirect_stdout

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import kit_lint  # noqa: E402

PAGE = "Assets/Framework/Media/Runtime/Page/SomePage.cs"
FIXTURE = """using TileStories.Services;
namespace TileStories.Media
{
    public sealed class SomePage
    {
        private readonly IScreenRouter _router;
        // router.Visit("comment", "x") is not code
        public void Open(IScreenRouter router) => router.Visit("poi:a/b:k", "block");
        public void Hook() => _router.PageReturned += (a, s) => { };
        public void Rest() => _router?.Keep("poi:a", null);
        public void Row() => ScreenRouter.Current.ReturnTo("poi:a");
        public void Rule() => TourPlaceRule.Keep(1, 2);
        public void Text() => Log("router.Visit(");
    }
}
"""


class PathByHandTests(unittest.TestCase):
    def test_a_bare_router_visit_in_a_page_is_red(self):
        hits = kit_lint.path_by_hand(PAGE, "class P { void O(IScreenRouter router) { router.Visit(\"poi:a\", \"card\"); } }")
        self.assertEqual([(1, "router.Visit(")], hits)

    def test_every_hand_call_found_comments_strings_and_other_keeps_not(self):
        calls = [c for _line, c in kit_lint.path_by_hand(PAGE, FIXTURE)]
        self.assertEqual(["router.Visit(", "PageReturned+=", "_router?.Keep(", "ScreenRouter.Current.ReturnTo("], calls)

    def test_an_aliased_router_is_red_too(self):
        text = """class P
{
    private readonly IScreenRouter _nav;
    void A() { var r = ScreenRouter.Current; r.Visit("poi:a", "card"); }
    void B() => _nav.Keep("poi:a", null);
    void C(IScreenRouter way) => way?.ReturnTo("poi:a");
    void D() { var list = new List<int>(); list.Keep(1); TourPlaceRule.Keep(1, 2); }
}
"""
        calls = [c for _line, c in kit_lint.path_by_hand(PAGE, text)]
        self.assertEqual(["r.Visit(", "_nav.Keep(", "way?.ReturnTo("], calls)

    def test_the_path_list_may_but_not_the_rest_of_its_folder(self):
        self.assertEqual([], kit_lint.path_by_hand("Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs", FIXTURE))
        self.assertNotEqual([], kit_lint.path_by_hand("Assets/Framework/Services/Runtime/Ui/Path/PathLineView.cs", FIXTURE))

    def test_the_path_owners_may(self):
        for owner in ("Assets/Framework/Services/Runtime/Ui/Screens/PathPage.cs", "Assets/Framework/Services/Runtime/Navigation/ScreenRouter.cs",
                      "Assets/Framework/AppShell/Runtime/Router/AppRouter.cs", "Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs"):
            self.assertEqual([], kit_lint.path_by_hand(owner, FIXTURE), owner)

    def test_the_tree_is_green_against_its_baseline(self):
        with redirect_stdout(io.StringIO()) as out:
            code = kit_lint.main()
        self.assertEqual(0, code, out.getvalue()[-2000:])
        self.assertIn("10 path by hand", out.getvalue())


if __name__ == "__main__":
    unittest.main(verbosity=2)
