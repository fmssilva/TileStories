using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TileStories.Services
{
    // One token of a format (the Lab's D.theme.formats[].tokens.lengths: "--ts-fmt-column" = "640px"; the numbers' list, L2f's
    // "--ts-fmt-type", is the same shape). Lives in the ThemeAsset's formats (Services.Ui), read by the generated sheet.
    [Serializable]
    public class FormatToken
    {
        public string name = "";
        public string value = "";

        public FormatToken() { }

        public FormatToken(string name, string value)
        {
            this.name = name ?? "";
            this.value = value ?? "";
        }
    }

    // One of the four formats (the Lab's core/theme.js D.theme.formats, round L2e): its id, its Editor name, the two shared classes'
    // flags (land: wider than tall; wide: a tablet) and its tokens. The device's size picks one, never the visitor or the author.
    [Serializable]
    public class ScreenFormat
    {
        public string format = "";
        public string name = "";
        public bool land;
        public bool wide;
        public List<FormatToken> lengths = new List<FormatToken>();
        public List<FormatToken> numbers = new List<FormatToken>();
    }

    // The format rule's one number (the Lab's D.theme.formatRule): a shortest side of this many dp or more is a tablet
    [Serializable]
    public class FormatRuleSettings
    {
        public int tabletMinShort = 600;
    }

    // The safe area's insets (the system's status bar, notch, a landscape phone's cut-out side; the Lab's DEVICES[].safe, written as
    // --ts-safe-*): top, right, bottom, left. In pixels from SafeAreaHelper.ComputePadding, in dp once ScreenFormatRule.Now converts them.
    public readonly struct SafeInsets
    {
        public readonly float Top, Right, Bottom, Left;

        public SafeInsets(float top, float right, float bottom, float left)
        {
            Top = top;
            Right = right;
            Bottom = bottom;
            Left = left;
        }

        // True when the safe area is edge to edge (nothing to keep clear)
        public bool IsEmpty => Top == 0f && Right == 0f && Bottom == 0f && Left == 0f;

        public override string ToString() => Top + "," + Right + "," + Bottom + "," + Left;
    }

    // A format's length as USS can use it: a percentage of its container or a number of dp ("100%", "560px", "33.333%")
    public readonly struct FormatLength
    {
        public readonly bool Percent;
        public readonly float Value;

        public FormatLength(bool percent, float value)
        {
            Percent = percent;
            Value = value;
        }

        // "560px" → 560 dp; "33.333%" → 33.333 %; anything else is an error naming it (a token the theme cannot draw)
        public static FormatLength Parse(string text)
        {
            string t = (text ?? "").Trim();
            bool pct = t.EndsWith("%", StringComparison.Ordinal);
            string num = pct ? t.Substring(0, t.Length - 1) : t.EndsWith("px", StringComparison.Ordinal) ? t.Substring(0, t.Length - 2) : null;
            if (num == null || !float.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out float v))
                throw new FormatException("formats: \"" + text + "\" is not a length (px or %)");
            return new FormatLength(pct, v);
        }

        // Its size in a container this many dp wide
        public float In(float container) => Percent ? container * Value / 100f : Value;
    }

    // What the root carries now: the format, its classes, the screen in dp and the safe insets in dp
    public sealed class ScreenFormatNow
    {
        public ScreenFormat Format;
        public List<string> Classes = new List<string>();
        public float Width;
        public float Height;
        public SafeInsets Insets;
    }

    // The four formats as the Lab ships them (round L2e; tokens "proposed, awaiting" the 10 Dec device check): the ThemeAsset's default
    // formats. Unity keeps them as data on the ThemeAsset (Editor 1.2's token rows); this table is the reset and the tests' reference.
    public static class ScreenFormats
    {
        public const string PhonePortrait = "phone-p", PhoneLandscape = "phone-l", TabletPortrait = "tablet-p", TabletLandscape = "tablet-l";
        public const string Column = "--ts-fmt-column", SideSheet = "--ts-fmt-side-sheet", BarMax = "--ts-fmt-bar-max", Col = "--ts-fmt-col", Search = "--ts-fmt-search";
        // round L3e: the system notices' width in a landscape and the On tap panel's on a tablet (first in a format's lengths when it has them)
        public const string Toast = "--ts-fmt-toast", OnTapPanel = "--ts-ontap-panel";
        // the format's type scale (round L2f: the entry pages' titles and lines larger on a tablet)
        public const string Type = "--ts-fmt-type";
        // round L3e: the type scale of the whole app per format: every title size times Title, every other size times Body (after the
        // visitor's text step); the entry pages' own extra, Type, comes on top of the body's factor (1.2 x 1.17 = 1.4 on a tablet)
        public const string Title = "--ts-fmt-title", Body = "--ts-fmt-body";
        // LY-08/10 (Unity ahead of the Lab, LY-20): the card hero's most, a share of the screen's height or pt (phone 100 %, phone
        // landscape 55 %, tablet portrait 40 %, tablet landscape 300 pt)
        public const string Hero = "--ts-fmt-hero";
        // The tokens Unity has before the Lab (the Lab-parity check leaves them out)
        public static readonly string[] UnityAhead = { Hero };
        // The sizes a format's title factor scales (the Lab's THEME_FMT_TITLES); every other --ts-size-* takes the body factor
        public static readonly string[] TitleSizes =
            { "display", "display-xl", "hero", "hero-narrow", "title", "title-large", "heading", "panel-title", "stat", "quote", "dropcap", "ornament" };

        public static List<ScreenFormat> Defaults() => new List<ScreenFormat>
        {
            Make(PhonePortrait, "Phone, portrait", false, false, "100%", "100%", "100%", "100%", "100%", "1", "1", "1", hero: "100%"),
            Make(PhoneLandscape, "Phone, landscape", true, false, "560px", "360px", "100%", "50%", "360px", "1", "1", "1", toast: "520px", hero: "55%"),
            Make(TabletPortrait, "Tablet, portrait", false, true, "640px", "100%", "560px", "50%", "480px", "1.17", "1.25", "1.2", ontapPanel: "348px", hero: "40%"),
            Make(TabletLandscape, "Tablet, landscape", true, true, "880px", "440px", "560px", "33.333%", "480px", "1.17", "1.25", "1.2", toast: "540px", ontapPanel: "348px", hero: "300px"),
        };

        private static ScreenFormat Make(string id, string name, bool land, bool wide, string column, string side, string bar, string col, string search, string type, string title, string body, string toast = "", string ontapPanel = "", string hero = "") =>
            new ScreenFormat
            {
                format = id, name = name, land = land, wide = wide,
                lengths = new[] { new FormatToken(Toast, toast), new FormatToken(OnTapPanel, ontapPanel) }.Where(x => x.value != "").Concat(new[]
                {
                    new FormatToken(Column, column), new FormatToken(SideSheet, side), new FormatToken(BarMax, bar), new FormatToken(Col, col),
                    new FormatToken(Search, search), new FormatToken(Hero, hero),
                }).Where(x => x.value != "").ToList(),
                numbers = new List<FormatToken> { new FormatToken(Type, type), new FormatToken(Title, title), new FormatToken(Body, body) },
            };
    }

    // The screen's format from its size in dp: one of four, its classes and tokens.
    // The screen's format (the Lab's core/theme.js formatOf and formatClasses, screen/formats.css; _6.0 M2b "phone + tablet × portrait +
    // landscape"): the size in dp picks one of the four; the root's classes follow (ts-fmt-<id>, ts-fmt-land, ts-fmt-wide: USS has no
    // media query, so every view's sheet keys these); the tokens are the format's data. Set on the root's GeometryChangedEvent. Pure.
    // (Named ScreenFormatRule: part 1's FormatRule is the numbers' and lists' forms.)
    public static class ScreenFormatRule
    {
        public const string ClassPrefix = "ts-fmt-", Land = "ts-fmt-land", Wide = "ts-fmt-wide";

        // The format's id of a screen w × h dp: a shortest side of tabletMinShort or more is a tablet, else a phone; wider than tall is
        // landscape (a square is portrait)
        public static string IdOf(float width, float height, int tabletMinShort = 600) =>
            (Math.Min(width, height) >= tabletMinShort ? "tablet" : "phone") + "-" + (width > height ? "l" : "p");

        // The format of a screen w × h dp among the theme's formats; one the theme lacks is an error naming it
        public static ScreenFormat Of(float width, float height, IReadOnlyList<ScreenFormat> formats, FormatRuleSettings settings = null)
        {
            string id = IdOf(width, height, (settings ?? new FormatRuleSettings()).tabletMinShort);
            return formats?.FirstOrDefault(f => f.format == id) ?? throw new ArgumentException("formats: the theme has no format \"" + id + "\"");
        }

        // The root's classes for a format, in the Lab's order: ts-fmt-<id>, then ts-fmt-land and ts-fmt-wide when they apply
        public static List<string> Classes(ScreenFormat f)
        {
            var c = new List<string> { ClassPrefix + f.format };
            if (f.land) c.Add(Land);
            if (f.wide) c.Add(Wide);
            return c;
        }

        // Every class any format sets (the host removes these before it adds the new format's)
        public static List<string> AllClasses(IReadOnlyList<ScreenFormat> formats) =>
            formats.SelectMany(Classes).Distinct().ToList();

        // A token's value in a format ("" when it has none)
        public static string Token(ScreenFormat f, string name) =>
            f?.lengths.Concat(f.numbers).FirstOrDefault(t => t.name == name)?.value ?? "";

        // Pixels to dp (Android's density: px × 160 / dpi). The threshold is in dp: a phone of 1080 × 2400 px is 411 × 914 dp, a phone,
        // never a tablet. A dpi of 0 or less (the Editor's Game view, unknown) leaves the pixels as dp.
        public static float ToDp(float px, float dpi) => dpi > 0 ? px * 160f / dpi : px;

        // Everything the root needs now, from Screen.width / height / dpi and SafeAreaHelper.ComputePadding's insets (pixels)
        public static ScreenFormatNow Now(float widthPx, float heightPx, float dpi, SafeInsets insetsPx, IReadOnlyList<ScreenFormat> formats,
            FormatRuleSettings settings = null)
        {
            float w = ToDp(widthPx, dpi), h = ToDp(heightPx, dpi);
            var f = Of(w, h, formats, settings);
            return new ScreenFormatNow
            {
                Format = f, Classes = Classes(f), Width = w, Height = h,
                Insets = new SafeInsets(ToDp(insetsPx.Top, dpi), ToDp(insetsPx.Right, dpi), ToDp(insetsPx.Bottom, dpi), ToDp(insetsPx.Left, dpi)),
            };
        }

        // The format's type scales (--ts-fmt-type the entry's extra, --ts-fmt-title every title size, --ts-fmt-body every other size; 1 when it has none)
        public static float TypeScale(ScreenFormat f) => Scale(f, ScreenFormats.Type);
        public static float TitleScale(ScreenFormat f) => Scale(f, ScreenFormats.Title);
        public static float BodyScale(ScreenFormat f) => Scale(f, ScreenFormats.Body);

        // A --ts-size-* token's factor on a format: the title factor for a title size (TitleSizes), the body factor for any other (the
        // Lab's themeSizes with themeFmtK); 1 for a token that is not a size
        public static double SizeFactor(ScreenFormat f, string sizeToken)
        {
            const string prefix = "--ts-size-";
            if (f == null || sizeToken == null || !sizeToken.StartsWith(prefix, StringComparison.Ordinal)) return 1;
            return Array.IndexOf(ScreenFormats.TitleSizes, sizeToken.Substring(prefix.Length)) >= 0 ? TitleScale(f) : BodyScale(f);
        }

        // Whether a format scales any size (a phone's factors are 1: no rule)
        public static bool ScalesSizes(ScreenFormat f) => TitleScale(f) != 1f || BodyScale(f) != 1f;

        // A length token of a format in dp against `container` (its % of it, or its px); NaN when the format lacks it
        public static float Length(ScreenFormat f, string token, float container)
        {
            string v = Token(f, token);
            return v == "" ? float.NaN : FormatLength.Parse(v).In(container);
        }

        private static float Scale(ScreenFormat f, string token) =>
            float.TryParse(Token(f, token), NumberStyles.Float, CultureInfo.InvariantCulture, out float k) && k > 0 ? k : 1f;

        // A text size on a format (USS has no calc(): the generated sheet writes each format's size): the Lab's calc(size * type) for
        // the entry pages' titles, calc(size * (1 + type) / 2) for their lines (half the step)
        public static float TypeSize(float size, ScreenFormat f, bool half = false) =>
            half ? size * (1f + TypeScale(f)) / 2f : size * TypeScale(f);

        // The card's side sheet in dp on a screen this wide (the landscapes' side sheet; a portrait's "100%" is its bottom sheet)
        public static float SideSheet(ScreenFormat f, float width) => FormatLength.Parse(Token(f, ScreenFormats.SideSheet)).In(width);

        // The share of the screen's width the live wall keeps beside an open card in a landscape format (_6.0 M2b's gate: 55 % with a
        // card); a portrait format's card is a bottom sheet, its share is its stop's (the card's own rule), so 1 here
        public static float WallShareWithCard(ScreenFormat f, float width) => f.land ? 1f - SideSheet(f, width) / width : 1f;

        // The Editor's check of a theme's formats: the four ids once each, every length a length; one line each, naming the format
        public static List<string> Problems(IReadOnlyList<ScreenFormat> formats)
        {
            var result = new List<string>();
            foreach (string id in new[] { ScreenFormats.PhonePortrait, ScreenFormats.PhoneLandscape, ScreenFormats.TabletPortrait, ScreenFormats.TabletLandscape })
            {
                int n = formats?.Count(f => f.format == id) ?? 0;
                if (n != 1) result.Add("Formats: \"" + id + "\" is there " + n + " times (once each)");
            }
            foreach (var f in formats ?? new List<ScreenFormat>())
            foreach (var t in f.lengths)
            {
                try { FormatLength.Parse(t.value); }
                catch (FormatException) { result.Add(f.name + ": " + t.name + " \"" + t.value + "\" is not a length"); }
            }
            return result;
        }
    }
}
