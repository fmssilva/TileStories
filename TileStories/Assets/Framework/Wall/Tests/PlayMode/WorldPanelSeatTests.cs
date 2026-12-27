// A wall panel's seat under a finger and beside the Azu
// U-ONTAP-SEAT: a finger down on a key holds the panel's seat (HoldsSeat) and the tap lands; the pending seat comes after the finger lifts (slid off: no tap);
// in Playful the Azu Beside an open On tap no longer chases its seat (the panel keeps clear of where he goes, not of his hops).
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldPanelSeatTests : SearchSceneFixture
    {
        private const string Place = "painting";

        private WorldLayer Layer => WorldLayer.Of(Session);

        [UnityTearDown]
        public IEnumerator Leave()
        {
            OnTap.Close(false);
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Frames(3);
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Opened(string style)
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            yield return null;
            Object.FindFirstObjectByType<FlatWallView>()?.ZoomTo(2f);
            yield return Frames(4);
            var m = Marker(Place);
            float d = Vector3.Dot(m.transform.position - Cam.transform.position, Cam.transform.forward);
            Cam.transform.position += m.transform.position - Cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, d));
            ThemeController.SetTheme(style);
            ThemeController.SetMode("light");
            yield return Frames(4);
            Assert.IsTrue(OnTapHost.Tap(Session, Place), "On tap opened");
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.IsNotNull(OnTap.Panel, "its wall panel");
        }

        [UnityTest]
        public IEnumerator AFingerOnAKey_HoldsTheSeat_TheTapLands_TheSeatMovesAfterTheLift()
        {
            yield return Opened("premium");
            var panel = OnTap.Panel;
            var key = OnTap.View.Button(OnTapView.AboutKey);
            Assert.IsNotNull(key, "the About key");
            var px = ScreenOf(panel.Document, key);

            Vector3 at = default;
            IEnumerator Pending()
            {
                at = panel.transform.position;
                Assert.IsTrue(panel.HoldsSeat, "a finger down on the panel holds its seat");
                panel.State.Dx += 80;
                yield return Frames(4);
                Assert.Less(Vector3.Distance(at, panel.transform.position), 1e-4f, "a seat change waits while the finger is down");
            }
            yield return Finger(px, Pending, new Vector2(px.x, 700f));
            Assert.IsNotNull(OnTap.Panel, "a finger lifted off the panel taps nothing");
            Assert.IsFalse(panel.HoldsSeat, "the finger lifted off the panel");
            Assert.Greater(Vector3.Distance(at, panel.transform.position), 1e-3f, "the pending seat after the lift");

            panel.State.Dx = 0;
            yield return Frames(4);
            yield return new WaitForSecondsRealtime(0.3f);
            px = ScreenOf(panel.Document, key);
            string ran = "";
            void Ran(string id, bool ok) => ran += id + " ";
            OnTap.Ran += Ran;
            IEnumerator Moves()
            {
                at = panel.transform.position;
                panel.State.Dx += 80;
                yield return Frames(4);
                Assert.Less(Vector3.Distance(at, panel.transform.position), 1e-4f, "held under the tap");
            }
            yield return Finger(px, Moves);
            OnTap.Ran -= Ran;
            StringAssert.Contains(OnTapView.AboutKey, ran, "the tap landed on About while a seat change was pending");
        }

        [UnityTest]
        public IEnumerator Playful_TheAzuBesideAnOpenOnTap_LeavesItsSeatStill()
        {
            yield return Opened("playful");
            var panel = OnTap.Panel;
            var azu = Layer.Azu;
            float t0 = Time.realtimeSinceStartup;
            while (!(azu.Role == AzuRole.Beside && azu.Arrived) && Time.realtimeSinceStartup - t0 < 4f) yield return null;
            Assert.AreEqual(AzuRole.Beside, azu.Role, "the Azu Beside the open On tap");
            Assert.IsTrue(azu.Arrived, "the Azu arrives beside it (kind " + azu.Place.Kind + ", walking " + azu.Walking + ")");
            var first = panel.Box;
            var seats = new System.Collections.Generic.List<SpotBox>();
            for (int i = 0; i < 30; i++)
            {
                yield return null;
                seats.Add(panel.Box);
            }
            double worst = seats.Max(b => System.Math.Max(System.Math.Abs(b.X - first.X), System.Math.Abs(b.Y - first.Y)));
            Assert.Less(worst, 1.0, "the panel's seat holds for 30 frames; seats " + string.Join(" ", seats.Select(b => b.X.ToString("F0") + "," + b.Y.ToString("F0")).Distinct()));
        }
    }
}
