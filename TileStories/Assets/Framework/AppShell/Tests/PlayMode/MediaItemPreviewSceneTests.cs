using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The 3D and 360 item pages on the real LivingRoom (U-MD8b).
    // Real drag, wheel pinch, double tap, Parts tap, Tour, points, path, gyro, Step in; prints for the sheets.
    [Category("AppShell")]
    [Category("Media")]
    public class MediaItemPreviewSceneTests : SearchSceneFixture
    {
        private const string Folder = "U-MD8b/prints", Place = "painting", PartsFile = "test:arch_parts", ArchFile = "test:arch", RoomFile = "test:room";
        private const string StockArch = "TileStories/CardMedia/models/azulejo_arch";
        private const string StockRoom = "TileStories/CardMedia/panoramas/tiled_room_360";
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private VisualElement Page => Screens.PagesLayer.Q("md-item");
        private MediaItemPage ItemPage => MediaPageMount.Current?.Page;
        private ModelPiece Model => ItemPage?.Model;
        private PanoramaPiece Pano => ItemPage?.Panorama;
        private string _suffix = "";
        private GameObject _template;
        private MediaPreviewService _realPreview;

        private sealed class PartsSource : IMediaSource
        {
            private readonly IMediaSource _real;
            private readonly GameObject _model;
            public PartsSource(IMediaSource real, GameObject model) { _real = real; _model = model; }
            public T Load<T>(string path) where T : Object =>
                path == PartsFile ? _model as T : path == ArchFile ? Resources.Load<GameObject>(StockArch) as T
                : path == RoomFile ? Resources.Load<Texture2D>(StockRoom) as T : _real?.Load<T>(path);
            public void Release(string path) { if (path != PartsFile && path != ArchFile && path != RoomFile) _real?.Release(path); }
        }

        private static GameObject ArchParts()
        {
            var root = new GameObject("arch_parts");
            root.transform.position = new Vector3(0f, -5000f, 0f);
            void Box(string name, Vector3 centre, Vector3 size)
            {
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(box.GetComponent<Collider>());
                box.name = name;
                box.transform.SetParent(root.transform, false);
                box.transform.localPosition = centre;
                box.transform.localScale = size;
            }
            Box("step", new Vector3(0f, 0.05f, 0f), new Vector3(1.56f, 0.1f, 0.44f));
            Box("pillar_left", new Vector3(-0.525f, 0.6f, 0f), new Vector3(0.25f, 1.0f, 0.3f));
            Box("pillar_right", new Vector3(0.525f, 0.6f, 0f), new Vector3(0.25f, 1.0f, 0.3f));
            Box("lintel", new Vector3(0f, 1.25f, 0f), new Vector3(1.3f, 0.3f, 0.3f));
            Box("keystone", new Vector3(0f, 1.47f, 0f), new Vector3(0.14f, 0.14f, 0.34f));
            var material = Resources.Load<GameObject>(StockArch)?.GetComponentInChildren<Renderer>()?.sharedMaterial;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>())
            {
                if (material != null) r.sharedMaterial = material;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            return root;
        }

        private static List<ScopeCell> En(string words) => new List<ScopeCell> { new ScopeCell("en", words) };

        private static MediaPart Part(string id, string name, string text, string node, string when = "", string opens = "") =>
            new MediaPart { id = id, name = En(name), text = En(text), nodes = node.Split(',').ToList(), opens = opens,
                when = when == "" ? new List<TimeTag>() : new List<TimeTag> { new TimeTag { from = when, to = when } } };

        private static MediaRecord Model3D(string id, string file, string name)
        {
            var r = new MediaRecord
            {
                id = id, kind = MediaRecordKinds.Model, file = file, name = name,
                when = new List<TimeTag> { new TimeTag { from = "c. 1700", to = "c. 1700" } },
                caption = En("The Ribeira Palace. Turn it with one finger; pinch to see it closer. Four points tell what each part was."),
                credit = En("Reconstruction \u00b7 TileStories, 2026"),
                world = new MediaWorld { verb = MediaWorldVerbs.Fit },
            };
            r.model.entry_view = new MediaView { has_view = true, yaw = 158f, pitch = 14f, zoom = 1f };
            r.model.parts = new List<MediaPart>
            {
                Part("p_step", "The quay step", "Where the boats tied up below the palace.", "step"),
                Part("p_pillars", "The tiled pillars", "Blue and white tiles from Lisbon's own kilns.", "pillar_left,pillar_right", "1580s"),
                Part("p_lintel", "The arch", "The gate the king rode through to the river.", "lintel", "", "m:m_procession"),
                Part("p_key", "The keystone", "The blue stone that holds the arch.", "keystone"),
            };
            r.model.points = new List<MediaPoint>
            {
                new MediaPoint { id = "p3d001", name = En("The gate's tiles"), text = En("Painted in Lisbon around 1700."), at = new[] { 0.525f, 0.85f, 0.16f } },
                new MediaPoint { id = "p3d002", name = En("The keystone"), text = En("It holds the whole arch."), part = "p_key", opens = "m:m_procession" },
            };
            if (_pointOnTheArch) r.model.points[1] = new MediaPoint { id = "p3d002", name = En("The arch"), text = En("The gate the king rode through to the river."), part = "p_lintel" };
            r.model.tour.stops = new List<MediaTourStop>
            {
                new MediaTourStop { part = "p_step", view = new MediaView { has_view = true, yaw = 0f, pitch = 10f, zoom = 1f } },
                new MediaTourStop { part = "p_pillars", view = new MediaView { has_view = true, yaw = 40f, pitch = 5f, zoom = 1.2f } },
                new MediaTourStop { part = "p_lintel", view = new MediaView { has_view = true, yaw = -30f, pitch = 15f, zoom = 1.1f } },
                new MediaTourStop { part = "p_key", view = new MediaView { has_view = true, yaw = 0f, pitch = 25f, zoom = 1.6f } },
            };
            return r;
        }

        private static bool _pointOnTheArch;

        private static readonly string[] Rooms = { "m_room", "m_chapel", "m_hall", "m_stair", "m_gallery" };

        private static MediaRecord Room(string id, int order)
        {
            string name = id == "m_room" ? "The tiled room" : id == "m_chapel" ? "Chapel" : "Room " + order;
            var r = new MediaRecord
            {
                id = id, kind = MediaRecordKinds.Panorama, file = RoomFile, name = name,
                when = new List<TimeTag> { new TimeTag { from = "c. 1700", to = "c. 1700" } },
                caption = En("Where the king received ambassadors. Turn the phone to look around."),
                credit = En("Reconstruction \u00b7 TileStories, 2026"),
                world = new MediaWorld { verb = MediaWorldVerbs.Fit },
                panorama = new MediaPanorama { name = En(name), group = En("Upper floor"), order = order, north = 30f,
                    entry_view = new MediaView { has_view = true, yaw = 0f, pitch = 0f, zoom = 1f } },
            };
            if (id == "m_room")
                r.panorama.points = new List<MediaPoint>
                {
                    new MediaPoint { id = "p36001", name = En("The throne's door"), text = En("Where the king came in."), yaw = -25f, pitch = 4f },
                    new MediaPoint { id = "p36002", name = En("Chapel"), text = En("The next room."), yaw = 14f, pitch = -2f, opens = "m:m_chapel" },
                };
            return r;
        }

        private static List<MediaRecord> Records()
        {
            var procession = new MediaRecord { id = "m_procession", kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "The royal procession" };
            var square = new MediaRecord { id = "m_square", kind = MediaRecordKinds.Picture, file = "images/paco_gallery_2.jpg", name = "The square" };
            var anims = Enumerable.Range(1, 2).Select(i => new MediaRecord { id = "m_anim_" + i, kind = MediaRecordKinds.Animation,
                animation = new MediaAnimation { @base = new MediaAnimationBase { m = "m:m_arch" } } });
            return new List<MediaRecord> { procession, square, Model3D("m_arch", ArchFile, "The palace in 3D"),
                Model3D("m_arch_parts", PartsFile, "The palace in parts") }.Concat(Rooms.Select((id, i) => Room(id, i + 1))).Concat(anims).ToList();
        }

        [UnitySetUp]
        public IEnumerator UsePartsModel()
        {
            for (int i = 0; i < 120 && (Session.Config == null || Screens == null || Card == null); i++) yield return null;
            _template = ArchParts();
            _template.layer = LayerMask.NameToLayer("CardPreview");
            foreach (Transform t in _template.transform) t.gameObject.layer = _template.layer;
            var owners = (CardOwners)typeof(PoiCardHost).GetField("_owners", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Card);
            _realPreview = owners.Preview;
            var card = Card;
            owners.UsePreview(new MediaPreviewService(card.GetComponent<MediaPreviewStage>(), () => new PartsSource(card.Media, _template)));
        }

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            CardHost.Of(Session)?.UseMedia(null);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            var owners = (CardOwners)typeof(PoiCardHost).GetField("_owners", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Card);
            if (_realPreview != null) owners.UsePreview(_realPreview);
            if (_template != null) Object.Destroy(_template);
            yield return null;
        }

        private IEnumerator Open(string item, bool path = false)
        {
            var records = Records();
            Media.UseRecords(records);
            var set = new MediaSet(MediaSet.PlacePrefix + Place, records.Where(r => r.kind != MediaRecordKinds.Animation).ToList());
            if (path)
            {
                SelectionEventBus.Select(Place);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                Media.Open(set, "", new MediaOrigin("poi:" + Place));
            }
            Media.Open(set, item, new MediaOrigin("poi:" + Place));
            yield return Drawn();
        }

        private IEnumerator Drawn()
        {
            for (int i = 0; i < 60 && !(Model != null && Model.ShowsModel) && !(Pano != null && Pano.ShowsPanorama); i++) yield return null;
            yield return Frames(4);
            Assert.IsNotNull(Page, "the item page is mounted");
            Assert.IsTrue(Model != null && Model.ShowsModel || Pano != null && Pano.ShowsPanorama, "the one preview owner drew the 3D or the 360");
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static Vector2 Middle(VisualElement e) => e.worldBound.center;

        private Vector2 SpotAt(Vector3 at)
        {
            var spot = Model.Slot.Parts.PlaceAt(Model.State, at);
            Assert.IsNotNull(spot, at + " is in front of the camera");
            var box = Model.Root.worldBound;
            return new Vector2(box.x + spot.Value.x * box.width, box.y + spot.Value.y * box.height);
        }

        private Vector2 PartAt(string id)
        {
            var part = Model.Parts.First(p => p.id == id);
            var at = Model.Slot.Parts.Place(Model.State, path => PartsOverlayRule.PartOf(Model.Parts, path) == part);
            Assert.IsNotNull(at, id + " is in front of the camera");
            var box = Model.Root.worldBound;
            return new Vector2(box.x + at.Value.x * box.width, box.y + at.Value.y * box.height);
        }

        [UnityTest]
        public IEnumerator ADragTurnsTheModel_NeverTheItem_TheWheelZooms_ADoubleTapIsTheEntryView()
        {
            yield return Open("m_arch");
            Assert.AreEqual(DisplayStyle.Flex, Model.Hint.resolvedStyle.display, "\u00abDrag to turn\u00bb on the stage");
            Assert.AreEqual(TsIcons.TurnModel, Model.Hint.Icon);
            float yaw = Model.State.Yaw;
            yield return CardTestInput.DragFrom(Page.panel, Middle(Model.Root), new Vector2(-160f, 0f));
            yield return Frames(4);
            Assert.AreEqual("m_arch", ItemPage.Record.id, "the drag never moved to the next item (MD-132)");
            Assert.AreNotEqual(yaw, Model.State.Yaw, "a real drag turned the model");
            float zoom = Model.State.Zoom;
            yield return CardTestInput.CtrlWheel(Page.panel, Middle(Model.Root), -6f);
            yield return Frames(2);
            Assert.Greater(Model.State.Zoom, zoom, "Ctrl + wheel (the desktop's pinch) zooms in");
            yield return CardTestInput.Tap(Page.panel, Middle(Model.Root));
            yield return CardTestInput.Tap(Page.panel, Middle(Model.Root));
            for (int i = 0; i < 90 && !Same(Model.State, Model.Entry); i++) yield return null;
            Assert.IsTrue(Same(Model.State, Model.Entry), "a double tap eased back to the entry view");
            Assert.AreEqual("m_arch", ItemPage.Record.id);
        }

        private static bool Same(TurntableState a, TurntableState b) =>
            Mathf.Abs(Mathf.DeltaAngle(a.Yaw, b.Yaw)) < 0.01f && Mathf.Abs(a.Pitch - b.Pitch) < 0.01f && Mathf.Abs(a.Zoom - b.Zoom) < 0.001f;

        [UnityTest]
        public IEnumerator Parts_PaintsAndNamesEveryPart_ATapOnOneChoosesIt_ThePanelSaysIt()
        {
            yield return Open("m_arch_parts");
            Assert.AreEqual("Parts \u00b7 4", ItemPage.PartsKey.Words);
            yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.PartsKey));
            yield return Frames(4);
            Assert.IsTrue(Model.PartsOn);
            Assert.IsTrue(ItemPage.PartsKey.Checked, "Parts on wears the kit's Checked form (MD-607)");
            Assert.AreEqual(4, Model.Chips.Query<TsChip>().ToList().Count(c => c.resolvedStyle.display == DisplayStyle.Flex), "every part named on the model");
            Assert.AreNotEqual(Model.ColourOf(Model.Parts[0]), Model.ColourOf(Model.Parts[1]), "each part its own section colour");
            yield return CardTestInput.Tap(Page.panel, PartAt("p_pillars"));
            yield return Frames(4);
            Assert.AreEqual("p_pillars", Model.ChosenPart, "a real tap on the pillars chose them");
            Assert.AreEqual("Part \u00b7 1580s", ItemPage.Panel.Feature.Q<TsText>("part-eyebrow").Words);
            Assert.AreEqual("The tiled pillars", ItemPage.Panel.Feature.Q<TsText>("part-name").Words);
            Assert.IsTrue(ItemPage.Panel.PartRows[1].Chosen, "\u00abOn the model\u00bb marks it");
            var lintel = SpotAt(new Vector3(0.45f, 1.25f, 0.15f));
            yield return CardTestInput.Tap(Page.panel, lintel);
            yield return Frames(4);
            Assert.AreEqual("p_lintel", Model.ChosenPart, "a real tap on the lintel chose it, never a point over it");
            Assert.IsNotNull(ItemPage.Panel.Feature.Q<TsButton>("part-opens"), "a part that opens a show path offers it");
        }

        [UnityTest]
        public IEnumerator Tour_StepsThroughItsStops_WithThePanelsWords_AndEnds()
        {
            yield return Open("m_arch_parts");
            Assert.AreEqual("Tour \u00b7 4", ItemPage.TourKey.Words);
            yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TourKey));
            yield return Frames(4);
            Assert.AreEqual(0, Model.Stop);
            Assert.AreEqual("p_step", Model.ChosenPart, "the stop's part is lit");
            Assert.AreEqual("Stop 1 of 4", ItemPage.Panel.Feature.Q<TsText>("stop-eyebrow").Words);
            yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.Panel.Feature.Q<TsChevron>("stop-next")));
            for (int i = 0; i < 90 && Mathf.Abs(Mathf.DeltaAngle(Model.State.Yaw, 40f)) > 0.01f; i++) yield return null;
            Assert.AreEqual(1, Model.Stop);
            Assert.AreEqual(40f, Model.State.Yaw, 0.01f, "the stop's own view eased in");
            yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TourKey));
            yield return Frames(2);
            Assert.AreEqual(-1, Model.Stop, "the Tour key again ends it");
        }

        [UnityTest]
        public IEnumerator ThreeD_ItsPoints_AreMarkersOnTheModel_ATapRaisesItsEntry()
        {
            yield return Open("m_arch_parts");
            Assert.AreEqual(2, Model.Markers.Count, "a place and a part: two markers");
            var marker = Model.Markers.First(m => m.resolvedStyle.display == DisplayStyle.Flex);
            yield return CardTestInput.Tap(Page.panel, Middle(marker));
            yield return Frames(4);
            Assert.AreEqual("m_arch_parts", ItemPage.Record.id, "a tap on a point never moves the item");
            StringAssert.StartsWith("p:p3d00", ItemPage.State.Point, "a real tap chose the point");
            Assert.IsTrue(marker.Chosen, "its marker wears the chosen ring");
            Assert.IsNotNull(ItemPage.Panel.Points.Q<TsPanel>("entry-highlight"), "its row opened and highlighted in \u00abIn this picture\u00bb");
            Assert.AreEqual(DisplayStyle.None, ItemPage.Panel.PartsList.resolvedStyle.display, "\u00abOn the model\u00bb waits for Parts (Q-D)");
        }

        [UnityTest]
        public IEnumerator ThreeSixty_InAWindow_ADragLooksAround_NeverTheItem_ADoubleTapIsTheEntryView_TheConeFollows()
        {
            yield return Open("m_room");
            Assert.IsTrue(Pano.ShowsPanorama, "the 360 in its window, drawn by the one preview owner");
            Assert.Less(Pano.Root.worldBound.height, Page.worldBound.height * 0.5f, "a window, not the whole page");
            Assert.AreEqual("Upper floor \u00b7 1 of 5", ItemPage.Panel.Group.Words, "the group line (PanoramaGroupRule)");
            float yaw = Pano.State.Yaw;
            yield return CardTestInput.DragFrom(Page.panel, Middle(Pano.Root) + new Vector2(0f, -70f), new Vector2(-120f, 0f));
            yield return Frames(4);
            Assert.AreEqual("m_room", ItemPage.Record.id, "the drag never moved to the next item (MD-132)");
            Assert.AreNotEqual(yaw, Pano.State.Yaw, "a real drag looked around");
            var cone = PanoramaPlanRule.Cone(30f, Pano.State.Yaw, Pano.State.Fov);
            Assert.AreEqual(cone.From, Pano.Plan.Cone.From, 0.01f, "the mini-plan's cone follows the view (MD-472)");
            Assert.AreEqual(cone.To, Pano.Plan.Cone.To, 0.01f);
            yield return CardTestInput.Tap(Page.panel, Middle(Pano.Root) + new Vector2(0f, 70f));
            yield return CardTestInput.Tap(Page.panel, Middle(Pano.Root) + new Vector2(0f, 70f));
            for (int i = 0; i < 90 && Mathf.Abs(Mathf.DeltaAngle(Pano.State.Yaw, Pano.Entry.Yaw)) > 0.01f; i++) yield return null;
            Assert.AreEqual(Pano.Entry.Yaw, Pano.State.Yaw, 0.01f, "a double tap eased back to the entry view");
        }

        [UnityTest]
        public IEnumerator ThreeSixty_APointRaisesItsText_ThePathPointGoesToItsView()
        {
            yield return Open("m_room");
            Assert.AreEqual(DisplayStyle.Flex, ItemPage.Panel.CaptionPoint.resolvedStyle.display, "the caption's (1) chip at rest");
            Assert.AreEqual(DisplayStyle.None, ItemPage.Panel.Points.resolvedStyle.display, "no \u00abIn this picture\u00bb list at rest");
            Assert.AreEqual(DisplayStyle.Flex, ItemPage.Panel.Heading.resolvedStyle.display, "the panel's heading shows");
            Assert.AreEqual("The tiled room", ItemPage.Panel.Heading.Words, "the heading = the view's name");
            var caption = ItemPage.Panel.Caption.worldBound;
            var disc = ItemPage.Panel.CaptionPoint.Q(className: TsPointMarker.Block + "__disc").worldBound;
            Assert.AreEqual(caption.xMin, disc.xMin, 1f, "(1)'s disc at the caption's own left edge, never a column beside it");
            Assert.Less(disc.yMin, caption.yMin + disc.height, "on its first line");
            var point = Pano.Markers.First(m => m.Path == "");
            var path = Pano.Markers.First(m => m.Path != "");
            Assert.AreEqual("Chapel", path.Path, "a point to another view of the group takes the path form (MD-405)");
            Assert.AreEqual(DisplayStyle.Flex, point.resolvedStyle.display, "the point is in the window at the entry view");
            yield return CardTestInput.Tap(Page.panel, Middle(point));
            yield return Frames(4);
            Assert.AreEqual("p:p36001", ItemPage.State.Point, "a real tap chose the point");
            Assert.IsTrue(point.Chosen);
            Assert.AreEqual(DisplayStyle.Flex, ItemPage.Panel.Points.resolvedStyle.display, "the chosen point lists the points, its entry raised");
            Assert.AreEqual(DisplayStyle.None, ItemPage.Panel.CaptionPoint.resolvedStyle.display);
            yield return CardTestInput.Tap(Page.panel, Middle(path));
            for (int i = 0; i < 60 && ItemPage?.Record?.id != "m_chapel"; i++) yield return null;
            yield return Drawn();
            Assert.AreEqual("m_chapel", ItemPage.Record.id, "the path point went to the chapel");
            Assert.AreEqual("Upper floor \u00b7 2 of 5", ItemPage.Panel.Group.Words);
        }

        private static Quaternion TurnedRight(float degrees) => Quaternion.AngleAxis(-degrees, Vector3.forward) * Quaternion.AngleAxis(90f, Vector3.right);

        [UnityTest]
        public IEnumerator TurnWithThePhone_ASimulatedSensorTurnsTheView_StepInIsFull()
        {
            var input = new BackgroundSafeInput(compensateForScreenOrientation: false);
            var sensor = InputSystem.AddDevice<AttitudeSensor>();
            try
            {
                yield return Open("m_room");
                Assert.AreEqual(TsIcons.TurnPhone, ItemPage.TurnKey.Icon);
                yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TurnKey));
                yield return Frames(2);
                Assert.IsTrue(Pano.GyroOn);
                Assert.IsTrue(ItemPage.TurnKey.Checked, "on wears the kit's Checked form (MD-607)");
                InputSystem.QueueDeltaStateEvent(sensor.attitude, TurnedRight(0f));
                for (int i = 0; i < 120 && !Pano.IsFollowingSensor; i++) yield return null;
                Assert.IsTrue(Pano.IsFollowingSensor, "the piece's timer read the sensor");
                float anchor = Pano.State.Yaw;
                InputSystem.QueueDeltaStateEvent(sensor.attitude, TurnedRight(90f));
                for (int i = 0; i < 120 && Mathf.Abs(Mathf.DeltaAngle(Pano.State.Yaw, anchor + 90f)) > 0.1f; i++) yield return null;
                Assert.AreEqual(Mathf.Repeat(anchor + 90f, 360f), Pano.State.Yaw, 0.1f, "the phone turned right: so did the view");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-step_in")));
                yield return Frames(4);
                Assert.IsTrue(ItemPage.IsFull, "Step in = Full of the same page");
                Assert.Greater(Pano.Root.worldBound.height, Page.worldBound.height * 0.9f, "the 360 over the whole page");
                Assert.AreEqual("m_room", ItemPage.Record.id);
                Assert.AreEqual(DisplayStyle.None, Pano.PlanTile.resolvedStyle.display, "Full has no mini-plan (md-23): the dock would cover it");
                yield return Frames(2);
                Assert.IsFalse(ItemPage.View.Root.ClassListContains(TsItemPage.NoLabelsClass), "two keys fit: Full keeps their words (MD-585)");
                Media.Close();
                yield return Frames(2);
                Assert.AreEqual(0, DeviceAttitude.Users, "the page left: its sensor follower let go");
            }
            finally
            {
                if (sensor.added) InputSystem.RemoveDevice(sensor);
                input.Dispose();
            }
        }

        private IEnumerator Print(string id)
        {
            yield return Frames(6);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, id + _suffix + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_B1Options()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    _pointOnTheArch = true;
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_arch_parts", true);
                        yield return CardTestInput.Settle(0.6f);
                        if (Model.Markers[1].resolvedStyle.display == DisplayStyle.Flex)
                        {
                            yield return CardTestInput.Tap(Page.panel, Middle(Model.Markers[1]));
                            yield return CardTestInput.Settle(0.4f);
                        }
                        yield return MediaB1Options.Block(ItemPage, "a1_proposal");
                        foreach (string effect in MediaB1Options.ModelEffects)
                        {
                            MediaB1Options.ModelEffect(Model, 2, "p_lintel", new Vector3(0f, 1.25f, 0f), new Vector3(1.3f, 0.3f, 0.3f), effect);
                            yield return MediaB1Options.Shot("b_3d_" + effect, pair);
                        }
                        Media.Close();
                        AppScreens.Router.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { _pointOnTheArch = false; MediaPagePrints.Leave(Session); }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMedia([Values("final")] string run)
        {
            var found = new System.Collections.Generic.List<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_arch", true);
                        yield return CardTestInput.Settle(0.6f);
                        yield return MediaPagePrints.Shot(run, "s09_3d", pair, "normal");
                        MediaPagePrints.Fit(Page, "s09_3d", pair, found);
                        Media.Close();
                        AppScreens.Router.ClosePath();
                        yield return Open("m_room", true);
                        yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TurnKey));
                        yield return CardTestInput.Settle(0.6f);
                        yield return MediaPagePrints.Shot(run, "s10_360", pair, "normal");
                        MediaPagePrints.Fit(Page, "s10_360", pair, found);
                        yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TurnKey));
                        Media.Close();
                        AppScreens.Router.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_3D_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            ThemeController.SetTheme(parts[0]);
            ThemeController.SetMode(parts[1]);
            _suffix = pair == "premium_light" ? "" : "_" + pair;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Open("m_arch", true);
                yield return Print("md-05");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                yield return Print("md-23-3d");
                Media.Close();
                AppScreens.Router.ClosePath();
                yield return Open("m_arch_parts");
                yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.PartsKey));
                yield return Print("3d-parts");
                yield return CardTestInput.Tap(Page.panel, PartAt("p_pillars"));
                yield return Print("3d-part-tapped");
                yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TourKey));
                for (int i = 0; i < 60; i++) yield return null;
                yield return Print("3d-tour");
                yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TourKey));
                yield return Frames(2);
                yield return CardTestInput.Tap(Page.panel, Middle(Model.Markers.First(m => m.resolvedStyle.display == DisplayStyle.Flex)));
                yield return Print("md-16-3d");
                Media.Close();
            }
            _suffix = "";
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_360_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            ThemeController.SetTheme(parts[0]);
            ThemeController.SetMode(parts[1]);
            _suffix = pair == "premium_light" ? "" : "_" + pair;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Open("m_room", true);
                yield return Print("360-turn-off");
                yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TurnKey));
                yield return Print("md-06");
                yield return CardTestInput.Tap(Page.panel, Middle(ItemPage.TurnKey));
                yield return CardTestInput.Tap(Page.panel, Middle(Pano.Markers.First(m => m.Path == "")));
                yield return Print("md-16-360");
                yield return CardTestInput.DragFrom(Page.panel, Middle(Pano.Root), new Vector2(-150f, 0f));
                yield return Print("360-turned-cone");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-step_in")));
                yield return Print("md-23-360");
                Media.Close();
            }
            _suffix = "";
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GestureMid([Values("before", "after")] string run)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                PickLook("premium", "light");
                yield return Open("m_arch");
                yield return CardTestInput.Settle(0.6f);
                var panel = Page.panel;
                var at = Middle(Model.Root);
                CardTestInput.TouchDown(panel, at);
                yield return null;
                for (int i = 1; i <= 8; i++) { CardTestInput.TouchMove(panel, at + new Vector2(-15f * i, 4f * i)); yield return null; }
                yield return RoundPrint("U-KIT-GESTURE", "media3d_drag_" + run);
                CardTestInput.TouchUp(panel, at + new Vector2(-120f, 32f));
                yield return null;
                yield return CardTestInput.CtrlWheel(panel, at, -6f);
                yield return Frames(2);
                yield return RoundPrint("U-KIT-GESTURE", "media3d_zoom_" + run);
            }
        }
    }
}
