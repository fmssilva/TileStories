using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The composed screen registries and the app's router's changes.
    // The composed screen registries and the app's router: its changes in order, and the guard that no owner's screens go uncomposed.
    [Category("AppShell")]
    public class AppRouterTests
    {
        [Test]
        public void TheComposedRegistries_HoldAppShellsOwn_WithNoProblem()
        {
            var set = AppScreens.Build();
            CollectionAssert.IsEmpty(set.Problems());
            CollectionAssert.AreEqual(new[] { "start", "main", "explore", "you" }, set.Screens.All.Select(s => s.Key).ToList());
            CollectionAssert.AreEqual(new[] { "settings", "path", "menu" }, set.Overlays.All.Select(o => o.Key).ToList());
            Assert.IsTrue(set.Overlays.Find("settings").HidesChrome, "Settings covers the main screen's chrome");
        }

        [Test]
        public void AScriptOfGoOpenBack_RaisesOneChangeEach_InOrder()
        {
            var router = new AppRouter(AppScreens.Build());
            var lines = new List<string>();
            router.Changed += c => lines.Add(c.ToString());
            router.Go("start", RouterRule.Closed, true);
            router.Go("main", RouterRule.Closed, true);
            router.Go("explore");
            router.Open("settings");
            Assert.AreEqual("settings", router.Back());
            Assert.AreEqual("explore", router.Back());
            router.SheetTo(RouterRule.Half);
            Assert.AreEqual("sheet", router.Back());
            Assert.IsNull(router.Back(), "nothing left to go back to");
            CollectionAssert.AreEqual(new[]
            {
                "screen::start:closed:closed::",
                "screen:start:main:closed:closed::",
                "screen:main:explore:closed:closed::",
                "open:explore:explore:closed::settings:",
                "close:explore:explore:closed::settings:",
                "screen:explore:main:closed:closed::back",
                "stop:main:main:half:closed::",
                "stop:main:main:closed:half::",
            }, lines);
            Assert.Throws<ArgumentException>(() => router.Go("nowhere"), "an unknown screen is an error naming it");
        }

        // The path's port (U-AP1a, NB-73): Visit/Back raise PageReturned with the line's state; ✕ raises "" first; the page's own steps first
        [Test]
        public void ThePathPort_PageReturnedWithState_InnerStepsFirst_NamesAndRows()
        {
            var router = new AppRouter(AppScreens.Build()) { NameOf = a => a == RouterRule.Main ? "Home" : a.ToUpperInvariant() };
            var returned = new List<string>();
            router.PageReturned += (a, st) => returned.Add(a + "=" + (st ?? "null"));
            router.Go("main", RouterRule.Half, true);
            Assert.IsNull(router.Crumb(), "a base: no crumb");
            router.Visit("poi:a", "card", start: true, state: "a0");
            router.Keep("poi:a", "a1");
            router.Visit("poi:a/b:k", "block");
            Assert.AreEqual("poi:a/b:k", router.Here);
            var crumb = router.Crumb();
            Assert.AreEqual(("Home", "POI:A", "", 0, 2), (crumb.Base, crumb.Place, crumb.Previous, crumb.Skipped, crumb.Pages));
            var rows = router.List();
            Assert.AreEqual(new[] { "POI:A/B:K", "POI:A" }, rows.Select(r => r.Name).ToArray());
            Assert.IsTrue(rows[0].Here && !rows[0].Start && rows[1].Start && !rows[1].Here);

            int inner = 1;
            router.InnerBack = () => inner-- > 0;
            Assert.AreEqual("inner", router.Back(), "the shown page's own step first (Q1)");
            Assert.AreEqual(3, router.State.History.Count);
            router.Open("settings");
            inner = 1;
            Assert.AreEqual("settings", router.Back(), "an overlay before the page's own steps");
            Assert.AreEqual(1, inner, "InnerBack not asked while an overlay is open");
            inner = 0;
            Assert.AreEqual(RouterRule.PageChange, router.Back());
            CollectionAssert.AreEqual(new[] { "poi:a=a1" }, returned, "one line back: the root with its kept state");
            Assert.AreEqual(RouterRule.PageChange, router.Back());
            Assert.AreEqual("=null", returned.Last(), "the root's Back = ✕: the path closed");
            Assert.AreEqual(RouterRule.Closed, router.Stop);
            Assert.AreEqual("", router.Here);
        }

        [Test]
        public void ReturnTo_RaisesPageReturned_ClosePath_GoesToTheBase()
        {
            var router = new AppRouter(AppScreens.Build());
            var returned = new List<string>();
            router.PageReturned += (a, st) => returned.Add(a);
            router.Go("explore", RouterRule.Closed, true);
            router.Visit("poi:a", "card", start: true);
            router.Go("main", RouterRule.Full);
            router.Visit("poi:b", "card");
            router.Visit("poi:c", "card");
            Assert.IsTrue(router.ReturnTo("poi:b"));
            Assert.IsFalse(router.ReturnTo("poi:b"), "the page shown: nothing");
            router.ClosePath();
            CollectionAssert.AreEqual(new[] { "poi:b", "" }, returned);
            Assert.AreEqual("explore", router.View, "✕ to the base the path started at (NB-71)");
        }

        // Every public static Register(<registry>) of a *Registrations type in the shipping assemblies, as (owner, call)
        private static List<(string Owner, Action<T> Register)> Registers<T>()
        {
            var found = new List<(string, Action<T>)>();
            foreach (var type in SourceRoots.RuntimeAssemblies().SelectMany(a => a.GetTypes()).Where(t => t.Name.EndsWith("Registrations")))
            {
                var m = type.GetMethod("Register", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(T) }, null);
                if (m != null) found.Add((type.Name, r => m.Invoke(null, new object[] { r })));
            }
            return found;
        }

        private static List<string> NotComposed<T, TDef>(IEnumerable<(string Owner, Action<T> Register)> registers, T composed)
            where T : KeyedRegistry<TDef>, new() where TDef : class
        {
            var missing = new List<string>();
            foreach (var (owner, register) in registers)
            {
                var fresh = new T();
                register(fresh);
                missing.AddRange(fresh.All.Where(d => !composed.All.Any(c => KeyOf(c) == KeyOf(d))).Select(d => owner + ": " + KeyOf(d)));
            }
            return missing;
        }

        private static string KeyOf(object def) => (string)def.GetType().GetField("Key").GetValue(def);

        [Test]
        public void EveryDomainsScreensAndOverlays_AreComposed_AndAPlantedOneFails()
        {
            var set = AppScreens.Build();
            var screens = Registers<ScreenRegistry>();
            Assert.IsTrue(screens.Any(r => r.Owner == "AppShellRegistrations"), "precondition: AppShell's own Register was found");
            CollectionAssert.IsEmpty(NotComposed<ScreenRegistry, ScreenDef>(screens, set.Screens), "a domain registers a screen AppScreens.Build never calls");
            CollectionAssert.IsEmpty(NotComposed<OverlayRegistry, OverlayDef>(Registers<OverlayRegistry>(), set.Overlays), "an overlay AppScreens.Build never calls");
            var planted = new List<(string, Action<ScreenRegistry>)> { ("GeoRegistrations", r => r.Register(new ScreenDef("city", "The city", "", "Geo"))) };
            CollectionAssert.AreEqual(new[] { "GeoRegistrations: city" }, NotComposed<ScreenRegistry, ScreenDef>(planted, set.Screens));
        }

        // AP1b: PathChanged once per change of the path or of its list (a head redraws), never for a stop; the crumb names its base's key
        // (✕'s name); a row's picture from PictureOf
        [Test]
        public void PathChanged_OncePerPathChange_BaseKeyAndPictures()
        {
            var router = new AppRouter(AppScreens.Build()) { PictureOf = a => a == "poi:a" ? "pics/a.jpg" : "" };
            int changed = 0;
            router.PathChanged += () => changed++;
            router.Go("main", RouterRule.Half, true);
            Assert.AreEqual(0, changed, "a base: no path change");
            router.Visit("poi:a", "card", start: true);
            Assert.AreEqual(1, changed, "a page visited");
            router.Keep("poi:a", null);
            Assert.AreEqual(1, changed, "a state kept: the path is the same");
            router.Visit("poi:a/b:k", "block");
            Assert.AreEqual(2, changed);
            Assert.AreEqual("main", router.Crumb().BaseKey, "the base's key: path_close_main");
            Assert.AreEqual(new[] { "", "pics/a.jpg" }, router.List().Select(r => r.Picture).ToArray());
            router.Open(PathList.Overlay);
            Assert.AreEqual(3, changed, "the list opened");
            router.SheetTo(RouterRule.Full);
            Assert.AreEqual(3, changed, "a stop is no path change");
            router.Back();
            Assert.AreEqual(4, changed, "Back closed the list first");
            Assert.AreEqual("poi:a/b:k", router.Here);
            router.ClosePath();
            Assert.AreEqual(5, changed, "✕: the path emptied");
            Assert.IsNull(router.Crumb());
        }
    }
}
