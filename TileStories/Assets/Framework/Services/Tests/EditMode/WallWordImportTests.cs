using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // A wall's own words from a CSV (Tools > TileStories > Import this wall's words from a CSV), over a temp copy of the test wall.
    //   - a run writes the CSV's words into the wall's words/card.json (an audience row as that audience's cells) and keeps the
    //     wall's other words; a second run writes no file;
    //   - a cell the author changed is kept when the CSV changes it too, and reported.
    [Category("Services")]
    public class WallWordImportTests
    {
        private const string Head = "Key,Id,Shared Comments,English(en),Portuguese(pt)\n";
        private string _dir;
        private string Data => Path.Combine(_dir, "Data");
        private string Csv => Path.Combine(_dir, "wall_words.csv");

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetFullPath("Temp"), "__WallWordImportTests");
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
            WallDataStore.WriteFolder(Data, TestWall.LoadWithoutSwitches());
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private void WriteCsv(string rows) => File.WriteAllText(Csv, Head + rows, new UTF8Encoding(false));

        private static string Cell(WallConfigData config, string key, string cell) =>
            config.card_settings.strings.First(e => e.key == key).cells.First(c => c.key == cell).value;

        [Test]
        public void ARun_WritesTheWallsWords_KeepsItsOthers_AndASecondRunWritesNothing()
        {
            int before = WallDataStore.LoadAuthoring(Data, null).Config.card_settings.strings.Count;
            Assert.Greater(before, 0, "precondition: the wall has words of its own");
            WriteCsv("test_place,,the wall's own word,A place · long ago,Um lugar · há muito\n"
                + "test_title,,the wall's own word,Ready?,Pronto?\ntest_title.expert,,Expert's own words,Make it yours,Faz à tua medida\n");

            var first = WallWordImportMenu.Run(Csv, Data);
            Assert.IsNull(first.Refusal);
            CollectionAssert.AreEqual(new[] { "words/card.json" }, first.Written, "only the wall's words file is written");
            var config = WallDataStore.LoadAuthoring(Data, null).Config;
            Assert.AreEqual(before + 2, config.card_settings.strings.Count, "two words added, the wall's others kept");
            Assert.AreEqual("A place · long ago", Cell(config, "test_place", "en"));
            Assert.AreEqual("Um lugar · há muito", Cell(config, "test_place", "pt"));
            Assert.AreEqual("Make it yours", Cell(config, "test_title", "en|expert"));
            Assert.AreEqual("Ready?", Cell(config, "test_title", "en|fun"));
            Assert.AreEqual("Faz à tua medida", Cell(config, "test_title", "pt|expert"));

            var second = WallWordImportMenu.Run(Csv, Data);
            CollectionAssert.IsEmpty(second.Written, "nothing new: no file written");
            Assert.AreEqual(0, second.Report.Conflicts.Count);
        }

        [Test]
        public void ACellTheAuthorChanged_IsKept_AndReported_WhenTheCsvChangesItToo()
        {
            WriteCsv("test_place,,the wall's own word,A place,Um lugar\n");
            WallWordImportMenu.Run(Csv, Data);
            var load = WallDataStore.LoadAuthoring(Data, null);
            load.Config.card_settings.strings.First(e => e.key == "test_place").cells.First(c => c.key == "en").value = "My place";
            WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _);

            WriteCsv("test_place,,the wall's own word,Another place,Outro lugar\n");
            var run = WallWordImportMenu.Run(Csv, Data);
            var config = WallDataStore.LoadAuthoring(Data, null).Config;
            Assert.AreEqual("My place", Cell(config, "test_place", "en"), "the author's cell is kept");
            Assert.AreEqual("Outro lugar", Cell(config, "test_place", "pt"), "an untouched cell takes the CSV's new text");
            Assert.AreEqual(1, run.Report.Conflicts.Count, "the kept cell is reported");
        }
    }
}
