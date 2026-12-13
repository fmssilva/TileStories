using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The screen router's rule against the Lab's recorded changes.
    // The screen router (the Lab's screen/router.js goScreen, sheetTo, setOverlay, closeOverlays, back, topOverlay; main.js mainOn): the
    // Lab's 11 scripted tap sequences replayed step by step (the screen, the stop, the history, the overlays, what Back would close, each
    // call's answer, the changes it announced: byte for byte the Lab's), the chrome over 448 cases, the card's stop and the home
    [Category("AppShell")]
    public class AppShellRouterTests
    {
        [Test]
        public void Router_TheLabsScripts_EveryStepTheLabsState()
        {
            var shell = new LabShell();
            Assert.AreEqual(11, LabAppShellFixture.RouterScripts.Length);
            foreach (var (name, ops, after) in LabAppShellFixture.RouterScripts)
            {
                var s = new RouterState();
                bool wall = true;
                for (int i = 0; i < ops.Length; i++)
                {
                    string[] a = ops[i].Split(':', '|');
                    var changes = new List<RouterChange>();
                    string ret = "";
                    if (a[0] == "go") changes = RouterRule.Go(s, a[1], shell.Screens, a.Length > 2 ? a[2] : null, a.Length > 3 && a[3] == "reset");
                    else if (a[0] == "sheet") changes = RouterRule.SheetTo(s, a[1], wall, shell.Screens);
                    else if (a[0] == "open") ret = RouterRule.SetOverlay(s, a[1], true, shell.Overlays, changes) ? "true" : "false";
                    else if (a[0] == "close") ret = RouterRule.SetOverlay(s, a[1], false, shell.Overlays, changes) ? "true" : "false";
                    else if (a[0] == "closeAll") changes = RouterRule.CloseAll(s, shell.Overlays);
                    else if (a[0] == "back") ret = RouterRule.Back(s, wall, shell.Screens, shell.Overlays, changes) ?? "null";
                    else if (a[0] == "wall") wall = a[1] == "1";
                    string line = string.Join("|", s.View, s.Stop, string.Join(",", s.Screens), string.Join(",", s.Overlays), RouterRule.Top(s) ?? "", ret,
                        string.Join(" ", changes));
                    Assert.AreEqual(after[i], line, name + ", step " + (i + 1) + " (" + ops[i] + ")");
                }
            }
            Assert.Throws<ArgumentException>(() => RouterRule.Go(new RouterState(), "nowhere", shell.Screens), "no screen: an error naming it");
            Assert.Throws<ArgumentException>(() => RouterRule.SetOverlay(new RouterState(), "nothing", true, shell.Overlays));
        }

        [Test]
        public void Chrome_EveryLabCase_TheLabsAnswer_TheCardsStop_TheHome()
        {
            var shell = new LabShell();
            Assert.AreEqual(1568, LabAppShellFixture.ChromeCases.Length);
            foreach (string c in LabAppShellFixture.ChromeCases)
            {
                string[] k = c.Split('=')[0].Split(',');
                var s = new RouterState { View = k[0], Stop = k[1] };
                if (k[6] != "") s.Overlays.Add(k[6]);
                // the camera's state (round L3g): on | off | denied+flat | denied+explore | later+flat | later+explore | noAR+explore
                string[] cam = k[2].Split('+');
                var flow = new AppFlowState { Camera = cam[0] == "denied" ? CameraPermission.Denied : CameraPermission.Allowed, CamLater = cam[0] == "later" };
                var cfg = new AppFlowConfig { CameraHardware = cam[0] != "off" && cam[0] != "noAR" };
                cfg.Main.noCam = cam.Length > 1 && cam[1] == "explore" && cam[0] != "noAR" ? "explore" : "flat";
                bool shows = RouterRule.ChromeShows(s, AppFlowRule.CameraOn(flow, cfg), k[4] == "1", k[5] == "1", shell.Overlays, k[3] == "1");
                Assert.AreEqual(c.Split('=')[1], shows ? "1" : "0", c);
            }
            Assert.AreEqual("half", RouterRule.CardStop(true, "half"));
            Assert.AreEqual("full", RouterRule.CardStop(false, "half"), "without the camera the card opens at Full");
            Assert.AreEqual("main", RouterRule.Home(true));
            Assert.AreEqual("explore", RouterRule.Home(false), "Explore is the no-camera home");
            Assert.IsTrue(RouterRule.SettingsHost("you") && RouterRule.SettingsHost("main") && !RouterRule.SettingsHost("explore"));
        }
    }
}
