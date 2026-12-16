using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    // The UI kit's literal guard: no literal colour or px in UI files.
    // The UI kit's literal guard (M2.0 step 10; _6.0 section 1): no literal colour or px in a UI sheet, no literal colour or style value
    // in a UI view -- every value a token (LiteralGuardSpec's rules and files). Today's legacy is a ratchet: each file may hold at most
    // its allowance, and a file that holds fewer asks for the allowance to come down. A new file has none.
    [Category("TestKit")]
    public class UiKitGuardTests
    {
        // The legacy, counted by the first run (2026-12-01): a file's literals; only ever lowered
        private static readonly Dictionary<string, int> Allowance = new()
        {
            ["Assets/Framework/Card/Runtime/Navigation/Screen/CardPagerView.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Navigation/Screen/NavStrip.cs"] = 1,
            ["Assets/Framework/Card/Runtime/Sheet/Screen/BlockFullView.cs"] = 1,
            // - the card's own token sheet: its px are token definitions (the M2 card restyle moves them to the theme)
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss"] = 90, // DC-121: 94 at U-DC7, +2 from U-DC8 (e0dc148), -1 U-DC11, -2 U-DC24 (the open rule on tokens), -3 U-MD5b (the timeline's to TimelineTokens)
            ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss"] = 1,
            ["Assets/Framework/Card/Runtime/Sheet/Screen/Light/RimLightView.cs"] = 3,
            ["Assets/Framework/Find/Runtime/Screen/Minimap/MinimapView.cs"] = 2,
            ["Assets/Framework/Find/Runtime/Screen/Search/SearchUI.uss"] = 22, // U-AT2: the minimap dot's edge is a token (--ts-minimap-dot-edge); U-CL K5: the listening line is TsProgress
            ["Assets/Framework/Guide/Runtime/Tour/Screen/TourCaption.uss"] = 1,
            // - the Navigation bar's own token sheet (.clinerules/30 S1: a component's sizes in its *Tokens.uss): its px are token definitions
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/NavTokens.uss"] = 10,
            // - the page parts' own token sheet (U-MD6b-1: the Item bar, the Chevron, the Point marker, the empty state)
            ["Assets/Framework/Services/Runtime/Ui/Components/Page/PageTokens.uss"] = 24, // U-CL K8: + the effect's disc and rings (from MediaPageTokens)
            // - the media parts' own token sheet (MD-343: the time bar's touch band, clear gap, names, knob, mark)
            ["Assets/Framework/Services/Runtime/Ui/Components/Media/MediaTokens.uss"] = 9,
            // - the Timeline's own token sheet (MD-06, md-11: the events' dot, ring and cell, the lanes' ring column, the now line)
            ["Assets/Framework/Services/Runtime/Ui/Components/Timeline/TimelineTokens.uss"] = 7, // K7: the event dot went to the theme (--ts-dot-event)
            // - the dock's own token sheet (MD-264, 266: the grab zone, the handle's height, the progress edge; MD-650: the 6 pt gap under the grab zone)
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/SheetTokens.uss"] = 4,
            ["Assets/Framework/Services/Runtime/Ui/Shared/SafeAreaHelper.cs"] = 4,
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/HandShapeRule.cs"] = 1,
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/VolumeRule.cs"] = 6,
            // - computed poses, no literal: the effect's frame (translate, scale, rotate) and the parallax offset (U-AT1: the rest are
            //   layout geometry -- positions, a control's own sizes -- or colours computed from tokens: VolumeRule, HandShapeRule)
            ["Assets/Framework/Services/Runtime/Ui/Effects/UiEffectDriver.cs"] = 3,
            ["Assets/Framework/Services/Runtime/Ui/Effects/UiEffects.cs"] = 1,
            // - DC-119: the Avatar button's face scale follows the voice each frame
            ["Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs"] = 1,
            // - DC-150, U-DC13: a Live layer fills its surface (insets 0) and needs a background, or UITK makes no mesh for its material
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs"] = 2,
            // - the show mark's zoom (style.scale / translate from ShowFrameRule, U-DC15)
            ["Assets/Framework/Card/Runtime/Sheet/Screen/CardShowMark.cs"] = 2,
            // - U-DC20: Azu on the card, his still mirrored toward the thing and lifted (CarriedScale) under the finger
            ["Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs"] = 2,
            // - the theme asset turns the Lab's css colour into a Color (ColourOf): data parsing, not a view
            ["Assets/Framework/Services/Runtime/Ui/Theme/ThemeAsset.cs"] = 1,
            ["Assets/Framework/Wall/Runtime/Zoom/Screen/ZoomControlView.cs"] = 1,
            ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss"] = 18,
            // - GG5: the files the computed roots added, each with the round that turns its literals into tokens
            ["Assets/Framework/AppShell/Runtime/Main/MainScreenHost.cs"] = 1, // A2
            ["Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs"] = 1, // A1
            ["Assets/Framework/Card/Runtime/Blocks/About/HeaderBlockView.cs"] = 3, // A6
            ["Assets/Framework/Card/Runtime/Blocks/About/HeroWordsOnPicture.cs"] = 1, // A6
            ["Assets/Framework/Card/Runtime/Blocks/Media/Media.uss"] = 2, // A10
            ["Assets/Framework/Card/Runtime/Blocks/Play/CollectBlockView.cs"] = 1, // A11
            ["Assets/Framework/Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs"] = 1, // A11
            ["Assets/Framework/Card/Runtime/Blocks/Play/PollBlockView.cs"] = 1, // A11
            ["Assets/Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs"] = 1, // A11
            ["Assets/Framework/Card/Runtime/Elements/Components.uss"] = 23, // A8
            // - the card elements' own token sheet (AT-49): its px are token definitions
            ["Assets/Framework/Card/Runtime/Elements/ElementTokens.uss"] = 21,
            ["Assets/Framework/Card/Runtime/Elements/ElementMotion.cs"] = 3, // A8
            ["Assets/Framework/Card/Runtime/OnWall/World/CardOnWallView.cs"] = 2, // A8
            // - the media page's own token sheet (M15): its px are token definitions; A5 moves the blur and the offset to tokens
            ["Assets/Framework/Media/Runtime/Page/MediaPageTokens.uss"] = 18, // U-CL K5: --md-dot, --md-wall-dot* went to the kit; K7: the tile, compare, fill and illustration sizes; K8: the effect's disc and rings
            ["Assets/Framework/Media/Runtime/Page/Pieces/AudioPiece.cs"] = 1, // A4
            ["Assets/Framework/Media/Runtime/Page/Pieces/MiniPlanView.cs"] = 4, // A4 (GG4: a local painter)
            ["Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs"] = 1, // A4
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTap.uss"] = 36, // A12
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs"] = 1, // A12
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapView.cs"] = 10, // A12
            ["Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs"] = 2, // A12
            ["Assets/Framework/Wall/Runtime/Panel/World/ChosenPlaceGuide.cs"] = 3, // A12
        };

        // Every UI file LiteralGuardSpec reads, with its kind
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

        // The mutation proof: one literal colour, or one literal px, inserted into a kit sheet turns its verdict red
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
