// On tap's content: a place's words and keys on the place float.
// A wall panel's content (OT-31, WP-69): TsPlaceFloat (the kit, U-CL-WALL) in its Panel or Bunch form draws it; this keeps the place's words,
// its keys' actions (Media opens the kinds, Save its saved face, the body About), the ramp and bunch rules it hands the kit, the panel's wiring.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class OnTapView
    {
        public const string AboutKey = "card";
        public const string SavedRole = "saved";
        public static float MinScale => KitTheme.Number("--ts-cmp-ontap-min-scale");
        public static float BunchMinScale => KitTheme.Number("--ts-cmp-ontap-bunch-min-scale");
        public const int RampSteps = 128;

        private readonly List<string> _actions = new();
        private bool _saved;
        private WallPanelView _panel;

        public OnTapView(OnTapPlaceWords words, IReadOnlyList<TapButton> row, IReadOnlyList<TapButton> kinds, bool balloon)
        {
            words ??= new OnTapPlaceWords();
            Balloon = balloon;
            var keys = (row ?? new TapButton[0]).Select(b => new PlaceFloatKey { Action = b.Action, Icon = b.Icon, Word = AppWords.Get(b.Word), Role = RoleOf(b.Action), Cta = b.Action == "guide" }).ToList();
            _actions.AddRange(keys.Select(k => k.Action));
            var kindKeys = (kinds ?? new TapButton[0]).Select(k => new PlaceFloatKey { Action = k.Action, Icon = k.Icon, Word = AppWords.Get(k.Word) }).ToList();
            Float = new TsPlaceFloat(new PlaceFloatWords { Eyebrow = words.Eyebrow, EyebrowIcon = words.EyebrowIcon, Title = words.Title, Subtitle = words.Subtitle, Picture = words.Picture },
                keys, kindKeys, balloon, BunchOf(OnTapDecl.Bunch)) { Ramp = RampFor };
            Content = new UiDocumentContent(Float, Float.DesignSize) { MinScale = balloon ? BunchMinScale : MinScale };
            Float.Resized += (size, body) => Content.Resize(size, body);
            Float.Pressed += Press;
            Float.BodyTapped += () => { if (_actions.Contains(AboutKey)) Pressed?.Invoke(AboutKey); };
        }

        public TsPlaceFloat Float { get; }
        public VisualElement Root => Float;
        public bool Balloon { get; }
        public UiDocumentContent Content { get; }
        public SubRowView Kinds => Float.Kinds;
        public IReadOnlyList<TsIconButton> Buttons => Float.Keys;
        public bool MediaOpen => Float.KindsOpen;
        public bool Saved => _saved;
        public float Width => Float.Width;
        public FullBalloonView Main => Float.Main;
        public IReadOnlyList<FullBalloonView> Ties => Float.Ties;
        public Vector2 Split => Float.Split;
        public double RampAlpha => Float.RampAlpha;
        public bool RampMet => Float.RampMet;

        public event Action<string> Pressed;

        public TsIconButton Button(string action) => Float.Key(action);

        public void Part(float pictureDx, float buttonsDx) => Float.Part(pictureDx, buttonsDx);

        public void Attach(WallPanelView panel)
        {
            if (_panel != null) { _panel.Laid -= OnLaid; _panel.HeldChanged -= Float.LightHeld; }
            _panel = panel;
            if (panel == null) return;
            panel.Laid += OnLaid;
            panel.HeldShape = Float.HeldShape;
            panel.HeldRadius = Float.HeldRadius;
            panel.ContentLineWidth = Balloon ? Float.MainLineWidth() : null;
            panel.HeldChanged += Float.LightHeld;
            var cam = Camera.main;
            if (!Balloon && panel.Class?.Max != null && cam != null)
                Float.FitWidth((float)Math.Floor(panel.Class.Max.Value.Px(Math.Min(ScreenFrame.Of(cam).W, ScreenFrame.Of(cam).H)) / MinScale));
        }

        public void OpenMedia(bool open) => Float.OpenKinds(open, OnTapRule.MediaSlotKey);

        public void SetSaved(bool saved)
        {
            _saved = saved;
            Float.ShowKey("save", AppWords.Get(saved ? "tap_saved" : "tap_save"), saved, saved ? SavedRole : RoleOf("save"));
        }

        private void Press(string action)
        {
            if (action == OnTapRule.MediaSlotKey) OpenMedia(!MediaOpen);
            else if (action == "save") SetSaved(!_saved);
            Pressed?.Invoke(action);
        }

        private static string RoleOf(string action) =>
            action == "guide" ? "guide" : action == AboutKey ? "story" : action == "save" ? "save" : action == OnTapRule.MediaSlotKey ? "media" : "";

        public static PlaceFloatBunch BunchOf(TapBunchDecl b) => new()
        {
            Slots = b.Slots.Select(s => new Vector2((float)s[0], (float)s[1])).ToArray(),
            PictureSlot = new Vector2((float)b.PicSlot[0], (float)b.PicSlot[1]),
            KnotGap = (float)b.KnotPt,
            TurnCapDeg = (float)b.TurnDeg,
        };

        private static PlaceFloatRamp RampFor(PlaceFloatRampAsk ask)
        {
            var tone = OnTapScrimRule.Tone(ask.Samples, OnTapScrimRule.KindOf(ask.Dark ? "dark" : "light"));
            var scrim = OnTapScrimRule.Alpha(ask.Samples, tone, ask.Inks);
            return new PlaceFloatRamp { Tone = tone, Alpha = scrim.Alpha, Met = scrim.Met, Alphas = OnTapScrimRule.Texture(OnTapScrimRule.Stops(ask.WordsTop, ask.Height, scrim.Alpha), ask.Height, RampSteps) };
        }

        private void OnLaid(WallPanelView p)
        {
            if (p.DesignSize.x > 0 && p.Box.W > 0) Float.TouchFloor((float)(TsChip.TouchFloor * p.DesignSize.x / p.Box.W));
            if (!Balloon) return;
            p.ContentLineWidth = Float.MainLineWidth();
            var seen = p.LineSeen;
            if (seen == null || seen.Count < 2 || p.DesignSize.x <= 0) { Float.SplitAlong(null); return; }
            double kx = p.Box.W / p.DesignSize.x, ky = p.Box.H / p.DesignSize.y;
            Float.SplitAlong(seen.Select(q => new Vector2((float)((q.X - p.Box.X) / kx), (float)((q.Y - p.Box.Y) / ky))).ToList());
        }
    }

    public sealed class OnTapPlaceWords
    {
        public string Eyebrow = "";
        public Sprite EyebrowIcon;
        public string Title = "";
        public string Subtitle = "";
        public Texture2D Picture;

        public static OnTapPlaceWords Of(WallSession session, string poiId, string lang = "en")
        {
            var config = session != null ? session.Config : null;
            var poi = config?.pois?.FirstOrDefault(p => p.id == poiId);
            var head = poi?.card?.blocks?.FirstOrDefault(b => b.kind == "header");
            var o = new OnTapPlaceWords();
            if (session != null)
                foreach (var m in session.SpawnedMarkers)
                    if (m != null && m.PoiId == poiId) { o.EyebrowIcon = m.CategoryIcon; break; }
            if (head == null) return o;
            string Text(string key)
            {
                var f = head.fields.FirstOrDefault(x => x.key == key);
                var cell = f?.text.FirstOrDefault(c => c.key == lang + "|expert") ?? f?.text.FirstOrDefault(c => c.key.StartsWith(lang + "|")) ?? f?.text.FirstOrDefault();
                return cell?.value ?? "";
            }
            (o.Eyebrow, o.Title, o.Subtitle) = (Text("eyebrow"), Text("title"), Text("subtitle"));
            var path = head.fields.FirstOrDefault(x => x.key == "image")?.asset;
            if (!string.IsNullOrEmpty(path))
                o.Picture = new ResourcesMediaSource(config.card_settings != null ? config.card_settings.media_resources_path : "").Load<Texture2D>(path);
            return o;
        }
    }
}
