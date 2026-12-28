// The icon list by function, its pairs, loops, names and colour rule.
// A loop rests while not really shown; pairs swap by the Action / State rule; one owner fills an icon, by Style and face.
// The by-name guard reads kit_lint §15's files; unlike §15 it also counts a line symbol outside the onboarding/consent pictures.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class IconRegistryTests
    {
        [Test]
        public void EveryFunction_ResolvesToADrawing_WithAFamilyAndAMeaning()
        {
            Assert.GreaterOrEqual(TsIcons.All.Count, 80, "precondition: the whole list");
            CollectionAssert.AllItemsAreUnique(TsIcons.All.Select(f => f.Id), "one entry per function");
            foreach (var fn in TsIcons.All)
            {
                Assert.IsTrue(TsIcons.Resolves(fn.Id), fn.Id + ": draws");
                Assert.IsNotEmpty(IconPathRule.Parse(TsIcons.Svg(fn.Drawing)), fn.Id + ": its drawing parses");
                Assert.IsFalse(string.IsNullOrEmpty(fn.Family) || string.IsNullOrEmpty(fn.Meaning), fn.Id + ": a family and a meaning");
                if (fn.PlayfulDrawing != null) Assert.IsTrue(UiIcons.Has(fn.PlayfulDrawing), fn.Id + ": its Playful drawing");
            }
        }

        [Test]
        public void TwoFunctions_ShareADrawing_OnlyWhenTheListSaysSo()
        {
            foreach (var same in TsIcons.All.GroupBy(f => f.Drawing).Where(g => g.Count() > 1))
            {
                var fns = same.ToList();
                Assert.IsTrue(fns.Skip(1).All(f => f.SharesWith == fns[0].Id || fns[0].SharesWith == f.Id),
                    same.Key + " drawn by " + string.Join(", ", fns.Select(f => f.Id)) + " without SharesWith");
            }
            foreach (var fn in TsIcons.All.Where(f => f.SharesWith != ""))
                Assert.AreEqual(TsIcons.Of(fn.SharesWith).Drawing, fn.Drawing, fn.Id + " shares " + fn.SharesWith + "'s drawing");
        }

        [Test]
        public void EveryPair_HasItsSecondDrawing_AndATogglePairKeepsItsOwn()
        {
            foreach (var fn in TsIcons.All.Where(f => f.Pair != IconPair.None))
            {
                Assert.IsTrue(TsIcons.Svg(fn.PairDrawing).Length > 0, fn.Id + ": its second drawing " + fn.PairDrawing);
                Assert.AreEqual(fn.PairDrawing, TsIcons.Drawing(fn.Id, on: true), fn.Id + ": On shows the second drawing");
                if (fn.Pair == IconPair.Toggle) Assert.AreEqual(fn.Drawing, fn.PairDrawing, fn.Id + ": a toggle only turns bold");
                else Assert.AreNotEqual(fn.Drawing, fn.PairDrawing, fn.Id + ": an action or state swaps the drawing");
            }
            Assert.AreEqual((IconPair.Action, "toScreen"), (TsIcons.Of(TsIcons.OnTheWall).Pair, TsIcons.Of(TsIcons.OnTheWall).PairDrawing));
            Assert.AreEqual(IconPair.Toggle, TsIcons.Of(TsIcons.Cc).Pair);
        }

        [Test]
        public void TheDecidedDrawings_AreNoLongerProposed_AndEachMeaningHasItsOwn()
        {
            CollectionAssert.IsEmpty(TsIcons.All.Where(f => f.Proposed).Select(f => f.Id), "P9: every new drawing decided");
            Assert.AreEqual("again", TsIcons.Of(TsIcons.Reset).Drawing);
            Assert.AreNotEqual(TsIcons.Of(TsIcons.Scale).Drawing, TsIcons.Of(TsIcons.FullScreen).Drawing, "scale is not expand");
            Assert.AreEqual(("turn3d", "sparkle", "arLetters", "storyBookStars"),
                (TsIcons.Of(TsIcons.TurnModel).Drawing, TsIcons.Of(TsIcons.Style).Drawing, TsIcons.Of(TsIcons.Ar).Drawing, TsIcons.Of(TsIcons.Story).Drawing));
            Assert.AreEqual((TsIcons.View360, TsIcons.TurnModel, TsIcons.Story, TsIcons.Ar),
                (TsIcons.FunctionOf("compass"), TsIcons.FunctionOf("turn3d"), TsIcons.FunctionOf("storyBook"), TsIcons.FunctionOf("arCube")), "the old drawings load as their function");
            Assert.AreEqual((TsIcons.Save, "", "", ""), (TsIcons.FunctionOf("heart"), TsIcons.FunctionOf("star"), TsIcons.FunctionOf("no-such-icon"), TsIcons.FunctionOf(null)), "one loader: a symbol or an unknown name is no function");
        }

        [Test]
        public void TheCardsFunctions_SitInTheirFamilies_WithNoPairNoMood_AndTheirSymbolsStayWords()
        {
            var families = new Dictionary<string, (string drawing, string family)>
            {
                [TsIcons.Time] = ("clock", TsIcons.VisitFamily), [TsIcons.Accessibility] = ("access", TsIcons.VisitFamily),
                [TsIcons.Tickets] = ("ticket", TsIcons.VisitFamily), [TsIcons.Light] = ("sun", TsIcons.VisitFamily),
                [TsIcons.JumpTo] = ("jumpTo", TsIcons.Nav), [TsIcons.Grid] = ("grid", TsIcons.Nav),
                [TsIcons.Timeline] = ("timeline", TsIcons.Stories), [TsIcons.Chat] = ("chat", TsIcons.CommunityFamily),
                [TsIcons.Chart] = ("chart", TsIcons.AboutFamily),
            };
            foreach (var kv in families)
            {
                var fn = TsIcons.Of(kv.Key);
                Assert.IsNotNull(fn, kv.Key + ": in the register");
                Assert.AreEqual(kv.Value, (fn.Drawing, fn.Family), kv.Key + ": its drawing and family");
                Assert.AreEqual((IconPair.None, "", false, (AnimatedIcon?)null), (fn.Pair, fn.Mood, fn.Proposed, fn.Frames), kv.Key + ": a still, decided icon");
                StringAssert.EndsWith("-tint", IconColourRule.TintToken(fn, IconFace.Plain, true), kv.Key + ": Playful fills it in its family's tint");
            }
            foreach (string symbol in new[] { "clock", "access", "ticket", "sun", "star" })
                Assert.AreEqual(("", symbol), (TsIcons.FunctionOf(symbol), TsIcons.Drawing(symbol)), symbol + ": still a line symbol, drawn as itself");
        }

        [Test]
        public void TheDemosFunctions_KeepTheDrawingTheyHad_InTheirFamilies()
        {
            var families = new Dictionary<string, (string drawing, string family)>
            {
                [TsIcons.Film] = ("film", TsIcons.MediaFamily), [TsIcons.Magic] = ("wand", TsIcons.App), [TsIcons.Phone] = ("phone", TsIcons.ArFamily),
                [TsIcons.Royal] = ("crown", TsIcons.Stories), [TsIcons.Motion] = ("motion", TsIcons.App),
            };
            foreach (var kv in families)
            {
                var fn = TsIcons.Of(kv.Key);
                Assert.IsNotNull(fn, kv.Key + ": in the register");
                Assert.AreEqual(kv.Value, (fn.Drawing, fn.Family), kv.Key + ": its drawing and family");
                Assert.AreEqual((IconPair.None, "", false, (AnimatedIcon?)null), (fn.Pair, fn.Mood, fn.Proposed, fn.Frames), kv.Key + ": a still, decided icon");
                Assert.IsFalse(TsIcons.IsSymbol(kv.Key), kv.Key + ": no clash with a line symbol");
            }
            Assert.AreEqual(("", "crown"), (TsIcons.FunctionOf("crown"), TsIcons.Drawing("crown")), "crown stays a line symbol, drawn as itself");
        }

        [Test]
        public void OldDrawingNames_LoadAsTheirFunction_AndSymbolsStayWords()
        {
            foreach (var kv in TsIcons.Aliases)
            {
                Assert.IsTrue(TsIcons.IsFunction(kv.Value), kv.Key + " -> " + kv.Value + ": a function");
                Assert.AreEqual(kv.Value, TsIcons.FunctionOf(kv.Key), kv.Key + ": loads as its function");
                Assert.IsTrue(TsIcons.Resolves(kv.Key), kv.Key + ": still draws");
            }
            Assert.AreEqual(TsIcons.Settings, TsIcons.FunctionOf("gear"));
            Assert.AreEqual(TsIcons.Save, TsIcons.FunctionOf("heart"));
            Assert.AreEqual(TsIcons.Of(TsIcons.Settings).Drawing, new TsIcon("gear").Drawn, "a saved old name draws its function");
            foreach (string symbol in TsIcons.Symbols)
            {
                Assert.IsFalse(TsIcons.IsFunction(symbol), symbol + ": a line symbol, not a function");
                Assert.AreEqual("", TsIcons.FunctionOf(symbol), symbol + ": never read as an action");
                Assert.IsTrue(TsIcons.Resolves(symbol), symbol + ": draws as itself");
            }
            Assert.AreEqual("", TsIcons.Drawing("no-such-icon"), "an unknown name draws nothing");
        }

        [Test]
        public void KitParts_TakeFunctionIds_BoldOnlyWhenChosenOrOn()
        {
            var map = new TsIconButton(TsIcons.Map);
            Assert.AreEqual((TsIcons.Map, TsIcons.Of(TsIcons.Map).Drawing, false), (map.Icon, map.Glyph.Drawn, map.Glyph.Bold), "normal: the line");
            map.Strong = true;
            Assert.IsTrue(map.Glyph.Bold, "chosen: the same drawing, bold");

            var cc = new TsIconButton(TsIcons.Cc) { Form = ButtonStateRule.FormChecked, Strong = true };
            Assert.AreEqual((TsIcons.Of(TsIcons.Cc).Drawing, true), (cc.Glyph.Drawn, cc.Glyph.Bold), "a toggle on: bold, same drawing");

            var wall = new TsIconButton(TsIcons.OnTheWall) { Form = ButtonStateRule.FormChecked, Strong = true };
            Assert.AreEqual((true, "toScreen"), (wall.Glyph.On, wall.Glyph.Drawn), "an action on: its second drawing");

            var sound = new TsIconButton(TsIcons.Sound) { Form = ButtonStateRule.FormChecked };
            Assert.AreEqual("sound", sound.Glyph.Drawn, "a state pair off: the current state, sound");
            sound.Strong = true;
            Assert.AreEqual((true, "mute"), (sound.Glyph.On, sound.Glyph.Drawn), "a state pair checked = the state is on: muted draws mute");

            var moving = new TsIconButton(TsIcons.OnTheWall) { Form = ButtonStateRule.FormChecked };
            moving.Animate(TsIcons.OnTheWall);
            Assert.AreEqual((TsIcons.OnTheWall, TsIcons.OnTheWall), (moving.Icon, moving.Animated.Glyph), "animated: Function stays the glyph");
            moving.Strong = true;
            Assert.AreEqual((true, "toScreen"), (moving.Glyph.On, moving.Glyph.Drawn), "animated: its pair still swaps");
            moving.Icon = TsIcons.Compose;
            Assert.AreEqual(TsIcons.Compose, moving.Animated.Glyph, "animated: a later Icon = moves the loop");

            var play = new TsIconButton(TsIcons.Play, "main");
            Assert.IsTrue(play.Glyph.Filled, "the main play is solid");

            var chip = new TsChip("Azulejo", "filter", true);
            var check = chip.Query<TsIcon>().ToList().FirstOrDefault(i => i.Function == TsIcons.Check);
            Assert.IsNotNull(check, "the chip's check is asked for by function");
            Assert.IsTrue(check.Bold, "a chip on: its check is bold");
        }

        [Test]
        public void ADisabledChosenDisc_KeepsItsChosenFace()
        {
            Assert.AreEqual(ButtonStateRule.DiscState.DisabledChosen, ButtonStateRule.DiscOf(false, false, "", ButtonStateRule.State.Selected));
            Assert.AreEqual(ButtonStateRule.DiscState.Disabled, ButtonStateRule.DiscOf(false, false, "", ButtonStateRule.State.Normal));
            Assert.AreEqual(ButtonStateRule.DiscPick[ButtonStateRule.DiscState.Chosen], ButtonStateRule.DiscPick[ButtonStateRule.DiscState.DisabledChosen]);
            Assert.IsTrue(ButtonStateRule.Bold(ButtonStateRule.State.Selected, false) && ButtonStateRule.Bold(ButtonStateRule.State.Normal, true));
            Assert.IsFalse(ButtonStateRule.Bold(ButtonStateRule.State.Normal, false), "bold only when chosen or on");
        }

        [Test]
        public void TheParser_ReadsLayers_Dashes_Quadratics_AndEllipses()
        {
            var layers = IconPathRule.Layers("<path d=\"M2 2h10\"/><path d=\"M2 6h10\" opacity=\"0.35\" stroke-width=\"1.4\"/><circle cx=\"5\" cy=\"5\" r=\"1\" fill=\"1\"/>");
            Assert.AreEqual(3, layers.Count, "three looks, three layers");
            Assert.AreEqual((1f, 1f), (layers[0].Opacity, layers[0].Width));
            Assert.AreEqual(0.35f, layers[1].Opacity, 1e-5f);
            Assert.AreEqual(0.7f, layers[1].Width, 1e-5f, "a width is a share of the look's stroke 2");
            Assert.IsTrue(layers[2].Fill);
            var dashed = IconPathRule.Parse("<path d=\"M0 0h12\" stroke-dasharray=\"2 2\"/>");
            Assert.AreEqual(3, dashed.Count(o => o.Op == IconOp.Kind.Line), "a 12 line in 2-2 dashes: three dashes");
            var quad = IconPathRule.Parse("<path d=\"M0 0Q6 6 12 0\"/>");
            Assert.AreEqual(IconOp.Kind.Cubic, quad[1].Op, "a quadratic becomes a cubic");
            Assert.AreEqual((12f, 0f), (quad[1].X, quad[1].Y));
            var ellipse = IconPathRule.Parse("<ellipse cx=\"12\" cy=\"12\" rx=\"6\" ry=\"3\"/>");
            Assert.AreEqual(18f, ellipse.Max(o => o.X), 1e-4f);
            Assert.AreEqual(15f, ellipse.Max(o => o.Y), 1e-4f);
        }

        [Test]
        public void Loops_HaveEveryFrame_AndAnAnimatedIconAsksByFunction()
        {
            foreach (var fn in TsIcons.All.Where(f => f.Frames.HasValue))
                for (int f = 0; f < fn.Frames.Value.Frames; f++)
                    Assert.IsTrue(UiIcons.Has(UiIcons.FrameKey(fn.Drawing, f)), fn.Id + " frame " + f);
            var moving = new TsAnimatedIcon(TsIcons.OnTheWall);
            Assert.AreEqual(UiIcons.FrameKey("onWall", AnimatedIconRule.OnTheWall.Rest), moving.Drawn, "off a panel it shows its rest frame");
        }

        [UnityTest]
        public IEnumerator ALoop_StopsUnderAHiddenAncestor_RunsWhenShownAgain_StopsDetached()
        {
            var window = ScriptableObject.CreateInstance<EditorWindow>();
            window.titleContent = new GUIContent("IconLoopShownTests");
            UnityBehind.ShowUtility(window);
            window.position = new Rect(120, 120, 240, 160);
            try
            {
                var page = new VisualElement();
                page.AddToClassList(ThemeController.AppClass);
                page.style.width = 200;
                page.style.height = 100;
                var sheet = new VisualElement();
                var icon = new TsAnimatedIcon(TsIcons.OnTheWall);
                icon.style.width = 24;
                icon.style.height = 24;
                sheet.Add(icon);
                page.Add(sheet);
                window.rootVisualElement.Add(page);
                yield return Until(window, () => icon.Looping && icon.layout.width > 0f);
                Assert.IsTrue(icon.Looping && icon.layout.width > 0f, "precondition: shown, it loops");

                page.style.display = DisplayStyle.None;
                yield return Until(window, () => !icon.Looping);
                Assert.IsFalse(icon.Looping, "an ancestor display none: the ticker stops");
                for (int i = 0; i < 5; i++) yield return null;
                Assert.IsFalse(icon.Looping, "and stays stopped while hidden");

                page.style.display = DisplayStyle.Flex;
                yield return Until(window, () => icon.Looping);
                Assert.IsTrue(icon.Looping, "shown again: it loops again");

                sheet.RemoveFromHierarchy();
                Assert.IsFalse(icon.Looping, "detached: the ticker stops");
            }
            finally
            {
                window.Close();
            }
        }

        [Test]
        public void TheColourRule_FillsOnlyClosedShapes_ChosenThenCtaThenFamily_MoodNeverFills()
        {
            var media = TsIcons.Of(TsIcons.Media);
            Assert.AreEqual("", IconColourRule.TintToken(media, IconFace.Plain, false), "box off: nothing fills");
            Assert.AreEqual("--ts-family-media-tint", IconColourRule.TintToken(media, IconFace.Plain, true));
            Assert.AreEqual(IconColourRule.CtaTint, IconColourRule.TintToken(media, IconFace.Cta, true), "CTA wins over the family");
            Assert.AreEqual(IconColourRule.ChosenTint, IconColourRule.TintToken(media, IconFace.Strong, true), "the chosen veil wins");
            Assert.AreEqual("", IconColourRule.TintToken(TsIcons.Of(TsIcons.Offline), IconFace.Plain, true), "a state icon never fills");
            Assert.AreEqual("--ts-icon-mood-offline", IconColourRule.MoodToken(TsIcons.Of(TsIcons.Offline), true), "its mark takes the mood");
            Assert.AreEqual("", IconColourRule.MoodToken(TsIcons.Of(TsIcons.Offline), false), "box off: one ink");
            foreach (string id in new[] { TsIcons.Fit, TsIcons.Points, TsIcons.Sources })
                Assert.AreEqual("", IconColourRule.TintToken(TsIcons.Of(id), IconFace.Plain, true), id + ": no fill");
            var none = new[] { TsIcons.MoodFamily, TsIcons.Meta };
            foreach (var fn in TsIcons.All.Where(f => f.Mood == "" && !f.NoFill && !none.Contains(f.Family)))
                if (fn.Family == TsIcons.Cta) Assert.AreEqual(IconColourRule.CtaTint, IconColourRule.TintToken(fn, IconFace.Plain, true), fn.Id + ": a CTA icon takes the gold tint");
                else StringAssert.EndsWith("-tint", IconColourRule.TintToken(fn, IconFace.Plain, true), fn.Id + " (" + fn.Family + "): its family has a tint");
            foreach (string open in new[] { TsIcons.Back, TsIcons.Close, TsIcons.Down, TsIcons.Download, TsIcons.Up })
                Assert.IsEmpty(IconPathRule.ClosedShapes(IconPathRule.Layers(TsIcons.Svg(TsIcons.Drawing(open)))), open + ": an open drawing never fills");
            foreach (string shut in new[] { TsIcons.Media, TsIcons.Save, TsIcons.Search, TsIcons.Map })
                Assert.IsNotEmpty(IconPathRule.ClosedShapes(IconPathRule.Layers(TsIcons.Svg(TsIcons.Drawing(shut)))), shut + ": its closed shapes fill");
            foreach (string mood in new[] { TsIcons.Offline, TsIcons.Warning, TsIcons.Error, TsIcons.ArLimited, TsIcons.ArLost })
                Assert.IsTrue(IconPathRule.Layers(TsIcons.Svg(TsIcons.Drawing(mood))).Any(l => l.Mood), mood + ": its mood part is marked");
        }

        [Test]
        public void ThePerStyleBox_DefaultsPremiumOffPlayfulOn_AndTheFileRoundTrips()
        {
            var none = new AppIconsSettings();
            Assert.AreEqual((false, true), (none.ColourOn(AppIconsSettings.Premium), none.ColourOn(AppIconsSettings.Playful)), "defaults");
            var empty = new AppIconsSettings { color = new System.Collections.Generic.List<ScopeCell>() };
            Assert.AreEqual((false, true), (empty.ColourOn(AppIconsSettings.Premium), empty.ColourOn(AppIconsSettings.Playful)), "empty = the defaults");
            var flipped = new AppIconsSettings { color = new System.Collections.Generic.List<ScopeCell>
            {
                new ScopeCell("theme:premium", AppIconsSettings.Colour),
                new ScopeCell("theme:playful", AppIconsSettings.Line),
            } };
            var back = JsonUtility.FromJson<AppIconsSettings>(JsonUtility.ToJson(flipped));
            Assert.AreEqual((true, false), (back.ColourOn(AppIconsSettings.Premium), back.ColourOn(AppIconsSettings.Playful)), "a choice per Style survives the file");
        }

        [UnityTest]
        public IEnumerator AnIcon_FillsByItsStylesBox_AndItsFace()
        {
            var window = ScriptableObject.CreateInstance<EditorWindow>();
            window.titleContent = new GUIContent("IconColourTests");
            UnityBehind.ShowUtility(window);
            window.position = new Rect(120, 120, 240, 160);
            try
            {
                var premium = new VisualElement();
                var playful = new VisualElement();
                ThemeController.ApplyLook(premium, "premium", "light");
                ThemeController.ApplyLook(playful, "playful", "light");
                var plain = new TsIcon(TsIcons.Media);
                var shown = new TsIcon(TsIcons.Media);
                var open = new TsIcon(TsIcons.Back);
                premium.Add(plain);
                playful.Add(shown);
                playful.Add(open);
                window.rootVisualElement.Add(premium);
                window.rootVisualElement.Add(playful);
                ThemeController.SetIconColours(null);
                yield return Until(window, () => shown.Tinted);
                Assert.AreEqual((false, true, false), (plain.Tinted, shown.Tinted, open.Tinted), "defaults: Premium line, Playful colour, an open drawing never");
                Assert.IsTrue(ThemeController.TryResolverFor(shown, out var look) && look.TryColour("--ts-family-media-tint", out var tint) && tint == shown.Tint, "the family tint");
                shown.Face = IconFace.Strong;
                Assert.IsTrue(look.TryColour(IconColourRule.ChosenTint, out var veil) && veil == shown.Tint, "chosen: the veil");
                ThemeController.SetIconColours(new System.Collections.Generic.Dictionary<string, bool> { ["glass"] = true, ["balloons"] = false });
                Assert.AreEqual((true, false), (plain.Tinted, shown.Tinted), "the box flips each Style live");
            }
            finally
            {
                ThemeController.SetIconColours(null);
                window.Close();
            }
        }

        private const string Q = "\"([\\w-]*)\"";
        private static readonly Regex[] IconAt =
        {
            new(@"\bnew\s+(?:TsIcon|TsIconButton|TsAnimatedIcon)\s*\(\s*" + Q),
            new(@"\b(?:TsIcon|TsIconButton|TsAnimatedIcon)\s+\w+\s*=\s*new\s*\(\s*" + Q),
            new(@"(?:\.|\b)(?:Animate|AddTool)\s*\(\s*" + Q),
            new(@"\bCardIconKeys\s*\.\s*Glyph\s*\(\s*" + Q),
            new(@"\bShowTag\s*\([^;]*?,\s*" + Q),
            new(@"\bnew\s+ActionDef\s*\(\s*[^,]+,\s*""[^""]*""\s*,\s*" + Q),
            new(@"\bnew\s+ItemRef\s*\(\s*[^,]+,\s*" + Q),
            new(@"\bTsTransport\s*\.\s*Key\s*\(\s*" + Q),
            new(@"\b(?:AddOption|AddKind)\s*\([^;]*?,\s*" + Q + @"\s*\)"),
        };
        private static readonly Regex[] IconSet =
        {
            new(@"(?:\b(?:Icon|Glyph|Function|DefaultIcon|OutIcon|WallGlyph|IconKey)|\b\w*(?:[Ii]con|[Gg]lyph|[Mm]ark)\w*\.Key)\s*=(?!=)([^;{},\n]*)"),
            new(@"\b\w*Icons?\s*=(?!=)\s*(?:new\b[^;]*?\{([^;]*?)\}|([^;{}\n]*))"),
        };
        private static readonly Regex IconSwitch = new(@"\b(?:\w*Icon\w*|MarkOf)\s*\([^)]*\)\s*=>\s*[^;]*?\bswitch\b([^;]*);");
        private static readonly Regex Literal = new(Q);
        private static readonly Regex CommentOrString = new("(\"(?:[^\"\\\\\\n]|\\\\.)*\")|//[^\\n]*|/\\*.*?\\*/", RegexOptions.Singleline);
        private static readonly Regex IconUxml = new(@"\b(?:icon|glyph|key)\s*=\s*" + Q);
        private static readonly string[] Roots = { "Assets/Framework", "Assets/Apps" }, Skipped = { "/Generated/", "/Tests/", "/Editor/", "/TestKit/", "/DevTools/" },
            ContentPictures = { "Assets/Framework/AppShell/Runtime/Onboarding/Screen/ChooseView.cs", "Assets/Framework/AppShell/Runtime/Onboarding/Screen/ConsentView.cs" };
        private const string IconsOwner = "Assets/Framework/Services/Runtime/Ui/Components/Icons/";
        private static readonly Dictionary<string, int> StillByName = new()
        {
            ["Assets/Framework/Card/Runtime/Blocks/Play/CollectBlockView.cs"] = 1,
            ["Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryPages.cs"] = 2, ["Assets/Framework/Services/Dev/ComponentGallery/ComponentGallerySheet.cs"] = 2,
        };

        private static IEnumerable<string> IconScope(string project)
        {
            foreach (string root in Roots)
                foreach (string full in Directory.EnumerateFiles(project + root, "*", SearchOption.AllDirectories))
                {
                    string p = full.Replace('\\', '/').Substring(project.Length);
                    if (!(p.EndsWith(".cs") || p.EndsWith(".uxml")) || p.StartsWith(IconsOwner) || Skipped.Any(p.Contains)) continue;
                    if (p.Contains("/Runtime/") || p.Contains("/Dev/") || p.StartsWith("Assets/Apps/")) yield return p;
                }
        }

        [Test]
        public void NoClientPageNamesADrawing_TheCardAndDemosOnlyShrink()
        {
            var byName = new HashSet<string>(UiIcons.All.Keys.Concat(TsIcons.Aliases.Keys).Where(n => !TsIcons.IsFunction(n) && !TsIcons.IsSymbol(n)));
            string project = Path.GetDirectoryName(Application.dataPath).Replace('\\', '/') + "/";
            var found = new List<string>();
            int read = 0;
            foreach (string p in IconScope(project))
            {
                read++;
                string text = File.ReadAllText(project + p);
                var at = new HashSet<(string, int)>();
                string code = text;
                if (p.EndsWith(".uxml"))
                    foreach (Match m in IconUxml.Matches(text)) at.Add((m.Groups[1].Value, m.Index));
                else
                {
                    code = CommentOrString.Replace(text, m => m.Groups[1].Success ? m.Value : "");
                    foreach (var rx in IconAt)
                        foreach (Match m in rx.Matches(code)) at.Add((m.Groups[1].Value, m.Index));
                    foreach (var rx in IconSet)
                        foreach (Match m in rx.Matches(code))
                        {
                            var body = m.Groups[1].Success ? m.Groups[1] : m.Groups[2];
                            foreach (Match s in Literal.Matches(body.Value))
                                if (!Regex.IsMatch(body.Value.Substring(0, s.Index), @"(?:[=!]=|\+)\s*$") && !Regex.IsMatch(body.Value.Substring(s.Index + s.Length), @"^\s*(?:[=!]=|\+|\])"))
                                    at.Add((s.Groups[1].Value, body.Index + s.Index));
                        }
                    foreach (Match m in IconSwitch.Matches(code))
                        foreach (Match s in Literal.Matches(m.Groups[1].Value))
                            if (!Regex.IsMatch(m.Groups[1].Value.Substring(s.Index + s.Length), @"^\s*(?:=>|or\b|and\b|,\s*\w+\s*=>)"))
                                at.Add((s.Groups[1].Value, m.Groups[1].Index + s.Index));
                }
                bool pictures = ContentPictures.Contains(p);
                var lines = at.Where(h => byName.Contains(h.Item1) || TsIcons.IsSymbol(h.Item1) && !pictures)
                    .Select(h => (h.Item1, code.Take(h.Item2).Count(c => c == '\n') + 1)).Distinct().ToList();
                StillByName.TryGetValue(p, out int allowed);
                if (lines.Count > allowed)
                    found.Add(p + ": " + string.Join(", ", lines.Select(l => l.Item1 + "@" + l.Item2)) + (allowed > 0 ? " (allowed " + allowed + ")" : ""));
            }
            Assert.Greater(read, 800, "precondition: kit_lint §15's files were read");
            CollectionAssert.IsEmpty(found, "a client page asks the function (TsIcons.<Function>); a line symbol only as onboarding/consent pictures; the Card (U-CL-CARD-2) and demo pages (U-ICONS-DEMO) only shrink");
        }

        [Serializable]
        private class ListFile { public List<ItemRef> buttons = new(); }

        [Test]
        public void AWallsOldDrawingNames_LoadAsTheirFunction_AnUnknownOneIsTheActionsOwn()
        {
            var file = JsonUtility.FromJson<ListFile>("{\"buttons\":[{\"action\":\"card\",\"icon\":\"gear\"},{\"action\":\"save\",\"icon\":\"heart\"},{\"action\":\"media\",\"icon\":\"no-such-icon\"},{\"action\":\"guide\",\"icon\":\"sun\"}]}");
            var shown = ItemListRule.Resolve(file.buttons, LabActionsFixture.Registry(), new ItemListSpec("On tap › Buttons", ActionScope.Place, 5, "button"),
                LabActionsFixture.Place("paco", "gallery")).Shown;
            Assert.AreEqual((TsIcons.Settings, TsIcons.Save, "image", "sparkles"), (shown[0].Icon, shown[1].Icon, shown[2].Icon, shown[3].Icon), "gear and heart read as their functions; an unknown name or a symbol (sun): the action's own");
            Assert.IsTrue(shown.All(s => TsIcons.Resolves(s.Icon)), "every one draws");
        }

        [Test]
        public void IconLabels_OffByDefault_TheAuthorsWordElseTheWallsWord_AndTheFileRoundTrips()
        {
            var file = new AppIconsSettings { show_labels = true };
            file.SetLabel(TsIcons.Map, "Planta");
            file.SetLabel(TsIcons.Save, "");
            var back = JsonUtility.FromJson<AppIconsSettings>(JsonUtility.ToJson(file));
            Assert.IsTrue(back.show_labels, "the box survives the file");
            Assert.AreEqual(("Planta", ""), (back.LabelOf(TsIcons.Map), back.LabelOf(TsIcons.Save)), "a word per function; empty = none");
            Assert.IsFalse(new AppIconsSettings().show_labels, "off by default");
            try
            {
                ThemeController.SetIconLabels(false, back.Labels());
                Assert.AreEqual("", ThemeController.IconLabel(TsIcons.Map), "box off: no label");
                ThemeController.SetIconLabels(true, back.Labels());
                Assert.AreEqual("Planta", ThemeController.IconLabel(TsIcons.Map), "the author's word");
                var plain = new TsIconButton(TsIcons.Map);
                Assert.AreEqual("Planta", plain.LabelShown, "a kit button shows it");
                var own = new TsIconButton(TsIcons.Map) { Named = true, Label = "Mapa" };
                Assert.AreEqual("Mapa", own.LabelShown, "a button's own label wins");
                ThemeController.SetIconLabels(false, null);
                Assert.AreEqual("", new TsIconButton(TsIcons.Map).LabelShown, "the box off: no label");
            }
            finally
            {
                ThemeController.SetIconLabels(false, null);
            }
        }

        private static IEnumerator Until(EditorWindow window, Func<bool> done)
        {
            for (int frame = 0; frame < 120 && !done(); frame++)
            {
                window.Repaint();
                yield return null;
            }
        }
    }
}
