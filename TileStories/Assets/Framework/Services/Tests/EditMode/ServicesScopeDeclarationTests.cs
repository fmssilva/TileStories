using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test11k [declare] and [key]: what a field varies by, and its cell key (the Lab's core/scope.js scopeDims, scopeField, scopeKey)
    [Category("Services")]
    public class ServicesScopeDeclarationTests
    {
        private ScopeDeclarations declarations;

        [SetUp]
        public void SetUp()
        {
            declarations = new ScopeDeclarations();
            declarations.Declare(new ScopeField("t.aud", ScopeDimension.Audience));
            declarations.Declare(new ScopeField("t.design", ScopeKind.Design));
            declarations.Declare(new ScopeField("t.words", ScopeKind.Words));
            declarations.Declare(new ScopeField("t.ui", ScopeKind.Ui));
            declarations.Declare(new ScopeField("t.mixed", ScopeDimension.Audience, ScopeDimension.Style));
            declarations.Declare(new ScopeField("t.list.*.v", ScopeKind.Design));
        }

        private static string Dims(ScopeDeclarations d, string path) =>
            d.DimensionsOf(path) == null ? "null" : string.Join(",", d.DimensionsOf(path).Select(ProfileValues.Name));

        [Test]
        public void Declare_ByKindOrOwnDimensions_InTheFixedOrder()
        {
            Assert.AreEqual("style,mode", Dims(declarations, "t.design"), "design = Style x Mode");
            Assert.AreEqual("lang,audience", Dims(declarations, "t.words"), "words = Language x Audience");
            Assert.AreEqual("lang", Dims(declarations, "t.ui"), "ui = Language");
            Assert.AreEqual("style,audience", Dims(declarations, "t.mixed"), "a row's own dimensions, put in the fixed order");
        }

        [Test]
        public void Declare_StarMatchesOneSegment_UndeclaredIsNull()
        {
            Assert.AreEqual("style,mode", Dims(declarations, "t.list.3.v"));
            Assert.AreEqual("null", Dims(declarations, "t.list.3.x.v"), "a star matches one segment, not two");
            Assert.AreEqual("null", Dims(declarations, "t.list.v"));
            Assert.AreEqual("null", Dims(declarations, "t.plain"), "an undeclared path declares nothing");
        }

        [Test]
        public void Declare_FullPathWinsOverTemplate_AndANewDeclarationIsSeenAtOnce()
        {
            declarations.Declare(new ScopeField("t.words2.*", ScopeKind.Ui));
            Assert.AreEqual("lang", Dims(declarations, "t.words2.intro"));
            declarations.Declare(new ScopeField("t.words2.intro", ScopeKind.Words));
            Assert.AreEqual("lang,audience", Dims(declarations, "t.words2.intro"), "a declaration naming the path in full wins");
            Assert.AreEqual("lang", Dims(declarations, "t.words2.other"));
            Assert.AreEqual("null", Dims(declarations, "t.late"));
            declarations.Declare(new ScopeField("t.late", ScopeDimension.Audience));
            Assert.AreEqual("audience", Dims(declarations, "t.late"), "remembered per path, cleared by a new declaration");
        }

        [Test]
        public void Declare_TheFourteenKnobSlots()
        {
            Assert.AreEqual("accent,roundness,density,glass,motion,edges,cards,shadows,focus,depth,voice,motif,buttons,wobble", string.Join(",", ScopeDeclarations.KnobSlots));
        }

        [Test]
        public void Key_FixedOrder_WordsBare_OnlyTheFieldsDimensions()
        {
            var mixed = declarations.Find("t.mixed");
            Assert.AreEqual("style:playful|audience:fun", ProfileValues.Key(mixed, new ScopeOptions(style: "playful", audience: "fun")));
            Assert.AreEqual("pt|fun", ProfileValues.Key(declarations.Find("t.words"), new ScopeOptions(audience: "fun", lang: "pt", mode: "dark")));
            Assert.AreEqual("pt", ProfileValues.Key(declarations.Find("t.ui"), new ScopeOptions(lang: "pt", audience: "fun")));
            var now = LabScopeFixture.Now();
            Assert.AreEqual("audience:expert", ProfileValues.Key(declarations.Find("t.aud"), now));
            Assert.AreEqual("style:premium|mode:light", ProfileValues.Key(declarations.Find("t.design"), now));
        }

        [Test]
        public void Key_NoneWhenAnOptionIsMissing_OrTheFieldIsUndeclared()
        {
            Assert.IsNull(ProfileValues.Key(declarations.Find("t.design"), new ScopeOptions(style: "premium")));
            Assert.IsNull(ProfileValues.Key(declarations.Find("t.aud"), new ScopeOptions(audience: "")));
            Assert.IsNull(ProfileValues.Key(declarations.Find("t.plain"), LabScopeFixture.Now()));
        }

        [Test]
        public void Key_ReadsBackItsOptions()
        {
            var mixed = declarations.Find("t.mixed");
            var o = ProfileValues.OptionsOfKey(mixed, "style:playful|audience:fun");
            Assert.AreEqual("playful", o.Style);
            Assert.AreEqual("fun", o.Audience);
            var w = ProfileValues.OptionsOfKey(declarations.Find("t.words"), "pt|fun");
            Assert.AreEqual("pt", w.Lang);
            Assert.AreEqual("fun", w.Audience);
        }
    }
}
