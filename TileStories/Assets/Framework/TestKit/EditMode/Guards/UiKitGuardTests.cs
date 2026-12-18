using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    // The UI kit's literal guard (M2.0 step 10): no literal colour or px in a UI sheet, no literal colour or style value in a UI view.
    // Every value a token (LiteralGuardSpec's rules and files). Today's legacy is a ratchet: each file may hold at most its allowance,
    // and a file that holds fewer asks for the allowance to come down. A new file has none.
    [Category("TestKit")]
    public class UiKitGuardTests
    {
        private static readonly Dictionary<string, int> Allowance = new()
        {
            ["Assets/Framework/Card/Runtime/Navigation/Screen/CardPagerView.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Navigation/Screen/NavStrip.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Sheet/Screen/BlockFullView.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss"] = 85,
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = 1,
            ["Assets/Framework/Card/Runtime/Sheet/Screen/Light/RimLightView.cs"] = 3,
            ["Assets/Framework/Find/Runtime/Screen/Minimap/MinimapView.cs"] = 2,
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = 22,
            ["Assets/Framework/Guide/Runtime/Tour/Screen/TourCaption.uss"] = 1,
            ["Assets/Framework/Services/Runtime/Ui/Shared/SafeAreaHelper.cs"] = 4,
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/HandShapeRule.cs"] = 1,
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/VolumeRule.cs"] = 6, // + the graded rim's per-row tint (U-CL VOL, AT-238)
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGlint.cs"] = 1, // a missing glint token draws no glint (Color.clear), AT-236
            ["Assets/Framework/Services/Runtime/Ui/Effects/UiEffectDriver.cs"] = 3,
            ["Assets/Framework/Services/Runtime/Ui/Effects/UiEffects.cs"] = 1,
            ["Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs"] = 1,
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs"] = 2,
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLiveGround.cs"] = 1, // the baked blob texel (its tokens' colour at the seen alpha), AT-247
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardShowMark.cs"] = 2,
            ["Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs"] = 2,
            ["Assets/Framework/Services/Runtime/Ui/Theme/ThemeAsset.cs"] = 1,
            ["Assets/Framework/Wall/Runtime/Zoom/Screen/ZoomControlView.cs"] = 1,
            ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss"] = 18,
            ["Assets/Framework/AppShell/Runtime/Main/MainScreenHost.cs"] = 1,
            ["Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Blocks/About/HeaderBlockView.cs"] = 3,
            ["Assets/Framework/Card/Runtime/Blocks/About/HeroWordsOnPicture.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss"] = 2,
            ["Assets/Framework/Card/Runtime/Blocks/Play/CollectBlockView.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Blocks/Play/PollBlockView.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = 23,
            ["Assets/Framework/Card/Runtime/Elements/ElementTokens.uss"] = 21,
            ["Assets/Framework/Card/Runtime/Elements/ElementMotion.cs"] = 3,
            ["Assets/Framework/Card/Runtime/OnWall/World/CardOnWallView.cs"] = 2,
            ["Assets/Framework/Media/Runtime/Page/Pieces/AudioPiece.cs"] = 1,
            ["Assets/Framework/Media/Runtime/Page/Pieces/MiniPlanView.cs"] = 4,
            ["Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs"] = 1,
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss"] = 36,
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs"] = 1,
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapView.cs"] = 10,
            ["Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs"] = 2,
            ["Assets/Framework/Wall/Runtime/Panel/World/ChosenPlaceGuide.cs"] = 3,
        };

        private static List<(string path, GuardFileKind kind)> Files()
        {
            var files = new List<(string, GuardFileKind)>();
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.*", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if ((p.EndsWith(".uss") || p.EndsWith(".cs")) && LiteralGuardSpec.Scanned(p, File.ReadAllText(p), out var kind)) files.Add((p, kind));
                }
            return files;
        }

        [Test, Category("Core")]
        public void EveryUiFile_HoldsNoMoreLiteralsThanItsAllowance_AndTheKitNone()
        {
            var files = Files();
            Assert.Greater(files.Count, 100, "precondition: the shared UI and every screen's sheets and views were scanned");
            Assert.IsTrue(files.Any(f => f.path.Contains("/Runtime/Ui/Components/")), "precondition: the kit's own files are among them");
            Assert.IsTrue(files.Any(f => f.path.Contains("/Media/Runtime/Page/")) && files.Any(f => f.path.Contains("/Wall/Runtime/OnTap/World/")),
                "precondition: the computed roots read the media page and the On tap panel (GG5)");
            var fail = new List<string>();
            var lower = new List<string>();
            foreach (var (path, kind) in files)
            {
                var hits = LiteralGuardSpec.Check(File.ReadAllText(path), kind);
                Allowance.TryGetValue(path, out int allowed);
                switch (LiteralGuardSpec.Verdict(hits.Count, allowed))
                {
                    case RatchetVerdict.Fail: fail.Add(path + " (" + hits.Count + " > " + allowed + "): " + string.Join("; ", hits.Take(6))); break;
                    case RatchetVerdict.Lower: lower.Add(path + ": " + allowed + " -> " + hits.Count); break;
                }
            }
            Assert.IsEmpty(fail, "literal colours or px in UI files (use a --ts-* token):\n" + string.Join("\n", fail));
            Assert.IsEmpty(lower, "fewer literals than allowed: lower the allowance:\n" + string.Join("\n", lower));
        }

        [Test]
        public void OneInsertedLiteral_InAKitSheet_TurnsTheGuardRed()
        {
            const string sheet = "Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss";
            Assert.IsTrue(LiteralGuardSpec.Scanned(sheet, null, out var kind), "precondition: the kit's sheets are scanned");
            string text = File.ReadAllText(sheet);
            Assert.AreEqual(RatchetVerdict.Pass, LiteralGuardSpec.Verdict(LiteralGuardSpec.Check(text, kind).Count, 0), "the kit holds none");
            foreach (string literal in new[] { "    color: #FF0000;", "    margin-top: 7px;" })
            {
                string broken = text.Replace(".ts-btn {\n", ".ts-btn {\n" + literal + "\n").Replace(".ts-btn {\r\n", ".ts-btn {\r\n" + literal + "\r\n");
                Assert.AreNotEqual(text, broken, "precondition: the literal went in");
                Assert.AreEqual(RatchetVerdict.Fail, LiteralGuardSpec.Verdict(LiteralGuardSpec.Check(broken, kind).Count, 0), literal.Trim());
            }
        }
    }
}
