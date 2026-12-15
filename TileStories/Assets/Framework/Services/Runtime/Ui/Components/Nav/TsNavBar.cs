using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Navigation bar: one painted bar of items, neutral until one is chosen (a raised disc, a pill or an underline), with at most one item lit apart (Highlight).
    [UxmlElement]
    public partial class TsNavBar : VisualElement
    {
        public const string Block = "ts-navbar";
        public const string ItemClass = Block + "__item";
        public const string ChosenClass = Block + "__item--chosen";
        public const string OverHeroClass = Block + "--over-hero";
        public const string BoldClass = Block + "--bold";

        public const string Bottom = "bottom", Top = "top";
        public const string Floating = "floating", FullWidth = "full_width";
        public const string FillSolid = "solid", FillGlass = "glass", FillClear = "clear";
        public const string IndicatorRaised = "raised", IndicatorPill = "pill", IndicatorUnderline = "underline", IndicatorNone = "none";
        public static readonly string[] Shapes = { Floating, FullWidth };
        public static readonly string[] Fills = { FillSolid, FillGlass, FillClear };
        public static readonly string[] Indicators = { IndicatorRaised, IndicatorPill, IndicatorUnderline, IndicatorNone };
        public const string HiRaised = "raised", HiLit = "lit";
        // NB-55: the share of the lit disc over the bar's top at rest
        public const float HiOver = 1f / 3f;
        public const string HighlightOne = "one", HighlightNone = "none";
        public static readonly string[] HiLooks = { HiRaised, HiLit };
        public static readonly string[] HighlightValues = { HighlightOne, HighlightNone };

        public static string AppHighlight { get; private set; } = HighlightOne;
        public static string AppHiLook { get; private set; } = HiRaised;
        public const float DepthDefault = -1f;
        public static float AppDepth { get; private set; } = DepthDefault;

        public static void UseHighlight(string highlight, string look)
        {
            AppHighlight = Array.IndexOf(HighlightValues, highlight) >= 0 ? highlight : HighlightOne;
            AppHiLook = Array.IndexOf(HiLooks, look) >= 0 ? look : HiRaised;
        }

        public static void UseDepth(float depth) => AppDepth = float.IsNaN(depth) ? DepthDefault : Mathf.Clamp(depth, -1f, 1f);

        public static void ResetStaticState()
        {
            UseHighlight(null, null);
            UseDepth(float.NaN);
        }

        public sealed class Look
        {
            public string Position = Bottom;
            public string Shape = Floating;
            public string Fill = FillSolid;
            public string Indicator = IndicatorRaised;
            public float Depth = AppDepth;
            public string Labels = NavBarLookRule.LabelsIconAndText;
            public bool Bold = true;
            public bool ChosenFilled = true;
            public string HiLook = AppHiLook;
            public bool AtBottom => Position != Top;
            public bool IsFloating => Shape == Floating;
            public bool IsRaised => Indicator == IndicatorRaised;
            public bool ChosenDisc => NavBarLookRule.ChosenDisc(IsRaised, ChosenFilled, Labels);
        }

        public struct ItemLook
        {
            public string Words;
            public string Icon;
            public string SelectedIcon;
            public string IconToken;
            public string ChosenToken;
            public string ChosenWordsToken;
            public string DiscInkToken;
        }

        public sealed class Item
        {
            public readonly int Index;
            public readonly Button Button;
            public readonly VisualElement Icon;
            public readonly TsText Label;

            public Item(int index, Button button, VisualElement icon, TsText label)
            {
                Index = index;
                Button = button;
                Icon = icon;
                Label = label;
            }
        }

        public interface IIcons
        {
            VisualElement Create();
            void Set(VisualElement icon, string key);
            void Tint(VisualElement icon, Color colour);
        }

        private sealed class KitIcons : IIcons
        {
            public VisualElement Create() => new TsIcon();
            public void Set(VisualElement icon, string key) => ((TsIcon)icon).Key = key;
            public void Tint(VisualElement icon, Color colour) => icon.style.color = colour;
        }

        private static readonly CustomStyleProperty<float> HeightToken = new("--ts-navbar-height");
        private static readonly CustomStyleProperty<float> CompactHeightToken = new("--ts-navbar-height-compact");
        private static readonly CustomStyleProperty<float> InsetToken = new("--ts-navbar-inset");
        private static readonly CustomStyleProperty<float> GapToken = new("--ts-navbar-float-gap");
        private static readonly CustomStyleProperty<float> RoomToken = new("--ts-navbar-room");
        private static readonly CustomStyleProperty<float> BumpHalfToken = new("--ts-navbar-bump-half");
        private static readonly CustomStyleProperty<float> RaisedRadiusToken = new("--ts-navbar-raised-radius");
        private static readonly CustomStyleProperty<float> RaisedDiscToken = new("--ts-navbar-disc-raised");
        private static readonly CustomStyleProperty<float> FilledDiscToken = new("--ts-navbar-disc-filled");
        private static readonly CustomStyleProperty<float> CradleGapToken = new("--ts-navbar-cradle-gap");
        private static readonly CustomStyleProperty<float> PillInsetToken = new("--ts-navbar-pill-inset");
        private static readonly CustomStyleProperty<float> HiGrowToken = new("--ts-navbar-hi-grow");

        private const float EdgeStep = 2f;
        private readonly List<Item> _items = new();
        private readonly List<ItemLook> _looks = new();
        private readonly IIcons _icons;
        private IVisualElementScheduledItem _slide;
        private bool _sliding;
        private float _slideFrom, _slideStart;

        public TsNavBar() : this(null) { }

        public TsNavBar(IIcons icons)
        {
            _icons = icons ?? new KitIcons();
            name = "nav-bar";
            pickingMode = PickingMode.Ignore;
            AddToClassList(Block);
            Surface = Part("surface", PickingMode.Ignore);
            Surface.generateVisualContent += PaintSurface;
            Add(Surface);
            // NB-57: Premium glass's volume (the line with shine, the foot shade, the edge shadow) on the bar's straight body
            Body = Part("body", PickingMode.Ignore);
            Body.Add(new TsVolume { name = "volume" });
            Add(Body);
            Frame = TsParts.Frame();
            Frame.AddToClassList(Block + "__frame");
            Add(Frame);
            Row = Part("row", PickingMode.Position);
            Add(Row);
            Pill = Part("pill", PickingMode.Ignore);
            Row.Add(Pill);
            Underline = Part("underline", PickingMode.Ignore);
            Row.Add(Underline);
            DiscBlur = Part("disc-blur", PickingMode.Ignore);
            Blur = new TsHalo { Soft = true, name = "chosen-blur" };
            DiscBlur.Add(Blur);
            Add(DiscBlur);
            Disc = Part("disc", PickingMode.Position);
            DiscFrame = TsParts.Frame();
            Disc.Add(DiscFrame);
            Disc.AddManipulator(new Clickable(() => Tapped?.Invoke(ChosenIndex)));
            DiscIcon = _icons.Create();
            DiscIcon.AddToClassList(Block + "__disc-icon");
            Disc.Add(DiscIcon);
            Add(Disc);
            Hi = Part("hi", PickingMode.Position);
            Hi.AddManipulator(new Clickable(() => Tapped?.Invoke(HighlightIndex)));
            HiFace = Part("hi-face", PickingMode.Ignore);
            HiFace.Add(TsParts.Frame());
            HiFace.Add(new TsVolume { name = "volume" });
            HiIcon = _icons.Create();
            HiIcon.AddToClassList(Block + "__disc-icon");
            HiFace.Add(HiIcon);
            Hi.Add(HiFace);
            Add(Hi);
            RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Paint; ThemeController.ModeChanged += Paint; Refresh(); if (_sliding) RunSlide(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= Paint);
            RegisterCallback<CustomStyleResolvedEvent>(_ => Refresh());
            Row.RegisterCallback<GeometryChangedEvent>(_ => Place(false));
            RegisterCallback<GeometryChangedEvent>(_ => { if (BarHeight <= 0f) Refresh(); else Draw(); });
        }

        public event Action<int> Tapped;

        public VisualElement Surface { get; }
        public VisualElement Body { get; }
        public TsRoughFrame Frame { get; }
        public VisualElement Row { get; }
        public VisualElement Pill { get; }
        public VisualElement Underline { get; }
        public VisualElement Disc { get; }
        public TsRoughFrame DiscFrame { get; }
        public VisualElement DiscBlur { get; }
        public TsHalo Blur { get; }
        public VisualElement DiscIcon { get; }
        public VisualElement Hi { get; }
        public VisualElement HiFace { get; }
        public VisualElement HiIcon { get; }
        public int HighlightIndex { get; private set; } = -1;
        public bool HighlightShown => Hi.resolvedStyle.display == DisplayStyle.Flex && HighlightIndex >= 0;
        public bool HighlightChosen => HighlightIndex >= 0 && HighlightIndex == ChosenIndex;
        public IReadOnlyList<Item> Items => _items.Count == _looks.Count ? _items : _items.GetRange(0, _looks.Count);
        public int ChosenIndex { get; private set; } = -1;
        public Look Shown { get; private set; } = new Look();
        public bool OverHero { get; private set; }
        public bool OverImage => OverHero && Shown.Fill != FillSolid;
        public bool Playful => ClosestStyle() == "balloons";

        public IReadOnlyList<NavBarShapeRule.Command> PaintedPath { get; private set; } = new List<NavBarShapeRule.Command>();
        public Color PaintedFill { get; private set; }
        public Color PaintedLine { get; private set; }
        public bool PaintedShadow { get; private set; }
        public float Centre { get; private set; } = float.NaN;
        public float CentreTarget { get; private set; } = float.NaN;
        public bool Sliding => _slide != null && _sliding;
        public bool ReduceMotion { get; set; }
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;

        public float BarHeight { get; private set; }
        public float Room { get; private set; }
        public float BarWidth => layout.width;
        public float DiscSize { get; private set; }
        public float HiSize { get; private set; }
        public bool Sinks => Shown.Depth < 0f;
        public float BumpHeight => Rise(RaisedDiscRadius);
        public float BumpHalf => Token(BumpHalfToken);
        public float RaisedDiscRadius => Token(RaisedDiscToken) * 0.5f;
        public float CornerRadius => NavBarShapeRule.Radius(Shown.IsFloating, Shown.IsRaised, BarHeight, Token(RaisedRadiusToken));
        public float FootClearance => Shown.AtBottom ? BarHeight + (Shown.IsFloating ? Token(GapToken) : 0f) : 0f;

        public void Show(Look look, IReadOnlyList<ItemLook> items)
        {
            StopSlide();
            Shown = look ?? new Look();
            foreach (var item in _items) item.Button.RemoveFromHierarchy();
            _looks.Clear();
            if (items != null) _looks.AddRange(items);
            for (int i = 0; i < _looks.Count; i++)
            {
                if (i == _items.Count) _items.Add(NewItem(i));
                var item = _items[i];
                item.Label.text = _looks[i].Words ?? "";
                item.Button.tooltip = item.Label.text;
                Row.Add(item.Button);
            }
            ChosenIndex = -1;
            HighlightIndex = -1;
            Centre = CentreTarget = float.NaN;
            Disc.BringToFront();
            Hi.BringToFront();
            Refresh();
            Choose(-1);
        }

        public void Clear() => Show(Shown, null);

        public int ItemCount => _looks.Count;

        public void SetOverHero(bool overHero)
        {
            if (overHero == OverHero) return;
            OverHero = overHero;
            EnableInClassList(OverHeroClass, overHero);
            Paint();
        }

        public void Highlight(int index)
        {
            HighlightIndex = index >= 0 && index < _looks.Count ? index : -1;
            Choose(ChosenIndex);
        }

        public void Choose(int index)
        {
            bool first = ChosenIndex < 0 || float.IsNaN(Centre);
            ChosenIndex = index;
            bool disc = Shown.ChosenDisc;
            for (int i = 0; i < _looks.Count; i++)
            {
                var item = _items[i];
                bool chosen = i == index;
                item.Button.EnableInClassList(ChosenClass, chosen);
                item.Label.Role = Shown.Labels == NavBarLookRule.LabelsText ? "caption" : "tab";
                item.Label.Weight = chosen ? "bold" : "role";
                string key = chosen ? _looks[i].SelectedIcon : _looks[i].Icon;
                bool hasIcon = !string.IsNullOrEmpty(key);
                _icons.Set(item.Icon, key);
                item.Icon.style.display = NavBarLookRule.ShowsIcon(Shown.Labels, hasIcon) ? DisplayStyle.Flex : DisplayStyle.None;
                item.Icon.style.opacity = chosen && disc || i == HighlightIndex ? 0f : 1f;
                item.Label.style.display = NavBarLookRule.ShowsWords(Shown.Labels, hasIcon, chosen) ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (index >= 0 && index < _looks.Count) _icons.Set(DiscIcon, _looks[index].SelectedIcon);
            if (HighlightIndex >= 0) _icons.Set(HiIcon, _looks[HighlightIndex].Icon);
            Paint();
            Place(!first);
        }

        private Item NewItem(int index)
        {
            var button = new Button(() => Tapped?.Invoke(index)) { name = "nav-bar-item-" + index };
            button.RemoveFromClassList(Button.ussClassName);
            button.AddToClassList(ItemClass);
            var icon = _icons.Create();
            icon.AddToClassList(Block + "__icon");
            button.Add(icon);
            var label = new TsText("", "tab") { UnityBox = true, pickingMode = PickingMode.Ignore };
            label.AddToClassList(Block + "__label");
            label.AddToClassList(GeneratedSheetSpec.MediumClass);
            button.Add(label);
            return new Item(index, button, icon, label);
        }

        private void Refresh()
        {
            var look = Shown;
            BarHeight = Token(look.Labels == NavBarLookRule.LabelsIconAndText ? HeightToken : CompactHeightToken);
            Room = Token(RoomToken);
            foreach (string option in Shapes) EnableInClassList(Block + "--" + option, option == look.Shape);
            foreach (string option in Fills) EnableInClassList(Block + "--fill-" + option, option == look.Fill);
            foreach (string option in Indicators) EnableInClassList(Block + "--indicator-" + option, option == look.Indicator);
            foreach (string option in NavBarLookRule.Labels) EnableInClassList(Block + "--labels-" + option, option == look.Labels);
            EnableInClassList(Block + "--bottom", look.AtBottom);
            EnableInClassList(Block + "--top", !look.AtBottom);
            EnableInClassList(BoldClass, look.Bold);
            EnableInClassList(Block + "--filled", look.ChosenFilled);
            float inset = look.IsFloating ? Token(InsetToken) : 0f;
            style.marginLeft = inset;
            style.marginRight = inset;
            style.marginBottom = look.IsFloating && look.AtBottom ? Token(GapToken) : 0f;
            style.height = Room + BarHeight;
            Row.style.top = look.AtBottom ? Room : 0f;
            Row.style.height = BarHeight;
            Frame.style.top = look.AtBottom ? Room : 0f;
            Frame.style.height = BarHeight;
            Frame.style.bottom = StyleKeyword.Auto;
            HiSize = Token(RaisedDiscToken) + Token(HiGrowToken);
            Hi.style.width = Hi.style.height = HiSize;
            HiFace.style.width = HiFace.style.height = HiSize;
            HiFace.style.borderTopLeftRadius = HiFace.style.borderTopRightRadius =
                HiFace.style.borderBottomLeftRadius = HiFace.style.borderBottomRightRadius = HiSize * 0.5f;
            DiscSize = look.IsRaised ? Token(RaisedDiscToken) : Token(FilledDiscToken);
            Disc.style.width = Disc.style.height = DiscSize;
            DiscBlur.style.width = DiscBlur.style.height = DiscSize;
            Disc.style.borderTopLeftRadius = Disc.style.borderTopRightRadius =
                Disc.style.borderBottomLeftRadius = Disc.style.borderBottomRightRadius = DiscSize * 0.5f;
            Paint();
            Place(false);
        }

        private void Paint()
        {
            var look = Shown;
            bool overImage = OverImage, playful = Playful;
            string fillToken = look.Fill == FillSolid ? "--ts-bar"
                : look.Fill == FillGlass ? (OverHero ? "--ts-chrome-glass-hero" : "--ts-navbar-glass")
                : !OverHero ? "--ts-bar" : look.AtBottom ? null : "--ts-scrim-hero";
            string lineToken = look.Fill == FillGlass && OverHero ? "--ts-chrome-line-hero" : look.Fill == FillClear && OverHero ? null : "--ts-hair";
            PaintedFill = playful ? default : Colour(fillToken);
            PaintedLine = playful ? default : Colour(lineToken);
            PaintedShadow = !playful && look.IsFloating && look.Fill == FillSolid;

            Color white = Colour("--ts-on-scrim");
            string chosenToken = ChosenIndex >= 0 && ChosenIndex < _looks.Count ? _looks[ChosenIndex].ChosenToken : "--ts-accent";
            Color chosenColour = overImage ? white : Colour(chosenToken ?? "--ts-accent");
            for (int i = 0; i < _looks.Count; i++)
            {
                bool chosen = i == ChosenIndex, hi = i == HighlightIndex && !chosen;
                var item = _looks[i];
                Color icon = overImage ? white : Colour(item.IconToken ?? "--ts-ink-2");
                _icons.Tint(_items[i].Icon, chosen ? chosenColour : icon);
                _items[i].Label.style.color = overImage ? white
                    : Colour(NavBarLookRule.LabelToken(chosen, hi, item.IconToken, item.ChosenToken, item.ChosenWordsToken));
                _items[i].Label.style.unityFontStyleAndWeight = NavBarLookRule.LabelBold(chosen, hi)
                    ? new StyleEnum<FontStyle>(FontStyle.Bold) : new StyleEnum<FontStyle>(StyleKeyword.Null);
            }
            string inkToken = ChosenIndex >= 0 && ChosenIndex < _looks.Count ? _looks[ChosenIndex].DiscInkToken : "--ts-on-accent";
            Color discInk = overImage ? Opaque(Colour("--ts-scrim-hero")) : Colour(inkToken ?? "--ts-on-accent");
            Disc.style.backgroundColor = playful ? default : chosenColour;
            DiscFrame.FaceOverride = playful ? chosenColour : null;
            Blur.SoftColour = chosenColour;
            Blur.style.display = playful || overImage ? DisplayStyle.None : DisplayStyle.Flex;
            _icons.Tint(DiscIcon, discInk);
            // - the lit item wears the App tab's states (AT-25, OT-78): CTA = its normal face lit gold; chosen too = CTA + Selected, the strong face in its group colour (AT-92)
            ButtonStates.Show(Hi, Block + "__hi", HiFace, ButtonStateRule.Of(HighlightIndex >= 0, HighlightChosen), "", TsHalo.Disc);
            // - NB-56: its icon in the wall's gold at rest (the strong face's ink once chosen); a look whose face is too light for that gold
            //   darkens it in --ts-navbar-cta-ink (Premium light: 3:1 on the cream face)
            Color gold = Colour("--ts-navbar-cta-ink");
            if (gold.a <= 0f) gold = Colour("--ts-wall-mark");
            var hiLook = HighlightIndex >= 0 && HighlightIndex < _looks.Count ? _looks[HighlightIndex] : default;
            string hiFace = HighlightChosen ? hiLook.ChosenToken : null;
            HiFace.style.backgroundColor = hiFace != null && !playful ? Colour(hiFace) : new StyleColor(StyleKeyword.Null);
            var hiFrame = HiFace.Q<TsRoughFrame>();
            if (hiFrame != null) hiFrame.FaceOverride = hiFace != null && playful ? Colour(hiFace) : null;
            _icons.Tint(HiIcon, HighlightChosen ? Colour(hiFace != null ? hiLook.DiscInkToken ?? NavBarLookRule.InkOn(hiFace) : "--ts-on-accent") : gold);
            var wash = chosenColour;
            wash.a = overImage ? 0.2f : 0.12f;
            Pill.style.backgroundColor = wash;
            Underline.style.backgroundColor = chosenColour;
            Surface.MarkDirtyRepaint();
        }

        private void Place(bool slide)
        {
            bool shown = ChosenIndex >= 0 && ChosenIndex < _looks.Count;
            var box = shown ? _items[ChosenIndex].Button.layout : default;
            if (!shown || float.IsNaN(box.width) || box.width <= 0f)
            {
                Draw();
                return;
            }
            CentreTarget = Row.layout.x + box.center.x;
            if (!slide || ReduceMotion || float.IsNaN(Centre))
            {
                StopSlide();
                Centre = CentreTarget;
            }
            else if (!Mathf.Approximately(Centre, CentreTarget))
            {
                _slideFrom = Centre;
                _slideStart = Clock();
                _sliding = true;
                RunSlide();
            }
            Draw();
        }

        private void SlideFrame()
        {
            if (!_sliding) return;
            float t = (Clock() - _slideStart) / NavBarShapeRule.SlideSeconds;
            Centre = Mathf.LerpUnclamped(_slideFrom, CentreTarget, NavBarShapeRule.Slide(t));
            if (t >= 1f) StopSlide();
            Draw();
        }

        private void RunSlide()
        {
            _slide?.Pause();
            _slide = schedule.Execute(SlideFrame).Every(16);
        }

        private void StopSlide()
        {
            _sliding = false;
            _slide?.Pause();
            _slide = null;
            if (!float.IsNaN(CentreTarget)) Centre = CentreTarget;
        }

        private void Draw()
        {
            var look = Shown;
            bool chosen = ChosenIndex >= 0 && ChosenIndex < _looks.Count && !float.IsNaN(Centre);
            bool raised = look.IsRaised;
            float width = BarWidth;
            float bellX = float.IsNaN(width) ? Centre : NavBarShapeRule.BumpX(chosen ? Centre : width * 0.5f, width, RaisedDiscRadius);
            float hiX = HiCentre();
            if (!float.IsNaN(width) && width > 0f)
            {
                var bumps = new List<NavBarShapeRule.Bump>();
                float gap = Token(CradleGapToken);
                float discRadius = HighlightChosen ? HiSize * 0.5f : RaisedDiscRadius, rise = Rise(discRadius);
                if (raised && chosen)
                    bumps.Add(new NavBarShapeRule.Bump(HighlightChosen ? hiX : bellX, rise, NavBarShapeRule.CrestRadius(rise, discRadius, gap)));
                var path = NavBarShapeRule.Path(width, BarHeight, Room, CornerRadius, bumps, BumpHalf);
                PaintedPath = look.AtBottom ? path : NavBarShapeRule.Mirror(path, Room + BarHeight);
                Frame.SetEdge(NavBarShapeRule.EdgeProfile(path, Room, width, EdgeStep), EdgeStep, look.AtBottom ? 't' : 'b');
                PlaceBody(bumps.Count == 0);
                Surface.MarkDirtyRepaint();
            }

            bool disc = chosen && look.ChosenDisc && !HighlightChosen;
            Disc.style.display = disc ? DisplayStyle.Flex : DisplayStyle.None;
            DiscBlur.style.display = Disc.style.display;
            if (disc)
            {
                Disc.style.left = (raised ? bellX : Centre) - DiscSize * 0.5f;
                if (raised)
                {
                    float discTop = NavBarShapeRule.DiscTop(Room, NavBarShapeRule.BellHeight(RaisedDiscRadius)) + NavBarShapeRule.Sink(look.Depth, RaisedDiscRadius);
                    Disc.style.top = look.AtBottom ? discTop : Room + BarHeight - discTop - DiscSize;
                }
                else
                {
                    var icon = _items[ChosenIndex].Icon.layout;
                    var button = _items[ChosenIndex].Button.layout;
                    float iconCentre = Row.layout.y + button.y + icon.center.y;
                    Disc.style.top = float.IsNaN(iconCentre) ? Row.layout.y : iconCentre - DiscSize * 0.5f;
                }
                DiscBlur.style.left = Disc.style.left;
                DiscBlur.style.top = Disc.style.top;
            }
            DrawHi(hiX);
            bool pill = chosen && look.Indicator == IndicatorPill && !HighlightChosen;
            Pill.style.display = pill ? DisplayStyle.Flex : DisplayStyle.None;
            bool underline = chosen && look.Indicator == IndicatorUnderline && !HighlightChosen;
            Underline.style.display = underline ? DisplayStyle.Flex : DisplayStyle.None;
            if (chosen && (pill || underline))
            {
                float itemWidth = _items[ChosenIndex].Button.layout.width;
                float local = Centre - Row.layout.x;
                if (pill)
                {
                    float inset = Token(PillInsetToken);
                    Pill.style.left = local - itemWidth * 0.5f + inset;
                    Pill.style.width = Mathf.Max(0f, itemWidth - 2f * inset);
                }
                else Underline.style.left = local;
            }
        }

        private float HiCentre()
        {
            bool shown = HighlightIndex >= 0 && HighlightIndex < _looks.Count;
            var button = shown ? _items[HighlightIndex].Button.layout : default;
            if (!shown || float.IsNaN(button.width) || button.width <= 0f) return float.NaN;
            float centre = Row.layout.x + button.center.x;
            return float.IsNaN(BarWidth) ? centre : NavBarShapeRule.BumpX(centre, BarWidth, HiSize * 0.5f);
        }

        private void DrawHi(float centre)
        {
            bool shown = !float.IsNaN(centre);
            Hi.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown) return;
            Hi.style.left = centre - HiSize * 0.5f;
            // - NB-55: at rest a third of it over the bar's top (its centre a sixth below the edge); chosen too, centred on the edge (its bell)
            float over = HighlightChosen ? 0.5f : HiOver;
            float sink = HighlightChosen ? NavBarShapeRule.Sink(Shown.Depth, HiSize * 0.5f) : 0f;
            if (Shown.HiLook == HiRaised) Hi.style.top = Shown.AtBottom ? Room - HiSize * over + sink : BarHeight - HiSize * (1f - over) - sink;
            else
            {
                var button = _items[HighlightIndex].Button.layout;
                float iconCentre = Row.layout.y + button.y + _items[HighlightIndex].Icon.layout.center.y;
                Hi.style.top = float.IsNaN(iconCentre) ? Row.layout.y : iconCentre - HiSize * 0.5f;
            }
            Hi.MarkDirtyRepaint();
        }

        // The volume's box: the bar's body (its bell, when one rises, has no rounded-rect volume: the box hides then)
        private void PlaceBody(bool shown)
        {
            Body.EnableInClassList(Block + "__body--off", !shown);
            Body.style.top = Shown.AtBottom ? Room : 0f;
            Body.style.height = BarHeight;
            float r = CornerRadius;
            Body.style.borderTopLeftRadius = r;
            Body.style.borderTopRightRadius = r;
            Body.style.borderBottomLeftRadius = r;
            Body.style.borderBottomRightRadius = r;
        }

        private float Rise(float discRadius) =>
            NavBarShapeRule.EdgeRise(Shown.Depth, discRadius, Token(CradleGapToken));

        private void PaintSurface(MeshGenerationContext mgc)
        {
            if (PaintedPath.Count == 0) return;
            var painter = mgc.painter2D;
            if (PaintedShadow && PaintedFill.a > 0f)
            {
                var shade = Colour("--ts-elevation-1");
                shade.a *= 0.3f;
                for (int i = 1; i <= 3; i++) Trace(painter, PaintedPath, new Vector2(0f, i * 2f), shade, null);
            }
            Trace(painter, PaintedPath, Vector2.zero, PaintedFill.a > 0f ? PaintedFill : (Color?)null, PaintedLine.a > 0f ? PaintedLine : (Color?)null);
        }

        private static void Trace(Painter2D painter, IReadOnlyList<NavBarShapeRule.Command> path, Vector2 offset, Color? fill, Color? line)
        {
            if (fill == null && line == null) return;
            painter.BeginPath();
            Vector2 start = default, at = default;
            foreach (var c in path)
            {
                switch (c.Op)
                {
                    case NavBarShapeRule.Op.Move: painter.MoveTo(start = at = c.P1 + offset); break;
                    case NavBarShapeRule.Op.Line: painter.LineTo(at = c.P1 + offset); break;
                    case NavBarShapeRule.Op.Quad: painter.QuadraticCurveTo(c.P1 + offset, at = c.P2 + offset); break;
                    case NavBarShapeRule.Op.Cubic: painter.BezierCurveTo(c.P1 + offset, c.P2 + offset, at = c.P3 + offset); break;
                    // - a path already back at its start: closing it again adds a zero-length side whose join the stroke draws as a
                    //   hairline spike up the left edge (navbar _todo «Premium: hairline on the left edge»); the fill closes it anyway
                    case NavBarShapeRule.Op.Close: if ((at - start).sqrMagnitude > 1e-4f) painter.ClosePath(); break;
                }
            }
            if (fill.HasValue)
            {
                painter.fillColor = fill.Value;
                painter.Fill();
            }
            if (line.HasValue)
            {
                painter.strokeColor = line.Value;
                painter.lineWidth = 1f;
                painter.Stroke();
            }
        }

        private string ClosestStyle()
        {
            for (var e = (VisualElement)this; e != null; e = e.parent)
                foreach (string c in e.GetClasses())
                    if (c.StartsWith("ts-style-")) return c.Substring("ts-style-".Length);
            return "";
        }

        private Color Colour(string token) =>
            token != null && ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(token, out Color colour) ? colour : default;

        private static Color Opaque(Color colour)
        {
            colour.a = 1f;
            return colour;
        }

        private float Token(CustomStyleProperty<float> token)
        {
            for (var e = (VisualElement)this; e != null; e = e.parent)
                if (e.customStyle.TryGetValue(token, out float value)) return value;
            return 0f;
        }

        private VisualElement Part(string part, PickingMode picking)
        {
            var el = new VisualElement { name = "nav-bar-" + part, pickingMode = picking };
            el.AddToClassList(Block + "__" + part);
            return el;
        }
    }
}
