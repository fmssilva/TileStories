// One token of a format (the Lab's D.theme.formats[].tokens.lengths: "--ts-fmt-column" = "640px"; the numbers' list, L2f's
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TileStories.Services
{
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

    [Serializable]
    public class FormatRuleSettings
    {
        public int tabletMinShort = 600;
    }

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

        public bool IsEmpty => Top == 0f && Right == 0f && Bottom == 0f && Left == 0f;

        public override string ToString() => Top + "," + Right + "," + Bottom + "," + Left;
    }

    public readonly struct FormatLength
    {
        public readonly bool Percent;
        public readonly float Value;

        public FormatLength(bool percent, float value)
        {
            Percent = percent;
            Value = value;
        }

        public static FormatLength Parse(string text)
        {
            string t = (text ?? "").Trim();
            bool pct = t.EndsWith("%", StringComparison.Ordinal);
            string num = pct ? t.Substring(0, t.Length - 1) : t.EndsWith("px", StringComparison.Ordinal) ? t.Substring(0, t.Length - 2) : null;
            if (num == null || !float.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out float v))
                throw new FormatException("formats: \"" + text + "\" is not a length (px or %)");
            return new FormatLength(pct, v);
        }

        public float In(float container) => Percent ? container * Value / 100f : Value;
    }

    public sealed class ScreenFormatNow
    {
        public ScreenFormat Format;
        public List<string> Classes = new List<string>();
        public float Width;
        public float Height;
        public SafeInsets Insets;
    }

    public static class ScreenFormats
    {
        public const string PhonePortrait = "phone-p", PhoneLandscape = "phone-l", TabletPortrait = "tablet-p", TabletLandscape = "tablet-l";
        public const string Column = "--ts-fmt-column", SideSheet = "--ts-fmt-side-sheet", BarMax = "--ts-fmt-bar-max", Col = "--ts-fmt-col", Search = "--ts-fmt-search";
        public const string Toast = "--ts-fmt-toast", OnTapPanel = "--ts-ontap-panel";
        public const string Type = "--ts-fmt-type";
        public const string Title = "--ts-fmt-title", Body = "--ts-fmt-body";
        public const string Hero = "--ts-fmt-hero";
        public static readonly string[] UnityAhead = { Hero };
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

    public static class ScreenFormatRule
    {
        public const string ClassPrefix = "ts-fmt-", Land = "ts-fmt-land", Wide = "ts-fmt-wide";

        public static string IdOf(float width, float height, int tabletMinShort = 600) =>
            (Math.Min(width, height) >= tabletMinShort ? "tablet" : "phone") + "-" + (width > height ? "l" : "p");

        public static ScreenFormat Of(float width, float height, IReadOnlyList<ScreenFormat> formats, FormatRuleSettings settings = null)
        {
            string id = IdOf(width, height, (settings ?? new FormatRuleSettings()).tabletMinShort);
            return formats?.FirstOrDefault(f => f.format == id) ?? throw new ArgumentException("formats: the theme has no format \"" + id + "\"");
        }

        public static List<string> Classes(ScreenFormat f)
        {
            var c = new List<string> { ClassPrefix + f.format };
            if (f.land) c.Add(Land);
            if (f.wide) c.Add(Wide);
            return c;
        }

        public static List<string> AllClasses(IReadOnlyList<ScreenFormat> formats) =>
            formats.SelectMany(Classes).Distinct().ToList();

        public static string Token(ScreenFormat f, string name) =>
            f?.lengths.Concat(f.numbers).FirstOrDefault(t => t.name == name)?.value ?? "";

        public static float ToDp(float px, float dpi) => dpi > 0 ? px * 160f / dpi : px;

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

        public static float TypeScale(ScreenFormat f) => Scale(f, ScreenFormats.Type);
        public static float TitleScale(ScreenFormat f) => Scale(f, ScreenFormats.Title);
        public static float BodyScale(ScreenFormat f) => Scale(f, ScreenFormats.Body);

        public static double SizeFactor(ScreenFormat f, string sizeToken)
        {
            const string prefix = "--ts-size-";
            if (f == null || sizeToken == null || !sizeToken.StartsWith(prefix, StringComparison.Ordinal)) return 1;
            return Array.IndexOf(ScreenFormats.TitleSizes, sizeToken.Substring(prefix.Length)) >= 0 ? TitleScale(f) : BodyScale(f);
        }

        public static bool ScalesSizes(ScreenFormat f) => TitleScale(f) != 1f || BodyScale(f) != 1f;

        public static float Length(ScreenFormat f, string token, float container)
        {
            string v = Token(f, token);
            return v == "" ? float.NaN : FormatLength.Parse(v).In(container);
        }

        private static float Scale(ScreenFormat f, string token) =>
            float.TryParse(Token(f, token), NumberStyles.Float, CultureInfo.InvariantCulture, out float k) && k > 0 ? k : 1f;

        public static float TypeSize(float size, ScreenFormat f, bool half = false) =>
            half ? size * (1f + TypeScale(f)) / 2f : size * TypeScale(f);

        public static float SideSheet(ScreenFormat f, float width) => FormatLength.Parse(Token(f, ScreenFormats.SideSheet)).In(width);

        public static float WallShareWithCard(ScreenFormat f, float width) => f.land ? 1f - SideSheet(f, width) / width : 1f;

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
