// The world container's guard: no world panel made outside it.
// The world container's guard: no world-space panel and no wall panel made outside the container (U-WC2-1). kit_lint §14 keeps the hand-placing calls (UIDocument, positions, projections); this keeps the panel doors; both name the same owners.
// Clients still opening their own panel are a shrink-only allowance; See through is the container's, the full background the skeleton's (U-WC2-6b); no look line in the container or its clients: tokens only (U-WC2-7); Media calls no world at all, its item page goes on the wall through the skeleton (TsItemPage → WorldStage.Lay, U-MD10), its gallery prints through its scroll page (TsScrollPage → WorldStage.Print, U-MD11): WorldCalls; On tap asks one panel (Place(id).Open, U-CL-WALL-WORLD): OnTapWorldLines; so does the card on the wall, Allowed now empty (U-CL-CARD-WORLD): CardWorldLines. The Azu, the chosen frame and the show targets project nothing: they read the layer's one pass (GuideProjects, U-CL-GUIDE-WORLD). The card's place_in_ar stands no model itself: it lays one (ArPlacementLines, U-MD-3D-WORLD).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldOwnerGuardTests
    {
        public static readonly string[] Owners =
        {
            "Assets/Framework/Wall/Runtime/Panel/World/", "Assets/Framework/Wall/Runtime/Rules/World/", "Assets/Framework/Wall/Runtime/Lines/World/",
            "Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs", "Assets/Framework/Media/Runtime/Preview/MediaPreviewStage.cs",
        };

        public static readonly Dictionary<string, (int count, string owner)> Allowed = new();

        private static readonly Regex Door = new(@"\bPanelRenderMode\s*\.\s*WorldSpace\b|\bWallPanelView\s*\.\s*(?:Make|Spawn)\s*\(|AddComponent\s*<\s*WallPanelView\s*>|\bnew\s+PlaceWorldGroup\s*\(");
        private static readonly Regex Sight = new(@"\bnew\s+SeeThroughView\s*\(|\bnew\s+PictureQuadContent\s*\(|\bWallSurfaceStep\s*\.\s*SeeThrough\b");
        private static readonly Regex Ground = new(@"\b(?:Blurry|Covers)\s*=(?!=)|\.\s*Ground\s*\.\s*Show\s*\(");
        public const string Kit = "Assets/Framework/Services/Runtime/Ui/";
        private static readonly Regex Comment = new(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline);
        private static readonly Regex Text = new(@"@?""(?:[^""\\\n]|\\.)*""");

        public static readonly string[] Clients =
        {
            "Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "Assets/Framework/Media/Runtime/Page/MediaItemPanel.cs", "Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs",
            "Assets/Framework/Card/Runtime/OnWall/World/CardOnWallView.cs", "Assets/Framework/Card/Runtime/ArPlacement/ArPlacementService.cs", "Assets/Framework/AppShell/Runtime/AppGlassHost.cs",
        };

        public static readonly Dictionary<string, (int count, string why)> LookAllowed = new()
        {
            ["Assets/Framework/Wall/Runtime/Panel/World/PictureQuadContent.cs"] = (2, "white = the picture's own colours (no tint) and the soft shadow's mask texture, not a look"),
            ["Assets/Framework/Wall/Runtime/Panel/World/PieceFrameView.cs"] = (2, "a band's fading end at zero alpha (the shadow's and the glow's outer edge), not a look"),
        };

        private static readonly Regex Look = new(@"\bnew\s+Color(?:32)?\s*\(|\bColor\s*\.\s*(?:white|black|red|green|blue|yellow|cyan|magenta|gray|grey)\b|\.\s*a\s*\*?=\s*[0-9]*\.?[0-9]+f?\s*;" +
            @"|\b(?:const|static\s+readonly)\s+(?:float|double)\s+(?:\w+\s*=\s*[^,;]+,\s*)*\w*(?:Alpha|Ghost|Glow|Opacity|Blur|Tint|Fade\w*S|Gap\w*Pt|Target\w*Pt)\w*\s*=\s*[0-9]*\.?[0-9]+" +
            @"|\b\w*(?:Size|Room)\s*\*\s*[0-9]*\.?[0-9]+f?\b" +
            @"|\.style\s*\.\s*(?:color|backgroundColor|border\w*Color|unityBackgroundImageTintColor)\s*=(?!=)");

        public static readonly Dictionary<string, int> WorldCallAllowed = new() { ["Assets/Framework/Media/Runtime/"] = 0 };

        private static readonly Regex WorldCall = new(@"\.\s*Lay\s*\(|\bPlacingAids\s*\.|\bWorldLayer\b|\bWorldPiece\b|\bPlaceWorldGroup\b|\bWorldItem\b|\bWorldStage\s*\.|\bPrintSlot\b|\bPagePrint\b|\bStopPrint\s*\(\s*\w");

        public static int WorldCalls(string path, string code) =>
            WorldCallAllowed.Keys.Any(path.StartsWith) ? WorldCall.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count : 0;

        [Test]
        public void Media_CallsNoWorld_ItsItemPageGoesThroughTheSkeleton_APlantedLineIsRed()
        {
            var errors = new List<string>();
            foreach (var (dir, allowed) in WorldCallAllowed)
            {
                int n = 0;
                foreach (string file in Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    int k = WorldCalls(p, File.ReadAllText(p));
                    if (k > 0) errors.Add(p + ": " + k + " world call(s): hand the skeleton data (TsItemPage.OpenIn), the container lays it");
                    n += k;
                }
                if (n > allowed) errors.Add(dir + ": " + n + " > its allowance " + allowed);
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
            const string planted = "var piece = WorldLayer.Of(session).Place(id).Lay(item, PlacingAids.Visit(), origin); /" + "/ group.Lay(\n var s = \"WorldStage.Current\";";
            Assert.AreEqual(3, WorldCalls("Assets/Framework/Media/Runtime/Page/PlantedWorldPage.cs", planted), "a world call in Media: red (comments and strings do not count)");
            Assert.AreEqual(0, WorldCalls("Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs", planted), "the container itself may");
            Assert.AreEqual(0, WorldCalls("Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", "Item.OpenIn(MediaSettings.PlaceChoice);"), "the one call to the skeleton is no world call");
            const string printer = "group.Print(new List<PrintSlot> { slot }, () => top, aids); group.StopPrint(owner);";
            Assert.AreEqual(2, WorldCalls("Assets/Framework/Media/Runtime/Page/PlantedPrinter.cs", printer), "the container's printer called from Media: red");
            Assert.AreEqual(0, WorldCalls("Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs", "Skeleton.Print(Block, _poiId, slots, InStrip ? Strip : null); Skeleton.StopPrint();"), "the gallery's one call to its skeleton is no world call");
        }

        public const string OnTap = "Assets/Framework/Wall/Runtime/OnTap/";

        private static readonly Regex OnTapWorld = new(@"\bWallPanelView\s*\.\s*(?:Make|Spawn)\s*\(|\.\s*(?:Lift|IdlePt|IdleDeg)\s*=(?!=)|\.\s*Line\s*\.|\bDestroy\s*\(\s*\w*[Pp]anel|\bUiEffects\s*\.\s*Leave\s*\(|\bEffectDirector\s*\.\s*LoopsTaken\b|\.\s*LineKind\s*=(?!=)|\.\s*HoldGuide\s*\(|\.\s*SetSelected\s*\(");

        public static int OnTapWorldLines(string path, string code) =>
            path.StartsWith(OnTap) ? OnTapWorld.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count : 0;

        [Test]
        public void OnTap_MovesNothingInTheWorld_ItAsksOnePanel_APlantedLineIsRed()
        {
            var errors = new List<string>();
            foreach (string file in Directory.GetFiles(OnTap, "*.cs", SearchOption.AllDirectories))
            {
                string p = file.Replace('\\', '/');
                int n = OnTapWorldLines(p, File.ReadAllText(p));
                if (n > 0) errors.Add(p + ": " + n + " world line(s): the lift, the wave, the line, the leave and the destroy are the container's (WorldLayer.Of(session).Place(id).Open(PanelAsk))");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
            const string planted = "Panel.Lift = cm; Panel.IdlePt = a; Panel.IdleDeg = t; Panel.Line.SetKind(k); Destroy(Panel.gameObject); UiEffects.Leave(el, role, pick, pivot, done); Panel.LineKind = k; Panel.HoldGuide(p, n); Marker.SetSelected(true); " +
                                   "/" + "/ Panel.Lift = 0;\n var s = \"Panel.Lift = 1\";";
            Assert.AreEqual(9, OnTapWorldLines("Assets/Framework/Wall/Runtime/OnTap/World/PlantedHost.cs", planted), "the lift, the wave, the line, the destroy, the leave, the line kind, the guide and the marker in On tap: red (comments and strings do not count)");
            Assert.AreEqual(0, OnTapWorldLines("Assets/Framework/Wall/Runtime/Panel/World/WorldPanel.cs", planted), "the container itself may");
            Assert.AreEqual(0, OnTapWorldLines("Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs", "var opened = WorldLayer.Of(_session).Place(poiId)?.Open(ask); bool lifted = a.Lift == b;"), "the one ask and a comparison are no world line");
        }

        public const string CardOnWall = "Assets/Framework/Card/Runtime/OnWall/";

        private static readonly Regex CardWorld = new(@"\bWallPanelView\s*\.\s*(?:Make|Spawn)\s*\(|\.\s*(?:LineKind|LineCell|HeldShape|Lift|IdlePt|IdleDeg)\s*=(?!=)|\bDestroy\s*\(\s*\w*[Pp]anel|\bUiEffects\s*\.\s*(?:Enter|Leave)\s*\(|\.\s*HoldGuide\s*\(|\.\s*SetSelected\s*\(|\.\s*Open\s*\(\s*WorldClasses\b");

        public static int CardWorldLines(string path, string code) =>
            path.StartsWith(CardOnWall) ? CardWorld.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count : 0;

        [Test]
        public void TheCardOnTheWall_MovesNothingInTheWorld_ItAsksOnePanel_APlantedLineIsRed()
        {
            var errors = new List<string>();
            foreach (string file in Directory.GetFiles(CardOnWall, "*.cs", SearchOption.AllDirectories))
            {
                string p = file.Replace('\\', '/');
                int n = CardWorldLines(p, File.ReadAllText(p));
                if (n > 0) errors.Add(p + ": " + n + " world line(s): the line, the seat, the entrance and the guide are the container's (WorldLayer.Of(session).Place(id).Open(PanelAsk))");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
            const string planted = "var p = WallPanelView.Make(s, id, c, null, x); p.LineKind = k; p.LineCell = f; p.HeldShape = h; Destroy(panel.gameObject); UiEffects.Leave(el, r, k, v, d); p.HoldGuide(a, b); m.SetSelected(true); group.Open(WorldClasses.Panel, null, x); " +
                                   "/" + "/ p.LineKind = k;\n var t = \"p.LineCell = f\";";
            Assert.AreEqual(9, CardWorldLines("Assets/Framework/Card/Runtime/OnWall/World/PlantedWall.cs", planted), "a panel door, the line's kind and cell, the held shape, the destroy, the leave, the guide, the marker and the raw door in the card: red");
            Assert.AreEqual(0, CardWorldLines("Assets/Framework/Wall/Runtime/Panel/World/WorldPanel.cs", planted), "the container itself may");
            Assert.AreEqual(0, CardWorldLines("Assets/Framework/Card/Runtime/OnWall/World/CardOnWallView.cs", "var opened = WorldLayer.Of(session).Place(poiId)?.Open(new PanelAsk { Line = LineKind, LineCell = () => w });"), "the one ask (its initialiser names fields, not writes to a panel) is no world line");
        }

        public const string ArPlacement = "Assets/Framework/Card/Runtime/ArPlacement/";

        private static readonly Regex Stands = new(@"\b(?:Object\s*\.\s*)?Instantiate\s*\(|\.\s*local(?:Position|Rotation|Scale)\s*=(?!=)|\.\s*(?:position|rotation)\s*=(?!=)|\.\s*Set(?:Local)?PositionAndRotation\s*\(|\.\s*SetParent\s*\(");

        public static int ArPlacementLines(string path, string code) =>
            path.StartsWith(ArPlacement) ? Stands.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count : 0;

        [Test]
        public void ArPlacement_StandsNothingItself_ItLaysThroughTheContainer_APlantedLineIsRed()
        {
            var errors = new List<string>();
            foreach (string file in Directory.GetFiles(ArPlacement, "*.cs", SearchOption.AllDirectories))
            {
                string p = file.Replace('\\', '/');
                int n = ArPlacementLines(p, File.ReadAllText(p));
                if (n > 0) errors.Add(p + ": " + n + " line(s) standing a model by hand: lay a WorldItem (WorldLayer.Of(session).Place(id).Lay), the container stands it (Object3DContent)");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
            const string planted = "var m = Object.Instantiate(prefab, root); m.transform.localPosition = p; m.transform.localRotation = r; m.transform.localScale = s; m.transform.SetPositionAndRotation(a, b); " +
                                   "/" + "/ m.transform.localScale = s;\n var t = \"Instantiate(\";";
            Assert.AreEqual(5, ArPlacementLines("Assets/Framework/Card/Runtime/ArPlacement/PlantedPlacement.cs", planted), "an instantiate and four transform writes in the card's placement: red (comments and strings do not count)");
            Assert.AreEqual(0, ArPlacementLines("Assets/Framework/Wall/Runtime/Panel/World/Object3DContent.cs", planted), "the container itself may");
            Assert.AreEqual(0, ArPlacementLines("Assets/Framework/Card/Runtime/ArPlacement/ArPlacementService.cs", "var piece = group.Lay(item, PlacingAids.Visit()); bool same = a.localScale == b;"), "the one lay and a comparison are no hand placing");
        }

        public static int LookLines(string path, string code) =>
            Owns(path) || Clients.Contains(path) ? Look.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count : 0;

        public static bool Owns(string path) => Owners.Any(o => o.EndsWith("/") ? path.StartsWith(o) : path == o);

        public static int Doors(string path, string code)
        {
            if (Owns(path)) return 0;
            return Door.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count;
        }

        public static int Sights(string path, string code)
        {
            string bare = Text.Replace(Comment.Replace(code, ""), "\"\"");
            return (Owns(path) ? 0 : Sight.Matches(bare).Count) + (path.StartsWith(Kit) ? 0 : Ground.Matches(bare).Count);
        }

        private static Dictionary<string, int> Scan()
        {
            var found = new Dictionary<string, int>();
            foreach (string root in SourceRoots.Runtime())
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    int n = Doors(p, File.ReadAllText(p));
                    if (n > 0) found[p] = n;
                }
            return found;
        }

        [Test]
        public void NoClient_OpensAWorldPanelItself_BeyondItsAllowance()
        {
            var found = Scan();
            var errors = new List<string>();
            foreach (var (p, n) in found)
            {
                if (!Allowed.TryGetValue(p, out var a)) errors.Add(p + ": " + n + " world panel door(s) outside the container: open it through WorldLayer.Place(id).Open (PlaceWorldGroup)");
                else if (n > a.count) errors.Add(p + ": " + n + " > its allowance " + a.count + " (" + a.owner + ")");
            }
            foreach (var (p, a) in Allowed)
            {
                found.TryGetValue(p, out int n);
                if (n < a.count) errors.Add(p + ": " + n + " < its allowance " + a.count + ": shrink it (" + a.owner + ")");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void APlantedWorldSpacePanel_InMedia_IsRed_TheSameInTheContainerIsNot()
        {
            const string planted = "var doc = go.AddComponent<UIDocument>(); doc.panelSettings.renderMode = PanelRenderMode.WorldSpace;" + " // PanelRenderMode.WorldSpace\n" +
                                   "var p = WallPanelView.Make(session, id, \"panel\", null, content); var s = \"WallPanelView.Make(\";";
            Assert.AreEqual(2, Doors("Assets/Framework/Media/Runtime/Page/PlantedWorldPage.cs", planted), "a world-space panel and a panel door in Media: red (comments and strings do not count)");
            Assert.AreEqual(0, Doors("Assets/Framework/Wall/Runtime/Panel/World/PlaceWorldGroup.cs", planted), "the container itself may");
            Assert.AreEqual(1, Doors("Assets/Framework/Card/Runtime/OnWall/World/CardOnWallView.cs", "new PlaceWorldGroup(layer, id);"), "a group made by hand: red");
        }

        [Test]
        public void NoClient_DrawsSeeThroughItself_ItAsksTheWorldStage()
        {
            var errors = new List<string>();
            foreach (string root in SourceRoots.Runtime())
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    if (Sights(p, File.ReadAllText(p)) > 0) errors.Add(p + ": draws See through or the full background itself: TsItemPage asks WorldStage.Current (SeeThrough, Ground)");
                }
            Assert.IsEmpty(errors, string.Join("\n", errors));
            const string planted = "var v = new SeeThroughView(layer, item, spot, face, 0.5f); WorldLayers.Seat(r, WorldLayerId.Surface, (int)WallSurfaceStep.SeeThrough);";
            Assert.AreEqual(2, Sights("Assets/Framework/Media/Runtime/Page/PlantedSeeThrough.cs", planted), "a sight drawn in Media: red");
            Assert.AreEqual(0, Sights("Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs", planted), "the container itself may");
            Assert.AreEqual(0, Sights("Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs", "_sight = WorldStage.Current?.SeeThrough(ItemId, Picture, value);"), "the door is no draw");
            const string ground = "var g = new TsGlassSource { Blurry = true }; item.Ground.Show(picture, place, grade); bool b = g.Covers == true;";
            Assert.AreEqual(2, Sights("Assets/Framework/Media/Runtime/Page/PlantedGround.cs", ground), "a full background set in Media: red");
            Assert.AreEqual(0, Sights("Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs", ground), "the skeleton sets it");
        }

        [Test]
        public void NoWorldPart_OrClient_CarriesALookLine_ItReadsAToken()
        {
            var errors = new List<string>();
            foreach (string root in SourceRoots.Runtime())
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    int n = LookLines(p, File.ReadAllText(p));
                    LookAllowed.TryGetValue(p, out var a);
                    if (n > a.count) errors.Add(p + ": " + n + " look line(s) (a colour, an alpha or a look number): read its --ts-cmp-* token (KitTheme) or a kit part" + (a.count > 0 ? " (allowed " + a.count + ": " + a.why + ")" : ""));
                    else if (n < a.count) errors.Add(p + ": " + n + " < its allowance " + a.count + ": shrink it");
                }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void APlantedLookLine_InAWorldClient_IsRed_ATokenReadIsNot()
        {
            const string planted = "public const float GhostAlpha = 0.45f; var c = new Color(1f, 0.8f, 0.2f); ink.a = 0.5f; e.style.backgroundColor = Color.black;";
            Assert.AreEqual(5, LookLines("Assets/Framework/Media/Runtime/Page/MediaItemPage.cs", planted), "a ghost alpha, a colour, an alpha and a painted background (with its colour) in a world client: red");
            Assert.AreEqual(5, LookLines("Assets/Framework/Wall/Runtime/Panel/World/WorldPiece.cs", planted), "the container itself carries none either");
            Assert.AreEqual(0, LookLines("Assets/Framework/Find/Runtime/Planted.cs", planted), "outside the world: kit_lint's");
            const string timing = "public const float TrailFadeS = 0.25f; public const double LookGapPt = 32; public const double TouchTargetPt = 44; var a = WithBar(piece, Edge.ChevronSize * 1.4f);";
            Assert.AreEqual(4, LookLines("Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs", timing), "a fade time, a gap, an edge keep and a room share as raw numbers: red (U-WC2-7 review)");
            const string token = "public static double EdgeChevron => KitTheme.Double(EdgeChevronToken); float g = KitTheme.Number(\"--ts-cmp-piece-ghost\"); " + "/" + "/ new Color(1,0,0)";
            Assert.AreEqual(0, LookLines("Assets/Framework/Wall/Runtime/Rules/World/EdgeGuideRule.cs", token), "a token read is no look line (comments and strings do not count)");
        }

        public static readonly string[] GuideWorld =
        {
            "Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs", "Assets/Framework/Wall/Runtime/Panel/World/ChosenPlaceGuide.cs", "Assets/Framework/Wall/Runtime/Show/WallShowTargets.cs",
        };

        private static readonly Regex Projects = new(@"\bWorldShowFrameRule\s*\.\s*Project\s*\(|(?<=\.)WorldTo(?:Screen|Viewport)Point\s*\(");

        public static int GuideProjects(string code) => Projects.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count;

        [Test]
        public void TheAzu_TheChosenFrame_AndTheShowTargets_ProjectNothing_APlantedLineIsRed()
        {
            foreach (string p in GuideWorld)
                Assert.AreEqual(0, GuideProjects(File.ReadAllText(p)), p + ": projects the world itself; read the layer's one pass (WorldLayer.SeenMarks, SeenQuad, SeenBox; group.Spot())");
            Assert.AreEqual(2, GuideProjects("var p = WorldShowFrameRule.Project(c, vp, w, h, s); var q = cam.WorldToScreenPoint(x);"), "a planted projection: red");
            Assert.AreEqual(0, GuideProjects("var q = WorldLayer.SeenQuad(cam, corners); " + "/" + "/ WorldShowFrameRule.Project(c)"), "the layer's pass, a comment: not");
        }

        [Test]
        public void TheGuard_AndKitLintSection14_NameTheSameContainer()
        {
            string lint = File.ReadAllText(Path.Combine(Path.GetDirectoryName(UnityEngine.Application.dataPath) ?? "", "..", "tools", "kit_lint.py"));
            int at = lint.IndexOf("OwnerRule(\"14 world by hand\"");
            Assert.GreaterOrEqual(at, 0, "kit_lint keeps its section 14");
            int end = lint.IndexOf("what goes on the wall", at);
            Assert.Greater(end, at, "kit_lint's section 14 keeps its hint after its owners");
            var owners = Regex.Matches(lint.Substring(at, end - at), "\"(Assets/Framework/[^\"]+)\"").Select(m => m.Groups[1].Value).ToList();
            Assert.IsNotEmpty(owners, "section 14 names its owners");
            var outside = owners.Where(o => !Owns(o)).ToList();
            Assert.IsEmpty(outside, "kit_lint §14 exempts a file this guard does not count as the world container: " + string.Join(", ", outside));
        }
    }
}
