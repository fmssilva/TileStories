// The visitor figure on the Panorama wall: way, arrival, setting, motion.
// WorldStatesDemo.Walk and StandOff stand a visitor off the best spot: the figure runs the right way in the 8 floor directions (a diagonal when both axes are off), turns gold with its check once,
// never covers the phone chevron or a shown kit button; wall.hints off hides it; its chevrons follow the one motion door; its pill beside it, never in the system notices' row (Too close with hints off: alone, same spot). Prints (Explicit): 7 states → U-WC2-8i; pills → U-WC2-8j.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class StandingFigureSceneTests : PanoramaWorldFixture
    {
        private MotionLevel _motion;
        private bool _cut;

        private static string Evidence
        {
            get
            {
                string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-8i"));
                Directory.CreateDirectory(to);
                return to;
            }
        }

        private static string PillEvidence
        {
            get
            {
                string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-8j"));
                Directory.CreateDirectory(to);
                return to;
            }
        }

        private static readonly (int W, int H, string Name)[] Formats = { (390, 844, "phone"), (844, 390, "phoneland"), (1180, 820, "tabletland") };
        private static readonly WorldStatesDemo.VisitorStep?[] PillSteps =
        {
            WorldStatesDemo.VisitorStep.Left, WorldStatesDemo.VisitorStep.Right, WorldStatesDemo.VisitorStep.Far, WorldStatesDemo.VisitorStep.Near, WorldStatesDemo.VisitorStep.Diagonal, null,
        };

        private static StandingPillView Pill => AppNoticesHost.Current != null ? AppNoticesHost.Current.Standing : null;
        private StandingFlow Flow => Layer.Standing;
        private TsHelperFigure Figure => Flow.Lead != null ? Flow.Lead.View.Figure : null;

        [UnitySetUp]
        public IEnumerator Keep()
        {
            (_motion, _cut) = (ThemeController.Motion, ThemeController.ReduceCut);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Put()
        {
            ThemeController.SetMotion(_motion, _cut);
            if (AppSettings.Service != null) AppSettings.Service.Set(WallRegistrations.Hints, "");
            AppUnprompted.GuideSpeaking = () => false;
            yield return null;
        }

        private static string PillName(WorldStatesDemo.VisitorStep? step) => step.HasValue ? step.Value.ToString().ToLowerInvariant() : "tooclose_hintsoff";

        private IEnumerator PillFor(WorldStatesDemo.VisitorStep? step, bool hintsOff)
        {
            yield return Reset();
            if (hintsOff) AppSettings.Service.Set(WallRegistrations.Hints, false);
            else AppSettings.Service.Set(WallRegistrations.Hints, "");
            AppUnprompted.GuideSpeaking = () => false;
            AppUnprompted.Host?.NewVisitor();
            yield return null;
            if (step.HasValue) WorldStatesDemo.Walk(_session, step.Value);
            else Assert.IsNotNull(WorldStatesDemo.Standing(_session, StandingHint.TooClose), "precondition: a piece laid, the visitor too close");
            string id = step.HasValue ? WallRegistrations.StandId : WallRegistrations.TooCloseId;
            bool figure = !hintsOff;
            yield return Until(() => Pill != null && Pill.Showing == id && Pill.At.HasValue && (!figure || Figure != null && Figure.Drawn), 6f);
            yield return Wait(0.4f);
            Assert.AreEqual(id, Pill?.Showing, PillName(step) + ": the pill shows (hint " + Flow.Shown + ", pill " + Flow.Pill + ")");
            Assert.IsTrue(Pill.At.HasValue, PillName(step) + ": placed beside the figure");
        }

        private static float Apart(Rect a, Rect b)
        {
            float dx = Mathf.Max(0f, Mathf.Max(a.xMin - b.xMax, b.xMin - a.xMax)), dy = Mathf.Max(0f, Mathf.Max(a.yMin - b.yMax, b.yMin - a.yMax));
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private void BesideTheFigure(string what, bool figure)
        {
            var notice = Pill.Notice;
            var box = notice.worldBound;
            var dock = AppNoticesHost.Current.Dock;
            Assert.AreNotEqual(dock, notice.parent, what + ": never in the system notices' row");
            CollectionAssert.DoesNotContain(dock.Ids, Pill.Showing, what + ": nothing of it in the dock");
            Assert.Less((box.position - Pill.At.Value.position).magnitude, 1.5f, what + ": drawn where placed " + box + " vs " + Pill.At.Value);
            var area = Flow.Lead.Area;
            Assert.IsTrue(area.Contains(box.min + Vector2.one) && area.Contains(box.max - Vector2.one), what + ": inside the free area " + area + ": " + box);
            Assert.AreEqual(figure, Figure != null && Figure.Drawn, what + (figure ? ": the figure shows" : ": no figure"));
            var near = Flow.FigureBox.Value;
            Assert.LessOrEqual(Apart(box, near), TsHelperFigure.SizePt(Helpers.FigureSize), what + ": beside the figure, within its height " + near + ": " + box);
            var keep = Layer.ScreenObstacles().Select(r => ("row", r)).Concat(HelpersWorldSceneTests.ShownButtons()).ToList();
            if (dock.childCount > 0) keep.Add(("system notices", dock.worldBound));
            var guide = Object.FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None)
                .Select(d => d.rootVisualElement == null ? null : UnityEngine.UIElements.UQueryExtensions.Q(d.rootVisualElement, AzuWorldView.FigureName)).FirstOrDefault(e => e != null && e.resolvedStyle.display != UnityEngine.UIElements.DisplayStyle.None);
            if (guide != null) keep.Add(("the Guide", guide.worldBound));
            if (figure)
            {
                var body = Box(Figure.FigureCorners);
                Assert.LessOrEqual(Apart(box, body), TsHelperFigure.SizePt(Helpers.FigureSize), what + ": next to the figure's body " + body + ": " + box);
                keep.Add(("the figure", body));
                for (int c = 0; c < Figure.Run; c++) keep.Add(("chevron " + c, Box(Figure.RunCorners(c))));
            }
            UnityEngine.Debug.Log("[pill] " + what + " at " + box + " figure " + near + " area " + area);
            foreach (var (name, r) in keep) Assert.IsFalse(box.Overlaps(r), what + ": the pill " + box + " clear of " + name + " " + r);
        }

        [UnityTest]
        public IEnumerator ThePill_BesideTheFigure_NeverInTheSystemRow_PhoneAndLandscape()
        {
            foreach (var f in Formats)
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    yield return Wait(0.3f);
                    foreach (var step in PillSteps)
                    {
                        bool off = !step.HasValue;
                        yield return PillFor(step, off);
                        BesideTheFigure(f.Name + " " + PillName(step), !off);
                    }
                }
        }

        [UnityTest]
        public IEnumerator TooClose_HintsOff_OnlyThePill_InTheFiguresSpot()
        {
            yield return PillFor(null, false);
            Assert.IsTrue(Figure.Drawn, "precondition: hints on, Too close draws the figure");
            var with = Pill.At.Value;
            yield return Reset();
            AppSettings.Service.Set(WallRegistrations.Hints, false);
            WorldStatesDemo.Walk(_session, WorldStatesDemo.VisitorStep.Left);
            yield return Wait((float)StandingRule.WaitS + 1f);
            Assert.AreEqual(StandingHint.Left, Flow.Hint, "precondition: the rule wants Left");
            Assert.AreEqual("", Pill.Showing, "wall.hints off: no «Move this way»");
            yield return PillFor(null, true);
            Assert.IsFalse(Figure != null && Figure.Drawn, "wall.hints off: Too close without the figure");
            Assert.AreEqual(WallRegistrations.TooCloseId, Pill.Showing, "Too close still shows: safety");
            var alone = Pill.At.Value;
            float h = TsHelperFigure.SizePt(Helpers.FigureSize);
            UnityEngine.Debug.Log("[pill] too close with figure " + with + ", alone " + alone + ", figure " + h + " pt");
            Assert.Less((with.center - alone.center).magnitude, h * 0.35f, "the same spot with or without the figure: " + with + " vs " + alone);
            BesideTheFigure("too close, hints off", false);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ThePills_FourLooks_PhoneAndLandscape()
        {
            var written = new List<string>();
            foreach (var f in Formats)
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    yield return Wait(0.3f);
                    foreach (var (theme, mode) in f.Name == "phone" ? Looks : new[] { Looks[0], Looks[3] })
                    {
                        ThemeController.SetTheme(theme);
                        ThemeController.SetMode(mode);
                        foreach (var step in PillSteps)
                        {
                            yield return PillFor(step, !step.HasValue);
                            yield return Wait(0.4f);
                            yield return new WaitForEndOfFrame();
                            var tex = ScreenCapture.CaptureScreenshotAsTexture();
                            string name = "pill_" + f.Name + "_" + PillName(step) + "_" + theme + "_" + mode;
                            try { File.WriteAllBytes(Path.Combine(PillEvidence, name + ".png"), tex.EncodeToPNG()); }
                            finally { Object.Destroy(tex); }
                            written.Add(name);
                        }
                    }
                }
            Assert.AreEqual(PillSteps.Length * (Looks.Length + 4), written.Count, string.Join(" ", written));
        }

        private IEnumerator Shown(StandingHint hint)
        {
            yield return Until(() => Flow.Shown == hint && Figure != null && Figure.Drawn, 5f);
            Assert.AreEqual(hint, Flow.Shown, "the hint shown (back " + Flow.Back.ToString("0.00") + " m, best " + Flow.Best.Back.ToString("0.00") + " m)");
            yield return Wait(0.3f);
        }

        private static Vector2 Pt(Vector3 world) => ScreenFrame.Of(Camera.main).ToPt(WorldLayer.OnScreenPx(Camera.main, world));

        private static Rect Box(IEnumerable<Vector3> corners)
        {
            var pts = corners.Select(Pt).ToList();
            return Rect.MinMaxRect(pts.Min(p => p.x), pts.Min(p => p.y), pts.Max(p => p.x), pts.Max(p => p.y));
        }

        private static readonly (string Name, int Along, int Back)[] Ways =
        {
            ("left", 1, 0), ("right", -1, 0), ("closer", 0, 1), ("back", 0, -1),
            ("closer-left", 1, 1), ("closer-right", -1, 1), ("back-left", 1, -1), ("back-right", -1, -1),
        };

        private static List<Vector2> Hull(List<Vector2> p)
        {
            p = p.OrderBy(q => q.x).ThenBy(q => q.y).ToList();
            var h = new List<Vector2>();
            for (int pass = 0; pass < 2; pass++)
            {
                int start = h.Count;
                foreach (var q in pass == 0 ? p : Enumerable.Reverse(p))
                {
                    while (h.Count >= start + 2 && Cross(h[^2], h[^1], q) <= 0f) h.RemoveAt(h.Count - 1);
                    h.Add(q);
                }
                h.RemoveAt(h.Count - 1);
            }
            return h;
        }

        private static float Cross(Vector2 o, Vector2 a, Vector2 b) => (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);

        public static (float Area, float Width) Seen(IEnumerable<Vector3> outline)
        {
            var h = Hull(outline.Select(Pt).ToList());
            float area = 0f, width = float.MaxValue;
            for (int i = 0; i < h.Count; i++)
            {
                Vector2 a = h[i], b = h[(i + 1) % h.Count];
                area += a.x * b.y - b.x * a.y;
                var n = new Vector2(-(b - a).y, (b - a).x).normalized;
                width = Mathf.Min(width, h.Max(q => Mathf.Abs(Vector2.Dot(q - a, n))));
            }
            return (Mathf.Abs(area) / 2f, width);
        }

        [UnityTest]
        public IEnumerator EightDirections_TheFigureRunsTheWayToTheBestSpot_EachChevronReadsLikeTheStraightRuns()
        {
            float refArea = 0f, refWidth = 0f;
            foreach (var (name, along, back) in Ways)
            {
                var laid = WorldStatesDemo.Standing(_session, StandingHint.StepBack);
                Assert.IsNotNull(laid, "precondition: a piece laid");
                WorldStatesDemo.StandOff(_session, along * WorldStatesDemo.StepM, back * WorldStatesDemo.StepM);
                yield return Shown(back > 0 ? StandingHint.ComeCloser : back < 0 ? StandingHint.StepBack : along > 0 ? StandingHint.Left : StandingHint.Right);
                var wall = Flow.Lead.Wall;
                var want = (wall.right.normalized * -along + wall.forward.normalized * back).normalized;
                Assert.Less(Vector3.Angle(Figure.Way, want), 2f, name + ": the run's way " + Figure.Way + ", want " + want);
                Assert.AreEqual(0f, Vector3.Dot(Figure.Way.normalized, Vector3.up), 1e-3f, name + ": on the floor");
                Assert.IsFalse(Figure.Arriving, name + ": green, not arriving");
                var body = Box(Figure.FigureCorners);
                var seen = Enumerable.Range(0, Figure.Run).Select(c => Seen(Figure.RunOutline(c))).ToList();
                UnityEngine.Debug.Log("[figure] " + name + " body " + body + " chevrons " + string.Join(" ", seen.Select(x => x.Area.ToString("0") + "/" + x.Width.ToString("0.0"))));
                if (name == "left")
                {
                    refArea = seen.Average(x => x.Area);
                    refWidth = seen.Average(x => x.Width);
                }
                for (int c = 0; c < Figure.Run; c++)
                {
                    Assert.GreaterOrEqual(seen[c].Area, refArea * 0.6f, name + " chevron " + c + ": as big on screen as the straight run's (" + refArea.ToString("0") + " pt²)");
                    Assert.GreaterOrEqual(seen[c].Width, refWidth * 0.6f, name + " chevron " + c + ": not a sliver (" + refWidth.ToString("0.0") + " pt)");
                    var run = Box(Figure.RunOutline(c));
                    Assert.IsFalse(run.Overlaps(body), name + " chevron " + c + " " + run + ": starts outside the body " + body);
                }
                if (along != 0 && back != 0)
                {
                    var d = Pt(Figure.RunAt(Figure.Run - 1)) - Pt(Figure.RunAt(0));
                    float deg = Mathf.Atan2(Mathf.Abs(d.y), Mathf.Abs(d.x)) * Mathf.Rad2Deg;
                    Assert.That(deg, Is.InRange(15f, 75f), name + ": the run goes along a diagonal on screen (" + d + ")");
                    Assert.AreEqual(along > 0, d.x < 0, name + ": toward the right side");
                }
            }
        }

        [UnityTest]
        public IEnumerator Arrival_GoldWithItsCheck_Once_ThenAllFades()
        {
            WorldStatesDemo.Walk(_session, WorldStatesDemo.VisitorStep.Arrival);
            yield return Until(() => !double.IsNaN(Flow.ArrivedAt), 6f);
            Assert.IsFalse(double.IsNaN(Flow.ArrivedAt), "the visitor walked to the best spot: arrived");
            double at = Flow.ArrivedAt;
            yield return Wait(0.2f);
            Assert.IsTrue(Figure.Drawn && Figure.Arriving, "arriving: the figure shows");
            Assert.IsTrue(Figure.Lit.All(l => l == 0f), "the chevrons gone");
            yield return Wait((float)Helpers.Timing.Pulse * 0.4f);
            Assert.Greater(Figure.CheckLift, 0f, "the gold check rises");
            yield return Wait((float)Helpers.Timing.Pulse + 0.3f);
            Assert.IsFalse(Figure.Drawn, "then all fades");
            yield return Wait(1f);
            Assert.AreEqual(at, Flow.ArrivedAt, "once: no second arrival while the visitor stays");
            Assert.IsFalse(Figure.Drawn, "and nothing shows again");
        }

        [UnityTest]
        public IEnumerator TheFigure_NeverCoversThePhoneChevron_NorAShownButton()
        {
            var laid = WorldStatesDemo.Walk(_session, WorldStatesDemo.VisitorStep.Left);
            yield return Until(() => laid[0].IsSnapped && !laid[0].Flying && !laid[0].Settling);
            Assert.IsTrue(WorldStatesDemo.TurnAway(_session, true), "the Mock turns the phone off the place");
            yield return Wait(0.5f);
            yield return Until(() => !laid[0].Flying, 2f);
            yield return Shown(StandingHint.Left);
            var edge = Flow.Lead.View.Edge;
            Assert.AreNotEqual(EdgeSide.None, edge.Side, "precondition: the phone chevron (the spot off screen)");
            var phone = new Rect(edge.ChevronAt - Vector2.one * edge.ChevronSize / 2f, Vector2.one * edge.ChevronSize);
            var body = Box(Figure.FigureCorners);
            Assert.IsFalse(body.Overlaps(phone), "the figure " + body + " clear of the phone chevron " + phone);
            var keep = HelpersWorldSceneTests.ShownButtons();
            foreach (var (name, r) in keep) Assert.IsFalse(body.Overlaps(r), "the figure " + body + " clear of " + name + " " + r);
            for (int c = 0; c < Figure.Run; c++)
            {
                var run = Box(Figure.RunCorners(c));
                Assert.IsFalse(run.Overlaps(phone), "chevron " + c + " " + run + " clear of the phone chevron " + phone);
                foreach (var (name, r) in keep) Assert.IsFalse(run.Overlaps(r), "chevron " + c + " " + run + " clear of " + name + " " + r);
            }
        }

        [UnityTest]
        public IEnumerator HintsOff_NoFigure()
        {
            Assert.IsNotNull(AppSettings.Service, "precondition: the settings service");
            AppSettings.Service.Set(WallRegistrations.Hints, false);
            WorldStatesDemo.Walk(_session, WorldStatesDemo.VisitorStep.Left);
            yield return Wait((float)StandingRule.WaitS + 1f);
            Assert.AreEqual(StandingHint.Left, Flow.Hint, "precondition: the rule wants Left");
            Assert.AreEqual(StandingHint.Ok, Flow.Shown, "wall.hints off: nothing shown");
            Assert.IsFalse(Figure != null && Figure.Drawn, "no visitor figure");
        }

        [UnityTest]
        public IEnumerator TheChevrons_FollowTheMotionDoor()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            WorldStatesDemo.Walk(_session, WorldStatesDemo.VisitorStep.Far);
            yield return Shown(StandingHint.ComeCloser);
            var seen = new HashSet<string>();
            for (int i = 0; i < 20; i++) { seen.Add(string.Join(",", Figure.Lit.Select(l => l.ToString("0.00")))); yield return Wait(0.05f); }
            Assert.Greater(seen.Count, 1, "full motion: the chevrons light in turn");

            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return Wait(0.2f);
            seen.Clear();
            for (int i = 0; i < 20; i++) { seen.Add(string.Join(",", Figure.Lit.Select(l => l.ToString("0.00")))); yield return Wait(0.05f); }
            Assert.AreEqual(1, seen.Count, "reduced motion: the chevrons hold still (" + string.Join(" | ", seen) + ")");
        }

        private static float Differs(Texture2D a, Texture2D b, IEnumerable<Rect> boxesPt, IReadOnlyList<Rect> skip = null)
        {
            var f = ScreenFrame.Of(Camera.main);
            double sum = 0;
            int n = 0;
            foreach (var r in boxesPt)
            {
                Vector2 p0 = f.ToPx(new Vector2(r.xMin, r.yMax)), p1 = f.ToPx(new Vector2(r.xMax, r.yMin));
                for (int x = Mathf.Max(0, (int)p0.x); x < Mathf.Min(a.width, (int)p1.x); x++)
                    for (int y = Mathf.Max(0, (int)p0.y); y < Mathf.Min(a.height, (int)p1.y); y++)
                    {
                        var pt = f.ToPt(new Vector2(x, y));
                        if (skip != null && skip.Any(k => k.Contains(pt))) continue;
                        Color ca = a.GetPixel(x, y), cb = b.GetPixel(x, y);
                        sum += (Mathf.Abs(ca.r - cb.r) + Mathf.Abs(ca.g - cb.g) + Mathf.Abs(ca.b - cb.b)) / 3f;
                        n++;
                    }
            }
            return n > 0 ? (float)(sum / n) * 255f : 0f;
        }

        [UnityTest]
        public IEnumerator Toward_OverTheWall_TheGoldRunAndItsGlowRead_InTheFourLooks_ClearOfTheGuideAndButtons()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Reset();
                WorldStatesDemo.Walk(_session, WorldStatesDemo.VisitorStep.Toward);
                EdgeIndicatorView edge = null;
                yield return Until(() => (edge = Layer.Chosen.Indicator) != null && edge.Side != EdgeSide.None, 4f);
                string look = theme + "_" + mode;
                Assert.IsNotNull(edge, look + ": the Toward helper");
                Assert.AreNotEqual(EdgeSide.None, edge.Side, look + ": Toward shown (the place off screen)");
                yield return Wait(0.6f);
                float glow = 0f, lit = 0f, floor = 1f, glowLow = 1f;
                var t = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t < (float)Helpers.Timing.Pulse + 0.2f)
                {
                    glow = Mathf.Max(glow, edge.GlowAlpha);
                    glowLow = Mathf.Min(glowLow, edge.GlowAlpha);
                    for (int i = 0; i < edge.RunLength; i++)
                    {
                        lit = Mathf.Max(lit, edge.RunAlpha(i) * edge.ChevronAlpha);
                        floor = Mathf.Min(floor, edge.RunAlpha(i) * edge.ChevronAlpha);
                    }
                    yield return null;
                }
                var runs = edge.Run.Take(edge.RunLength).ToList();
                var boxes = runs.Select(r => r.worldBound).ToList();
                UnityEngine.Debug.Log("[toward] " + look + " side " + edge.Side + " at " + edge.ChevronAt + " area " + edge.Area + " chevron " + edge.ChevronAlpha + " glow max " + glow
                    + " lit max " + lit + " floor " + floor + " glow min " + glowLow + " gold " + edge.ChevronGold + " runs " + string.Join(" ", boxes.Select(b => b.ToString())) + " opac " + string.Join(",", runs.Select(r => r.resolvedStyle.opacity.ToString("0.00"))));
                Assert.GreaterOrEqual(edge.ChevronAlpha, 0.99f, look + ": the run at full strength");
                Assert.GreaterOrEqual(glow, 0.99f, look + ": the edge glow shows");
                Assert.GreaterOrEqual(lit, 0.99f, look + ": each chevron lights fully in its turn");
                Assert.GreaterOrEqual(floor, (float)Helpers.Timing.Still - 1e-3f, look + ": between pulses never fainter than the still form (" + floor + ")");
                Assert.GreaterOrEqual(glowLow, 0.99f, look + ": the edge glow held steady (" + glowLow + ")");
                var free = edge.Area ?? default;
                Assert.Greater(free.width, 0f, look + ": given the camera's free area");
                var screen = new Rect(0f, 0f, (float)ScreenFrame.Of(Camera.main).W, (float)ScreenFrame.Of(Camera.main).H);
                var guide = Object.FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None)
                    .Select(d => d.rootVisualElement == null ? null : UnityEngine.UIElements.UQueryExtensions.Q(d.rootVisualElement, AzuWorldView.FigureName)).FirstOrDefault(e => e != null && e.resolvedStyle.display != UnityEngine.UIElements.DisplayStyle.None);
                var buttons = HelpersWorldSceneTests.ShownButtons();
                Assert.AreEqual(edge.RunLength, boxes.Count, look + ": the whole run");
                foreach (var b in boxes)
                {
                    Assert.GreaterOrEqual(Mathf.Min(b.width, b.height), EdgeIndicatorView.RunChevron * 0.9f, look + ": each chevron at its size " + b);
                    Assert.IsTrue(screen.Contains(b.min) && screen.Contains(b.max), look + ": on screen " + b);
                    Assert.IsTrue(free.Contains(b.center), look + ": inside the free area " + free + ": " + b);
                    foreach (var (name, r) in buttons) Assert.IsFalse(b.Overlaps(r), look + ": " + b + " clear of " + name + " " + r);
                    if (guide != null) Assert.IsFalse(b.Overlaps(guide.worldBound), look + ": " + b + " clear of the Guide " + guide.worldBound);
                }

                var c = edge.ChevronAt;
                HelpersWorldDemo.Pin = 0.15;
                var handle = Helpers.Live.FirstOrDefault(x => x.Owner is ChosenPlaceGuide && x.Kind == HelperKind.Toward);
                if (handle != null) handle.Pinned = HelpersWorldDemo.Pin;
                yield return Wait(0.2f);
                yield return new WaitForEndOfFrame();
                var on = ScreenCapture.CaptureScreenshotAsTexture();
                Layer.Chosen.Clear();
                yield return Wait(0.3f);
                yield return new WaitForEndOfFrame();
                var off = ScreenCapture.CaptureScreenshotAsTexture();
                HelpersWorldDemo.Pin = null;
                try
                {
                    float d = Differs(on, off, boxes);
                    UnityEngine.Debug.Log("[toward] " + look + " pixels differ " + d.ToString("0.0"));
                    Assert.GreaterOrEqual(d, 40f, look + ": the run reads against the wall behind it (mean change " + d.ToString("0.0") + " of 255)");
                    var band = new Rect(c.x - EdgeIndicatorView.GlowToward, c.y - EdgeIndicatorView.GlowAlong / 3f, EdgeIndicatorView.GlowToward * 2f, EdgeIndicatorView.GlowAlong * 2f / 3f);
                    float soft = Differs(on, off, new[] { band }, boxes.Select(b => new Rect(b.x - 4f, b.y - 4f, b.width + 8f, b.height + 8f)).ToList());
                    UnityEngine.Debug.Log("[toward] " + look + " glow differs " + soft.ToString("0.0"));
                    Assert.GreaterOrEqual(soft, 6f, look + ": the soft edge glow shows round the run (mean change " + soft.ToString("0.0") + " of 255)");
                }
                finally { Object.Destroy(on); Object.Destroy(off); }
            }
        }

        private static IEnumerator Print(string name, List<string> written)
        {
            yield return Wait(0.2f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(Evidence, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
            written.Add(name);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TheSevenStates_FourLooks()
        {
            var written = new List<string>();
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                foreach (var step in WorldStatesDemo.VisitorSteps)
                {
                    yield return Reset();
                    WorldStatesDemo.Walk(_session, step);
                    if (step == WorldStatesDemo.VisitorStep.Arrival)
                    {
                        yield return Until(() => !double.IsNaN(Flow.ArrivedAt), 6f);
                        yield return Wait((float)Helpers.Timing.Pulse * 0.45f);
                    }
                    else if (step == WorldStatesDemo.VisitorStep.Toward) yield return Wait(1.5f);
                    else yield return Until(() => Flow.Shown != StandingHint.Ok && Figure != null && Figure.Drawn, 5f);
                    if (step != WorldStatesDemo.VisitorStep.Arrival) yield return Wait(0.8f);
                    yield return Print("visitor_" + step.ToString().ToLowerInvariant() + "_" + theme + "_" + mode, written);
                }
            }
            Assert.AreEqual(Looks.Length * WorldStatesDemo.VisitorSteps.Length, written.Count, string.Join(" ", written));
        }
    }
}
