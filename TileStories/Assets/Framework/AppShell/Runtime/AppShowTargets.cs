using System;
using System.Collections.Generic;
using TileStories.Card;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // The app's ONE show-target registry (DC-211), built at boot beside AppActions: each domain's resolver registered here, the one place
    // that names them (the card's poi: s: b:; Media's m: d: p: with its records and sets, MD-425; the wall's w:). Media hands a picture
    // index under a block back to the card (CardShowTargets.BlockPicture). The guide reads it through GuideActions.Targets (set by Boot),
    // never through a Card type; a duplicate prefix stops the boot naming it.
    public static class AppShowTargets
    {
        public static ShowTargetRegistry Current { get; private set; } = Build();

        public static void Boot()
        {
            Current = Build();
            GuideActions.Targets = () => Current;
            GuideActions.ShownPath = () => CardShowTargets.Here(UnityEngine.Object.FindFirstObjectByType<PoiCardHost>());
        }

        // The running app's: the scene's card host (its places and settings; its session's media records and sets; it opens an item and
        // moves the open page for the guide's show) and the wall
        public static ShowTargetRegistry Build()
        {
            PoiCardHost Host() => UnityEngine.Object.FindFirstObjectByType<PoiCardHost>();
            var card = CardShowTargets.OfScene();
            var media = new MediaShowTargets(() => Host()?.MediaRecords, subject => Host()?.MediaSetOf(subject) ?? MediaSet.Empty, card.BlockPicture,
                (subject, record) => Host() is { } h && h.OpenMedia(h.MediaSetOf(subject), record, null, MediaOrigin.Kind.GuideShow),
                path => Host()?.FollowMedia(path) ?? false);
            return Build(card, media, new WallShowTargets(() => AppLaunchHost.Wall));
        }

        // A wall's targets from its data alone (the Editor's 7.5 table: no card on screen); a place's set from its data (explicit, or
        // the card's files in the card's order)
        public static ShowTargetRegistry Build(Func<IReadOnlyList<POIData>> places, Func<CardSettings> settings,
            Func<IReadOnlyList<MediaRecord>> media = null)
        {
            CardShowTargets card = null;
            MediaSet SetOf(string subject)
            {
                if (subject == null || !subject.StartsWith(MediaSet.PlacePrefix)) return MediaSet.Empty;
                string id = subject.Substring(MediaSet.PlacePrefix.Length);
                POIData place = null;
                foreach (var p in places?.Invoke() ?? Array.Empty<POIData>()) if (p != null && p.id == id) { place = p; break; }
                if (place == null) return new MediaSet(subject, new List<MediaRecord>());
                return PlaceMediaSource.Set(place, media?.Invoke(), CardMediaFilesRule.Files(place, settings?.Invoke() ?? new CardSettings(), BlockRegistry.Shared));
            }
            card = new CardShowTargets(places, settings, null, SetOf);
            return Build(card, new MediaShowTargets(media, SetOf, card.BlockPicture), null);
        }

        // The card's resolver, Media's, and the wall's when a wall runs (the Editor's table has none)
        private static ShowTargetRegistry Build(CardShowTargets card, MediaShowTargets media, WallShowTargets wall)
        {
            var registry = new ShowTargetRegistry();
            card.RegisterInto(registry);
            media.RegisterInto(registry);
            wall?.RegisterInto(registry);
            return registry;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Current = Build();
    }
}
