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
            CollectionAssert.AreEqual(new[] { "settings", "menu" }, set.Overlays.All.Select(o => o.Key).ToList());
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
    }
}
