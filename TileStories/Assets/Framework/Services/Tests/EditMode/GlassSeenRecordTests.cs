// The 1.2.2 Glass row note: seen opacity read back.
using NUnit.Framework;
using TileStories.Editor;

namespace TileStories.Editor.Tests
{
    public class GlassSeenRecordTests
    {
        private const string Json = "{\"at\":\"2026-12-29 11:40\",\"faces\":[\n{\"look\":\"premium_dark\",\"part\":\"search\",\"token\":0.88,\"seen\":0.893},\n"
            + "{\"look\":\"premium_dark\",\"part\":\"navbar\",\"token\":0.88,\"seen\":0.661},\n{\"look\":\"premium_light\",\"part\":\"paper\",\"token\":1,\"seen\":NaN}\n]}";

        [Test]
        public void TheRecord_ReadsEachFace_AndItsTime()
        {
            var record = GlassSeenRecord.Parse(Json);
            Assert.AreEqual("2026-12-29 11:40", record.At);
            Assert.AreEqual(3, record.Faces.Count);
            Assert.AreEqual(0.893f, record.Faces[0].Seen, 1e-4f);
            Assert.IsTrue(float.IsNaN(record.Faces[2].Seen), "a face not measured reads NaN");
        }

        [Test]
        public void TheRowNote_ShowsSeenBesideTheToken_AndIsOffPastTheTolerance()
        {
            var record = GlassSeenRecord.Parse(Json);
            Assert.AreEqual("Seen on the real app: search 0.89 for 0.88 · navbar 0.66 for 0.88 (2026-12-29 11:40)", GlassSeenRecord.Line("premium_dark", record));
            Assert.IsTrue(GlassSeenRecord.Off("premium_dark", record), "0.66 for 0.88 is off");
            Assert.IsTrue(GlassSeenRecord.Off("premium_light", record), "an unmeasured face is off");
            Assert.IsFalse(GlassSeenRecord.Off("playful_dark", record), "no face, nothing off");
            StringAssert.Contains("not measured yet", GlassSeenRecord.Line("playful_dark", record));
        }
    }
}
