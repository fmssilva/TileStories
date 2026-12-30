// The fade part: a drawn one-colour gradient over its parent, stops from a token; its colour at --fade-colour-alpha (the page's one glass).
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsFade : VisualElement
    {
        public const string Block = "ts-fade";
        public const string StopsProperty = "--fade-stops", ColourProperty = "--fade-colour", ColourAlphaProperty = "--fade-colour-alpha";
        // the kit's fades by role (a page passes the role, never a token): the start page's ramp over the wall and under its words
        public const string StartRamp = "--ts-start-ramp", StartRampBody = "--ts-start-ramp-body";

        private static readonly CustomStyleProperty<string> StopsStyle = new(StopsProperty);
        private static readonly CustomStyleProperty<Color> ColourStyle = new(ColourProperty);
        private static readonly CustomStyleProperty<float> ColourAlphaStyle = new(ColourAlphaProperty);

        private readonly FadePainter _painter = new(new FadeOptions(null));
        private readonly string _stops;

        public TsFade() : this(null) { }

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

        public string Token { get; private set; } = "";
        public Color Colour { get; private set; }
        public FadeOptions Options => _painter.Options;

        private void OnStyle(CustomStyleResolvedEvent e)
        {
            Token = _stops ?? (e.customStyle.TryGetValue(StopsStyle, out string token) ? token ?? "" : "");
            Colour = e.customStyle.TryGetValue(ColourStyle, out Color colour) ? colour : default;
            if (e.customStyle.TryGetValue(ColourAlphaStyle, out float alpha)) Colour = ThemeColour.WithAlpha(Colour, Colour.a * alpha);
            Lay();
        }

        private void OnGeometry(GeometryChangedEvent e)
        {
            if (!Mathf.Approximately(e.oldRect.height, e.newRect.height)) Lay();
        }

        private void Lay()
        {
            var stops = default(ThemeFadeStops);
            if (Token != "" && ThemeController.TryResolverFor(this, out var theme)) theme.TryStops(Token, out stops);
            _painter.Options = new FadeOptions(Stops(stops, Colour, contentRect.height));
        }

        public static List<FadeStop> Stops(string text, Color colour, float height) => Stops(ThemeShadowText.ParseStops(text), colour, height);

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
