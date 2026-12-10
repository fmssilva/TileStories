using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // A tour step's cues (DC-182, DC-212; the Lab's guide/focus.js g3 step): the word that fires each, per language (EN and PT name their
    // own word), the line's first word that starts with it, in the order the words come; the target the same in every language; a
    // target that is gone resolves to nothing with a warning naming it "tower (missing)", never a throw.
    [Category("Guide")]
    public class CueTargetTests
    {
        private const string En = "Want to see the palace as it really was? This drawing shows the square in 1662: the long palace along the back, its great corner tower on the left, and a fountain built for a night of fireworks.";
        private const string Pt = "Quer ver o paço como era de verdade? Este desenho mostra a praça em 1662: o longo palácio ao fundo, o grande torreão à esquerda e uma fonte erguida para uma noite de fogo de artifício.";
        private const string Target = "poi:painting/b:block_12/m:0/d:";

        private static GuideCue Cue(string en, string pt, string region) => new GuideCue
        {
            at = new List<ScopeCell> { new("en", en), new("pt", pt) },
            target = Target + region,
        };

        // The Lab's three cues: palace, tower, fountain (written out of order: they fire in the line's order)
        private static List<GuideCue> Cues() => new() { Cue("tower", "torreão", "torreao"), Cue("palace", "palácio", "paco"), Cue("fountain", "fonte", "fonte") };

        private static readonly WordAt EnAt = new("en", "expert"), PtAt = new("pt", "fun");

        [Test]
        public void EachWord_FiresAtTheLinesFirstWordThatStartsWithIt_PerLanguage()
        {
            var en = CueRule.Words(En);
            var placed = CueRule.Place(Cues(), en, EnAt);
            CollectionAssert.AreEqual(new[] { "paco", "torreao", "fonte" }, placed.Select(p => p.Cue.target.Substring(Target.Length)), "the line's order");
            CollectionAssert.AreEqual(new[] { "palace", "tower", "fountain" }, placed.Select(p => CueRule.Bare(en[p.Word])), "its own word");
            Assert.AreEqual(System.Array.IndexOf(en, "palace"), placed[0].Word, "the FIRST palace, not the second");

            var pt = CueRule.Words(Pt);
            var placedPt = CueRule.Place(Cues(), pt, PtAt);
            CollectionAssert.AreEqual(new[] { "palácio", "torreão", "fonte" }, placedPt.Select(p => CueRule.Bare(pt[p.Word])), "PT names its own words");
            CollectionAssert.AreEqual(placed.Select(p => p.Cue.target), placedPt.Select(p => p.Cue.target), "the same targets in every language");
        }

        [Test]
        public void AWord_IgnoresCaseAndPunctuation_AndMatchesItsStart()
        {
            var words = CueRule.Words("Towers, a TOWER. (palace!) fountain");
            Assert.AreEqual(0, CueRule.IndexOf(Cue("tower", "", "t"), words, EnAt), "\"Towers,\" starts with tower");
            Assert.AreEqual(3, CueRule.IndexOf(Cue("palace", "", "p"), words, EnAt), "\"(palace!)\" is palace");
            Assert.AreEqual(-1, CueRule.IndexOf(Cue("", "x", "e"), words, EnAt), "no EN word: never fires in EN");
            Assert.AreEqual(-1, CueRule.IndexOf(Cue("bridge", "", "b"), words, EnAt), "a word not in the line never fires");
            Assert.AreEqual("palace", CueRule.Bare("«Palace»,"));

            var noTarget = new GuideCue { at = new List<ScopeCell> { new("en", "tower") } };
            Assert.AreEqual(0, CueRule.Place(new List<GuideCue> { noTarget }, words, EnAt).Count, "a cue with no target is no cue");
            var placed = CueRule.Place(new List<GuideCue> { Cue("bridge", "", "b"), Cue("tower", "", "t") }, words, EnAt);
            Assert.AreEqual((0, -1), (placed[0].Word, placed[1].Word), "one that never fires goes last");
        }

        [Test]
        public void ACueWhoseDetailIsGone_ResolvesToNothing_TheWarningNamesItByItsWord()
        {
            var wall = TestWall.Load();
            var media = new List<MediaRecord>();
            var registry = AppShowTargets.Build(() => wall.pois, () => wall.card_settings, () => media);
            var cue = Cue("tower", "torreão", "torreao");
            List<ShowNode> nodes = null;
            string why = "";
            Assert.DoesNotThrow(() => nodes = registry.Resolve(cue.target, "", out why));
            Assert.IsNull(nodes);
            StringAssert.Contains("no d:torreao", why);

            string warning = CueRule.MissingWarning(cue, EnAt, why);
            StringAssert.Contains("tower (missing)", warning, "named by its word");
            StringAssert.Contains(cue.target, warning, "the log adds the path");
            StringAssert.Contains("torreão (missing)", CueRule.MissingWarning(cue, PtAt, why), "in the visitor's language");
            StringAssert.Contains("poi:x (missing)", CueRule.MissingWarning(new GuideCue { target = "poi:x" }, EnAt, ""), "no word: its target");

            // - the guide's show action answers the same, and never throws
            var before = GuideActions.Targets;
            try
            {
                GuideActions.Targets = () => registry;
                Assert.IsFalse(GuideActions.ShowPath(cue.target, "", out why));
                StringAssert.Contains("no d:torreao", why);
                GuideActions.Targets = null;
                Assert.IsFalse(GuideActions.ShowPath(cue.target, "", out why));
                StringAssert.Contains("not booted", why);
            }
            finally { GuideActions.Targets = before; }
        }
    }
}
