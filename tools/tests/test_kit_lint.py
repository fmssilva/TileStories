"""kit_lint section 10 «path by hand» (U-KIT-PAGE): a runtime file that calls the router's path by hand is red, PathPage and the router are not.
Sections 10 (back key), 11-14 (U-KIT-GUARD2) and 21 (the helpers, U-KIT-HELPERS-1/-2): a global owner's job planted in a domain file is red, its owner's file is not; the
baseline only shrinks and its lines in 10-14 say why.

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


def rule(tag):
    return next(r for r in kit_lint.OWNER_RULES if r.tag == tag)


def hit(tag, path, code):
    return sorted(rule(tag).hits(path, "using UnityEngine.UIElements;\n" + code))


CARD = "Assets/Framework/Card/Runtime/Blocks/Some/SomeBlockView.cs"


class OwnerRuleTests(unittest.TestCase):
    def test_9_an_import_is_no_uss_block(self):
        names = [n for n, _ in kit_lint.domain_ui("Assets/Framework/X/Runtime/X.uss", '@import url("Other.uss");\n.x-row { flex-grow: 1; }')]
        self.assertEqual(["x-row"], names)

    def test_11_a_planted_raw_control_in_a_domain_is_red_in_the_kit_not(self):
        code = "class V { void B() { var b = new Button(() => {}); var s = new  ScrollView(); x.RegisterCallback<ClickEvent>(On); } }"
        self.assertEqual(["RegisterCallback<ClickEvent>", "new Button(", "new ScrollView("], hit("raw control", CARD, code))
        self.assertEqual([], hit("raw control", "Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs", code))

    def test_11_an_initializer_button_and_a_rule_file_are_red_too(self):
        code = "class V { Button b = new Button { text = \"\" }; }"
        self.assertEqual(["new Button {"], hit("raw control", CARD, code))
        self.assertEqual(["new Button {"], hit("raw control", "Assets/Framework/Card/Runtime/Rules/Blocks/SomeRule.cs", code))

    def test_11_a_lone_pointer_up_is_a_tap_a_drag_is_not_and_comments_or_strings_never(self):
        tap = "class V { void A() { x.RegisterCallback<PointerUpEvent>(Up); } }"
        drag = tap.replace("Up); }", "Up); x.RegisterCallback<PointerMoveEvent>(Move); }")
        self.assertEqual(["RegisterCallback<PointerUpEvent>"], hit("raw control", CARD, tap))
        self.assertEqual([], hit("raw control", CARD, drag))
        self.assertEqual([], hit("raw control", CARD, '// new Button(\nclass V { string s = "new Button("; }'))

    def test_12_a_planted_motion_read_is_red_the_gate_the_choice_owner_and_rules_not(self):
        code = "class V { bool a = ThemeController.Motion; bool b => UiMotion.MotionNow(); bool _reduceMotion; bool c = cfg.reduce_motion; }"
        self.assertEqual(["ThemeController.Motion", "UiMotion.MotionNow(", "_reduceMotion", "reduce_motion"], list(rule("motion read").hits(CARD, code)))
        for owner in ("Assets/Framework/Services/Runtime/Ui/Motion/UiMotion.cs", "Assets/Framework/Services/Runtime/Profile/IDeviceAppearance.cs",
                      "Assets/Framework/Card/Runtime/Rules/HeroMotionRule.cs", "Assets/Framework/Services/LookKit/Drift.cs"):
            self.assertEqual({}, rule("motion read").hits(owner, code), owner)
        self.assertEqual({}, rule("motion read").hits(CARD, "class V { void A(bool reduceMotion) { } }"))

    def test_13_a_planted_hand_scroll_is_red_tsscroll_and_pathpage_not(self):
        code = "class V { void A() { _scroll.scrollOffset = Vector2.zero; _scroll.ScrollTo(row); bool same = s.scrollOffset == o; } }"
        self.assertEqual(["ScrollTo(", "scrollOffset="], hit("hand scroll", CARD, code))
        for owner in ("Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs", "Assets/Framework/Services/Runtime/Ui/Screens/PathPage.cs"):
            self.assertEqual([], hit("hand scroll", owner, code), owner)

    def test_10_a_planted_back_key_is_red_the_router_not(self):
        code = "class V { void U() { if (Input.GetKeyDown(KeyCode.Escape)) _view.GoBack(); bool b = OwnsBackKey; } }"
        self.assertEqual(["GoBack(", "KeyCode.Escape", "OwnsBackKey"], hit("back key", CARD, code))
        self.assertEqual([], hit("back key", "Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs", code))

    def test_14_a_planted_world_placement_is_red_the_container_and_the_walls_engine_not(self):
        code = "class V { void A() { go.AddComponent<UIDocument>(); go.transform.position = p; var s = cam.WorldToScreenPoint(p); } }"
        self.assertEqual(["AddComponent<UIDocument>", "WorldToScreenPoint(", "transform.position="], hit("world by hand", CARD, code))
        self.assertEqual([], hit("world by hand", "Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs", code))
        engine = "class M { void A() { transform.position = p; } }"
        self.assertEqual({}, rule("world by hand").hits("Assets/Framework/Wall/Runtime/Markers/World/MarkerView.cs", engine))
        self.assertEqual(["transform.position="], list(rule("world by hand").hits("Assets/Framework/Media/Runtime/Page/X.cs", engine)))

    def test_14_a_planted_world_call_in_media_is_red_the_container_and_the_preview_stage_not(self):
        code = "class P { void A() { var p = WorldLayer.Of(s).Place(id).Lay(item, PlacingAids.Visit(), o); } }"
        self.assertEqual(3, len(hit("world call in a client", "Assets/Framework/Media/Runtime/Page/Planted.cs", code)))
        self.assertEqual([], hit("world call in a client", "Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs", code))
        self.assertEqual([], hit("world call in a client", "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "class P { void A() { Item.OpenIn(c); } }"))
        printer = "class P { void A() { group.Print(new List<PrintSlot> { x }, () => t, a); group.StopPrint(owner); } }"
        self.assertEqual(2, len(hit("world call in a client", "Assets/Framework/Media/Runtime/Page/Planted.cs", printer)))
        self.assertEqual([], hit("world call in a client", "Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs",
                                 "class P { void A() { Skeleton.Print(Block, id, slots, s); Skeleton.StopPrint(); } }"))
        stage = "class S { void A() { transform.position = p; transform.localPosition = q; } }"
        self.assertEqual([], hit("world by hand", "Assets/Framework/Media/Runtime/Preview/MediaPreviewStage.cs", stage))

    def test_14_a_planted_world_line_in_on_tap_is_red_the_container_not(self):
        code = "class H { void A() { Panel.Lift = cm; Panel.IdlePt = a; Panel.Line.SetKind(k); Destroy(Panel.gameObject); UiEffects.Leave(e, r, p, v, d); Panel.LineKind = k; Panel.HoldGuide(p, n); m.SetSelected(true); bool b = x.Lift == y; } }"
        self.assertEqual(8, len(hit("world line in on tap", "Assets/Framework/Wall/Runtime/OnTap/World/Planted.cs", code)))
        self.assertEqual([], hit("world line in on tap", "Assets/Framework/Wall/Runtime/Panel/World/WorldPanel.cs", code))
        self.assertEqual([], hit("world line in on tap", "Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs",
                                 "class H { void A() { var o = WorldLayer.Of(s).Place(id)?.Open(ask); } }"))

    def test_14_a_planted_projection_in_the_azu_the_frame_or_a_show_target_is_red_the_layer_not(self):
        code = "class A { void T() { var p = WorldShowFrameRule.Project(c, vp, w, h, s); var q = cam.WorldToScreenPoint(x); } }"
        for p in ("Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs", "Assets/Framework/Wall/Runtime/Panel/World/ChosenPlaceGuide.cs",
                  "Assets/Framework/Wall/Runtime/Show/WallShowTargets.cs"):
            self.assertEqual(2, len(hit("projection in the guide", p, code)), p)
        self.assertEqual([], hit("projection in the guide", "Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs", code))
        self.assertEqual([], hit("projection in the guide", "Assets/Framework/Wall/Runtime/Show/WallShowTargets.cs", "class A { void T() { var q = layer.Seen.Quad(c); } }"))

    def test_21_a_planted_3d_helper_is_red_helpers_not(self):
        code = "class V { TsMoveArrows _arrows = new(t, false); void A() { var a = new TsHelperArrow(t); var f = new TsHelperFigure { }; } }"
        self.assertEqual(["TsMoveArrows _arrows=new(", "new TsHelperArrow(", "new TsHelperFigure {"], sorted(hit("helper by hand", CARD, code)))
        self.assertEqual([], hit("helper by hand", "Assets/Framework/Services/Runtime/Ui/Components/Helpers/Helpers.cs", code))

    def test_22_a_planted_item_divider_or_full_view_is_red_the_skeleton_not(self):
        code = ("class P { void A() { var m = new SheetMotion(root, c); panel.Drag.TakeFrom(grab); var r = ItemSplitRule.Release(room, h, v); "
                "var f = ItemFullRule.Of(t, false, false, 2f); view.Path.BackInside = () => true; bool same = BackInside == null; } }")
        self.assertEqual(sorted(["new SheetMotion(", "Drag.TakeFrom(", "ItemSplitRule", "ItemFullRule", "BackInside="]), sorted(hit("item by hand", CARD, code)))
        self.assertEqual([], hit("item by hand", "Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs", code))

    def test_22_a_planted_see_through_or_ground_is_red_the_skeleton_not(self):
        code = "class P { void A() { var s = ItemSeeThroughRule.Step(s, e); var g = new TsGlassSource { Blurry = true, Covers = true }; bool b = g.Blurry == true; } }"
        self.assertEqual(sorted(["ItemSeeThroughRule", "Blurry=", "Covers="]), sorted(hit("item by hand", CARD, code)))
        self.assertEqual([], hit("item by hand", "Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs", code))
        out = kit_lint.Problems()
        kit_lint.out_item_selectors("Assets/Framework/Media/Runtime/Page/Media.uss",
                                    "/* .ts-item-page--full { } */\n.ts-item-page--full .media-stage { opacity: 0; }\n.media-stage { }", out)
        self.assertEqual(["Assets/Framework/Media/Runtime/Page/Media.uss: .ts-item-page--full .media-stage (item by hand)"], [k for k, _ in out])

    def test_23_a_hand_on_the_docks_head_is_red_the_kit_not(self):
        code = ("class P { void A() { Dock.FilterRow.Add(r); var h = dock.HeadRow; Mount.Dock.ControlRow.Add(c); _dock.Top.Hold(r); "
                "var x = sheet.FilterRow; } }")
        self.assertEqual(sorted(["Dock.FilterRow", "dock.HeadRow", "Dock.ControlRow", "_dock.Top", ".FilterRow"]),
                         sorted(hit("dock head by hand", CARD, code)))
        self.assertEqual([], hit("dock head by hand", "Assets/Framework/Services/Runtime/Ui/Screens/PageView.cs", code))

    def test_23_the_heads_hold_or_filters_by_any_name_is_red(self):
        code = "class P { void A() { sheet.Top.Hold(row); Mount.Surface.Top . Filters(panel); var t = bar.Top; } }"
        self.assertEqual(sorted([".Top.Hold(", ".Top.Filters("]), sorted(hit("dock head by hand", CARD, code)))

    def test_23_the_one_way_in_is_green(self):
        code = ("class P { void A() { Dock.Seat(page, line); Dock.SetLine(DockHead.FilterRow, row); Dock.Panel(panel); Skeleton.SetLine(Line); "
                "view.HeadRow.Add(r); var t = bar.Top; Dock.Head = DockHead.None; } }")
        self.assertEqual([], hit("dock head by hand", CARD, code))

    def test_24_a_card_head_by_hand_is_red(self):
        code = ("class NavMenuHeader { } class P { void A() { var x = new TsIconButton(TsIcons.Close, \"glass\", \"s\", c); "
                "bar.AddTrail(TsTopBar.Slot(TsIcons.Down)); var b = new TsIconButton( TsIcons . Back ); } }")
        self.assertEqual(sorted(["class NavMenuHeader", "new TsIconButton(TsIcons.Close", "TsTopBar.Slot(TsIcons.Down", "new TsIconButton(TsIcons.Back"]),
                         sorted(hit("card head by hand", "Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs", code)))
        self.assertEqual([], hit("card head by hand", "Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs", code))
        self.assertEqual([], hit("card head by hand", "Assets/Framework/Media/Runtime/Page/MediaPage.cs", code))

    def test_24_a_hand_chevron_and_a_head_row_are_red(self):
        code = ("class CardHeadRow { } class P { void A() { var back = new TsChevron(TsChevron.Left, TsChevron.Primary, () => Go()); "
                "var down = new TsChevron( TsChevron . Down , TsChevron.Primary, Lower); } }")
        self.assertEqual(sorted(["class CardHeadRow", "new TsChevron(TsChevron.Left, TsChevron.Primary,", "new TsChevron(TsChevron.Down , TsChevron.Primary,"]),
                         sorted(hit("card head by hand", "Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs", code)))

    def test_24_a_passive_chevron_is_green(self):
        code = "class P { void A() { Chevron = new TsChevron(TsChevron.Down, TsChevron.Secondary) { Passive = true }; var c = new TsChevron(direction, TsChevron.Secondary, Go); } }"
        self.assertEqual([], hit("card head by hand", "Assets/Framework/Card/Runtime/Sheet/Screen/CompactRowView.cs", code))

    def test_25_a_pointer_capture_by_hand_is_red_the_gesture_part_not(self):
        code = "class V { void D(PointerDownEvent e) { Frame.CapturePointer(e.pointerId); PointerCaptureHelper.CapturePointer(this, 1); bool h = Frame.HasPointerCapture(1); } }"
        self.assertEqual(["CapturePointer(", "PointerCaptureHelper."], hit("pointer capture by hand", CARD, code))
        self.assertEqual([], hit("pointer capture by hand", "Assets/Framework/Services/Runtime/Gestures/PinchPan.cs", code))
        self.assertEqual([], hit("pointer capture by hand", CARD, "class V { // Frame.CapturePointer(id)\n string s = \"CapturePointer(\"; }"))

    def test_25_a_mouse_capture_by_hand_is_red_too(self):
        code = "class V { void D(MouseDownEvent e) { Frame.CaptureMouse(); MouseCaptureController.CaptureMouse(this); bool h = Frame.HasMouseCapture(); } }"
        self.assertEqual(["CaptureMouse(", "MouseCaptureController."], hit("pointer capture by hand", CARD, code))
        self.assertEqual([], hit("pointer capture by hand", "Assets/Framework/Services/Runtime/Gestures/PressDrag.cs", code))

    def test_25_a_screen_finger_set_is_red_a_world_touch_set_and_the_part_not(self):
        screen = "class V { Dictionary<int, Vector2> _f = new(); void A() { x.RegisterCallback<PointerDownEvent>(D); } }"
        self.assertEqual(["Dictionary<int,Vector2>"], [k.replace(" ", "") for k in hit("finger set by hand", CARD, screen)])
        world = "class W { Dictionary<int, Vector2> _from = new(); void A() { foreach (var t in Touch.activeTouches) { } } }"
        self.assertEqual([], hit("finger set by hand", "Assets/Framework/Wall/Runtime/Panel/World/PieceGestures.cs", world))
        self.assertEqual([], hit("finger set by hand", "Assets/Framework/Services/Runtime/Gestures/Fingers.cs", screen))

    def test_24_the_kit_bar_is_green(self):
        code = ("class P { void A() { var bar = new TsTopBar(Close, Back, List) { Form = TsTopBar.InPanel }; bar.SetClose(c); "
                "bar.AddTrail(TsTopBar.Slot(TsIcons.More, \"s\", Open)); var h = new HeaderBlockView(); } }")
        self.assertEqual([], hit("card head by hand", "Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs", code))

    def test_a_key_carries_its_count(self):
        out = kit_lint.Problems()
        kit_lint.check_owner_rule(rule("raw control"), out, [(CARD, "using UnityEngine.UIElements; class V { Button a = new Button(), b = new Button(); }")])
        self.assertEqual([CARD + ": new Button( x2 (raw control)"], [k for k, _ in out])


class BaselineTests(unittest.TestCase):
    A = "Assets/Framework/Card/Runtime/A.cs"

    def test_it_only_shrinks(self):
        known = {self.A + ": new Button( x3 (raw control)": "finding 6: U-CL-CARD-2", self.A + ": scrollOffset= x1 (hand scroll)": "finding 5"}
        blocks = {"11 raw controls": "## 11 raw controls · x", "13 hand scroll": "## 13 hand scroll · x"}
        found = {self.A + ": new Button( x2 (raw control)", self.A + ": new Clickable( x1 (raw control)"}
        new, refused = kit_lint.shrink(known, blocks, found)
        self.assertEqual({self.A + ": new Button( x2 (raw control)": "finding 6: U-CL-CARD-2"}, new)
        self.assertEqual([self.A + ": new Clickable( x1 (raw control)"], refused)

    def test_a_count_that_grows_is_refused_a_section_first_snapshot_and_a_moved_file_are_taken(self):
        known = {self.A + ": new Button( x1 (raw control)": "finding 6", "Assets/Framework/Card/Old/B.cs: GoBack( x1 (back key)": "finding 11"}
        blocks = {"11 raw controls": "## 11", "10 path by hand": "## 10"}
        found = {self.A + ": new Button( x2 (raw control)", "Assets/Framework/Card/New/B.cs: GoBack( x1 (back key)",
                 self.A + ": scrollOffset= x1 (hand scroll)"}
        new, refused = kit_lint.shrink(known, blocks, found)
        self.assertEqual([self.A + ": new Button( x2 (raw control)"], refused)
        self.assertEqual("finding 11", new["Assets/Framework/Card/New/B.cs: GoBack( x1 (back key)"])
        self.assertEqual("?", new[self.A + ": scrollOffset= x1 (hand scroll)"])

    def test_an_old_or_untagged_section_takes_no_first_snapshot(self):
        found = {"Assets/X.cs: G-L = 2, allowed 1 (use the kit part)", "Assets/X.uss: color: red (client look)"}
        new, refused = kit_lint.shrink({}, {}, found)
        self.assertEqual({}, new)
        self.assertEqual(sorted(found), refused)

    def test_a_line_of_a_new_section_needs_its_reason(self):
        known = {self.A + ": new Button( x1 (raw control)": "", self.A + ": x (client look)": "", "B.cs: GoBack( x1 (back key)": "?",
                 "C.cs: GoBack( x1 (back key)": "finding 11: U-CL-CARD-1", "D.cs: GoBack( x1 (back key)": "a reason with no owner"}
        self.assertEqual([self.A + ": new Button( x1 (raw control)", "B.cs: GoBack( x1 (back key)", "D.cs: GoBack( x1 (back key)"],
                         kit_lint.unreasoned(known))

    def test_the_repo_baseline_has_a_block_per_section_and_every_new_line_its_reason(self):
        known, blocks = kit_lint.read_baseline()
        self.assertEqual([], kit_lint.unreasoned(known))
        for s in ("10 path by hand", "11 raw controls", "12 motion read", "13 hand scroll", "14 world by hand"):
            self.assertIn(s, blocks)
        self.assertNotIn("Assets/Framework/Card/Runtime/ArPlacement/ArPlacementService.cs", kit_lint.baseline_files())


class WorldLayersTests(unittest.TestCase):
    """Sections 18-20 (U-WORLD-LAYERS-0/1): a draw order written outside the owners, a wall offset or a saved order is red; the owners,
    an exact alias of the rule, a turned axis and a line renderer its script really seats are not."""
    PLANT = "Assets/Framework/Games/Runtime/World/Planted.cs"

    def orders(self, p, code):
        return sorted(kit_lint.order_hits(p, code))

    def depths(self, p, code):
        text = kit_lint.DEPTH_GUARD.read_text(encoding="utf-8")
        return sorted(kit_lint.depth_hits(p, code, set(kit_lint.guard_owners(text)) | set(kit_lint.guard_paths(text, "Allowed"))))

    def test_18_a_write_outside_the_owners_is_red_an_exact_alias_a_comparison_and_the_owners_are_not(self):
        red = ("class P { const int A = WorldStackRule.Order(x) + Other(y); void A() { r.sortingOrder = 7; c.sortingOrder = other.sortingOrder + 1;"
               " r.sortingOrder += WorldStackRule.Marks; d.sortingOrder = WorldStackRule.Panel; m.renderQueue = 3000; r.sortingLayerName = \"Top\"; } }")
        self.assertEqual(["SortingOrder = WorldStackRule.Order(x) + Other(y)", "c.sortingOrder = other.sortingOrder + 1", "d.sortingOrder = WorldStackRule.Panel",
                          "m.renderQueue=", "r.sortingLayerName=", "r.sortingOrder = 7", "r.sortingOrder = WorldStackRule.Marks"],
                         self.orders(self.PLANT, red.replace("const int A", "const int SortingOrder")))
        green = ("class P { public const int SortingOrder = WorldStackRule.Panel; const int O = WorldStackRule.Order(Id(a), 1);"
                 " void A() { if (r.sortingOrder == 3 || r.sortingOrder >= 4) return; } // r.sortingOrder = 9;\n}")
        self.assertEqual([], self.orders(self.PLANT, green))
        for owner in kit_lint.STACK_OWNERS:
            self.assertEqual([], self.orders(owner, "class P { void A() { r.sortingOrder = order; } }"))
        self.assertTrue(kit_lint.through_the_rule("WorldStackRule.Order(Id(a), 1)"))
        self.assertFalse(kit_lint.through_the_rule("WorldStackRule.Order(a) + WorldStackRule.Order(b)"))

    def test_20_a_line_renderer_is_seated_only_by_a_real_seat_call_for_it(self):
        self.assertTrue(kit_lint.seats_its_line("class M { void S() { if (TryGetComponent(out LineRenderer leader)) WorldLayers.Seat(leader, id); } }"))
        self.assertFalse(kit_lint.seats_its_line("class M { LineRenderer leader; // WorldLayers.Seat(leader, id)\n}"))
        self.assertFalse(kit_lint.seats_its_line("class M { LineRenderer leader; Renderer body; void S() { WorldLayers.Seat(body, id); } }"))

    def test_19_a_planted_wall_offset_is_red_worlddepth_the_owners_and_a_turned_axis_are_not(self):
        red = "class P { void A() { p = c - wall.forward * 0.05f;\n q = 0.02f * root.forward + c;\n v = a - fr.Normal * (Lift / 100f);\n w = n + normal * d;\n t.localPosition.z = 1; } }"
        self.assertEqual(["*root.forward", "fr.Normal*", "localPosition.z=", "normal*", "wall.forward*"], self.depths(self.PLANT, red))
        green = ("class P { void A() { p = c + WorldDepth.Off(wall.forward, WorldDepth.MarkerCm); var n = wall.forward;"
                 " var f = turn * Vector3.forward * d; var s = x.normalized * 2; var z = t.localPosition.z == 0; } }")
        self.assertEqual([], self.depths(self.PLANT, green))
        self.assertEqual([], self.depths(kit_lint.WALL_RT + "/Panel/World/WorldPiece.cs", "class P { void A() { p = c - wall.forward * SeatDepth; } }"))
        self.assertEqual([], self.depths(kit_lint.KIT_UI + "Components/Show/X.cs", "class P { Vector2 A() => mid + normal * Bend; }"))

    def test_19_a_world_drawer_reading_the_spawn_roots_axes_is_red_its_face_is_not(self):
        scopes, exempt = kit_lint.frame_rules(kit_lint.DEPTH_GUARD.read_text(encoding="utf-8"))
        drawer = kit_lint.WALL_RT + "/Panel/World/Planted.cs"
        red = ("class P { void A() { var wall = _layer.Session.MarkerSpawnRoot;\n float cm = WorldDepth.Cm(p, wall.position, wall.forward);\n"
               " q = session.MarkerSpawnRoot.rotation; } }")
        self.assertEqual(["MarkerSpawnRoot.rotation", "wall.forward"], sorted(kit_lint.frame_hits(drawer, red, scopes, exempt)))
        green = ("class P { void A() { var wall = m.Face; float cm = WorldDepth.Cm(p, wall.position, wall.forward);\n"
                 " go.transform.SetParent(session.MarkerSpawnRoot, false); if (Session.MarkerSpawnRoot == null) return;"
                 " // var root = session.MarkerSpawnRoot; root.forward\n } }")
        self.assertEqual({}, kit_lint.frame_hits(drawer, green, scopes, exempt))
        self.assertEqual({}, kit_lint.frame_hits(kit_lint.WALL_RT + "/Session/WallFaces.cs", red, scopes, exempt), "the owner")
        self.assertEqual({}, kit_lint.frame_hits(kit_lint.WALL_RT + "/Tracking/WallArSurface.cs", red, scopes, exempt), "outside the drawers")
        self.assertIn("Assets/Framework/Wall/Dev/WorldStatesDemo.cs", scopes)
        old = ("class P { void A() { var fr = new WallPanelFrame(cam, _session.MarkerSpawnRoot, at, f);\n p = c - WorldDepth.Off(transform.forward, 5f);\n"
               " n = session.Faces.Root.forward; var look = cam.transform.forward; } }")
        self.assertEqual(3, len(kit_lint.frame_hits(drawer, old, scopes, exempt)), "the panel's frame on the root, a drawer's own forward, the faces' root axis")
        self.assertIn(kit_lint.WALL_RT + "/Session/", scopes)

    def test_20_a_saved_order_or_line_renderer_is_red_a_zero_order_is_not(self):
        scene = ("--- !u!1 &10\nGameObject:\n  m_Name: Panel\n--- !u!114 &11\nMonoBehaviour:\n  m_GameObject: {fileID: 10}\n  m_SortingOrder: 3\n"
                 "--- !u!1 &20\nGameObject:\n  m_Name: Lead\n--- !u!120 &21\nLineRenderer:\n  m_GameObject: {fileID: 20}\n  m_SortingLayerID: 0\n  m_SortingOrder: 0\n"
                 "--- !u!1001 &30\nPrefabInstance:\n  m_Modification:\n    m_Modifications:\n    - target: {fileID: 1}\n      propertyPath: m_SortingOrder\n      value: 5\n")
        self.assertEqual({"Panel m_SortingOrder 3": 1, "Lead LineRenderer saved": 1, "(unnamed) override m_SortingOrder 5": 1}, kit_lint.asset_hits(scene))
        self.assertEqual({}, kit_lint.asset_hits("--- !u!1 &10\nGameObject:\n  m_Name: A\n--- !u!212 &11\nSpriteRenderer:\n  m_GameObject: {fileID: 10}\n  m_SortingOrder: 0\n"))

    def test_the_new_sections_take_reasoned_baselines(self):
        known, blocks = kit_lint.read_baseline()
        for s in ("18 world order by hand", "19 world depth by hand", "20 order in assets"):
            self.assertIn(s, blocks)
            self.assertIn(s, kit_lint.REASONED)


class OneGlassUnderAnOptionTests(unittest.TestCase):
    """Section 7 (U-KIT-SKEL): a face under a theme option's class reads that option's blocks; see-through stays red everywhere."""

    def test_a_role_paper_under_buttons_soft_is_opaque_and_green(self):
        self.assertEqual([], kit_lint.glass_bad("var(--ts-el-role-guide)", kit_lint.glass_faces(), kit_lint.look_vars({"ts-buttons-soft"})))

    def test_the_same_role_without_the_option_is_the_see_through_base_and_red(self):
        self.assertEqual(4, len(kit_lint.glass_bad("var(--ts-el-role-guide)", kit_lint.glass_faces(), kit_lint.look_vars())))

    def test_a_see_through_face_under_an_option_is_still_red(self):
        looks = kit_lint.look_vars({"ts-buttons-soft"})
        looks["premium_light"]["--ts-glass-sheet"] = "rgba(251, 250, 247, 0.5)"  # planted: since R8 the Sheet glass is opaque in every look
        self.assertTrue(kit_lint.glass_bad("var(--ts-glass-sheet)", kit_lint.glass_faces(), looks))


class TwoGlassLevelsTests(unittest.TestCase):
    """Section 7 (U-CL-CARD-3-D): exactly two glass levels -- the one glass, and the Sheet glass on the kit's paper owners only."""

    def test_the_sheet_glass_on_a_paper_owner_is_green_in_every_look(self):
        self.assertEqual([], kit_lint.glass_bad("var(--ts-glass-sheet)", kit_lint.glass_faces(), kit_lint.look_vars(), paper=True))

    def test_the_sheet_glass_off_the_paper_owners_is_red(self):
        looks = kit_lint.look_vars()
        looks["premium_light"]["--ts-glass-sheet"] = "rgba(251, 250, 247, 0.5)"  # planted: since R8 the Sheet glass is opaque in every look
        self.assertTrue(kit_lint.glass_bad("var(--ts-glass-sheet)", kit_lint.glass_faces(), looks))
        self.assertEqual([], kit_lint.glass_bad("var(--ts-glass-sheet)", kit_lint.glass_faces(), looks, paper=True))

    def test_a_paper_owner_gets_no_third_glass(self):
        self.assertEqual(4, len(kit_lint.glass_bad("var(--ts-el-role-guide)", kit_lint.glass_faces(), kit_lint.look_vars(), paper=True)))

    def test_the_paper_owners_are_the_kit_sheet_and_bar(self):
        self.assertEqual({"Surfaces.uss", "Nav.uss"}, {p.rsplit("/", 1)[1] for p in kit_lint.SHEET_GLASS_OWNERS})


