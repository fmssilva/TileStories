# U-CL KIT-AUDIT · round 3 · progress (newest on top)

## Estado
- Open ≠: 34 in the last ontology_dev.md (before the round-3 reprint); the fixes are in the code, re-judging after the next reprint.
- K3 MediaGallery: 2 reds (run 3, proofs/r3_mediagallery_run3.xml; it was 12, then 7). Fix: TsLiveGround bakes once per look.
  The 2 left: Prints_A5Gallery(before,yd), the first yd (a cold bake), and TheBarsMedia «the big tile first» (new; checking).
- Hand line (Playful): fixed once in HandShapeRule/HandPenRule + `--ts-hand-lo/hi/corner-thin` (.6/1.4/.55), using the mock's handPath model.
- CTA (cta0-011): fixed. Accent face (light) / cream (dark) + gold ring, Selected = accent (AT-247).
- Crops: TsSlider, TsChevron, TsChip, TsChipRow, TsGlint, FullBalloon are picked in make_dev.py (same element on both sides); TsProgress = not built.

## 18:04 · Sub-domain 1 review (Unity only) done + guards 243/245 · next: wait for the Architect · ETA 19:00 report
- Page for the developer: [kit_sub1.html](../../../_4.2_TileStories_Lab/design_review/kit_sub1.html). Strips from the new demo pages DemoSub1/DemoSub1b (kit parts only, plain ground), print 17:47:
  - [icon_disc](../../../_4.2_TileStories_Lab/design_review/kit_sub1/icon_disc.png) · [button](../../../_4.2_TileStories_Lab/design_review/kit_sub1/button.png) · [surface](../../../_4.2_TileStories_Lab/design_review/kit_sub1/surface.png)
  - [hand_line](../../../_4.2_TileStories_Lab/design_review/kit_sub1/hand_line.png) · [rim](../../../_4.2_TileStories_Lab/design_review/kit_sub1/rim.png) · [glint](../../../_4.2_TileStories_Lab/design_review/kit_sub1/glint.png) · halo / line / avatar / status_dot / button_stack
- Fixes stopped at 17:2x, on the Architect's order. To keep the guards green I took back 3 unprinted edits:
  - the Playful commands disc rule (Page.uss: GlobalSkinGuard red);
  - --ts-navbar-disc-raised 54 → 48 (Lab parity red);
  - the Playful period-key border is back to 0, so the hand frame draws the rim (PlayfulOutlineGuard red).
- EditMode guards 243/245. The 2 reds are NavBarShapeRuleTests (the cradle at the first group, the shoulder at the corner). Cause: the capsule corner --ts-navbar-raised-radius 32 leaves no room for the cradle near a side. Open at the owner NavBarShapeRule.

## 17:06 · 15 part sheets from a fresh print (17:00) + AT-262 Azu + 6 owner fixes · next: Media2 left-overs, then the ComponentGallery style guard · ETA 18:00
- Parts (mockup on top, Unity underneath, same map row): [icon_disc](parts_now/icon_disc.png) · [buttons](parts_now/buttons.png) · [chip](parts_now/chip.png) · [segmented](parts_now/segmented.png) · [switch](parts_now/switch.png) · [slider](parts_now/slider.png) · [panel_face](parts_now/panel_face.png) · [nested_plate](parts_now/nested_plate.png) · [sunk_well](parts_now/sunk_well.png) · [bar_capsule](parts_now/bar_capsule.png) · [period_key](parts_now/period_key.png) · [azu_avatar](parts_now/azu_avatar.png) · [hand_line_zoom](parts_now/hand_line_zoom.png) · [glints](parts_now/glints.png) · [cta_glow](parts_now/cta_glow.png)
- AT-262 (2): every Azu is the 3D explorer, through the kit hook TsAvatarButton.DressFace (set by MascotProfile). Covers TsChoice «Guide me», the nav Guide item and the item bar.
- Fixed at their owners:
  - TsItemBar: the count is fully bold;
  - TsDots: 1 filled + hollow dots, with a bold ink count in the pill;
  - CTA card bar: a capsule (--ts-navbar-raised-radius 32);
  - TsNavBar: the Guide label uses --ts-guide-label;
  - UiIcons: added «sort»;
  - Media2: «All · 12» is the kit TsField button (Open).

## 16:50 · today's prints, 7 pages (mockup on top, Unity 4 looks underneath) · next: the TheBarsMedia red, then the ≠ re-judge · ETA 17:30
- [DemoV12Item](sheets_now/DemoV12Item_1650.png) · [DemoV12Cards](sheets_now/DemoV12Cards_1650.png) · [DemoV12CardBar](sheets_now/DemoV12CardBar_1650.png) · [DemoV12HomeBar](sheets_now/DemoV12HomeBar_1650.png) · [DemoV12Media2](sheets_now/DemoV12Media2_1650.png) · [DemoV11Cta](sheets_now/DemoV11Cta_1650.png) · [DemoV12Controls](sheets_now/DemoV12Controls_1650.png)
- K3: MediaGallery 49/51, 2 reds (run 3). The cause: TsLiveGround re-baked its Cloud blobs (a CPU blur) on every card open. Its paint key was also cleared by Free(), so it never skipped a repaint. Now each picture is baked once per look.

## 16:37 · K3 cause found · next: the fix at TsLiveGround, then a full MediaGallery run · ETA 17:15
- The failing yd tests time out their wait: the card's first layout falls in a 0.56 s frame. TsLiveGround bakes the Cloud blobs (a CPU blur) again on every card open (attach), so the frame is slow. UntilSettled (0.45 s cap) then returns while the card is still 0×0, and it is laid out a frame later.
- Fix (at the owner): bake each blob picture once per look and reuse it on re-attach.
- Images: [CTA mock](crops/map/cta0-011_pl_m.png) · [CTA Unity](crops/map/cta0-011_pl_u.png) · [TsChoice mock](review/dev/TsChoice_mock.png) · [TsChoice Unity](review/dev/TsChoice_unity.png)
