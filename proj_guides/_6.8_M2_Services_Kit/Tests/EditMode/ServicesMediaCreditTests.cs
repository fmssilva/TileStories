using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test12s [credits] (the Lab's core/media.js mediaCredit, mediaWordBlank, mediaCredits)
    public class ServicesMediaCreditTests
    {
        [Test]
        public void Credit_InTheVisitorsLanguage_NoOtherLanguageStandsIn()
        {
            var before = LabMediaFixture.Get(LabMediaFixture.Records(), "paco_before_1755");
            Assert.AreEqual("Anonymous", MediaCreditRule.Credit(before, "en"));
            Assert.AreEqual("Anónimo", MediaCreditRule.Credit(before, "pt"));
            Assert.AreEqual("", MediaCreditRule.Credit(before, "fr"), "a language with no credit shows none (call 37 b)");
            before.credit = LabMediaFixture.T("Anonymous", "  ");
            Assert.AreEqual("", MediaCreditRule.Credit(before, "pt"), "a blank credit is none");
            Assert.AreEqual("", MediaCreditRule.Credit(null, "en"));
            Assert.IsTrue(MediaCreditRule.Blank(LabMediaFixture.T("", " ")));
            Assert.IsFalse(MediaCreditRule.Blank(LabMediaFixture.T("", "X")));
            Assert.IsTrue(MediaCreditRule.Blank(new List<ScopeCell>()));
        }

        [Test]
        public void Credits_EachCreditOnce_ForTheApprovedRecordsInAPack_ABlankOrADraftLeftOut()
        {
            MediaRecord R(string id, string credit, string review = "approved", string tier = "full")
            {
                var r = LabMediaFixture.Rec(id, "picture", id.ToUpperInvariant());
                r.credit = LabMediaFixture.T(credit, credit);
                r.review = review;
                r.tier = tier;
                return r;
            }
            var lines = MediaCreditRule.Credits(new[] { R("a", "X"), R("b", "X"), R("c", ""), R("d", "Y", "draft"), R("e", "Z", tier: "none"), R("f", "W") });
            Assert.AreEqual("a+b,f", string.Join(",", lines.Select(l => string.Join("+", l.Ids))));
            Assert.AreEqual("A,B", string.Join(",", lines[0].Names));
            var swapped = R("g", "X");
            swapped.credit.Reverse();
            Assert.AreEqual(1, MediaCreditRule.Credits(new[] { R("a", "X"), swapped }).Count, "the same words in another cell order are one credit");
        }

        [Test]
        public void Credits_ThePhotosCreditOnEveryRecordMadeFromThem_ListedOnceForTheApproved()
        {
            var records = LabMediaFixture.Records();
            var madeFromThePhoto = records.Where(r => r.make.inputs.Contains("media:wall_source_commons") && r.role != MediaVocabulary.RolePanel);
            Assert.IsTrue(madeFromThePhoto.All(r => MediaCreditRule.Credit(r, "en").Contains(LabMediaFixture.PhotoCredit) && MediaCreditRule.Credit(r, "pt").Contains(LabMediaFixture.PhotoCredit)));
            var lines = MediaCreditRule.Credits(records);
            var photo = lines.Where(l => MediaCreditRule.Credit(new MediaRecord { credit = l.Credit }, "en").Contains(LabMediaFixture.PhotoCredit)).ToList();
            Assert.AreEqual(1, photo.Count(l => l.Ids.Contains("h2_fall_glb")));
            Assert.AreEqual("h2_fall_glb,h2_fall_still,h3_carriage_cycle,h3_carriage_still,h3_palace_layers",
                string.Join(",", photo.Single(l => l.Ids.Contains("h2_fall_glb")).Ids.OrderBy(s => s, System.StringComparer.Ordinal)));
            Assert.IsFalse(lines.Any(l => l.Ids.Contains("h2_fall_video") || l.Ids.Contains("wall_belem") || l.Ids.Contains("wall_source_commons")),
                "never the Draft video, a stand-in or the source photo (in no pack)");
            Assert.AreEqual(lines.Count, lines.Select(l => string.Join("|", l.Credit.Select(c => c.key + c.value))).Distinct().Count(), "each credit once");
        }
    }
}
