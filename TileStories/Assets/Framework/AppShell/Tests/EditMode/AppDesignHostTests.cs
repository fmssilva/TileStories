using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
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
            _styleBefore = ThemeController.Style;
            _motionBefore = ThemeController.Motion;
            _cutBefore = ThemeController.ReduceCut;
        }

        [TearDown]
        public void TearDown()
        {
            ThemeController.SetAppCells(null);
            ThemeController.SetStyle(_styleBefore);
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
        public void TheDesignFile_HoldsOnlyWhatDiffersFromTheDefaults_AndComesBackWhole()
        {
            var config = new WallConfigData { wall_id = "t" };
            var texts = CanonicalJsonWriter.Texts(WallDataFiles.Split(config));
            Assert.IsFalse(texts.ContainsKey(WallDataFileMap.AppDesignFile), "all defaults: no app/design.json is written");
            config.app_design.motion_reduced = AppDesignHost.Cut;
            config.app_design.theme.knobs.Add(new KnobCells { knob = "accent", cells = new List<ScopeCell> { new ScopeCell("style:premium|mode:light", "cobalt") } });
            texts = CanonicalJsonWriter.Texts(WallDataFiles.Split(config));
            Assert.IsTrue(texts.TryGetValue(WallDataFileMap.AppDesignFile, out var text), "a change writes app/design.json");
            StringAssert.Contains("\"format\": \"app.design\"", text);
            StringAssert.Contains("\"motion_reduced\": \"cut\"", text);
            var back = WallDataFiles.AssembleTexts(WallDataFiles.DocumentTexts(UnityEngine.JsonUtility.ToJson(config)));
            Assert.AreEqual(AppDesignHost.Cut, back.app_design.motion_reduced, "split and assembled: the same");
            Assert.AreEqual("cobalt", back.app_design.theme.knobs.Single().cells.Single().value);
            Assert.AreEqual(WallDataFileMap.AppDesignFamily, AppDocumentFamilies.Build().FamilyOf(WallDataFileMap.AppDesignFile).Id, "its family: what the live push filters on");
            CollectionAssert.Contains(new LivePlayModeDesignApplier().Families, WallDataFileMap.AppDesignFamily, "the design applier listens to it");
            Assert.AreEqual(BrightLightRule.Auto, new BrightLightSettings().mode, "bright light's defaults are the rule's");
            Assert.AreEqual(BrightLightRule.DefaultThreshold, new BrightLightSettings().threshold);
        }

        [Test]
        public void Apply_TheKnobsCells_TheStartStyle_ReduceMotionsCut_AndTheCues()
        {
            var design = new AppDesignSettings();
            design.theme.style = "playful";
            design.theme.knobs.Add(new KnobCells { knob = "accent", cells = new List<ScopeCell> { new ScopeCell("style:playful|mode:" + ThemeController.CurrentMode, "terracotta") } });
            design.motion_reduced = AppDesignHost.Cut;
            design.cues.sound = true;
            AppDesignHost.Apply(design);
            Assert.AreEqual("playful", ThemeController.Style, "the start style");
            Assert.AreEqual("terracotta", ThemeController.KnobShown("accent"), "the accent cell for Playful in this mode");
            Assert.AreEqual("sketchy", ThemeController.KnobShown("wobble"), "a knob with no cells shows Playful's own");
            Assert.IsTrue(ThemeController.ReduceCut, "Under Reduce Motion = Cuts");
            Assert.AreEqual(MotionLevel.Follow, ThemeController.Motion, "the motion knob's own (Follow) with the phone's setting");
            Assert.IsTrue(UiCueService.Settings.sound, "the cues' settings reach the service");
            design.theme.knobs.Clear();
            AppDesignHost.Apply(design);
            Assert.AreEqual("cobalt", ThemeController.KnobShown("accent"), "no cells: Playful's own accent again");
        }
    }
}
