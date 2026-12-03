using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's long-text markup and glossary (_3.1 section 6): paragraphs at blank lines, [[term]] and
    // [[shown words|term]], the author's own characters never read as tags, definitions by language.
    [Category("Card")]
    public class GlossaryMarkupTests
    {
        [Test]
        public void Paragraphs_SplitAtBlankLines_TrimmedAndNeverEmpty()
        {
            CollectionAssert.AreEqual(new[] { "One.", "Two, still two.\nSame paragraph.", "Three." },
                GlossaryMarkup.Paragraphs("  One.\n\nTwo, still two.\nSame paragraph.\r\n  \r\nThree.\n\n\n"));
            CollectionAssert.IsEmpty(GlossaryMarkup.Paragraphs("   \n\n  "));
            CollectionAssert.IsEmpty(GlossaryMarkup.Paragraphs(null));
        }

        [Test]
        public void Parse_ReadsBothTermForms_AndKeepsTheTextAroundThem()
        {
            var runs = GlossaryMarkup.Parse("The [[keep]] and the [[Torre de menagem|keep]] fell.");
            CollectionAssert.AreEqual(new[] { "The ", "keep", " and the ", "Torre de menagem", " fell." }, runs.Select(r => r.Text));
            CollectionAssert.AreEqual(new[] { null, "keep", null, "keep", null }, runs.Select(r => r.Term));
            Assert.AreEqual("The keep and the Torre de menagem fell.", GlossaryMarkup.PlainText("The [[keep]] and the [[Torre de menagem|keep]] fell."));
        }

        [Test]
        public void BrokenMarkup_IsShownAsTheAuthorTypedIt()
        {
            Assert.AreEqual("a [[|x]] b", GlossaryMarkup.PlainText("a [[|x]] b"), "no shown words");
            Assert.AreEqual("a [[x|]] b", GlossaryMarkup.PlainText("a [[x|]] b"), "no term");
            Assert.AreEqual("a [[x b", GlossaryMarkup.PlainText("a [[x b"), "unclosed");
        }

        [Test]
        public void Terms_EachOnce_IgnoringCase_AcrossParagraphs()
        {
            CollectionAssert.AreEqual(new[] { "keep", "curtain wall" }, GlossaryMarkup.Terms("[[keep]] x [[Keep]]\n\n[[a|curtain wall]] [[x|KEEP]]"));
        }

        [Test]
        public void RichText_AKnownTermIsALink_AnUnknownOnePlain_AndTheAuthorsTagsAreNeverObeyed()
        {
            var runs = GlossaryMarkup.Parse("<b>bold?</b> [[keep]] [[moat]]");
            string rich = GlossaryMarkup.ToRichText(runs, t => t == "keep");
            StringAssert.Contains("<noparse><b>bold?</b> </noparse>", rich, "the author's <b> is shown literally");
            StringAssert.Contains("<link=\"keep\"><u><noparse>keep</noparse></u></link>", rich, "a known term links to its entry");
            StringAssert.DoesNotContain("<link=\"moat\"", rich, "an unknown term is not a link");
            StringAssert.Contains("<noparse>moat</noparse>", rich, "...it shows as plain text");
        }

        private static readonly List<GlossaryEntry> Entries = new()
        {
            new GlossaryEntry
            {
                term = "Keep",
                definition = new List<ScopeCell> { new ScopeCell("en", "The strongest tower."), new ScopeCell("pt", "A torre mais forte.") },
            },
            new GlossaryEntry { term = "moat", definition = new List<ScopeCell> { new ScopeCell("en", "A ditch of water.") } },
            new GlossaryEntry { term = "empty", definition = new List<ScopeCell> { new ScopeCell("en", "  ") } },
        };

        [Test]
        public void TheGlossary_MatchesIgnoringCase_InTheCardsLanguageOnly()
        {
            Assert.AreEqual("A torre mais forte.", new CardGlossary(Entries, new WordAt("pt", "expert")).Definition(" keep "));
            Assert.IsNull(new CardGlossary(Entries, new WordAt("pt", "expert")).Definition("MOAT"), "no pt text: no definition (the word shows as plain text)");
            Assert.IsNull(new CardGlossary(Entries, new WordAt("en", "expert")).Definition("tower"), "no entry");
            Assert.IsFalse(new CardGlossary(Entries, new WordAt("en", "expert")).Knows("empty"), "an entry with no definition text links nothing");
        }
    }
}
