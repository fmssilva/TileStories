using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's screens as composed: the four registries every owner's Register fills
    public sealed class AppScreenSet
    {
        public readonly ScreenRegistry Screens = new ScreenRegistry();
        public readonly OverlayRegistry Overlays = new OverlayRegistry();
        public readonly SectionRegistry Sections = new SectionRegistry();
        public readonly FootControlRegistry FootControls = new FootControlRegistry();

        // Every registry's problems (an Editor name missing), one line each
        public List<string> Problems()
        {
            var all = new List<string>();
            all.AddRange(Screens.Problems());
            all.AddRange(Overlays.Problems());
            all.AddRange(FootControls.Problems());
            return all;
        }
    }

    // The app's screen registries and its router, built at boot from every domain's registrations.
    // AppShell is the composition root (as AppActions): the one place that names each owner's Register(ScreenRegistry) /
    // Register(OverlayRegistry) / Register(SectionRegistry) / Register(FootControlRegistry). Today AppShell's own (Start, the wall's
    // screen, Explore, You; the Settings overlay), the Guide's panel and Services' Settings › Downloads area; the other screens and overlays join with their owners' blocks. The views are made
    // lazily by key (Views: the owner's factory), by AppScreensHost.
    public static class AppScreens
    {
        // The registries the running app reads and its one router (built at boot)
        public static AppScreenSet Current { get; private set; } = Build();
        public static AppRouter Router { get; private set; }

        // A screen's view by key: made when the screen first shows (a key with none is an empty screen on the page's ground)
        public static readonly Dictionary<string, Func<VisualElement>> Views = new Dictionary<string, Func<VisualElement>>();

        // Build the registries and the router afresh at boot; the router becomes the port lower domains read
        public static void Boot()
        {
            Current = Build();
            Router = new AppRouter(Current);
            // - the path's list shows each card page's picture (the card's places, read when the list opens)
            Router.PictureOf = address => TileStories.Card.CardPath.PictureOf(address, UnityEngine.Object.FindFirstObjectByType<TileStories.Card.PoiCardHost>()?.Places);
            ScreenRouter.Use(Router);
        }

        // Every domain's screens, overlays, sections and foot controls, in registration order (the Editor's lists)
        public static AppScreenSet Build()
        {
            var set = new AppScreenSet();
            AppShellRegistrations.Register(set.Screens);
            AppShellRegistrations.Register(set.Overlays);
            GuideRegistrations.Register(set.Overlays);
            OnboardingQuestions.Register(set.Sections, AppLaunchHost.Facts);
            ServicesUiRegistrations.Register(set.Sections, () => AppLaunchHost.Settings.settings.downloads);
            return set;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            Current = Build();
            Router = null;
            Views.Clear();
        }
    }
}
