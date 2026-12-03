using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test10o [resolve] and the pure kernel of test10p [phone] (the Lab's services/language.js langResolve)
    [Category("Services")]
    public class ServicesLanguageRuleTests
    {
        private static List<LanguageOption> Wall() => new List<LanguageOption> { new LanguageOption("en", "en-GB"), new LanguageOption("pt", "pt-PT") };

        private static LanguagePick R(string pick, string phone, List<LanguageOption> list = null, string fallback = "en",
            OpensIn opensIn = OpensIn.Phone, NearRegion near = NearRegion.Use) =>
            LanguageRule.Resolve(pick, list ?? Wall(), fallback, opensIn, near, phone);

        [Test]
        public void Resolve_TheVisitorsPick_WhenTheWallOffersIt()
        {
            var r = R("pt", "en-US");
            Assert.AreEqual("pt", r.Lang);
            Assert.AreEqual("pt-PT", r.Locale);
            Assert.AreEqual(LanguageWhy.Picked, r.Why);
            r = R("fr", "pt-PT");
            Assert.AreEqual("pt", r.Lang, "a pick the wall does not offer: the phone decides");
            Assert.AreEqual(LanguageWhy.Phone, r.Why);
        }

        [Test]
        public void Resolve_ThePhonesLanguage_ByLocaleCodeOrUnderscore()
        {
            Assert.AreEqual(LanguageWhy.Phone, R("", "pt-PT").Why);
            Assert.AreEqual("pt", R("", "pt-PT").Lang);
            Assert.AreEqual("pt", R("", "pt").Lang, "by the code");
            Assert.AreEqual("pt", R("", "pt_PT").Lang, "an underscore reads as a hyphen");
        }

        [Test]
        public void Resolve_AnotherRegion_UseItOrTheFallback()
        {
            var r = R("", "pt-BR");
            Assert.AreEqual("pt", r.Lang);
            Assert.AreEqual(LanguageWhy.PhoneOtherRegion, r.Why);
            r = R("", "pt-BR", near: NearRegion.Fallback);
            Assert.AreEqual("en", r.Lang);
            Assert.AreEqual(LanguageWhy.Fallback, r.Why);
            r = R("", "en-US", fallback: "pt");
            Assert.AreEqual("en", r.Lang, "an en-US phone on an en-GB wall: English, not the pt fallback");
            Assert.AreEqual(LanguageWhy.PhoneOtherRegion, r.Why);
        }

        [Test]
        public void Resolve_OpensInTheFallback_UnlessTheVisitorFollowsThePhone()
        {
            Assert.AreEqual("en", R("", "pt-PT", opensIn: OpensIn.Fallback).Lang);
            Assert.AreEqual(LanguageWhy.Fallback, R("", "pt-PT", opensIn: OpensIn.Fallback).Why);
            Assert.AreEqual("pt", R(LanguageRule.FollowPhone, "pt-PT", opensIn: OpensIn.Fallback).Lang, "Phone: whatever Opens in says");
        }

        [Test]
        public void Resolve_TheFallback_ElseTheFirst_ElseNone()
        {
            Assert.AreEqual("en", R("", "fr-FR").Lang);
            Assert.AreEqual(LanguageWhy.Fallback, R("", "fr-FR").Why);
            Assert.AreEqual("en", R("", "ja-JP", fallback: "de").Lang, "a fallback the wall lacks: the first language");
            var none = R("pt", "pt-PT", new List<LanguageOption>());
            Assert.AreEqual("", none.Lang);
            Assert.AreEqual(LanguageWhy.NoLanguage, none.Why);
        }

        [Test]
        public void Resolve_AWallPtBR_WinsForABrazilianPhone_AndAMissingLocaleTakesItsCodesDefault()
        {
            var w = Wall();
            w.Add(new LanguageOption("pt-BR", "pt-BR"));
            Assert.AreEqual("pt-BR", R("", "pt-BR", w).Lang);
            Assert.AreEqual(LanguageWhy.Phone, R("", "pt-BR", w).Why);
            var noLocale = new List<LanguageOption> { new LanguageOption("en", "en-GB"), new LanguageOption("pt") };
            Assert.AreEqual("pt-PT", R("", "pt-PT", noLocale).Locale);
        }

        [Test]
        public void Catalog_LocalesOfACode_ItsDefaultFirst()
        {
            Assert.AreEqual("pt-PT,pt-BR", string.Join(",", LanguageRule.LocalesOf("pt")));
            Assert.AreEqual("xx", string.Join(",", LanguageRule.LocalesOf("xx")), "a code the catalog lacks is its own locale");
            foreach (var p in LanguageRule.Catalog)
                Assert.IsFalse(p.Key == "ar" || p.Key == "he", "no right-to-left language");
        }
    }
}
