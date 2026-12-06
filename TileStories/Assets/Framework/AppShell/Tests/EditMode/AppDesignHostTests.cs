using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The boot's action registry and the wall's app/design.json, as a file and as applied.
    // The app's composition: the boot's one action registry (AppActions), and the wall's app/design.json (AppDesignSettings) as a file,
    // as a live push and as what AppDesignHost hands ThemeController and UiCueService.
    [Category("AppShell")]
    public class AppDesignHostTests
    {
        private string _styleBefore;
        private MotionLevel _motionBefore;
        private bool _cutBefore;

        [SetUp]
        public void SetUp()
        {
            _styleBefore = ThemeController.Theme;
            _motionBefore = ThemeController.Motion;
            _cutBefore = ThemeController.ReduceCut;
        }

        [TearDown]
        public void TearDown()
        {
            ThemeController.SetAppCells(null);
            ThemeController.SetThemeStyles(null);
            ThemeController.SetTheme(_styleBefore);
            ThemeController.SetMotion(_motionBefore, _cutBefore);
            UiCueService.Apply(null);
            SelectionEventBus.ResetState();
        }

        [Test]
        public void TheBootsRegistry_HasNoProblems_AndOpenTheCard_SelectsThePlace()
        {
            var registry = AppActions.Build();
            CollectionAssert.IsEmpty(registry.Problems(), "every action has a name, an icon, words and something to run");
            Assert.IsNotNull(registry.Find(CardActions.Card), "the card registers Open the card");
            Assert.IsTrue(registry.Run(CardActions.Card, new ActionContext { Place = "lamp" }), "it runs");
            Assert.AreEqual("lamp", SelectionEventBus.CurrentPoiId, "...by selecting the place, as a marker tap does");
            Assert.IsFalse(registry.Run(CardActions.Card, new ActionContext()), "no place: nothing to open");
            Assert.Throws<System.ArgumentException>(() => CardActions.Register(registry), "a key registered twice stops the boot");
        }

        [Test]
        public void TheDesignFile_IsItsOwnRecord_HoldsOnlyWhatDiffersFromTheDefaults_AndComesBackWhole()
        {
            var family = AppShellRegistrations.Design;
            Assert.IsFalse(family.IsConfig, "app/design.json is a record of its own: the wall's model holds no design");
            Assert.IsNull(typeof(WallConfigData).GetField("app_design"), "no design field on the wall's model");
            Assert.AreSame(family, AppDocumentFamilies.Build().FamilyOf("app/design.json"), "its family: what the live push filters on");
            CollectionAssert.Contains(new LivePlayModeDesignApplier().Families, family.Id, "the design applier listens to it");

            var design = new AppDesignSettings();
            var fresh = CanonicalJsonWriter.RecordText(design, family);
            StringAssert.Contains("\"format\": \"app.design\"", fresh);
            StringAssert.DoesNotContain("motion_reduced", fresh, "all defaults: only the header");
            design.motion_reduced = AppDesignHost.Cut;
            design.theme.knobs.Add(new KnobCells { knob = "accent", cells = new List<ScopeCell> { new ScopeCell("theme:premium|mode:light", "cobalt") } });
            string text = CanonicalJsonWriter.RecordText(design, family);
            StringAssert.Contains("\"motion_reduced\": \"cut\"", text);
            StringAssert.DoesNotContain("bright_light", text, "a group at its defaults is not written");
            var back = UnityEngine.JsonUtility.FromJson<AppDesignSettings>(text);
            Assert.AreEqual(AppDesignHost.Cut, back.motion_reduced, "written and read: the same");
            Assert.AreEqual("cobalt", back.theme.knobs.Single().cells.Single().value);
            Assert.AreEqual(BrightLightRule.Auto, back.bright_light.mode, "a dropped group reads its defaults");
            Assert.AreEqual(BrightLightRule.Auto, new BrightLightSettings().mode, "bright light's defaults are the rule's");
            Assert.AreEqual(BrightLightRule.DefaultThreshold, new BrightLightSettings().threshold);
        }

        [Test]
        public void Apply_TheKnobsCells_TheStartStyle_ReduceMotionsCut_AndTheCues()
        {
            var design = new AppDesignSettings();
            design.theme.theme = "playful";
            design.theme.knobs.Add(new KnobCells { knob = "accent", cells = new List<ScopeCell> { new ScopeCell("theme:playful|mode:" + ThemeController.CurrentMode, "terracotta") } });
            design.motion_reduced = AppDesignHost.Cut;
            design.cues.sound = true;
            AppDesignHost.Apply(design);
            Assert.AreEqual("playful", ThemeController.Theme, "the start style");
            Assert.AreEqual("terracotta", ThemeController.KnobShown("accent"), "the accent cell for Playful in this mode");
            Assert.AreEqual("sketchy", ThemeController.KnobShown("wobble"), "a knob with no cells shows Playful's own");
            Assert.IsTrue(ThemeController.ReduceCut, "Under Reduce Motion = Cuts");
            Assert.AreEqual(MotionLevel.Follow, ThemeController.Motion, "the motion knob's own (Follow) with the phone's setting");
            Assert.IsTrue(UiCueService.Settings.sound, "the cues' settings reach the service");
            design.theme.knobs.Clear();
            AppDesignHost.Apply(design);
            string own = ThemeController.OwnPicks(ThemeController.Load(ThemeController.DefaultThemeKey), "playful")["accent"];
            Assert.AreNotEqual("terracotta", own, "precondition: Playful's own accent is not the cell's");
            Assert.AreEqual(own, ThemeController.KnobShown("accent"), "no cells: Playful's own accent again (its style's, read from the theme)");
        }

        // App > 1.1 Themes: the wall's own Theme -> style map over the theme asset's; the root's style class and the knobs' own follow it
        [Test]
        public void Apply_TheStyleEachThemeWears_TheWallsPickOverTheAssets_AnEmptyOrUnknownOneTheAssets()
        {
            // - a root marked in the look shown now (a root with no panel is not re-marked later: mark it again after each push)
            var root = new VisualElement();
            var design = new AppDesignSettings();
            design.theme.theme = "premium";
            AppDesignHost.Apply(design);
            ThemeController.Apply(root);
            Assert.AreEqual("glass", ThemeController.StyleShown, "precondition: Premium wears the asset's Glass");
            Assert.IsTrue(root.ClassListContains("ts-style-glass"), "precondition: the root wears Glass");
            Assert.AreNotEqual("sketchy", ThemeController.KnobShown("wobble"), "precondition: Glass's own wobble is not Balloons'");

            design.themes.premium = "balloons";
            AppDesignHost.Apply(design);
            ThemeController.Apply(root);
            Assert.AreEqual("balloons", ThemeController.StyleShown, "the wall's pick: Premium wears Balloons");
            Assert.IsTrue(root.ClassListContains("ts-style-balloons") && !root.ClassListContains("ts-style-glass"), "the root wears Balloons");
            Assert.AreEqual("sketchy", ThemeController.KnobShown("wobble"), "the knobs show Balloons' own");
            Assert.AreEqual("premium", ThemeController.Theme, "the Theme stays the visitor's");

            design.themes.premium = "paper";
            AppDesignHost.Apply(design);
            Assert.AreEqual("glass", ThemeController.StyleShown, "a style the catalogue lacks: the asset's");
            design.themes.premium = "";
            AppDesignHost.Apply(design);
            ThemeController.Apply(root);
            Assert.AreEqual("glass", ThemeController.StyleShown, "an empty pick: the asset's");
            Assert.IsTrue(root.ClassListContains("ts-style-glass"), "the root wears Glass again");
        }
    }
}
