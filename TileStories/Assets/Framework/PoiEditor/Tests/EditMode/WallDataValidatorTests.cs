using System.IO;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Tests;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The wall data validator's first rules (`_6.3_M1_Data_Kit/undo_and_io.md` section 5) over a temp copy of the real LivingRoom, each
    // rule broken once by hand the way a person or a merge would break a file. The shipped wall has no error.
    [Category("PoiEditor")]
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

        // The real LivingRoom's time beside the hand-written copy's files
        private string CopyTheTime()
        {
            string file = Path.Combine(Data, WallTimeRegistrations.Time.Path);
            File.Copy(Path.Combine(TestPaths.WallData, WallTimeRegistrations.Time.Path), file);
            return file;
        }

        // V8: a place with no name in a wall language is a warning naming it (by name, its id beside), never an error; one with every
        // language's name has none
        [Test]
        public void APlaceWithNoNameInALanguage_IsAWarningNamingIt()
        {
            var config = new TileStories.Data.WallConfigData { langs = WallLanguageRule.Of("en", "pt") };
            config.pois.Add(new TileStories.Data.POIData { id = "gate", name = new List<TileStories.Services.ScopeCell> { new TileStories.Services.ScopeCell("en", "North gate") } });
            config.pois.Add(new TileStories.Data.POIData { id = "keep", name = PlaceText.Words("Keep", config.langs) });
            config.pois.Add(new TileStories.Data.POIData { id = "blank" });
            var findings = new List<WallDataFinding>();
            WallDataValidator.CheckPlaceNames(config, findings);
            Assert.AreEqual(2, findings.Count, string.Join("; ", findings.Select(f => f.Message)));
            Assert.IsTrue(findings.All(f => !f.IsError), "a warning, never a block");
            Assert.AreEqual("places/gate.json", findings[0].File);
            StringAssert.Contains("'North gate' (gate) has no name in 'pt'", findings[0].Message);
            StringAssert.Contains("with no name (blank) has no name in 'en', 'pt'", findings[1].Message);
        }

        [Test]
        public void TheShippedLivingRoom_HasTheSameFindingsAsBeforeTheFamilies_AndNoneFromItsTime()
        {
            foreach (var moment in new[] { ValidationMoment.Load, ValidationMoment.Save, ValidationMoment.Build })
            {
                var findings = WallDataValidator.Run(TestPaths.WallData, moment);
                // - Feedback's four (M13b): no knowledge items yet, the exit survey and the context questions' words drafts (EN, PT)
                var feedback = findings.Where(f => f.File == "app/feedback.json" || f.File == "feedback.json").ToList();
                Assert.AreEqual(4, feedback.Count, moment + ": Feedback's warnings: " + string.Join(" | ", feedback.Select(f => f.Message)));
                Assert.AreEqual(2, findings.Count - feedback.Count, moment + ": the two config warnings the wall had (a POI with no level, a custom symbol unset)");
                Assert.IsTrue(findings.All(f => !f.IsError && f.File != WallTimeRegistrations.Time.Path), moment.ToString());
            }
        }

        [Test]
        public void ATimeProblem_JoinsTheFindingsAsAWarning_AtEveryMoment_NamedByItsFile()
        {
            string file = CopyTheTime();
            CollectionAssert.IsEmpty(WallDataValidator.Run(Data, ValidationMoment.Build).Where(f => f.File == WallTimeRegistrations.Time.Path), "the shipped time is clean");
            File.WriteAllText(file, File.ReadAllText(file).Replace("\"home\": \"c1700\"", "\"home\": \"c9999\""));
            foreach (var moment in new[] { ValidationMoment.Load, ValidationMoment.Save, ValidationMoment.Build })
            {
                var finding = WallDataValidator.Run(Data, moment).Single(f => f.File == WallTimeRegistrations.Time.Path);
                Assert.IsFalse(finding.IsError, moment + ": a warning, it never blocks");
                StringAssert.Contains("its home (c9999) is not one of its stops", finding.Message);
            }
        }

        [Test]
        public void ARecordFamilysFile_HasItsHeaderAndKeysChecked_AsEveryFile()
        {
            string file = CopyTheTime();
            string original = File.ReadAllText(file);
            File.WriteAllText(file, original.Replace("\"format\": \"time\"", "\"format\": \"clock\""));
            Assert.IsTrue(Single(Data, ValidationMoment.Load, "V1").IsError, "another format at the time's path");
            File.WriteAllText(file, original.Replace("\"version\": 2", "\"version\": 7"));
            StringAssert.Contains("newer Editor", Single(Data, ValidationMoment.Load, "V1").Message);
            File.WriteAllText(file, original.Replace("\"loupe\":", "\"loup\":"));
            Assert.IsFalse(Single(Data, ValidationMoment.Save, "V2").IsError, "a stray key warns at Save");
            Assert.IsTrue(Single(Data, ValidationMoment.Build, "V2").IsError, "and stops the build");
        }

        private sealed class PlantedRules : IWallDocumentRules
        {
            public string Family { get; set; }
            public void Validate(WallDocumentSet documents, ValidationMoment moment, List<WallDataFinding> findings) =>
                findings.Add(new WallDataFinding(false, "planted.json", "seen " + documents.Languages.Count + " languages"));
        }

        [Test]
        public void EveryFamilysRules_NameARegisteredFamily_Once_AndReceiveTheWholeDocumentSet()
        {
            var families = AppDocumentFamilies.Build();
            Assert.Greater(WallDocumentRules.All.Count, 0, "precondition: the time's rules were found");
            CollectionAssert.IsEmpty(WallDocumentRules.Problems(WallDocumentRules.All, families));
            CollectionAssert.Contains(WallDocumentRules.All.Select(r => r.Family).ToList(), WallTimeRegistrations.Time.Id);

            var planted = new IWallDocumentRules[] { new PlantedRules { Family = "time" }, new PlantedRules { Family = "time" }, new PlantedRules { Family = "ghost" } };
            var problems = WallDocumentRules.Problems(planted, families);
            Assert.AreEqual(2, problems.Count);
            StringAssert.Contains("the family 'time' has 2 rule sets", problems[0]);
            StringAssert.Contains("names the family 'ghost', which is not registered", problems[1]);
            // - PlantedRules sits in the test assembly: the discovery reads the Editor assembly only
            Assert.IsFalse(WallDocumentRules.All.Any(r => r is PlantedRules));

            var findings = WallDataValidator.Run(TestPaths.WallData, ValidationMoment.Load, families, new[] { planted[0] });
            Assert.AreEqual("seen 2 languages", findings.Single(f => f.File == "planted.json").Message, "a family's rules read the config beside their record");
        }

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
            Rewrite("terms.json", "\"version\": 2", "\"version\": 3");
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
            Rewrite("places/lamp.json", "\"key\": \"pt|fun\"", "\"key\": \"fr|fun\"");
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
