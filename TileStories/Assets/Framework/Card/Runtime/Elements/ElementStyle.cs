using UnityEngine.UIElements;

namespace TileStories.Card
{
    // An element row's closed style options as classes on its component (_3.3 R14.2): ts-el--tone-<tone>, ts-el--size-<size>,
    // ts-el--align-<align>, a media row's ts-el--width-<inset | full-bleed> and ts-el--frame-<rectangle | arch>, and ts-el--preview on a
    // block's preview -- Components.uss gives each its look from theme tokens. The Family
    public static class ElementStyle
    {
        public const string RootClass = "ts-el";
        public const string PreviewClass = "ts-el--preview";
        public const string DisplayClass = "ts-el--display";

        public static void Init(VisualElement root, string kind)
        {
            root.AddToClassList(RootClass);
            root.AddToClassList(RootClass + "-" + kind.Replace('_', '-'));
        }

        public static string SizeOf(ElementRow row, ElementBindContext context) =>
            context.Compact ? BuiltInElements.SizeSmall : context.StyleOf(BuiltInElements.SizeStyle, row);

        public static void Apply(VisualElement root, ElementRow row, ElementBindContext context)
        {
            Clear(root);
            root.EnableInClassList(PreviewClass, context.Surface == ElementSurface.Preview);
            if (context.Element?.Field(BuiltInElements.ToneStyle) != null)
                root.AddToClassList(RootClass + "--tone-" + context.StyleOf(BuiltInElements.ToneStyle, row));
            if (context.Element?.Field(BuiltInElements.SizeStyle) != null)
                root.AddToClassList(RootClass + "--size-" + SizeOf(row, context));
            if (context.Element?.Field(BuiltInElements.AlignStyle) != null)
                root.AddToClassList(RootClass + "--align-" + context.StyleOf(BuiltInElements.AlignStyle, row));
            if (context.Element?.Field(BuiltInElements.WidthStyle) != null)
            {
                bool fullBleed = context.StyleOf(BuiltInElements.WidthStyle, row) == BuiltInElements.WidthFullBleed;
                root.AddToClassList(RootClass + "--width-" + (fullBleed ? "full-bleed" : "inset"));
                root.EnableInClassList(BlockFrame.BleedClass, fullBleed);
            }
            if (context.Element?.Field(BuiltInElements.FrameStyle) != null)
                root.AddToClassList(RootClass + "--frame-" + context.StyleOf(BuiltInElements.FrameStyle, row));
        }

        public static bool IsArch(ElementRow row, ElementBindContext context) =>
            context.Element?.Field(BuiltInElements.FrameStyle) != null && context.StyleOf(BuiltInElements.FrameStyle, row) == BuiltInElements.FrameArch;

        public static readonly CustomStyleProperty<float> LeadingProperty = new("--ts-el-leading");

        public static float LeadingOf(VisualElement root) => root.customStyle.TryGetValue(LeadingProperty, out float percent) ? percent : 0f;

        public static string WithLeading(string richText, float percent) =>
            percent > 0f && !string.IsNullOrEmpty(richText)
                ? "<line-height=" + percent.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "%>" + richText
                : richText ?? "";

        public static string Capitals(string words, string language)
        {
            if (string.IsNullOrEmpty(words)) return "";
            System.Globalization.CultureInfo culture;
            try { culture = string.IsNullOrEmpty(language) ? System.Globalization.CultureInfo.InvariantCulture : System.Globalization.CultureInfo.GetCultureInfo(language); }
            catch (System.Globalization.CultureNotFoundException) { culture = System.Globalization.CultureInfo.InvariantCulture; }
            return words.ToUpper(culture);
        }

        public static bool IsFamilyTone(ElementRow row, ElementBindContext context) =>
            context.Element?.Field(BuiltInElements.ToneStyle) != null && context.StyleOf(BuiltInElements.ToneStyle, row) == BuiltInElements.ToneFamily;

        private static void Clear(VisualElement root)
        {
            var stale = new System.Collections.Generic.List<string>();
            foreach (string c in root.GetClasses())
                if (c.StartsWith(RootClass + "--tone-") || c.StartsWith(RootClass + "--size-") || c.StartsWith(RootClass + "--align-")
                    || c.StartsWith(RootClass + "--width-") || c.StartsWith(RootClass + "--frame-")) stale.Add(c);
            foreach (string c in stale) root.RemoveFromClassList(c);
        }
    }
}
