using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The wall data validator's first rules (`_6.3_M1_Data_Kit/undo_and_io.md` section 5) over a temp copy of the real LivingRoom, each
    // rule broken once by hand the way a person or a merge would break a file. The shipped wall has no error.
    public class WallDataValidatorTests
    {
        private string _dir;
        private string Data => Path.Combine(_dir, "Data");

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetFullPath("Temp"), "__WallDataValidatorTests");
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
            WallDataStore.WriteFolder(Data, TestWall.LoadWithoutSwitches());
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private void Rewrite(string file, string from, string to)
        {
            string path = Path.Combine(Data, file);
            string text = File.ReadAllText(path);
            Assert.IsTrue(text.Contains(from), "precondition: " + file + " holds " + from);
            File.WriteAllText(path, text.Replace(from, to));
        }

        private static WallDataFinding Single(string dataFolder, ValidationMoment moment, string rule) =>
            WallDataValidator.Run(dataFolder, moment).Single(f => f.Message.Contains("(" + rule + ")"));

        [Test]
        public void TheShippedLivingRoom_HasNoError_AtAnyMoment()
        {
            foreach (var moment in new[] { ValidationMoment.Load, ValidationMoment.Save, ValidationMoment.Build })
                CollectionAssert.IsEmpty(WallDataValidator.Errors(WallDataValidator.Run(TestPaths.WallData, moment)), moment.ToString());
        }

        [Test]
        public void V1_AFileAtTheWrongPath_OrFromANewerEditor_IsAnError()
        {
            Rewrite("terms.json", "\"format\": \"terms\"", "\"format\": \"markers\"");
            Assert.IsTrue(Single(Data, ValidationMoment.Load, "V1").IsError);
            Rewrite("terms.json", "\"format\": \"markers\"", "\"format\": \"terms\"");
            Rewrite("terms.json", "\"version\": 1", "\"version\": 3");
            StringAssert.Contains("newer Editor", Single(Data, ValidationMoment.Load, "V1").Message);
        }

        [Test]
        public void V2_AStrayKey_IsAWarningInTheEditor_AndAnErrorAtBuild()
        {
            Rewrite("markers.json", "\"format\": \"markers\",", "\"format\": \"markers\",\n  \"marker_shpae\": \"circle\",");
            var atSave = Single(Data, ValidationMoment.Save, "V2");
            Assert.IsFalse(atSave.IsError, "never blocks an edit");
            StringAssert.Contains("marker_shpae", atSave.Message);
            Assert.IsTrue(Single(Data, ValidationMoment.Build, "V2").IsError, "a build refuses it");
        }

        [Test]
        public void V3_APlaceWhoseIdIsNotItsFileName_IsAnError()
        {
            Rewrite("places/lamp.json", "\"id\": \"lamp\"", "\"id\": \"the_lamp\"");
            var finding = WallDataValidator.Run(Data, ValidationMoment.Load).First(f => f.Message.Contains("(V3)"));
            Assert.AreEqual("places/lamp.json", finding.File);
        }

        [Test]
        public void V4_APlaceOrderThatListsAMissingFile_OrMissesAFile_IsAnError()
        {
            File.Delete(Path.Combine(Data, "places", "camera.json"));
            File.WriteAllText(Path.Combine(Data, "places", "stray.json"), "{\n  \"format\": \"place\",\n  \"version\": 1,\n  \"id\": \"stray\"\n}\n");
            var v4 = WallDataValidator.Run(Data, ValidationMoment.Load).Where(f => f.Message.Contains("(V4)")).ToList();
            Assert.IsTrue(v4.Any(f => f.Message.Contains("'camera', which has no file")), "the order names a file that is gone");
            Assert.IsTrue(v4.Any(f => f.File == "places/stray.json"), "a file the order misses");
            Assert.IsTrue(v4.All(f => f.IsError));
        }

        [Test]
        public void V5_AFileOutsideTheFamilies_OrADeveloperSwitchInAFile_IsAnError()
        {
            File.WriteAllText(Path.Combine(Data, "notes.json"), "{}");
            Assert.AreEqual("notes.json", Single(Data, ValidationMoment.Load, "V5").File);
            File.Delete(Path.Combine(Data, "notes.json"));
            Rewrite("markers.json", "\"effect_defaults\": {}", "\"effect_defaults\": {\"preview\": {\"enabled\": true}}");
            var finding = Single(Data, ValidationMoment.Load, "V5");
            Assert.IsTrue(finding.IsError);
            StringAssert.Contains("effect_defaults.preview", finding.Message);
        }

        [Test]
        public void V7_WordsInALanguageTheWallDoesNotHave_AreAWarning_NamingThePlace()
        {
            Rewrite("places/lamp.json", "\"lang\": \"pt\"", "\"lang\": \"fr\"");
            var finding = Single(Data, ValidationMoment.Load, "V7");
            Assert.IsFalse(finding.IsError);
            StringAssert.Contains("'fr'", finding.Message);
            StringAssert.DoesNotContain("places/", finding.Message, "the place by its name, not its file");
        }

        [Test]
        public void V8_TodaysChecks_RunFromTheValidator_AsWarnings()
        {
            Rewrite("places/lamp.json", "\"hierarchy_level_key\": \"", "\"hierarchy_level_key\": \"gone_");
            var findings = WallDataValidator.Run(Data, ValidationMoment.Build);
            Assert.IsTrue(findings.Any(f => !f.IsError && f.Message.Contains("Hierarchy Level")), "the moved hierarchy key check");
            CollectionAssert.IsEmpty(WallDataValidator.Errors(findings), "today's checks never block a build");
        }
    }
}
