using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The literal guard's rules (UiKitGuardTests, M2 step 0 #8: "a mutation (insert one literal) turns it red"): each pattern on the
    // lines it must reject and the lines it must let through, the files it reads, comments, and the ratchet
    [Category("TestKit")]
    public class LiteralGuardSpecTests
    {
        private static string[] Rules(string text, GuardFileKind kind) => LiteralGuardSpec.Check(text, kind).Select(h => h.Rule).ToArray();

        [TestCase(".a { color: #F4F0E8; }", "a literal colour")]
        [TestCase(".a { border-color: #fff; }", "a literal colour")]
        [TestCase(".a { border-top: 1px solid #000000; }", "a literal colour")]
        [TestCase(".a { background-color: rgba(0, 0, 0, 0.5); }", "a literal colour")]
        [TestCase(".a { -unity-background-image-tint-color: hsl(10, 50%, 50%); }", "a literal colour")]
        [TestCase(".a { color: white; }", "a named colour")]
        [TestCase(".a { border-left-color: transparent; }", "a named colour")]
        [TestCase(".a { width: 120px; }", "a literal px")]
        [TestCase(".a { margin-top: -4px; }", "a literal px")]
        [TestCase(".a { border-width: 1.5px; }", "a literal px")]
        [TestCase(".a { padding: 0 10px; }", "a literal px")]
        public void Uss_EachLiteral_Rejected(string line, string rule)
        {
            CollectionAssert.AreEqual(new[] { rule }, Rules(line, GuardFileKind.Uss));
        }

        [TestCase(".a { color: var(--ts-ink); }")]
        [TestCase(".a { border-width: 1px; margin: 0px; padding: 0; }")]
        [TestCase(".a { width: 50%; translate: 0 var(--ts-space-3); }")]
        [TestCase("/* was #FFFFFF and 12px */ .a { color: var(--ts-bg); }")]
        [TestCase(".a { background-color: var(--ts-clear); }")]
        [TestCase("#fade .ts-chip #add { opacity: 1; }")]
        public void Uss_TokensZeroTheHairlineAndComments_Pass(string line)
        {
            Assert.IsEmpty(Rules(line, GuardFileKind.Uss), line);
        }

        [TestCase("label.style.color = new Color(1f, 0f, 0f);", "a literal colour")]
        [TestCase("var c = new Color32(20, 17, 13, 255);", "a literal colour")]
        [TestCase("tint = Color.white;", "a literal colour")]
        [TestCase("ColorUtility.TryParseHtmlString(\"#F2B544\", out var c);", "a literal colour")]
        [TestCase("root.style.width = 120;", "a literal style value")]
        [TestCase("root.style.opacity = 0.5f;", "a literal style value")]
        [TestCase("root.style.unityFontDefinition = \"Fraunces\";", "a literal style value")]
        [TestCase("root.style.marginTop = new Length(12, LengthUnit.Pixel);", "a literal style value")]
        [TestCase("var u = \"https://x.org\"; root.style.width = 120;", "a literal style value")]
        public void CSharp_EachLiteral_Rejected(string line, string rule)
        {
            CollectionAssert.Contains(Rules(line, GuardFileKind.CSharpView), rule);
        }

        [TestCase("root.style.display = DisplayStyle.None;")]
        [TestCase("root.style.transitionDelay = new List<TimeValue> { new TimeValue((float)plan.DelayS) };")]
        [TestCase("root.AddToClassList(\"ts-enter-rise\");")]
        [TestCase("if (root.style.display == DisplayStyle.None) return;")]
        [TestCase("// new Color(1, 0, 0) was the old tint")]
        [TestCase("/* root.style.width = 120; */ Refresh();")]
        [TestCase("var url = \"http://example.org/a\"; // new Color(1, 0, 0): the old link's tint")]
        [TestCase("resolver.TryColour(\"--ts-accent\", out var accent);")]
        public void CSharp_TokensEnumsClassesAndComments_Pass(string line)
        {
            Assert.IsEmpty(Rules(line, GuardFileKind.CSharpView), line);
        }

        [Test]
        public void Check_EveryHitWithItsTrueLine_AcrossABlockComment()
        {
            var hits = LiteralGuardSpec.Check(".a {\n  /* two\n  lines: #fff */\n  color: #000;\n  margin-top: -8px;\n}", GuardFileKind.Uss);
            Assert.AreEqual(new[] { "line 4: a literal colour (#000)", "line 5: a literal px (-8px)" }, hits.Select(h => h.ToString()).ToArray());
        }

        [TestCase("Framework/Services/Runtime/Ui/Components/Button/Button.uss", "", true, GuardFileKind.Uss)]
        [TestCase("Framework/WallTime/Runtime/Control/Screen/TimeControl.uss", "", true, GuardFileKind.Uss)]
        [TestCase("Framework/Services/Runtime/Ui/Components/Chip/ChipView.cs", "", true, GuardFileKind.CSharpView)]
        [TestCase("Framework/Media/Runtime/Page/MediaGallery.uss", "", true, GuardFileKind.Uss)]
        [TestCase("Framework/Wall/Runtime/OnTap/World/OnTapView.cs", "using UnityEngine.UIElements;", true, GuardFileKind.CSharpView)]
        [TestCase("Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss", "", true, GuardFileKind.Uss)]
        [TestCase("Framework/Card/Runtime/Rules/Sheet/SheetStopRule.cs", "using System;", false, GuardFileKind.Uss)]
        [TestCase("Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss", "", false, GuardFileKind.Uss)]
        [TestCase("Framework/Card/Tests/PlayMode/Screen/CardGalleryTests.cs", "using UnityEngine.UIElements;", false, GuardFileKind.Uss)]
        [TestCase("Framework/Services/Runtime/Ui/Editor/ThemeAssetEditor.cs", "using UnityEngine.UIElements;", false, GuardFileKind.Uss)]
        [TestCase("Framework/DevTools/Screen/ComponentGallery.cs", "using UnityEngine.UIElements;", false, GuardFileKind.Uss)]
        [TestCase("Framework/Services/Dev/ComponentGallery/ComponentGallery.uss", "", false, GuardFileKind.Uss)]
        public void Scanned_EveryRuntimeSheetAndUiView_NeverTheGeneratedSheetTestsEditorOrDev(string path, string text, bool scanned, GuardFileKind kind)
        {
            Assert.AreEqual(scanned, LiteralGuardSpec.Scanned(path, text, out var k), path);
            if (scanned) Assert.AreEqual(kind, k);
        }

        [Test]
        public void TheRatchet_AFileMayOnlyGoDown()
        {
            Assert.AreEqual(RatchetVerdict.Fail, LiteralGuardSpec.Verdict(1, 0), "one inserted literal in a new file turns it red");
            Assert.AreEqual(RatchetVerdict.Fail, LiteralGuardSpec.Verdict(10, 9), "SearchUI's 9, one more");
            Assert.AreEqual(RatchetVerdict.Pass, LiteralGuardSpec.Verdict(9, 9));
            Assert.AreEqual(RatchetVerdict.Lower, LiteralGuardSpec.Verdict(6, 9), "fixed three: the allowance comes down");
        }
    }
}