class _Out(list):
    def append(self, msg, key=None):
        super().append(msg)


class IconMapTests(unittest.TestCase):
    """Section 15 reads a word-to-icon map (CardIconKeys.Icons, U-ICONS-CARD): a drawing name in it is red, a function is not."""
    CARD = "Assets/Framework/Card/Runtime/Sheet/Screen/CardIconKeys.cs"

    def check(self, body):
        code = "class K { private static readonly Dictionary<string, string> Icons = new()\n{\n" + body + "\n};\n}"
        out = _Out()
        kit_lint.check_icons(out, [(self.CARD, code)], 15)
        return out

    def test_a_drawing_name_in_the_card_map_is_red(self):
        out = self.check('[OpenBlock] = "jumpTo", [Menu] = "lines", [Info] = TsIcons.About,')
        self.assertEqual(1, len(out))
        self.assertIn("2 icon(s) by drawing name", out[0])

    def test_functions_and_symbols_in_the_card_map_pass(self):
        self.assertEqual([], self.check('[Time] = TsIcons.Time, [Info] = "about", [Mark] = "anchor",'))

    def test_the_real_card_map_names_no_drawing(self):
        path = kit_lint.PROJECT / self.CARD
        out = _Out()
        kit_lint.check_icons(out, [(self.CARD, path.read_text(encoding="utf-8"))], 15)
        self.assertEqual([], out)


if __name__ == "__main__":
    unittest.main(verbosity=2)
