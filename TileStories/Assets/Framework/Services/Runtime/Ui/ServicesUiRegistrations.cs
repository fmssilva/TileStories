using System;

namespace TileStories.Services
{
    // Services' screen sections: Settings' Downloads area (the visit pack's size and state).
    // Services' sections for a host screen (the Lab's sectionDef("settings","downloads"), services/packs.js). Here, not in
    // ServicesRegistrations: the section records are Services.Ui's, which the core assembly cannot name. AppScreens.Build calls it with
    // the area's own switch (App > 1.3.3 > Downloads in Settings, app/screens.json's settings.downloads, read at each call);
    // CompositionRootGuardTests holds that.
    public static class ServicesUiRegistrations
    {
        private const string Owner = "Services";

        // on: Downloads in Settings (null: always)
        public static void Register(SectionRegistry sections, Func<bool> on)
        {
            sections.Register(SectionRegistry.Settings, new SectionDef("downloads", "Downloads", "the visit pack's size and state", on, node: "app.screens.settings-and-you", owner: Owner));
        }
    }
}
