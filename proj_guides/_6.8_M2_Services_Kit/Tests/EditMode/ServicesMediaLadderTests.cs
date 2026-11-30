using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test12s [ladder] and [heroes]' rungs (the Lab's core/media.js mediaRung); the library's reader and pack meter (mediaId, mediaRec,
    // mediaPacks)
    public class ServicesMediaLadderTests
    {
        private static MediaRecord File()
        {
            var r = LabMediaFixture.Rec("f", "video");
            r.moves = true;
            r.fallback = "look:wl_ships";
            r.still = "media:paco_hero";
            return r;
        }

        private static MediaRecord With(System.Action<MediaRecord> o)
        {
            var r = File();
            o(r);
            return r;
        }

        [Test]
        public void Ladder_FileTwinStillOrNothing_EachSaysWhy()
        {
            var cases = new[]
            {
                MediaLadderRule.Rung(File(), new MediaRungContext()),
                MediaLadderRule.Rung(With(r => r.review = "draft"), new MediaRungContext()),
                MediaLadderRule.Rung(With(r => r.review = "review"), new MediaRungContext { Preview = true }),
                MediaLadderRule.Rung(File(), new MediaRungContext { Reduce = true, Calm = true }),
                MediaLadderRule.Rung(File(), new MediaRungContext { Calm = true }),
                MediaLadderRule.Rung(File(), new MediaRungContext { Tier = 0 }),
                MediaLadderRule.Rung(File(), new MediaRungContext { Failed = true }),
                MediaLadderRule.Rung(File(), new MediaRungContext { Busy = true }),
                MediaLadderRule.Rung(File(), new MediaRungContext { Loading = true }),
                MediaLadderRule.Rung(With(r => r.fallback = ""), new MediaRungContext { Calm = true }),
                MediaLadderRule.Rung(With(r => { r.fallback = ""; r.still = ""; }), new MediaRungContext { Reduce = true }),
                MediaLadderRule.Rung(null, new MediaRungContext()),
                MediaLadderRule.Rung(LabMediaFixture.Rec("l", "layers"), new MediaRungContext { Reduce = true }),
            };
            Assert.AreEqual("File,Twin,File,Still,Twin,Twin,Twin,Twin,Still,Still,Hidden,Twin,File", string.Join(",", cases.Select(c => c.Kind)));
            StringAssert.Contains("still a Draft", cases[1].Why);
            StringAssert.Contains("under review", cases[2].Why);
            StringAssert.Contains("Reduce Motion", cases[3].Why);
            StringAssert.Contains("Calm", cases[4].Why);
            StringAssert.Contains("one decoder at a time", cases[7].Why);
            StringAssert.Contains("no code twin", cases[9].Why);
            StringAssert.Contains("nothing plays", cases[10].Why);
            Assert.AreEqual("look:wl_ships", cases[4].Twin);
            Assert.AreEqual("media:paco_hero", cases[3].Still);
            Assert.AreEqual("the file is still in review", MediaLadderRule.Rung(With(r => r.review = "review"), null).Why, "a build for visitors never plays a take in review");
        }

        [Test]
        public void Ladder_TheHeroes_TheFallsGlbForVisitors_TheCracksStillUnderReduceMotion_TheirTwinOnATierZeroPhone()
        {
            var records = LabMediaFixture.Records();
            Assert.AreEqual(MediaRungKind.File, MediaLadderRule.Rung(LabMediaFixture.Get(records, "h2_fall_glb"), new MediaRungContext { Tier = 2 }).Kind);
            Assert.AreEqual(MediaRungKind.Twin, MediaLadderRule.Rung(LabMediaFixture.Get(records, "h2_fall_video"), new MediaRungContext()).Kind, "H2's video stays a Draft choice");
            var cracks = LabMediaFixture.Get(records, "h2c_cracks");
            Assert.AreEqual("File,Still,Twin", string.Join(",", new[]
            {
                MediaLadderRule.Rung(cracks, new MediaRungContext { Tier = 2 }).Kind, MediaLadderRule.Rung(cracks, new MediaRungContext { Reduce = true }).Kind,
                MediaLadderRule.Rung(cracks, new MediaRungContext { Tier = 0 }).Kind,
            }));
            Assert.AreEqual("scene:quake1755.cracks", MediaLadderRule.Rung(cracks, new MediaRungContext { Tier = 0 }).Twin);
            Assert.AreEqual(MediaRungKind.Still, MediaLadderRule.Rung(LabMediaFixture.Get(records, "h2_fall_glb"), new MediaRungContext { Tier = 0 }).Kind,
                "the GLB has no code twin of its own: its still");
        }

        [Test]
        public void Library_AReferenceOrABareId_FindsItsRecord_ATwinsReferenceNever_AndThePackMeter()
        {
            var records = LabMediaFixture.Records();
            Assert.AreEqual("paco_hero", MediaLibraryRule.IdOf("media:paco_hero"));
            Assert.AreEqual("paco_hero", MediaLibraryRule.IdOf("paco_hero"));
            Assert.IsNull(MediaLibraryRule.IdOf("look:wl_flow_river"));
            Assert.IsNull(MediaLibraryRule.IdOf(""));
            Assert.AreSame(LabMediaFixture.Get(records, "paco_hero"), MediaLibraryRule.Find(records, "media:paco_hero"));
            Assert.IsNull(MediaLibraryRule.Find(records, "media:nothing"));
            Assert.IsNull(MediaLibraryRule.Find(records, "scene:quake1755.fall"));
            var packs = MediaLibraryRule.Packs(records).ToDictionary(p => p.Tier);
            Assert.AreEqual("essential,full,showcase", string.Join(",", packs.Keys));
            Assert.AreEqual(48698 + 87337 + 48088560L, packs["essential"].Size);
            Assert.AreEqual(3, packs["essential"].Count);
            Assert.AreEqual(2, packs["showcase"].Count);
            Assert.AreEqual(15476 + 30096L, packs["showcase"].Size);
            Assert.AreEqual(records.Count(r => r.tier == "full"), packs["full"].Count, "a stand-in and the source photo count nowhere");
        }

        [Test]
        public void Records_ADocumentsDefaults_ARecordReadWithNoKeysIsADraftOfUnknownRights()
        {
            var doc = new MediaDocument();
            Assert.AreEqual("media", doc.format);
            Assert.AreEqual(1, doc.version);
            Assert.IsNotNull(doc.records);
            var r = new MediaRecord();
            Assert.AreEqual("draft,full,unknown,upload,record", string.Join(",", r.review, r.tier, r.input_rights, r.make.how, r.evidence.kind));
            Assert.IsNotNull(r.fits.box);
            Assert.IsFalse(MediaLabelRule.Animates(r));
            Assert.AreEqual("Living panel", MediaVocabulary.WordOf(MediaVocabulary.Roles, "living"));
            Assert.AreEqual("A story's panel (the tile comic)", MediaVocabulary.WordOf(MediaVocabulary.Roles, MediaVocabulary.RolePanel));
            Assert.AreEqual("zz", MediaVocabulary.WordOf(MediaVocabulary.Kinds, "zz"), "an unknown id shows itself");
            Assert.AreEqual(13, MediaVocabulary.Kinds.Count);
            Assert.IsTrue(new[] { "before", "after", "img" }.All(MediaVocabulary.UseFields.Contains), "Before and After and the hero are uses of a record, not its roles");
        }
    }
}
