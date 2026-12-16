using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The fade part: a drawn one-colour gradient over its parent, stops from a token.
    // The App tab's one fade (U-CL K4, D-21): a layer filling its parent (padding included, under the parent's children when first)
    // that draws the Look Kit's FadePainter, its stops read from the stop-list token its client or its style names (--fade-stops:
    // "--ts-backdrop-veil-figure"), its colour from --fade-colour (the page's ground: var(--ts-page-ground)). A stop-list token is
    // "share alpha, share alpha, ..." top to bottom: how far down (0-1 of the height) and the colour's alpha there; the end alphas hold
    // past the first and last stops. Drawn, so it is exact at any height, mode and colour (the entry pages' veils and Start's ramps were
    // one tinted PNG per kind, format and mode). It skips the hand line's seed (TsRoughFrame.SeedSkip) and takes no tap.
    [UxmlElement]
    public partial class TsFade : VisualElement
    {
        public const string Block = "ts-fade";
        public const string StopsProperty = "--fade-stops", ColourProperty = "--fade-colour";

        private static readonly CustomStyleProperty<string> StopsStyle = new(StopsProperty);
        private static readonly CustomStyleProperty<Color> ColourStyle = new(ColourProperty);

        private readonly FadePainter _painter = new(new FadeOptions(null));
        private readonly string _stops;

        public TsFade() : this(null) { }

        // `stops`: the stop-list token its client names (else the one its style names)
        public TsFade(string stops)
        {
            _stops = string.IsNullOrEmpty(stops) ? null : stops;
            AddToClassList(Block);
            AddToClassList(TsRoughFrame.SeedSkip);
            pickingMode = PickingMode.Ignore;
            this.AddManipulator(_painter);
            RegisterCallback<CustomStyleResolvedEvent>(OnStyle);
            RegisterCallback<GeometryChangedEvent>(OnGeometry);
        }

        // What the last lay used (read by the tests): the stop-list token, its colour, the stops drawn
        public string Token { get; private set; } = "";
        public Color Colour { get; private set; }
        public FadeOptions Options => _painter.Options;

        private void OnStyle(CustomStyleResolvedEvent e)
        {
            Token = _stops ?? (e.customStyle.TryGetValue(StopsStyle, out string token) ? token ?? "" : "");
            Colour = e.customStyle.TryGetValue(ColourStyle, out Color colour) ? colour : default;
            Lay();
        }

        private void OnGeometry(GeometryChangedEvent e)
        {
            if (!Mathf.Approximately(e.oldRect.height, e.newRect.height)) Lay();
        }

        // The stops for the element's height now, from the token in the element's look (none without a token or a theme)
        private void Lay()
        {
            var stops = default(ThemeFadeStops);
            if (Token != "" && ThemeController.TryResolverFor(this, out var theme)) theme.TryStops(Token, out stops);
            _painter.Options = new FadeOptions(Stops(stops, Colour, contentRect.height));
        }

        // A stop-list token's stops on an element `height` tall, in `colour` (its alpha times each stop's); unreadable pairs are skipped
        public static List<FadeStop> Stops(string text, Color colour, float height) => Stops(ThemeShadowText.ParseStops(text), colour, height);

        // The theme's typed stops (U-CL K9b) on an element `height` tall, in `colour` (its alpha times each stop's)
        public static List<FadeStop> Stops(ThemeFadeStops typed, Color colour, float height)
        {
            var stops = new List<FadeStop>();
            if (typed.stops == null || float.IsNaN(height)) return stops;
            foreach (var s in typed.stops)
            {
                var c = colour;
                c.a = colour.a * Mathf.Clamp01(s.y);
                stops.Add(new FadeStop(s.x * height, c));
            }
            return stops;
        }

    }
}
