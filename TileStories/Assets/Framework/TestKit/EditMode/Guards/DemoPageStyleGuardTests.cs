// AT-262 (3): the App tab's demo pages are compositions of kit parts only: they set no look of their own.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // A look value in a demo page hides a kit defect (the page draws what the kit does not). Guarded in Services/Dev/ComponentGallery:
    // - C#: no inline look write (colour, border colour/width/radius, opacity, font, text outline or shadow); placing a kit part
    //   (position, size, margin, flex) at the mock's coordinates and the wall photo (background image) are composition, not look;
    // - USS: ComponentGallery.uss may not grow a look property; the rules it holds today are the catalogue's stage chrome, listed
    //   below and handed to PROPAGATE to move into the kit or delete (the list may only shrink).
    [Category("TestKit")]
    public class DemoPageStyleGuardTests
    {
        private const string Folder = FrameworkPaths.ServicesRoot + "/Dev/ComponentGallery";

        private static readonly Regex InlineLook = new(
            @"\.style\.(color|backgroundColor|border\w*(Color|Width|Radius)|opacity|unityFont\w*|fontSize|unityText\w*|textShadow|letterSpacing)\b");
        private static readonly Regex UssLook = new(
            @"(?<![-\w])(color|background-color|border(-[\w-]+)?-(color|width|radius)|border-width|border-color|opacity|font-size|-unity-font[\w-]*|text-shadow|letter-spacing)\s*:");

        // U-CL KIT-AUDIT r3: the selectors holding look properties today (catalogue stages, effect subjects, read-along cards)
        private static readonly HashSet<string> UssToday = new()
        {
            ".cg-col", ".cg-section", ".cg-icons > .ts-icon", ".cg-start__in .ts-type", ".cg-start__in .ts-type--eyebrow, .cg-start__in .ts-type--caption",
            ".cg-shot", ".cg-shot--tall", ".cg-frame", ".cg-fx-stage", ".cg-fx-subject", ".cg-fx-preview", ".cg-fx-page", ".cg-fx-slide",
            ".cg-fx-slide--next", ".cg-fx-picture", ".cg-read-block", ".cg-read-cap", ".cg-read-cap .cg-read-cap__text", ".cg-sheet-shot", ".cg-tl-tile",
        };

        public static List<string> InlineHits(IEnumerable<(string Path, string Source)> sources)
        {
            var hits = new List<string>();
            foreach (var (path, source) in sources)
            {
                var lines = source.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                    if (InlineLook.IsMatch(lines[i])) hits.Add(path + ":" + (i + 1) + " | " + lines[i].Trim());
            }
            return hits;
        }

        public static List<string> UssSelectorsWithLook(string uss)
        {
            uss = Regex.Replace(uss, @"/\*.*?\*/", "", RegexOptions.Singleline);
            return Regex.Matches(uss, @"([^{}]+)\{([^}]*)\}").Cast<Match>()
                .Where(m => UssLook.IsMatch(m.Groups[2].Value)).Select(m => m.Groups[1].Value.Trim()).ToList();
        }

        [Test]
        public void DemoPages_WriteNoInlineLook()
        {
            var sources = Directory.GetFiles(Folder, "*.cs", SearchOption.AllDirectories).Select(p => (p.Replace('\\', '/'), File.ReadAllText(p)));
            var hits = InlineHits(sources);
            Assert.IsEmpty(hits, "a demo page sets a look inline; fix the kit part it shows (AT-262):\n" + string.Join("\n", hits));
        }

        [Test]
        public void TheGallerySheet_GrowsNoLook()
        {
            var extra = UssSelectorsWithLook(File.ReadAllText(Folder + "/ComponentGallery.uss")).Where(s => !UssToday.Contains(s)).ToList();
            Assert.IsEmpty(extra, "ComponentGallery.uss holds a new look rule; put it in the kit part (AT-262):\n" + string.Join("\n", extra));
        }

        [Test]
        public void Planted_AnInlineColour_AndANewUssRule_AreRed()
        {
            Assert.AreEqual(1, InlineHits(new[] { ("Planted.cs", "x.style.width = 10f;\nchip.style.backgroundColor = Color.red;\ne.style.left = 2f;") }).Count,
                "an inline colour is caught, placement is not");
            Assert.AreEqual(1, InlineHits(new[] { ("Planted.cs", "e.style.borderTopLeftRadius = 6f;") }).Count, "an inline radius is caught");
            var uss = UssSelectorsWithLook(".cg-place { position: absolute; left: 4px; }\n.cg-planted { border-top-left-radius: 6px; }");
            CollectionAssert.AreEqual(new[] { ".cg-planted" }, uss, "a USS look rule is caught, a placement rule is not");
            Assert.IsFalse(UssToday.Contains(".cg-planted"));
        }
    }
}
