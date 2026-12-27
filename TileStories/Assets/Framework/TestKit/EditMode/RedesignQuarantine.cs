using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    // The redesign quarantine (_6.0 section 9), in one place.
    // The tests that guard a look or element the plan redesigns (the card's looks before G1-G43, the Cards container look, the navigation elements until their rebuild) carry [Ignore("redesign: <what>; <block id>")] and are never fixed: their block rewrites or deletes them.
    // Stable contracts never enter. The list and the source attributes agree; Count is the number of quarantined test methods.
    public static class RedesignQuarantine
    {
        public const string ReasonPrefix = "redesign: ";

        public const int Count = 48;

        public static readonly IReadOnlyList<string> Entries = new[]
        {
            "TileStories.Tests.ThemeFrameSceneTests",
            "TileStories.Tests.SectionSheetSceneTests",
            "TileStories.Tests.CardLightSceneTests",
            "TileStories.Tests.PoiCardBrightPageSceneTests",
            "TileStories.Tests.PoiCardChromeMarksSceneTests",
            "TileStories.Tests.PoiCardHeroSceneTests.EveryWordOfTheHero_ReadsAgainstThePictureRightAroundItsLetters",
            "TileStories.Tests.PoiCardHeroSceneTests.TheTone_IsDrawnAtTheWorkedOutStrength_AtTheWords_AndIsNothingAtTheFarSide",
            "TileStories.Tests.PoiCardHeroSceneTests.TheHalo_IsTwoLayers_ABackLabelUnderEveryWord_AndOnTheRenderItDarkensTheRingRoundTheTitle",
            "TileStories.Tests.PoiCardHeroSceneTests.EveryWordsOnPictureLook_DrawsWhatItSays",
            "TileStories.Tests.PoiCardHeroSceneTests.Scrolling_TheToneRisesWithTheWords_AndThePicturesFootKeepsItsDarkening_NoCutEdge",
            "TileStories.Tests.PoiCardHeroSceneTests.ToneSpread_LessDarkensLessOfThePicture_AndEveryWordStillReads",
            "TileStories.Tests.PoiCardHeroSceneTests.ADarkHero_GetsLessToneThanALightOne_TheToneIsOnlyAsStrongAsThePictureNeeds",
            "TileStories.Tests.PoiCardSectionsSceneTests.EveryOptionValue_ChangesWhatTheSectionsDraw",
            "TileStories.Tests.PoiCardSectionsSceneTests.StartTimesColour_TheGroundUnderTheStart_IsTintedByEachColour_OnTheRender",
            "TileStories.Tests.PoiCardSectionsSceneTests.TheTint_IsABandUnderTheStart_FadingToThePaperAtTintDepth_OnTheRender",
            "TileStories.Tests.PoiCardSectionsSceneTests.EveryEyebrowAndBodyText_Keeps7To1_OverEveryStart_AtIntensityMax_LightAndDark",
            "TileStories.Tests.PoiCardNavBarSceneTests.TheRaisedBump_IsOneBellWhosePeakIsTheDiscsTop_OnTheRender",
            "TileStories.Tests.PoiCardNavBarSceneTests.EveryOptionValue_ChangesWhatTheVisitorSees",
            "TileStories.Tests.PoiCardNavBarSceneTests.TheLabels_ReadAt7To1_OnTheRealRender_OnEveryFill_OverTheHeroAndAfterIt",
            "TileStories.Tests.PoiCardNavBarSceneTests.Deformation_OnTheCardsRender_ABellAFlatEdgeOrACradle_TheDiscNeverMoves",
            "TileStories.Tests.PoiCardNavBarSceneTests.IconColour_EveryGroupsIconReadsOnEveryFill_AndEachChosenDiscWearsItsGroup_LightAndDark",
            "TileStories.Tests.CardStoryGalleryTests.EveryElementSheet_OnItsPage_EveryOptionDrawn_FitsAndReadsSevenToOne_InBothModes",
            "TileStories.Tests.CardStoryGalleryTests.TheOpenRow_PlainNudgeShine_AsFrameSequences_TheBrightestFrameAtSevenToOne",
            "TileStories.Tests.CardStoryMediaGalleryTests.EveryMediaSheet_OnItsPage_EveryWidthAndFrame_FitsAndItsWordsReadSevenToOne_InBothModes",
            "TileStories.Tests.PoiCardFullViewSiblingsSceneTests.TheCardsIcons_RenderAsOneSheet_OnAnUnreadChipAndOnTheChipBeingRead",
            "TileStories.Tests.PoiCardPageChromeSceneTests.AFullBleedPicture_ReachesThePhonesEdges_WhileTheTextKeepsItsGutter",
            "TileStories.Tests.PoiCardLayoutSceneTests.Tabs_WithTheBarOffAndNeitherBar_UsesTheFamilyPager_AndACardWithNothingToSwitchBetweenScrolls",
            "TileStories.Tests.PoiCardPaintingSceneTests.LampResidential_DrawsItsContentsBlock_AndNothingOfItsCardIsLeftOut",
            "TileStories.Editor.Tests.CardLayoutRuleTests.TheContentsRows_SectionsFirstByDefault_AlwaysForTheCardsOwnBlock_AndEveryBlockWhereAsked",
            "TileStories.Editor.Tests.CardLayoutRuleTests.TheOpenersWordsAndThePagersName_PerLayout_TabsDropTheOpenersWords_PagesDropThePagersName",
        };

        public static Dictionary<string, string> Declared()
        {
            var found = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var type in TestTypes())
            {
                string classReason = RedesignReason(type);
                if (classReason != null) found[type.FullName] = classReason;
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    string reason = RedesignReason(method);
                    if (reason != null) found[type.FullName + "." + method.Name] = reason;
                }
            }
            return found;
        }

        public static int QuarantinedTestMethods()
        {
            int n = 0;
            foreach (var type in TestTypes())
            {
                bool wholeClass = RedesignReason(type) != null;
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                    if (IsTest(method) && (wholeClass || RedesignReason(method) != null)) n++;
            }
            return n;
        }

        private static IEnumerable<Type> TestTypes() =>
            AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name == "TileStories.Tests.Runtime" || a.GetName().Name == "TileStories.Editor.Tests")
                .SelectMany(a => a.GetTypes());

        public static Dictionary<string, string> AllIgnoreReasons()
        {
            var found = new Dictionary<string, string>(StringComparer.Ordinal);
            var types = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name.StartsWith("TileStories.", StringComparison.Ordinal) && a.GetName().Name.Contains(".Tests"))
                .SelectMany(a => a.GetTypes());
            foreach (var type in types)
            {
                string classReason = IgnoreReason(type);
                if (classReason != null) found[type.FullName] = classReason;
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    string reason = IgnoreReason(method);
                    if (reason != null) found[type.FullName + "." + method.Name] = reason;
                }
            }
            return found;
        }

        public static bool EndsWithABlock(string reason) =>
            reason != null && System.Text.RegularExpressions.Regex.IsMatch(reason, @"(^|[\s,;])([A-Z]{1,3}\d+[a-z]?\d*|PUB|PR)$");

        private static string IgnoreReason(MemberInfo member)
        {
            var ignore = member.GetCustomAttributesData().FirstOrDefault(d => d.AttributeType == typeof(IgnoreAttribute));
            return ignore == null || ignore.ConstructorArguments.Count == 0 ? null : ignore.ConstructorArguments[0].Value as string;
        }

        private static bool IsTest(MethodInfo m) =>
            m.GetCustomAttributes(true).Any(a => a is TestAttribute || a.GetType().Name == "UnityTestAttribute" || a is TestCaseAttribute
                || a is TestCaseSourceAttribute);

        private static string RedesignReason(MemberInfo member)
        {
            var ignore = member.GetCustomAttributesData().FirstOrDefault(d => d.AttributeType == typeof(IgnoreAttribute));
            if (ignore == null || ignore.ConstructorArguments.Count == 0) return null;
            string reason = ignore.ConstructorArguments[0].Value as string;
            return reason != null && reason.StartsWith(ReasonPrefix, StringComparison.Ordinal) ? reason : null;
        }
    }

    [Category("TestKit")]
    public class RedesignQuarantineTests
    {
        [Test]
        public void TheListAndTheIgnoreAttributes_NameTheSameTests()
        {
            var declared = RedesignQuarantine.Declared();
            Assert.Greater(declared.Count, 0, "precondition: the reflection found the quarantine's [Ignore] reasons");
            var unlisted = declared.Keys.Where(k => !RedesignQuarantine.Entries.Contains(k)).OrderBy(k => k).ToList();
            Assert.IsEmpty(unlisted, "quarantined in the source but not in RedesignQuarantine.Entries:\n  " + string.Join("\n  ", unlisted));
            var stale = RedesignQuarantine.Entries.Where(e => !declared.ContainsKey(e)).ToList();
            Assert.IsEmpty(stale, "listed but carrying no [Ignore(\"redesign: ...\")]: delete them from the list:\n  " + string.Join("\n  ", stale));
            Assert.AreEqual(RedesignQuarantine.Entries.Count, RedesignQuarantine.Entries.Distinct().Count(), "each entry once");
        }

        [Test]
        public void EveryIgnore_EndsWithTheIdOfTheBlockThatRevisitsIt()
        {
            var reasons = RedesignQuarantine.AllIgnoreReasons();
            Assert.GreaterOrEqual(reasons.Count, RedesignQuarantine.Declared().Count, "precondition: the scan finds every quarantined test");
            var nameless = reasons.Where(p => !RedesignQuarantine.EndsWithABlock(p.Value)).Select(p => p.Key + ": " + p.Value).OrderBy(l => l).ToList();
            Assert.IsEmpty(nameless, "an [Ignore] that names no block (end its reason with \", M2b\" or the block that revisits it):\n  " + string.Join("\n  ", nameless));
        }

        [Test]
        public void TheBlockRule_TakesAnIdAtTheEnd_AndNothingElse()
        {
            Assert.IsTrue(RedesignQuarantine.EndsWithABlock("redesign: the bar; the card onto the global tokens G1-G43, M2b"));
            Assert.IsTrue(RedesignQuarantine.EndsWithABlock("redesign: the pager; the rebuild after the pilot, M12a"));
            Assert.IsTrue(RedesignQuarantine.EndsWithABlock("a flake; owner: the next card block, M2b"));
            Assert.IsFalse(RedesignQuarantine.EndsWithABlock("a flake; owner: the next card block"));
            Assert.IsFalse(RedesignQuarantine.EndsWithABlock("redesign: the bar; M2 - the card onto the global tokens G1-G43"));
            Assert.IsFalse(RedesignQuarantine.EndsWithABlock(null));
        }

        [Test]
        public void EveryReason_SaysWhatItMeasures_AndTheBlockThatRevisitsIt()
        {
            foreach (var pair in RedesignQuarantine.Declared())
            {
                string body = pair.Value.Substring(RedesignQuarantine.ReasonPrefix.Length);
                int semicolon = body.IndexOf("; ", StringComparison.Ordinal);
                Assert.Greater(semicolon, 0, pair.Key + ": the reason names what it measures, then '; ' and the block");
                Assert.IsNotEmpty(body.Substring(semicolon + 2).Trim(), pair.Key + ": the block that revisits it");
            }
        }

        [Test]
        public void TheCount_IsTheNumberOfQuarantinedTestMethods()
        {
            Assert.AreEqual(RedesignQuarantine.Count, RedesignQuarantine.QuarantinedTestMethods());
        }
    }
}
