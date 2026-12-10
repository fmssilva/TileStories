using System;
using System.Collections.Generic;
using TileStories.Card;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's ONE show-target registry (DC-211), built at boot beside AppActions: each domain's resolver registered here, the one place
    // that names them (the card's poi: s: b: m: d: today; the wall's w: with U-DC11; Media's p: with its records). The guide reads it
    // through GuideActions.Targets (set by Boot), never through a Card type; a duplicate prefix stops the boot naming it.
    public static class AppShowTargets
    {
        public static ShowTargetRegistry Current { get; private set; } = Build();

        public static void Boot()
        {
            Current = Build();
            GuideActions.Targets = () => Current;
            GuideActions.ShownPath = () => CardShowTargets.Here(UnityEngine.Object.FindFirstObjectByType<PoiCardHost>());
        }

        public static ShowTargetRegistry Build() => Build(CardShowTargets.OfScene());

        // A wall's targets from its data alone (the Editor's 7.5 table: no card on screen)
        public static ShowTargetRegistry Build(Func<IReadOnlyList<POIData>> places, Func<CardSettings> settings,
            Func<IReadOnlyList<MediaRecord>> media = null) =>
            Build(new CardShowTargets(places, settings, null, media));

        private static ShowTargetRegistry Build(CardShowTargets card)
        {
            var registry = new ShowTargetRegistry();
            card.RegisterInto(registry);
            return registry;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Current = Build();
    }
}
