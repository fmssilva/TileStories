using System;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Part 5, save slices (_6.0 §3's table; the Lab's services/slices.js, test15p, check_structure.js's unsliced): the table as the
    // Lab's own (LabDeviceStateFixture), one Forget clears every slice but packs, every saved key declared once, the file's version
    public class ServicesSaveSliceTests
    {
        [Test]
        public void TheTable_IsTheLabsOwn_PacksKept_TheVisitsMemorySessionOnly()
        {
            var v1 = SaveSlices.V1;
            Assert.AreEqual(LabDeviceStateFixture.Slices.Select(s => s.Id + ":" + s.Owner + ":" + s.Forget + ":" + string.Join("+", s.Keys) + ":" + string.Join("+", s.Parts)).ToArray(),
                v1.Select(s => s.Id + ":" + s.Owner + ":" + s.Forget.ToString().ToLowerInvariant() + ":" + string.Join("+", s.Keys) + ":" + string.Join("+", s.Parts)).ToArray(),
                "test15p [slices]: twelve slices in _6.0 §3's order, their owners, keys and parts");
            CollectionAssert.AreEqual(LabDeviceStateFixture.SessionOnly, SaveSlices.SessionOnly.ToArray(), "P.suggest: session only");
            Assert.AreEqual(new[] { "M2a", "M2a", "M2a", "M2a", "M2a", "M5a", "M5c", "M6", "M9", "M10", "M10", "M11" }, v1.Select(s => s.Block).ToArray(), "_6.0 §3's Built column");
            Assert.IsTrue(v1.All(s => s.Version == 1));
        }

        [Test]
        public void Forget_ClearsEverySliceButPacks_ClosesTheFile_ANewSession_ConsentAskedAgain()
        {
            var plan = SaveSlices.Registry().Forget();
            Assert.AreEqual(new[] { "profile", "prefs", "consent", "card", "guide", "guidance", "stories", "geo", "routes", "find", "album" }, plan.Clear.ToArray(),
                "test15p [forget]: only P.packs left");
            Assert.AreEqual(new[] { "packs" }, plan.Keep.ToArray(), "a download is never deleted");
            Assert.IsTrue(plan.ConsentAskedAgain && plan.CloseSessionFile && plan.NewSessionId && plan.ResetVisitMemory);
            var r = SaveSlices.Registry();
            Assert.IsTrue(r.HasPart("guidance", "tips"), "test15p [tips]: Show me tips and questions again, a named partial clear");
            Assert.IsFalse(r.HasPart("routes", "tips"), "My list kept");
            var noConsent = SaveSlices.Registry(SaveSlices.V1.Where(s => s.Id != SaveSlices.Consent)).Forget();
            Assert.IsFalse(noConsent.ConsentAskedAgain);
        }

        [Test]
        public void EveryKey_DeclaredByOneSlice_TheMostSpecificWins_AStoreByItsPrefix()
        {
            var r = SaveSlices.Registry();
            Assert.AreEqual("routes", r.OwnerOf("P.myRoute.ids").Id, "a key under a declared key");
            Assert.AreEqual("prefs", r.OwnerOf("P.gdVisitor.prefs.talk").Id, "prefs' P.gdVisitor.prefs inside guidance's P.gdVisitor");
            Assert.AreEqual("guidance", r.OwnerOf("P.gdVisitor.seen").Id);
            var guidanceFirst = SaveSlices.Registry(SaveSlices.V1.OrderBy(s => s.Id == "guidance" ? 0 : 1));
            Assert.AreEqual("prefs", guidanceFirst.OwnerOf("P.gdVisitor.prefs").Id, "whatever the order the slices register in");
            Assert.AreEqual("guide", r.OwnerOf("tilestories.tourPlace.painting").Id, "a browser store by its prefix");
            Assert.IsNull(r.OwnerOf("P.profileX"), "a name that only starts like a key is not under it");
            CollectionAssert.AreEqual(new[] { "P.cityNow", "tilestories.lab.width" }, r.Undeclared(new[] { "P.profile.lang", "P.suggest", "P.cityNow", "tilestories.lab.width", "P.cityNow" }, SaveSlices.SessionOnly).ToArray(),
                "check_structure.js unsliced: a key no slice declares (each once)");
            Assert.Throws<ArgumentException>(() => r.Register(new SaveSliceDecl("profile", "Services", new[] { "x" })), "a slice twice");
            Assert.Throws<ArgumentException>(() => r.Register(new SaveSliceDecl("other", "Services", new[] { "P.found" })), "a key two slices declare");
        }

        [Test]
        public void TheFile_FreshCurrentMigrateOrReset_WithTheReason()
        {
            Assert.AreEqual("profile.json", SaveFileRule.FileName("profile"));
            string why;
            Assert.AreEqual(SaveFileAction.Fresh, SaveFileRule.Action(null, 0, 2, v => true, out why), "no file: a new visitor's");
            Assert.AreEqual(SaveFileAction.Current, SaveFileRule.Action("slice", 2, 2, v => false, out why));
            Assert.AreEqual(SaveFileAction.Migrate, SaveFileRule.Action("slice", 1, 3, v => v >= 1, out why), "a migration per bump");
            Assert.AreEqual((SaveFileAction.Reset, "no migration from version 2"), (SaveFileRule.Action("slice", 1, 3, v => v == 1, out why), why));
            Assert.AreEqual(SaveFileAction.Reset, SaveFileRule.Action("slice", 4, 3, v => true, out why), "written by a newer app");
            StringAssert.Contains("newer", why);
            Assert.AreEqual(SaveFileAction.Reset, SaveFileRule.Action("words", 1, 1, v => true, out why), "another format");
        }
    }
}
