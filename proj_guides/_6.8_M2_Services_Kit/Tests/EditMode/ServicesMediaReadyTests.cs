using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test12s [checks] and [proto], test12b [ready] and [still] (their kernels: tools/media_check.js runs the same rule), test12s
    // [heroes]' cracks ready (the Lab's core/media.js mediaProblems, mediaProtoOnly)
    public class ServicesMediaReadyTests
    {
        private static readonly WallPlane? Plane = LabMediaFixture.Plane;

        private static MediaRecord Base(System.Action<MediaRecord> o)
        {
            var r = LabMediaFixture.Rec("x", "picture", "X");
            r.still = "media:paco_hero";
            o(r);
            return r;
        }

        private static string Kinds(MediaRecord r) =>
            string.Join(",", MediaReadyRule.Problems(new List<MediaRecord> { r }, LabMediaFixture.Records(), Plane, MediaStage.Authoring).Select(p => p.Kind));

        [Test]
        public void Checks_RightsTwinHowAndBox_ARecordInNoPackNever()
        {
            Assert.AreEqual("Rights", Kinds(Base(r => { r.make.how = "generate"; r.input_rights = "unknown"; })));
            Assert.AreEqual("", Kinds(Base(r => { r.make.how = "generate"; r.input_rights = "pd"; })));
            Assert.AreEqual("Twin", Kinds(Base(r => { r.kind = "video"; r.moves = true; })));
            Assert.AreEqual("", Kinds(Base(r => { r.kind = "video"; r.moves = true; r.fallback = "look:wl_ships"; })));
            Assert.AreEqual("", Kinds(Base(r => { r.kind = "model"; r.moves = true; })), "a model needs only its still");
            Assert.AreEqual("How", Kinds(Base(r => { r.evidence = new MediaEvidence { kind = "reconstruction", sure = "low", how = LabMediaFixture.T("", " ") }; })));
            Assert.AreEqual("", Kinds(Base(r => { r.evidence = new MediaEvidence { kind = "reconstruction", sure = "low", how = LabMediaFixture.T("", "Porque sim") }; })),
                "How we know in any one language");
            Assert.AreEqual("Box", Kinds(Base(r => r.fits.box = new List<float> { 600, 400, 700, 440 })));
            Assert.AreEqual("Box", Kinds(Base(r => r.fits.box = new List<float> { 20, 20, 10, 30 })), "an inverted box");
            Assert.AreEqual("", Kinds(Base(r => r.fits.box = new List<float> { 10, 10, 20, 20 })));
            Assert.AreEqual("", Kinds(Base(r => { r.tier = "none"; r.kind = "video"; r.moves = true; r.make.how = "generate"; r.review = "draft"; r.fits.box = new List<float> { -1, 0, 1, 1 }; })),
                "a record in no pack is never a problem");
            var line = MediaReadyRule.Problems(new List<MediaRecord> { Base(r => { r.kind = "video"; r.moves = true; }) }, LabMediaFixture.Records(), Plane, MediaStage.Authoring)[0];
            Assert.AreEqual("X: it moves on the wall and has no code twin", line.Line);
            Assert.AreEqual("x", line.Id);
        }

        [Test]
        public void Ready_NotApprovedInAPack_NamedByItsName_TheEditorWarnsTheBuildFails()
        {
            var records = LabMediaFixture.Records();
            LabMediaFixture.Get(records, "azulejo_arch").review = MediaVocabulary.InReview;
            var arch = MediaReadyRule.Problems(records, Plane, MediaStage.Authoring).Where(p => p.Id == "azulejo_arch").ToList();
            Assert.AreEqual(1, arch.Count);
            Assert.AreEqual("Azulejo arch (a stand-in): In review, not approved", arch[0].Line);
            Assert.AreEqual(MediaProblemKind.Approval, arch[0].Kind);
            var draft = MediaReadyRule.Problems(new List<MediaRecord> { Base(r => r.review = "draft") }, Plane, MediaStage.Authoring);
            Assert.AreEqual("X: Draft, not approved", draft.Single().Line);
            Assert.AreEqual("X: Not reviewed, not approved", MediaReadyRule.Problems(new List<MediaRecord> { Base(r => r.review = "") }, null, MediaStage.Authoring).Single().Line,
                "a record with no review state is not approved");
            Assert.AreEqual(MediaVocabulary.Draft, new MediaRecord().review, "a record with no state read from disk is a Draft: it never ships by accident");
        }

        [Test]
        public void Still_AMovingRecordWithoutAStill_TheStillMayLiveInAnotherHome()
        {
            var records = LabMediaFixture.Records();
            var arch = LabMediaFixture.Get(records, "azulejo_arch");
            Assert.IsFalse(MediaReadyRule.Problems(new List<MediaRecord> { arch }, records, Plane, MediaStage.Shipped).Any(), "its still is a record of the library");
            arch.still = "azulejo_arch_still";
            Assert.IsFalse(MediaReadyRule.Problems(new List<MediaRecord> { arch }, records, Plane, MediaStage.Shipped).Any(), "a bare id names its record too");
            arch.still = "";
            Assert.AreEqual("Azulejo arch (a stand-in): it moves, and has no still",
                MediaReadyRule.Problems(new List<MediaRecord> { arch }, records, Plane, MediaStage.Shipped).Single().Line);
            arch.still = "media:no_such_record";
            Assert.AreEqual(MediaProblemKind.Still, MediaReadyRule.Problems(new List<MediaRecord> { arch }, records, Plane, MediaStage.Shipped).Single().Kind, "a still that names nothing");
            var cracks = LabMediaFixture.Get(records, "h2c_cracks");
            Assert.AreEqual(0, MediaReadyRule.Problems(new List<MediaRecord> { cracks }, records, Plane, MediaStage.Shipped).Count, "the cracks: their still is themselves, our own, ready");
        }

        [Test]
        public void Proto_EveryRecordMadeFromThePhotos_TheShippedStageNamesEachInAPack_AnOwnPhotoNever()
        {
            var records = LabMediaFixture.Records();
            var fromPhoto = new[] { "h2_fall_video", "h2_fall_glb", "h2_fall_still", "h3_palace_layers", "h3_carriage_cycle", "h3_carriage_still", "h4_quay_living", "h4_quay_still", "s11_s2_panel" };
            Assert.IsTrue(fromPhoto.All(id => MediaReadyRule.ProtoOnly(LabMediaFixture.Get(records, id), records)));
            Assert.AreEqual(0, MediaReadyRule.Problems(records, Plane, MediaStage.Authoring).Count(p => p.Kind == MediaProblemKind.Prototype), "the Lab's and the Editor's stage names none");
            Assert.AreEqual(string.Join(",", fromPhoto.OrderBy(s => s, System.StringComparer.Ordinal)),
                string.Join(",", MediaReadyRule.Problems(records, Plane, MediaStage.Shipped).Where(p => p.Kind == MediaProblemKind.Prototype).Select(p => p.Id).OrderBy(s => s, System.StringComparer.Ordinal)),
                "the source photo itself is in no pack");
            var own = LabMediaFixture.Rec("own", "picture");
            own.input_rights = "own";
            own.make = new MediaMake { how = "blender", inputs = new List<string> { "media:wall_source_commons" } };
            Assert.IsTrue(MediaReadyRule.ProtoOnly(own, records), "made from a prototype-only record");
            own.make.inputs.Clear();
            Assert.IsFalse(MediaReadyRule.ProtoOnly(own, records), "an own photo never");
            own.make.inputs.Add("media:paco_hero");
            Assert.IsFalse(MediaReadyRule.ProtoOnly(own, records), "made from a public-domain record");
        }

        [Test]
        public void Ready_TheLabsShippedRecords_OnlyTheDraftsAndThePrototypesStopAShippedBuild()
        {
            var records = LabMediaFixture.Records();
            var problems = MediaReadyRule.Problems(records, Plane, MediaStage.Shipped);
            Assert.AreEqual(0, problems.Count(p => p.Kind != MediaProblemKind.Approval && p.Kind != MediaProblemKind.Prototype), string.Join("; ", problems.Select(p => p.Line)));
            Assert.AreEqual("h2_fall_video,h4_quay_living,h4_quay_still,s11_s2_panel,h7_act4_today",
                string.Join(",", problems.Where(p => p.Kind == MediaProblemKind.Approval).Select(p => p.Id)));
        }
    }
}
