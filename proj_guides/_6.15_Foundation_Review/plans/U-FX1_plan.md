# U-FX1 · Cartão: limpeza — plan (fix round, Card owner)

1. **Gold corners over pages (DC-289).**
   - Cause: `ChosenPlaceGuide` ends the band at every `WorldRow.Control`; `PoiCardHost` registers only the sheet and the Mini, never the takeover (a block's page, the viewer) nor «Your path history». Gap since U-DC11 (84a555a) + U-DC13 fix (aabb203); shown by U-AP1a/b flows (a page opened over the Half card).
   - Fix at the owner: `PoiCardHost` registers one more Control row = the card's full-screen cover (takeover open, else the open `PathListView` on the card's panel). Full-screen rect → band height 0 → no frame, no edge guide (also for shown wall targets).
   - Test: `ChosenPlaceGuideSceneTests.ACardPageOrThePathList_CoversTheCamera_NoCornersNorEdgeGuideOverThem` + prints `TestEvidence/U-FX1/` (before = U-AP1b 02/04/07a).
2. **Old reds** (all from U-DC7 1c8e73b, decided behaviour changed → tests follow):
   - `ALiveEdit` (no Ar section): DC-16 AR joins Media → count the section `NavBarRule.DefaultJoins[Ar]`.
   - `ASwitchToAnotherPoint` (5 vs 4): DC-02/DC-15 audio guide is a block (hero_chip → player) → 5 targets.
   - `AFamilyOfOne` (no Guides section): DC-16 → the wall's bar keeps Listen apart (`ReferenceCard.WithListenApart`, as the EditMode twins).
   - `StickyActionShown`, `TheDefaultBar_Floats` («never held still»): `GrabStill` now names the moving region; cause found from that, fixed in code unless a decision says otherwise.
3. **NB-69 drag down off the root:** `AppPathSceneTests.OffTheRoot_ARealDragDownAtHalf_StillMinimisesTheCard` (real touch drag, slow clock).
4. **Viewer address:** one owner `CardPath.ViewerAddress(under, page)` 0-based (= show targets' `m:<n>`); `CardFullViewOpener` writes it, `CardPath.PictureOf` reads n as is. EditMode test pins viewer line == `CardShowActions.MediaPath`.

Tests: the 5 reds + the 2 new PlayMode tests + `ChosenPlaceGuideSceneTests` + `AppPathSceneTests` fixtures; EditMode `CardShowActionsTests`. No CORE/FULL.
