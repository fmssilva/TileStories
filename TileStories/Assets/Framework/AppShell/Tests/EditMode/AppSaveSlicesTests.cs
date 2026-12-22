using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Find;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The composed save slices: ids, owners, forget kinds, every saved key declared.
    [Category("AppShell")]
    public class AppSaveSlicesTests
    {
        [Test]
        public void TheComposedSlices_AreServicesThenCardThenFindThenGuide()
        {
            CollectionAssert.AreEqual(new[] { "profile", "prefs", "consent", "packs", "study", "card", "find", "guide", "guidance", "routes" },
                AppSaveSlices.Build().All.Select(s => s.Id).ToList());
        }

        [Test]
        public void TheComposedSlices_MatchTheReference_OwnerAndWhatNewVisitorDoes()
        {
            var composed = AppSaveSlices.Build();
            CollectionAssert.IsEmpty(SaveSlices.Differences(composed, SaveSlices.V1, new[] { "M2a" }), "ids, owners and forget kinds of the frozen table");
            var study = composed.Of(SaveSlices.Study);
            Assert.AreEqual(("Services", ForgetKind.Keep), (study.Owner, study.Forget), "the study's slice is Services' and kept");
            CollectionAssert.AreEqual(new[] { "packs", "study" }, composed.Forget().Keep, "New visitor keeps the downloads and the study's own");
            CollectionAssert.AreEqual(new[] { "profile", "prefs", "consent", "card", "find", "guide", "guidance", "routes" }, composed.Forget().Clear);
        }

        [Test]
        public void EveryKeyTheAppSaves_IsDeclaredByItsOwnersSlice_AndAPlantedOneByNone()
        {
            var slices = AppSaveSlices.Build();
            var keys = new (string Key, string Slice)[]
            {
                (new CardLocalState(new MemoryCardStateStore(), "wall").KeyOf("lamp", "block_1", "answer-0"), "card"),
                (ProfileService.Key(ProfileService.Lang), "profile"),
                (ProfileService.Key(ProfileService.Mode), "profile"),
                (ServicesSaveKeys.Sounds, "prefs"),
                (AppSettings.Service.Key(ServicesSettings.SoundVibration).StoreKey, "prefs"),
                (RecentSearchesManager.PREFS_KEY, "find"),
                (ViewModeControl.LastViewPrefsKey, "find"),
                (ServicesSaveKeys.ConsentAnswer, "consent"),
                (ServicesSaveKeys.ConsentWho, "consent"),
                (ServicesSaveKeys.AnonymousId, "consent"),
                (ServicesSaveKeys.Session, "consent"),
                (ServicesSaveKeys.SessionStarted, "consent"),
                (ServicesSaveKeys.Adaptation, "study"),
                (ServicesSaveKeys.Condition, "study"),
                (ServicesSaveKeys.ProfilePrefix + "audience", "profile"),
                (ServicesSaveKeys.PacksPrefix + "base", "packs"),
                (TileStories.Guide.GuideRegistrations.TourPlaceKey("painting"), "guide"),
                (TileStories.Guide.GuideRegistrations.Visits, "guidance"),
            };
            foreach (var (key, slice) in keys) Assert.AreEqual(slice, slices.OwnerOf(key)?.Id, key);
            CollectionAssert.IsEmpty(slices.Undeclared(keys.Select(k => k.Key)));
            CollectionAssert.AreEqual(new[] { "geo.planted" }, slices.Undeclared(new[] { "geo.planted", ServicesSaveKeys.Sounds }), "a planted key no slice declares is named");
        }

        [Test]
        public void TheAppsStore_IsTheSliceFileStore_ComposedForTheEditor()
        {
            Assert.IsInstanceOf<SliceFileStore>(DeviceStateStore.App, "the Editor's load composed it (AppStateEditorBoot)");
        }
    }
}
