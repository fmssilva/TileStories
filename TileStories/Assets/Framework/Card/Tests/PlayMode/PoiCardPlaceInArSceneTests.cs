// place_in_ar on the REAL LivingRoom, laid by the world container.
// The Lamp's block_62 (`default:azulejo_arch`) through the real ArPlacementService, a thin client since U-MD-3D-WORLD: one Object3DContent piece at The Lamp, floating over its ring at the height each Scale promises, seen in the Game view.
// Remove, a second placement, losing the wall, closing the card, the chip at every stop and Keep Model On Switch do what the brief says; nothing is left behind, every load given back.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardPlaceInArSceneTests : SearchSceneFixture
    {
        private const float HeightToleranceMetres = 0.005f;
        private const string Arch = "default:azulejo_arch";

        private PoiCardSheetView Sheet => Card.Sheet;
        private ArPlacementService Placement => Card.ArPlacementService;
        private Transform WallFrame => Session.MarkerSpawnRoot;
        private POIData Lamp => FindHost.Of(Session).SearchPois.First(p => p.id == "lamp");
        private BlockInstanceData LampBlock => Lamp.card.blocks.First(b => b.key == "block_62");

        private IEnumerator OpenFull(string poiId)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
        }

        private PlaceInArBlockView View(string blockKey = "block_62")
        {
            var view = Sheet.Stack.BoundViews.OfType<PlaceInArBlockView>().FirstOrDefault(v => v.BlockKey == blockKey);
            if (view == null)
            {
                var skipped = BlockStackBuilder.Build(Lamp, CardHost.Of(Session).CardSettings, BlockRegistry.Shared, FindHost.Of(Session).SearchPois).Skipped;
                Assert.Fail("precondition: The Lamp's card shows " + blockKey + "; shown " + Card.ShownPoiId + " with " + Sheet.Stack.BoundViews.Count +
                    " views, place_in_ar views [" + string.Join(",", Sheet.Stack.BoundViews.OfType<PlaceInArBlockView>().Select(v => v.BlockKey)) + "], skipped [" +
                    string.Join(",", skipped.Select(k => k.Instance.key + ":" + k.Reason + ":" + k.FieldKey)) + "]");
            }
            return view;
        }

        private IEnumerator ScrollAndTap(VisualElement target)
        {
            yield return CardTestInput.TapInReach(Sheet, target);
            yield return CardTestInput.Settle();
        }

        private string WhatTheXsCentreHits()
        {
            var x = Sheet.CloseButton;
            var picked = x.panel.Pick(x.worldBound.center);
            string chain = "";
            for (var e = picked; e != null && chain.Length < 200; e = e.parent) chain += (e.name.Length > 0 ? e.name : e.GetType().Name) + " < ";
            return "X " + x.worldBound + ", stop " + Sheet.Stop + ", the finger lands on " + chain;
        }

        private static void SetField(BlockInstanceData block, string key, string value = null, float? number = null)
        {
            block.fields.RemoveAll(f => f.key == key);
            if (value != null) block.fields.Add(new BlockFieldValue { key = key, value = value });
            if (number.HasValue) block.fields.Add(new BlockFieldValue { key = key, number = number.Value });
        }

        private static Bounds WorldBox(WorldPiece piece)
        {
            var renderers = piece.Model.Renderers;
            var box = renderers[0].bounds;
            foreach (var r in renderers) box.Encapsulate(r.bounds);
            return box;
        }

        private static System.Collections.Generic.IEnumerable<WorldPiece> Pieces() =>
            Object.FindObjectsByType<WorldPiece>(FindObjectsSortMode.None).Where(p => p.Item?.Owner == ArPlacementService.Owner);

        private int PlacedInTheWorld() => Pieces().Count(p => !p.Returning);

        private static IEnumerator UntilGone(float cap = 4f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (Pieces().Any() && Time.realtimeSinceStartup - t0 < cap) yield return null;
        }

        private static IEnumerator UntilLanded(WorldPiece piece, float cap = 4f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (piece != null && (piece.Flying || piece.SeenRect.width <= 0f) && Time.realtimeSinceStartup - t0 < cap) yield return null;
        }

        private void LookAtTheModel() => Cam.transform.LookAt(WorldBox(Placement.Placed).center);

        [UnityTest]
        public IEnumerator TheLamp_ARealTapLaysTheArchAtItsPlace_FloatingOverItsRing_AtTheHeightEveryScalePromises_AndTheCardDropsToPeek()
        {
            Assert.IsTrue(Session.GetComponent<MockLocalizationProvider>().IsLocalised, "precondition: the mock has localised the wall");
            Assert.IsTrue(POIPositionResolver.TryResolvePosition(Lamp, out var lampPosition, logErrors: false));
            Assert.IsTrue(Session.MarkerStyle.Levels.TryResolveByKey(Lamp.hierarchy_level_key, out var level), "precondition: The Lamp's level is known");
            float markerDiameter = level.SizeCm / 100f;
            float wallScale = WallFrame.lossyScale.x;

            foreach (var scale in new[] { ArPlacementRule.ScaleRealSize, ArPlacementRule.ScaleHeightCm, ArPlacementRule.ScaleMarkerMultiple })
            {
                Placement.Remove();
                SetField(LampBlock, BuiltInBlocks.PlaceInArScaleField, value: scale == ArPlacementRule.ScaleRealSize ? null : scale);
                SetField(LampBlock, BuiltInBlocks.PlaceInArHeightField, number: 40f);
                SetField(LampBlock, BuiltInBlocks.PlaceInArMultipleField, number: 4f);
                SetField(LampBlock, BuiltInBlocks.PlaceInArOffsetField, number: 25f);
                yield return OpenFull("lamp");
                Card.Rebind();
                yield return CardTestInput.Settle();
                var view = View();
                Assert.IsTrue(view.Button.enabledInHierarchy, scale + ": localised, the button works");
                Assert.AreEqual("See it here in 3D", view.ButtonLabel.text);

                yield return ScrollAndTap(view.Button);
                var piece = Placement.Placed;
                Assert.IsNotNull(piece, scale + ": a real tap laid the arch");
                Assert.AreEqual("Remove from room", view.ButtonLabel.text, scale + ": placed: the same button now removes");
                Assert.IsNotNull(piece.Model, scale + ": the container's 3D body (Object3DContent)");
                Assert.IsNull(piece.Body, scale + ": no picture quad, so no frame");
                Assert.AreEqual(WorldVerb.Float, piece.Verb, scale + ": it floats");
                CollectionAssert.Contains(WorldLayer.Of(Session).Place("lamp").Pieces.ToList(), piece, scale + ": one of The Lamp's laid pieces");
                Assert.AreEqual(Arch, Placement.Current.ModelPath);
                Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, scale + ": the card dropped to its peek");
                Assert.IsTrue(Sheet.IsOpen);
                yield return UntilLanded(piece);
                Assert.IsTrue(!piece.Flying && piece.SeenRect.width > 0f, scale + ": landed, free in front of the wall");
                yield return new WaitForSecondsRealtime(1f);
                Assert.IsTrue(piece.Model.RingShown, scale + ": floating over its ring");
                Assert.AreEqual(25f, piece.Item.World.depth, scale + ": Offset From Wall is the item's world depth");
                Assert.GreaterOrEqual(piece.WallCm, 24.5f, scale + ": the container seats it 25 cm out (its arrangement layer over that), was " + piece.WallCm);

                var box = WorldBox(piece);
                var lampWorld = WallFrame.TransformPoint(lampPosition);
                Assert.Less(Vector3.Distance(Cam.transform.position, box.center), Vector3.Distance(Cam.transform.position, lampWorld), scale + ": on the camera's side of the wall");
                float own = piece.Model.Box.size.y;
                float promised = scale == ArPlacementRule.ScaleHeightCm ? 0.40f : scale == ArPlacementRule.ScaleMarkerMultiple ? 4f * markerDiameter * wallScale : own;
                Assert.AreEqual(promised, own * piece.Item.ModelScale, HeightToleranceMetres, scale + ": the height the Scale promises");
                Assert.LessOrEqual(box.size.y, promised + HeightToleranceMetres, scale + ": drawn at most that tall (a free float fits the free area)");

                LookAtTheModel();
                yield return CardTestInput.Settle(0.2f);
                yield return Capture("PlaceInAr_Lamp_" + scale);
            }
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
            Assert.IsNull(Placement.Placed, "closing the card removed it");
        }

        [UnityTest]
        public IEnumerator TheLamp_ThePlacedArchShowsInTheGameView_RemoveTakesItAway_ASecondReplacesIt_LosingTheWallDisables_ClosingLeavesNothing()
        {
            yield return OpenFull("lamp");
            yield return ScrollAndTap(View().Button);
            var model = Placement.Placed;
            Assert.IsNotNull(model, "a real tap placed the arch");
            yield return UntilLanded(model);

            LookAtTheModel();
            yield return CardTestInput.Settle(0.2f);
            var centre = Cam.WorldToScreenPoint(WorldBox(model).center);
            Assert.Greater(centre.z, 0f, "in front of the camera");
            float cardTop = Screen.height - Sheet.TargetHeight * Screen.height / Sheet.Layer.layout.height;
            Assert.Less(Screen.height - centre.y, cardTop, "above the peek card: the visitor sees it");
            var screenBox = ScreenBoxOf(WorldBox(model));
            Texture2D withModel = null, without = null;
            yield return Grab(t => withModel = t);
            yield return Capture("PlaceInAr_Lamp_Peek_GameView");
            model.Model.Body.SetActive(false);
            yield return Grab(t => without = t);
            model.Model.Body.SetActive(true);
            float changed = ChangedShare(withModel, without, screenBox, Screen.height - cardTop);
            Object.Destroy(withModel);
            Object.Destroy(without);
            Assert.GreaterOrEqual(changed, 0.2f, "the arch is drawn where it stands: " + changed.ToString("P0") + " of its screen box (" + screenBox + ") changes without it");

            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var view = View();
            Assert.IsTrue(view.IsPlaced, "re-opening keeps it placed");
            Assert.AreEqual("Remove from room", view.ButtonLabel.text, "the button removes");
            Sheet.Stack.Scroll.ScrollTo(view.Button);
            yield return CardTestInput.Settle(0.2f);
            yield return Capture("PlaceInAr_Lamp_PlacedButton");
            yield return ScrollAndTap(view.Button);
            Assert.IsNull(Placement.Placed, "Remove took it away");
            Assert.AreEqual(0, PlacedInTheWorld(), "nothing in the world");
            Assert.IsFalse(view.IsPlaced, "the first state is back");
            Assert.AreEqual("See it here in 3D", view.ButtonLabel.text);

            var second = new BlockInstanceData { key = "block_62b", kind = BuiltInBlocks.PlaceInArKind, variant = BuiltInBlocks.PlaceInArButton };
            second.fields.Add(new BlockFieldValue { key = BuiltInBlocks.PlaceInArModelField, asset = Arch });
            second.fields.Add(new BlockFieldValue { key = BuiltInBlocks.PlaceInArScaleField, value = ArPlacementRule.ScaleHeightCm });
            Lamp.card.blocks.Add(second);
            try
            {
                Card.Rebind();
                yield return CardTestInput.Settle();
                yield return ScrollAndTap(View().Button);
                var first = Placement.Placed;
                Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.Settle();
                yield return ScrollAndTap(View("block_62b").Button);
                Assert.IsTrue(first == null || first.Returning, "the first piece flies home");
                Assert.IsTrue(Placement.IsPlaced("lamp", "block_62b"));
                Assert.IsFalse(Placement.IsPlaced("lamp", "block_62"));
                Assert.AreEqual(1, PlacedInTheWorld(), "ONE model in the world");
                Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.Settle();
                Assert.AreEqual("See it here in 3D", View().ButtonLabel.text, "only the block that placed it reads Remove from room");
                Assert.AreEqual("Remove from room", View("block_62b").ButtonLabel.text);

                var tracker = Session.GetComponent<MockLocalizationProvider>();
                tracker.LoseTracking();
                yield return CardTestInput.Settle();
                Assert.IsFalse(View().Button.enabledInHierarchy, "not localised: disabled");
                Assert.IsTrue(CardTestInput.IsShown(View().Note, View().Root), "...with the line why");
                Assert.AreEqual("Point the camera at the wall first, then place it.", View().Note.text);
                Sheet.Stack.Scroll.ScrollTo(View().Note);
                yield return CardTestInput.Settle(0.2f);
                yield return Capture("PlaceInAr_Lamp_NotLocalised");
                tracker.Relocalise();
                yield return CardTestInput.Settle();
                Assert.IsTrue(View().Button.enabledInHierarchy, "the wall found again");

                yield return CardTestInput.Tap(Sheet.CloseButton.panel, Sheet.CloseButton.worldBound.center);
                yield return CardTestInput.Settle();
                Assert.IsFalse(Sheet.IsOpen, "the card closed (" + WhatTheXsCentreHits() + ")");
                Assert.IsNull(Placement.Placed, "closing the card removed the model");
                Assert.AreEqual(0, PlacedInTheWorld(), "nothing left in the world");
                yield return UntilGone();
                Assert.IsFalse(Pieces().Any(), "the piece flew home and went");
                Assert.AreEqual(0, Card.Media.RefCount(Arch), "every load of the arch given back");
            }
            finally { Lamp.card.blocks.Remove(second); }
        }

        [Category("CardSmoke")]
        [UnityTest]
        public IEnumerator WithAModelPlaced_AtEveryStop_AFingerOnTheXOrSettingsLandsOnThatMark_NeverOnTheChip()
        {
            yield return OpenFull("lamp");
            yield return ScrollAndTap(View().Button);
            Assert.IsNotNull(Placement.Placed, "precondition: a real tap placed the arch");
            foreach (var stop in new[] { SheetStopRule.Stop.Peek, SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
            {
                Sheet.SetStop(stop);
                yield return CardTestInput.Settle();
                if (stop == SheetStopRule.Stop.Peek && Card.PeekIsTheMini)
                {
                    Assert.AreEqual(DisplayStyle.None, Sheet.Root.resolvedStyle.display, "at Peek the Mini holds the stop: no card drawn");
                    continue;
                }
                Assert.IsTrue(Sheet.Floating.Chip.IsShown, "precondition: the placed-model chip shows at " + stop);
                foreach (var mark in new VisualElement[] { Sheet.CloseButton })
                {
                    var picked = mark.panel.Pick(mark.worldBound.center);
                    string chain = "";
                    for (var e = picked; e != null && chain.Length < 200; e = e.parent) chain += (e.name.Length > 0 ? e.name : e.GetType().Name) + " < ";
                    Assert.IsTrue(picked != null && (picked == mark || mark.Contains(picked)),
                        stop + ": a finger on " + mark.name + "'s centre lands on it, not on " + chain + " (chip " + Sheet.Floating.Chip.Root.worldBound + ")");
                }
                var chip = Sheet.Floating.Chip.Root.worldBound;
                Assert.IsFalse(chip.Overlaps(Sheet.CloseButton.worldBound),
                    stop + ": the chip " + chip + " clear of the chrome row's buttons");
                Rect words = Sheet.Floating.Chip.Words.worldBound, remove = Sheet.Floating.Chip.RemoveButton.worldBound;
                Assert.GreaterOrEqual(remove.xMin, words.xMax - 0.5f, stop + ": Remove beside the words (" + remove + " / " + words + "), never under them");
                Assert.Less(Mathf.Abs(remove.center.y - words.center.y), words.height / 2f, stop + ": on the chip's line");
            }
            yield return Capture("PlaceInAr_Lamp_ChipAtFull");
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle();
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return CardTestInput.Settle();
                yield return RoundPrint("U-CL-CARD-WORLD/prints", "chip_" + style + "_" + mode);
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            Placement.Remove();
            yield return CardTestInput.Settle();
        }

[UnityTest, Explicit("prints")]
        public IEnumerator Prints_ChipAtHalf_AndMidRise([Values("before", "after")] string phase)
        {
            yield return OpenFull("lamp");
            yield return ScrollAndTap(View().Button);
            Assert.IsNotNull(Placement.Placed, "precondition: a real tap placed the arch");
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                Sheet.SetStop(SheetStopRule.Stop.Half);
                yield return CardTestInput.Settle();
                Debug.Log("[U-CL-CARD-3-C] chip " + Sheet.Floating.Chip.IsShown + " slot " + Sheet.Floating.Root.worldBound + " sheet " + Sheet.Root.worldBound);
                yield return RoundPrint("U-CL-CARD-3-C/raw", phase + "_chip_half_" + style + "_" + mode);
            }
            Sheet.SetStop(SheetStopRule.Stop.Full);
            for (int i = 0; i < 6; i++) yield return null;
            Debug.Log("[U-CL-CARD-3-C] mid-rise slot " + Sheet.Floating.Root.worldBound + " sheet " + Sheet.Root.worldBound);
            yield return RoundPrint("U-CL-CARD-3-C/raw", phase + "_chip_midrise_playful_dark");
            yield return CardTestInput.Settle();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            Placement.Remove();
            yield return CardTestInput.Settle();
        }

        private const string Scan = "models/146267-LivingRoom2-tex.glb";
        private const string ScanBlockKey = "block_62c";

        private BlockInstanceData AddScanBlock()
        {
            var block = new BlockInstanceData { key = ScanBlockKey, kind = BuiltInBlocks.PlaceInArKind, variant = BuiltInBlocks.PlaceInArButton };
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.PlaceInArModelField, asset = Scan });
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.PlaceInArScaleField, value = ArPlacementRule.ScaleHeightCm });
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.PlaceInArHeightField, number = 40f });
            Lamp.card.blocks.Add(block);
            return block;
        }

        private IEnumerator PlaceThenSwitchPoint(string blockKey, System.Action<string> switched)
        {
            yield return OpenFull("lamp");
            yield return ScrollAndTap(View(blockKey).Button);
            Assert.IsTrue(Placement.IsPlaced("lamp", blockKey), "precondition: a real tap placed " + blockKey);
            Assert.AreEqual(1, PlacedInTheWorld(), "precondition: one model in the world");
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var neighbours = Sheet.Stack.BoundViews.OfType<ShowOnWallBlockView>().First(v => v.Neighbours.Count > 0);
            string target = neighbours.Neighbours[0].PoiId;
            Assert.AreNotEqual("lamp", target, "precondition: the neighbour is another point");
            yield return ScrollAndTap(neighbours.Neighbours[0].Button);
            Assert.AreEqual(target, SelectionEventBus.CurrentPoiId, "a real tap selected another point");
            Assert.AreEqual(target, Card.ShownPoiId, "the card moved to it");
            switched(target);
        }

        private static void SetFlag(BlockInstanceData block, string key, bool value)
        {
            block.fields.RemoveAll(f => f.key == key);
            block.fields.Add(new BlockFieldValue { key = key, flag = value });
        }

        private void SetWallKeepDefault(bool on)
        {
            var row = CardHost.Of(Session).CardSettings.kinds.Find(k => k.kind == BuiltInBlocks.PlaceInArKind);
            if (row == null) CardHost.Of(Session).CardSettings.kinds.Add(row = new BlockKindSetting { kind = BuiltInBlocks.PlaceInArKind });
            row.field_defaults.RemoveAll(d => d.key == BuiltInBlocks.PlaceInArKeepOnSwitchField);
            row.field_defaults.Add(new BlockFieldDefault { key = BuiltInBlocks.PlaceInArKeepOnSwitchField, value = on ? BlockLibraryRule.FlagTrue : BlockLibraryRule.FlagFalse });
        }

        [UnityTest]
        public IEnumerator KeepModelOnSwitch_Off_ARealTapOnAnotherPoint_RemovesTheModel_NothingLeaksAndTheFirstStateIsBack()
        {
            var keep = BuiltInBlocks.PlaceInAr.Field(BuiltInBlocks.PlaceInArKeepOnSwitchField);
            Assert.IsFalse(BlockLibraryRule.Flag(CardHost.Of(Session).CardSettings, BuiltInBlocks.PlaceInAr, keep, new BlockFieldReader(LampBlock, WordAt.Author)),
                "precondition: The Lamp's block and the shipped wall leave it off");
            var scan = AddScanBlock();
            try
            {
                Card.Rebind();
                yield return CardTestInput.Settle();
                string target = null;
                yield return PlaceThenSwitchPoint(ScanBlockKey, t => target = t);
                Assert.IsNull(Placement.Placed, "the model went with the point it was placed for (now showing " + target + ")");
                Assert.AreEqual(0, PlacedInTheWorld(), "nothing stands in the world");
                yield return UntilGone();
                Assert.AreEqual(0, Card.Media.RefCount(Scan), "its load was given back: no leak");
                Assert.IsTrue(Sheet.IsOpen, "the other point's card is open");

                SelectionEventBus.Select("lamp");
                yield return CardTestInput.Settle();
                Assert.AreEqual("See it here in 3D", View(ScanBlockKey).ButtonLabel.text, "the first state is back on The Lamp's card");
                Assert.IsFalse(View(ScanBlockKey).IsPlaced);
            }
            finally { Lamp.card.blocks.Remove(scan); }
        }

        [UnityTest]
        public IEnumerator KeepModelOnSwitch_OnInTheBlockLibrary_TheModelSurvivesAnotherPointAndAClosedCard_UntilARealTapOnRemoveFromRoom()
        {
            SetWallKeepDefault(true);
            var scan = AddScanBlock();
            try
            {
                Card.Rebind();
                yield return CardTestInput.Settle();
                string target = null;
                yield return PlaceThenSwitchPoint(ScanBlockKey, t => target = t);
                Assert.IsTrue(Placement.IsPlaced("lamp", ScanBlockKey), "kept through another point (now showing " + target + ")");
                Assert.AreEqual(1, PlacedInTheWorld(), "still ONE model in the world");
                Assert.AreEqual(1, Card.Media.RefCount(Scan), "its load is still held, once");

                yield return CardTestInput.Tap(Sheet.CloseButton.panel, Sheet.CloseButton.worldBound.center);
                yield return CardTestInput.Settle();
                Assert.IsFalse(Sheet.IsOpen, "the card closed (" + WhatTheXsCentreHits() + ")");
                Assert.IsTrue(Placement.IsPlaced("lamp", ScanBlockKey), "kept through a closed card");
                Assert.AreEqual(1, PlacedInTheWorld());

                yield return OpenFull("lamp");
                Assert.AreEqual("Remove from room", View(ScanBlockKey).ButtonLabel.text, "the kept model is this block's: its button removes it");
                Assert.AreEqual("See it here in 3D", View().ButtonLabel.text, "the Lamp's other Place In AR block still places");
                yield return ScrollAndTap(View(ScanBlockKey).Button);
                Assert.IsNull(Placement.Placed, "Remove took it away");
                Assert.AreEqual(0, PlacedInTheWorld());
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle();
                yield return UntilGone();
                Assert.AreEqual(0, Card.Media.RefCount(Scan), "every load given back, the placed model's included");
            }
            finally { Lamp.card.blocks.Remove(scan); }
        }

        [UnityTest]
        public IEnumerator KeepModelOnSwitch_TheBlocksOwnTickWinsOverTheLibrarysDefault_InBothDirections()
        {
            string target = null;
            SetWallKeepDefault(true);
            SetFlag(LampBlock, BuiltInBlocks.PlaceInArKeepOnSwitchField, false);
            yield return PlaceThenSwitchPoint("block_62", t => target = t);
            Assert.IsNull(Placement.Placed, "the block's own off wins: the arch went");
            Assert.AreEqual(0, PlacedInTheWorld());
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();

            SetWallKeepDefault(false);
            SetFlag(LampBlock, BuiltInBlocks.PlaceInArKeepOnSwitchField, true);
            yield return PlaceThenSwitchPoint("block_62", t => target = t);
            Assert.IsTrue(Placement.IsPlaced("lamp", "block_62"), "the block's own tick wins: the arch stays (now showing " + target + ")");
            Assert.AreEqual(1, PlacedInTheWorld());
            Placement.Remove();
            yield return CardTestInput.Settle();
            Assert.AreEqual(0, PlacedInTheWorld(), "Remove takes a kept arch away");
        }

        [UnityTest]
        public IEnumerator TheLamp_Placed_TheButtonReadsRemoveFromRoom_AStatusLineShows_TheCardScrollsToTheTopAtPeek_RemoveBringsTheFirstStateBack_InEnglishAndPortuguese()
        {
            foreach (string language in new[] { "en", "pt" })
            {
                SelectionEventBus.Clear();
                Session.Config.langs = WallLanguageRule.Of(language, "en");
                yield return OpenFull("lamp");
                var strings = new CardStrings(AppWords.Table.WithWall(CardHost.Of(Session).CardSettings.strings), language, AppWords.Audience);
                string placeWords = strings.Get(CardStrings.Keys.PlaceInArButton), removeWords = strings.Get(CardStrings.Keys.PlaceInArRemove), placedLine = strings.Get(CardStrings.Keys.PlaceInArPlaced);
                if (language == "en")
                {
                    Assert.AreEqual("See it here in 3D", placeWords);
                    Assert.AreEqual("Remove from room", removeWords);
                    Assert.AreEqual("Placed by the wall", placedLine);
                }
                else
                {
                    StringAssert.Contains("\u00E0", placedLine, "Portuguese keeps its accent: Colocado junto \u00E0 parede");
                    Assert.AreNotEqual("Remove from room", removeWords, "the Portuguese card has its own words");
                }

                var view = View();
                Assert.AreEqual(placeWords, view.ButtonLabel.text, language + ": the first state");
                Assert.IsFalse(CardTestInput.IsShown(view.Note, view.Root), language + ": no line while nothing stands");

                yield return CardTestInput.IntoReach(Sheet, view.Button);
                float scrolledBefore = Sheet.Stack.Scroll.scrollOffset.y;
                Assert.Greater(scrolledBefore, 1000f, language + ": precondition: the stack is scrolled far down (" + scrolledBefore + ")");
                yield return CardTestInput.Tap(view.Button.panel, view.Button.worldBound.center);
                yield return CardTestInput.Settle(0.3f);
                Assert.IsNotNull(Placement.Placed, language + ": a real tap placed the arch");
                Assert.IsTrue(view.IsPlaced);
                Assert.AreEqual(removeWords, view.ButtonLabel.text, language + ": the same button now reads Remove from room");
                Assert.IsTrue(CardTestInput.IsShown(view.Note, view.Root), language + ": the status line shows");
                Assert.AreEqual(placedLine, view.Note.text);
                Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, language + ": the card lowered to its peek");
                Assert.AreEqual(0f, Sheet.Stack.Scroll.scrollOffset.y, 0.5f, language + ": scrolled to the top first (was " + scrolledBefore + ")");
                yield return Capture("PlaceInAr_Lamp_PlacedPeek_" + language);

                Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.Settle();
                yield return CardTestInput.IntoReach(Sheet, view.Button);
                Assert.IsTrue(CardTestInput.IsShown(view.Note, view.Root), language + ": the line is there again at Full");
                yield return Capture("PlaceInAr_Lamp_PlacedFull_" + language);
                yield return CardTestInput.Tap(view.Button.panel, view.Button.worldBound.center);
                yield return CardTestInput.Settle();
                Assert.IsNull(Placement.Placed, language + ": Remove took it away");
                Assert.AreEqual(0, PlacedInTheWorld(), language + ": nothing in the world");
                Assert.IsFalse(view.IsPlaced);
                Assert.AreEqual(placeWords, view.ButtonLabel.text, language + ": the first state is back");
                Assert.IsFalse(CardTestInput.IsShown(view.Note, view.Root), language + ": the status line is gone");
                Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, language + ": Remove does not move the card");
            }
        }

        private static IEnumerator Grab(System.Action<Texture2D> got)
        {
            yield return new WaitForEndOfFrame();
            got(ScreenCapture.CaptureScreenshotAsTexture());
        }

        private Rect ScreenBoxOf(Bounds box)
        {
            float xMin = float.MaxValue, yMin = float.MaxValue, xMax = float.MinValue, yMax = float.MinValue;
            for (int corner = 0; corner < 8; corner++)
            {
                var p = box.center + Vector3.Scale(box.extents, new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1));
                var s = Cam.WorldToScreenPoint(p);
                xMin = Mathf.Min(xMin, s.x); xMax = Mathf.Max(xMax, s.x); yMin = Mathf.Min(yMin, s.y); yMax = Mathf.Max(yMax, s.y);
            }
            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        private static float ChangedShare(Texture2D a, Texture2D b, Rect box, float floorY)
        {
            int changed = 0, seen = 0;
            for (int i = 0; i < 12; i++)
                for (int j = 0; j < 12; j++)
                {
                    int x = Mathf.RoundToInt(Mathf.Lerp(box.xMin, box.xMax, (i + 0.5f) / 12f));
                    int y = Mathf.RoundToInt(Mathf.Lerp(box.yMin, box.yMax, (j + 0.5f) / 12f));
                    if (x < 0 || y < floorY || x >= a.width || y >= a.height) continue;
                    seen++;
                    Color ca = a.GetPixel(x, y), cb = b.GetPixel(x, y);
                    if (Mathf.Abs(ca.r - cb.r) + Mathf.Abs(ca.g - cb.g) + Mathf.Abs(ca.b - cb.b) > 0.1f) changed++;
                }
            Assert.Greater(seen, 20, "precondition: most of the arch's screen box is on screen above the card");
            return changed / (float)seen;
        }
    }
}
