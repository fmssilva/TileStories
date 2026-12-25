// The wall plan on the Panorama dev wall: faces, U, flat wall.
// Pointing away (WorldStatesDemo.Away) the plan draws every face; inside the U (in memory) the wall is everywhere, so «always» shows its three faces; the flat wall never shows it.
// The plate reads over the camera (line on its median, 4 looks); the wall to the right: the plan clears the piece. Prints (Explicit): the U, the own faces, the wall to the right in the 4 looks, the flat wall → TestEvidence/rounds/U-WC2-8e (U-WC2-8e, §19 R8).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WallPlanPanoramaTests : PanoramaWorldFixture
    {
        private static string Folder => Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-8e"))).FullName;

        private WallPlanFlow Plan => Layer.WallPlan;

        private IEnumerator Away(int side = 1)
        {
            Assert.IsTrue(WorldStatesDemo.Away(_session, true, null, side), "the demo turns away");
            yield return Wait(1.5f);
            Assert.IsFalse(Plan.WallSeen, "precondition: the whole wall out of the free area");
        }

        [UnityTest]
        public IEnumerator AUWall_DrawsItsThreeFaces()
        {
            string was = AppSettings.Service.Choice(WallRegistrations.Minimap);
            try
            {
                WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
                AppSettings.Service.Set(WallRegistrations.Minimap, "always");
                yield return Wait(0.5f);
                Assert.IsTrue(Plan.Shown, "inside a U the wall is everywhere: shown with always");
                Assert.AreEqual(3, Plan.Plan.Segments.Count, "the U's three faces");
                Assert.AreEqual(Plan.Plan.Segments[0].B.x, Plan.Plan.Segments[1].A.x, 0.01f, "joined");
            }
            finally { AppSettings.Service.Set(WallRegistrations.Minimap, was); }
        }

        [UnityTest]
        public IEnumerator ItsOwnFaces_AwayShowsThePlan()
        {
            yield return Away();
            Assert.IsTrue(Plan.Shown, "away: the plan");
            Assert.AreEqual(_session.Config.plane.faces.Count, Plan.Plan.Segments.Count, "one segment a face");
        }

        [UnityTest]
        public IEnumerator ThePlate_ReadsOverTheCamera_InTheFourLooks()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Away();
                yield return Wait(0.4f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                try
                {
                    var plate = Median(tex, Plan.View.worldBound, Plan.View.panel.visualTree.layout.width);
                    ThemeController.TryResolverFor(Plan.View, out var look);
                    look.TryColour(TsMiniPlan.LineToken, out var line);
                    double ratio = Contrast(line, plate);
                    Debug.Log("[WallPlanPanoramaTests] plate " + theme + " " + mode + ": line " + line + " on " + plate + " = " + ratio.ToString("0.00"));
                    Assert.GreaterOrEqual(ratio, 3.0, theme + " " + mode + ": the wall line reads on the plan's plate over the camera");
                }
                finally { Object.Destroy(tex); }
                yield return Reset();
            }
        }

        [UnityTest]
        public IEnumerator TheWallOnTheRight_ThePlanClearsThePieceAndItsChevron()
        {
            yield return Away(-1);
            Assert.IsTrue(Plan.Shown && Plan.Box.HasValue, "away, the wall to the right: the plan");
            foreach (var g in Layer.Places)
                foreach (var piece in g.Pieces)
                    if (piece != null) Assert.IsFalse(piece.SeenRect.Overlaps(Plan.Box.Value), "the piece at the right edge (its chevron) never under the plan: " + piece.SeenRect + " vs " + Plan.Box.Value);
        }

        private static Color Median(Texture2D tex, Rect pt, float panelWidth)
        {
            float k = tex.width / panelWidth;
            var rs = new List<float>(); var gs = new List<float>(); var bs = new List<float>();
            for (float y = pt.yMin + pt.height * 0.15f; y < pt.yMax - pt.height * 0.15f; y += 3f)
                for (float x = pt.xMin + pt.width * 0.15f; x < pt.xMax - pt.width * 0.15f; x += 3f)
                {
                    var c = tex.GetPixel(Mathf.RoundToInt(x * k), tex.height - 1 - Mathf.RoundToInt(y * k));
                    rs.Add(c.r); gs.Add(c.g); bs.Add(c.b);
                }
            rs.Sort(); gs.Sort(); bs.Sort();
            return new Color(rs[rs.Count / 2], gs[gs.Count / 2], bs[bs.Count / 2], 1f);
        }

        private static double Contrast(Color a, Color b)
        {
            double la = Luminance(a) + 0.05, lb = Luminance(b) + 0.05;
            return la > lb ? la / lb : lb / la;
        }

        private static double Luminance(Color c)
        {
            static double L(float v) => v <= 0.03928 ? v / 12.92 : System.Math.Pow((v + 0.055) / 1.055, 2.4);
            return 0.2126 * L(c.r) + 0.7152 * L(c.g) + 0.0722 * L(c.b);
        }

        [UnityTest]
        public IEnumerator TheFlatWall_NeverShowsThePlan()
        {
            WallArSessionHost.Of(_session).ShowFlat(true);
            yield return Wait(0.5f);
            WorldStatesDemo.TurnAway(_session, true);
            yield return Wait(2f);
            Assert.IsFalse(Plan.Shown, "the flat wall has no plan (§19)");
        }

        [Explicit("prints: TestEvidence/rounds/U-WC2-8e/u_<look>.png, own_<look>.png, flat.png")]
        [UnityTest]
        public IEnumerator Print_U_Own_Flat()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                string was = AppSettings.Service.Choice(WallRegistrations.Minimap);
                WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
                AppSettings.Service.Set(WallRegistrations.Minimap, "always");
                yield return Wait(0.6f);
                yield return Print("u_" + theme + "_" + mode);
                AppSettings.Service.Set(WallRegistrations.Minimap, was);
                yield return Reset();
                yield return Away();
                yield return Print("own_" + theme + "_" + mode);
                yield return Reset();
                yield return Away(-1);
                yield return Print("right_" + theme + "_" + mode);
                yield return Reset();
            }
            WallArSessionHost.Of(_session).ShowFlat(true);
            yield return Wait(0.5f);
            WorldStatesDemo.TurnAway(_session, true);
            yield return Wait(2f);
            yield return Print("flat_premium_light");
        }

        private static IEnumerator Print(string name)
        {
            yield return Wait(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(Folder, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
