// Azu in the kit is the Guide's mascot, the 3D explorer (KIT-U4B #8, AT-262): every kit avatar face is dressed by TsAvatarButton.DressFace
// (MascotProfile.Dress, stock = explorer), and no kit sheet or C# names a mascot picture or the old tile Azu. A static source scan.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class AzuFaceGuardTests
    {
        public const string AvatarOwner = KitUseGuardSpec.Kit + "Buttons/TsAvatarButton.cs";
        public const string MiniOwner = KitUseGuardSpec.Kit + "Mini/TsMini.cs";
        public const string Profile = "Assets/Framework/Guide/Runtime/Mascot/MascotProfile.cs";

        // A mascot picture: its face class, its still or face file, the Guide's picture folder, its model, or the old tile Azu
        private static readonly Regex MascotPicture = new(
            @"ts-mascot--|MascotStill|Mascot/Screen/|explorer_(?:idle|point|look)|explorer\.glb|tile[-_ ]?azu(?!lejo)|\bazu[-_ ]?tile|\bazu[-_]?(?:still|sprite|picture|portrait)\b|\bazu\.(?:png|jpe?g|svg|psd)\b",
            RegexOptions.IgnoreCase);
        // A face picture set by hand on a face, avatar, Azu or mascot element
        private static readonly Regex FacePicture = new(
            @"\b(?:_?(?:[Ff]ace|[Aa]vatar|[Aa]zu(?!lejo)|[Mm]ascot)\w*|\w*(?:Face|Avatar|Azu(?!lejo)|Mascot)\w*)\.style\.backgroundImage\s*=(?!=)");
        // A guide face built outside TsAvatarButton (its __face / __face-picture class)
        private static readonly Regex FaceClass = new(@"""[a-z0-9-]*__face(?:-picture)?""");
        private static readonly Regex Dressed = new(@"\bTsAvatarButton\.DressFace\s*\?\.\s*Invoke\s*\(");
        private static readonly Regex StringLiteral = new(@"@""(?:[^""]|"""")*""|""(?:[^""\\\n]|\\.)*""");

        // The lines of a kit file that name a mascot picture, paint a face by hand, or build a guide face without DressFace
        public static List<string> Hits(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            bool sheet = p.EndsWith(".uss");
            string code = sheet ? Regex.Replace(text ?? "", @"/\*.*?\*/", m => new string('\n', m.Value.Count(c => c == '\n')), RegexOptions.Singleline)
                : LiteralGuardSpec.StripComments(text ?? "", true);
            bool dresses = !sheet && Dressed.IsMatch(code);
            var hits = new List<string>();
            string[] lines = code.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                bool hit = MascotPicture.IsMatch(line);
                if (!sheet && p != AvatarOwner)
                {
                    string bare = StringLiteral.Replace(line, "\"\"");
                    hit |= FacePicture.IsMatch(bare) || (!dresses && FaceClass.IsMatch(line));
                }
                if (hit) hits.Add(p + ":" + (i + 1) + ": " + line.Trim());
            }
            return hits;
        }

        private static List<string> KitFiles() =>
            new[] { "*.cs", "*.uss" }.SelectMany(x => Directory.GetFiles(KitUseGuardSpec.Kit, x, SearchOption.AllDirectories))
                .Select(f => f.Replace('\\', '/')).ToList();

        [Test, Category("Core")]
        public void TheKitAvatar_IsDressedByTheGuide_AsTheExplorer()
        {
            string avatar = LiteralGuardSpec.StripComments(File.ReadAllText(AvatarOwner), true);
            Assert.IsTrue(Regex.IsMatch(avatar, @"\bDressFace\s*\?\.\s*Invoke\s*\(\s*Face\s*\)"), "TsAvatarButton dresses its face at birth (DressFace?.Invoke(Face))");
            Assert.IsTrue(Regex.IsMatch(avatar, @"public\s+static\s+Action<VisualElement>\s+DressFace\b"), "TsAvatarButton.DressFace is the kit's one face hook");
            string profile = LiteralGuardSpec.StripComments(File.ReadAllText(Profile), true);
            Assert.IsTrue(Regex.IsMatch(profile, @"TsAvatarButton\.DressFace\s*=\s*face\s*=>\s*Dress\(\s*face\s*\)"), "the Guide's MascotProfile.Dress is the face (AT-262)");
            Assert.IsTrue(Regex.IsMatch(profile, @"Stock\s*=\s*new\s*\[\]\s*\{\s*new\s+Mascot\(\s*""explorer""\s*,[^;]*""explorer\.glb"""), "the stock's first mascot is the 3D explorer");
        }

        [Test, Category("Core")]
        public void EveryKitFace_IsTheGuidesMascot_NoPictureOfItsOwn()
        {
            var files = KitFiles();
            Assert.Greater(files.Count, 100, "precondition: the kit's C# and sheets were read");
            Assert.IsTrue(files.Contains(AvatarOwner) && files.Contains(MiniOwner), "precondition: TsAvatarButton and TsMini are read");
            var hits = files.SelectMany(f => Hits(f, File.ReadAllText(f))).ToList();
            Assert.IsEmpty(hits, "Azu is the Guide's 3D explorer: a kit face is a TsAvatarButton (or TsAvatarButton.DressFace), never a mascot picture or the tile Azu:\n"
                + string.Join("\n", hits));
        }

        [TestCase(MiniOwner, "_face.style.backgroundImage = new StyleBackground(azu);", 1)]
        [TestCase(MiniOwner, "x.AddToClassList(\"ts-mascot--explorer\");", 1)]
        [TestCase(MiniOwner, "var f = new VisualElement(); f.AddToClassList(Block + \"__face\");", 1)]
        [TestCase(MiniOwner, "var t = Resources.Load<Texture2D>(\"Guide/tile_azu\");", 1)]
        [TestCase(KitUseGuardSpec.Kit + "Mini/Mini.uss", ".ts-mini__face { background-image: url(\"/Assets/Framework/Guide/Runtime/Mascot/Screen/MascotStill.png\"); }", 1)]
        [TestCase(KitUseGuardSpec.Kit + "Mini/Mini.uss", ".ts-mini__face { background-image: resource(\"azu-tile\"); }", 1)]
        [TestCase(MiniOwner, "var a = new TsAvatarButton(AvatarBadgeRule.S) { BadgeShown = false };", 0)]
        [TestCase(MiniOwner, "var i = new TsIcon(\"azulejo\");", 0)]
        [TestCase(MiniOwner, "// _face.style.backgroundImage = new StyleBackground(azu);", 0)]
        [TestCase(MiniOwner, "var b = new TsBubble(words, \"down\", \"Azu\");", 0)]
        [TestCase(KitUseGuardSpec.Kit + "Nav/TsNavBar.cs", "var f = new VisualElement(); f.AddToClassList(Block + \"__face\");", 0)]
        public void APlantedMascotPicture_IsCounted(string path, string line, int expected)
        {
            string text = File.ReadAllText(path);
            Assert.AreEqual(Hits(path, text).Count + expected, Hits(path, text + "\n" + line + "\n").Count, line);
        }
    }
}
