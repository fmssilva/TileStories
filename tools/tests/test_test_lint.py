"""test_lint --prints (U-TEST-SPEED): a print walk (Prints_*, or a test that only writes captures) without [Explicit] is red.

Run: python tools/tests/test_test_lint.py    (Python 3 standard library only; nothing is written)
"""

import os
import sys
import unittest

TOOLS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, TOOLS)
import test_lint  # noqa: E402


def fixture(attr, name, body):
    return ("namespace TileStories.Tests\n{\n    public class WallSceneTests\n    {\n        %s\n"
            "        public IEnumerator %s()\n        {\n%s\n        }\n    }\n}\n" % (attr, name, body))


SHOT = '            yield return Shot("a");'
CHECK = '            Assert.IsTrue(piece.IsSnapped, "snapped");'


class PrintWalkTests(unittest.TestCase):
    def red(self, src):
        return test_lint.lint({"Wall/Tests/PlayMode/WallSceneTests.cs": src})

    def test_a_new_prints_test_without_explicit_is_red(self):
        red = self.red(fixture("[UnityTest]", "Prints_TheBar_FourLooks", SHOT))
        self.assertEqual(1, len(red))
        self.assertIn("Prints_TheBar_FourLooks", red[0])
        self.assertIn('Explicit("print walk")', red[0])

    def test_a_prints_test_that_also_asserts_is_still_a_print_walk(self):
        self.assertEqual(1, len(self.red(fixture("[UnityTest]", "Prints_TheBar", SHOT + "\n" + CHECK))))

    def test_explicit_on_the_same_line_or_its_own_line_is_green(self):
        self.assertEqual([], self.red(fixture('[UnityTest, Explicit("print walk")]', "Prints_TheBar", SHOT)))
        self.assertEqual([], self.red(fixture('[UnityTest]\n        [Explicit("print walk")]', "PrintWalk_Rows", SHOT)))

    def test_a_test_that_only_captures_is_a_print_walk_whatever_its_name(self):
        self.assertEqual(1, len(self.red(fixture("[UnityTest]", "TheLamp_InPortuguese", SHOT))))
        self.assertEqual(1, len(self.red(fixture("[UnityTest]", "States", SHOT + '\n            Assert.Pass("printed");'))))

    def test_a_behaviour_test_that_also_captures_is_not_a_print_walk(self):
        self.assertEqual([], self.red(fixture("[UnityTest]", "ASnappedPiece_Lifts", SHOT + "\n" + CHECK)))

    def test_a_helper_or_a_comment_is_not_a_test(self):
        self.assertEqual([], self.red(fixture("", "Prints_Helper", SHOT)))
        self.assertEqual([], self.red(fixture("// [UnityTest]", "Prints_Helper", SHOT)))

    def test_the_repo_has_no_print_walk_that_runs_in_every_suite(self):
        self.assertEqual([], test_lint.lint())


if __name__ == "__main__":
    unittest.main()
