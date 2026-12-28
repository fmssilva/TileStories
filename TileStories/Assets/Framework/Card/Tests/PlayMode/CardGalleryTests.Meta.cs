using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    // Phase A promises of the meta family: sources.
    public partial class CardGalleryTests
    {

        [UnityTest]
        public IEnumerator Sources_TheConfidenceChip_FollowsContentStatus_OnlyInTheWithConfidenceLook()
        {
            SourcesBlockView sources = null;
            yield return ShowBlock("sources_with_confidence_short", v => sources = (SourcesBlockView)v);
            Assert.AreEqual("Sources", _harness.Sheet.Stack.HeadingOf(sources).Words, "no heading written: the kind's default heading from the card strings table (6C)");
            Assert.IsTrue(CardTestInput.IsShown(sources.Confidence, sources.Root));
            Assert.AreEqual("Verified", sources.Confidence.Words);
            Assert.AreEqual(TsIcons.Check, sources.Confidence.Icon, "checked: the strong badge with the check");
            Assert.AreEqual("strong", sources.Confidence.Form);
            Assert.GreaterOrEqual(CardTestInput.Contrast(sources.Confidence.Text.resolvedStyle.color, CardTestInput.FaceGround(sources.Confidence)),
                UIAccessibility.MinRatioNormalText, "the badge's words read on its painted face");

            yield return ShowBlock("sources_with_confidence_long", v => sources = (SourcesBlockView)v);
            Assert.AreEqual("Draft", sources.Confidence.Words);
            Assert.AreEqual("", sources.Confidence.Icon, "a draft: the plain tag");
            Assert.AreEqual("tag", sources.Confidence.Form);
            Assert.AreEqual(3, sources.Rows.Count);
            Assert.AreEqual("CC BY 4.0", sources.Rows[2].Licence);
            StringAssert.EndsWith("CC BY 4.0", sources.Rows[2].Box.Line, "the licence on the row's line");

            yield return ShowBlock("sources_with_confidence_partial", v => sources = (SourcesBlockView)v);
            Assert.IsFalse(CardTestInput.IsShown(sources.Confidence, sources.Root), "no Content Status: no chip");
            Assert.AreEqual("", sources.Rows[0].Box.Line, "no author and no licence: no line");

            yield return ShowBlock("sources_list_short", v => sources = (SourcesBlockView)v);
            Assert.IsFalse(CardTestInput.IsShown(sources.Confidence, sources.Root), "the list look never shows the chip, even when verified");
        }
    }
}
