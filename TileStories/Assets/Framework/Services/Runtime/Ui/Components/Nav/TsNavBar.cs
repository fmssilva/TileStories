// The Navigation bar: one painted bar of items, one chosen.
// The kit default look (AppLook, NB-101/AT-250): the chosen disc rises, the bar sinks, on the one glass; a client passes its items only
// (words, icons, guide, group, section colour), their colours come from the kit (NavBarLookRule).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsNavBar : VisualElement
    {
        public const string Block = "ts-navbar";
        public const string ItemClass = Block + "__item";
        public const string ChosenClass = Block + "__item--chosen";
        public const string OverHeroClass = Block + "--over-hero";
        public const string HaloClass = Block + "--halo";
        public const string BoldClass = Block + "--bold";

        public const string Bottom = "bottom", Top = "top";
        public const string Floating = "floating", FullWidth = "full_width";
        public const string FillSolid = "solid", FillGlass = "glass", FillClear = "clear";
        public const string IndicatorRaised = "raised", IndicatorPill = "pill", IndicatorUnderline = "underline", IndicatorNone = "none";
        public static readonly string[] Shapes = { Floating, FullWidth };
        public static readonly string[] Fills = { FillSolid, FillGlass, FillClear };
        public static readonly string[] Indicators = { IndicatorRaised, IndicatorPill, IndicatorUnderline, IndicatorNone };
        public const string HiRaised = "raised", HiLit = "lit";
        public static float HiOver => KitTheme.Number("--ts-navbar-hi-over");
        public const string HighlightOne = "one", HighlightNone = "none";
        public static readonly string[] HiLooks = { HiRaised, HiLit };
        public static readonly string[] HighlightValues = { HighlightOne, HighlightNone };

        public const float DepthDefault = -1f;

        public static string AppHighlight => KitOptions.NavHighlight.App;
        public static string AppHiLook => KitOptions.NavHiLook.App;
        public static float AppDepth => KitOption.Number(KitOptions.NavDepth.App);

        public sealed class Look
        {
            public string Position = Bottom;
            public string Shape = Floating;
            public string Fill = FillGlass;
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
            public bool Guide;
            public string Group;
            public string Colour;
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

        private static readonly CustomStyleProperty<float> HeightToken = new("--ts-navbar-height");
        private static readonly CustomStyleProperty<float> CompactHeightToken = new("--ts-navbar-height-compact");
        private static readonly CustomStyleProperty<float> InsetToken = new("--ts-navbar-inset");
        private static readonly CustomStyleProperty<float> GapToken = new("--ts-navbar-float-gap");
        private static readonly CustomStyleProperty<float> RoomToken = new("--ts-navbar-room");
        private static readonly CustomStyleProperty<float> BumpHalfToken = new("--ts-navbar-bump-half");
        private static readonly CustomStyleProperty<float> RaisedRadiusToken = new("--ts-navbar-raised-radius");
        private static readonly CustomStyleProperty<float> RaisedDiscToken = new("--ts-navbar-chosen");
        private static readonly CustomStyleProperty<float> FilledDiscToken = new("--ts-navbar-disc-filled");
        private static readonly CustomStyleProperty<float> CradleGapToken = new("--ts-navbar-cradle-gap");
        private static readonly CustomStyleProperty<float> PillInsetToken = new("--ts-navbar-pill-inset");
        private static readonly CustomStyleProperty<float> HiSizeToken = new("--ts-navbar-hi-size");
        private static readonly CustomStyleProperty<float> HiRiseToken = new("--ts-navbar-hi-rise");

        public const string AzuPick = ButtonStateRule.PickPrefix + "azu";
        private static float EdgeStep => KitTheme.Number("--ts-navbar-edge-step");
        private readonly List<Item> _items = new();
        private readonly List<ItemLook> _looks = new();
        private IVisualElementScheduledItem _slide;
        private bool _sliding;
        private float _slideFrom, _slideStart;

        public TsNavBar()
        {
            name = "nav-bar";
            pickingMode = PickingMode.Ignore;
            AddToClassList(Block);
            AddToClassList(TsSurface.ChromeClass);
            AddToClassList(TsIconButton.NoIconLabelsClass);
            Surface = Part("surface", PickingMode.Ignore);
            Add(Surface);
            Body = Part("body", PickingMode.Ignore);
            Body.Add(new TsVolume { name = "volume" });
            Add(Body);
            TsSurface.Wear(Body, SurfaceDepth.Raised, SurfaceTone.Normal, SurfaceStep.N1, "l");
            ComponentPicks.Wear(Body, ComponentPicks.NavBarBody);
            Frame = Body.hierarchy.Children().OfType<TsRoughFrame>().First();
            Row = Part("row", PickingMode.Position);
            Add(Row);
            Pill = Part("pill", PickingMode.Ignore);
            Row.Add(Pill);
            TsSurface.Wear(Pill, SurfaceDepth.Flat, SurfaceTone.Wash, SurfaceStep.Auto, "m", LineMark.Off);
            Underline = Part("underline", PickingMode.Ignore);
            Row.Add(Underline);
            DiscBlur = Part("disc-blur", PickingMode.Ignore);
            Blur = new TsHalo { Soft = true, name = "chosen-blur" };
            DiscBlur.Add(Blur);
            Add(DiscBlur);
            Disc = KitDisc("disc", () => Tapped?.Invoke(ChosenIndex));
            Disc.Strong = true;
            DiscFrame = Disc.DiscFace.Q<TsRoughFrame>();
            DiscIcon = Disc.Glyph;
            Add(Disc);
            Hi = KitDisc("hi", () => Tapped?.Invoke(HighlightIndex));
            HiFace = Hi.DiscFace;
            HiFace.AddToClassList(Block + "__hi-face");
            HiIcon = Hi.Glyph;
            Add(Hi);
            Hi.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= Paint; ThemeController.ModeChanged += Paint; });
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
        public TsIconButton Disc { get; }
        public TsRoughFrame DiscFrame { get; }
        public VisualElement DiscBlur { get; }
        public TsHalo Blur { get; }
        public VisualElement DiscIcon { get; }
        public TsIconButton Hi { get; }
        public VisualElement HiFace { get; }
        public VisualElement HiIcon { get; }
        public int HighlightIndex { get; private set; } = -1;
        public bool HighlightShown => Hi.resolvedStyle.display == DisplayStyle.Flex && HighlightIndex >= 0;
        public bool HighlightChosen => HighlightIndex >= 0 && HighlightIndex == ChosenIndex;
        public IReadOnlyList<Item> Items => _items.Count == _looks.Count ? _items : _items.GetRange(0, _looks.Count);
        public int ChosenIndex { get; private set; } = -1;
        public Look Shown { get; private set; } = new Look();
        public bool OverHero { get; private set; }
        public bool OverWorld
        {
            get
            {
                for (var e = parent; e != null; e = e.parent) if (e.ClassListContains(TsSurface.OverWorldClass)) return true;
                return false;
            }
        }

        public static Look WorldLook() => AppLook();

        public static Look AppLook() => new Look { Fill = FillGlass, Indicator = IndicatorRaised, Depth = AppDepth };

        public void Show(IReadOnlyList<ItemLook> items) => Show(AppLook(), items);

        public bool Halo { get => ClassListContains(HaloClass); set => EnableInClassList(HaloClass, value); }
        public bool OverImage => OverHero && Shown.Fill == FillClear;
        public bool Playful => ThemeController.IsPlayful(this);

        public IReadOnlyList<NavBarShapeRule.Command> PaintedPath { get; private set; } = new List<NavBarShapeRule.Command>();
        public Color PaintedFill => ThemeColour.None;
        public Color PaintedLine => ThemeColour.None;
        public bool PaintedShadow => false;
        public float Centre { get; private set; } = float.NaN;
        public float CentreTarget { get; private set; } = float.NaN;
        public bool Sliding => _slide != null && _sliding;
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
            Shown = look ?? AppLook();
            foreach (var item in _items) item.Button.RemoveFromHierarchy();
            _looks.Clear();
            if (items != null) _looks.AddRange(items.Select(Dressed));
            for (int i = 0; i < _looks.Count; i++)
            {
                if (i == _items.Count) _items.Add(NewItem(i));
                var item = _items[i];
                item.Label.text = _looks[i].Words ?? "";
                item.Button.EnableInClassList(Block + "__item--face", _looks[i].Guide);
                var face = item.Button.Q(className: Block + "__face");
                if (face != null && _looks[i].Guide) TsAvatarButton.DressFace?.Invoke(face.Q(className: Block + "__face-picture"));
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

        public static ItemLook Dressed(ItemLook item)
        {
            item.IconToken ??= NavBarLookRule.ItemIcon(item.Colour);
            item.ChosenToken ??= NavBarLookRule.ItemChosen(item.Colour);
            item.DiscInkToken ??= NavBarLookRule.InkOn(item.ChosenToken);
            return item;
        }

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
                string key = chosen ? _looks[i].SelectedIcon : _looks[i].Icon;
                bool hasIcon = !string.IsNullOrEmpty(key);
                ((TsIcon)item.Icon).Key = key;
                item.Icon.style.display = NavBarLookRule.ShowsIcon(Shown.Labels, hasIcon) && !_looks[i].Guide ? DisplayStyle.Flex : DisplayStyle.None;
                item.Icon.style.opacity = chosen && disc || i == HighlightIndex ? 0f : 1f;
                item.Label.style.display = NavBarLookRule.ShowsWords(Shown.Labels, hasIcon, chosen) ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (index >= 0 && index < _looks.Count) ((TsIcon)DiscIcon).Key = _looks[index].SelectedIcon;
            if (HighlightIndex >= 0) ((TsIcon)HiIcon).Key = _looks[HighlightIndex].Icon;
            Paint();
            Place(!first);
        }

        private Item NewItem(int index)
        {
            var button = new TsPressable(ItemClass, () => Tapped?.Invoke(index)) { name = "nav-bar-item-" + index };
            var face = new VisualElement { name = "face", pickingMode = PickingMode.Ignore };
            face.AddToClassList(Block + "__face");
            var picture = new VisualElement { name = "face-picture", pickingMode = PickingMode.Ignore };
            picture.AddToClassList(Block + "__face-picture");
            face.Add(picture);
            ComponentPicks.Wear(face, AzuPick, "round");
            button.Add(face);
            var icon = new TsIcon();
            icon.AddToClassList(Block + "__icon");
            button.Add(icon);
            var label = new TsText("", "tab") { UnityBox = true, pickingMode = PickingMode.Ignore };
            label.AddToClassList(Block + "__label");
            label.AddToClassList(GeneratedSheetSpec.MediumClass);
            button.Add(label);
            label.RegisterCallback<GeometryChangedEvent>(_ => { if (index == ChosenIndex || index == HighlightIndex) Draw(); }); // a risen disc clears its word as laid out last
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
            HiSize = Token(HiSizeToken);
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
            bool overImage = OverImage;
            Color white = Colour("--ts-on-scrim");
            Color chosenColour = overImage ? white : Colour(ChosenIndex >= 0 && ChosenIndex < _looks.Count ? _looks[ChosenIndex].ChosenToken : NavBarLookRule.MainChosen);
            for (int i = 0; i < _looks.Count; i++)
            {
                bool chosen = i == ChosenIndex, hi = i == HighlightIndex && !chosen;
                var item = _looks[i];
                Color icon = overImage ? white : Colour(item.IconToken);
                KitPaint.Ink(_items[i].Icon, chosen ? chosenColour : icon);
                if (_items[i].Icon is TsIcon glyph) glyph.Face = chosen ? IconFace.Strong : IconFace.Plain;
                KitPaint.Ink(_items[i].Label, overImage ? white
                    : Colour(NavBarLookRule.LabelToken(chosen, hi || item.Guide, item.IconToken, item.ChosenToken, item.ChosenWordsToken)));
                _items[i].Label.Weight = NavBarLookRule.LabelBold(chosen, hi || item.Guide || NavBarLookRule.Neutral(item.IconToken)) ? "bold" : "role";
            }
            Disc.Group = ChosenIndex >= 0 && ChosenIndex < _looks.Count ? GroupOf(_looks[ChosenIndex]) : "";
            Blur.style.display = DisplayStyle.None;
            bool rest = HighlightIndex >= 0 && !HighlightChosen;
            Hi.Hosted = rest;
            Hi.Cta = HighlightChosen;
            Hi.Strong = HighlightChosen;
            Hi.Group = HighlightChosen && HighlightIndex < _looks.Count ? GroupOf(_looks[HighlightIndex]) : "";
            if (rest) TsSurface.Wear(HiFace, ComponentPicks.Of(this, ComponentPicks.NavBarBody).With(LineMark.Cta), "m");
            if (HighlightIndex >= 0 && !HighlightChosen) KitPaint.Ink(HiIcon, Colour(GuideStar));
            else KitPaint.Ink(HiIcon, StyleKeyword.Null);
        }

        public const string GuideStar = "--ts-guide-star";

        public static string GroupOf(ItemLook item)
        {
            if (!string.IsNullOrEmpty(item.Group)) return item.Group;
            string token = item.ChosenToken ?? "";
            return token.StartsWith(ButtonStateRule.FamilyPrefix) ? token.Substring(ButtonStateRule.FamilyPrefix.Length) : "";
        }

        // every item whole inside the bar: when the items at the touch target overflow the row (7 on a narrow phone), each takes an equal share
        // of the row (the bar's height keeps the tap tall) instead of the last one being cut at the bar's end
        private void FitItems()
        {
            int shown = Mathf.Min(_looks.Count, _items.Count);
            if (shown == 0 || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryPixels(TouchToken, out float least)) return;
            float room = Row.contentRect.width;
            bool crowded = !float.IsNaN(room) && room > 0f && least * shown > room;
            for (int i = 0; i < shown; i++)
                _items[i].Button.style.minWidth = crowded ? new StyleLength(room / shown) : new StyleLength(StyleKeyword.Null);
        }

        private void Place(bool slide)
        {
            FitItems();
            bool shown = ChosenIndex >= 0 && ChosenIndex < _looks.Count;
            var box = shown ? _items[ChosenIndex].Button.layout : default;
            if (!shown || float.IsNaN(box.width) || box.width <= 0f)
            {
                Draw();
                return;
            }
            CentreTarget = Row.layout.x + box.center.x;
            if (!slide || !UiMotion.Plays(this, MotionRule.Travel) || float.IsNaN(Centre))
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
            _slide = schedule.Execute(SlideFrame).Every(UiMotion.FrameMs);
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
            float at = chosen ? Centre : width * 0.5f;
            float bellX = float.IsNaN(width) ? Centre : Sinks
                ? NavBarShapeRule.CradleX(at, width, NavBarShapeRule.CrestRadius(-1f, RaisedDiscRadius, Token(CradleGapToken)), CornerRadius, Token(CradleGapToken))
                : NavBarShapeRule.BumpX(at, width, RaisedDiscRadius);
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
                var edge = NavBarShapeRule.EdgeProfile(path, Room, width, EdgeStep);
                Frame.SetEdge(edge, EdgeStep, look.AtBottom ? 't' : 'b');
                Body.Q<TsVolume>("volume")?.Bend(look.AtBottom ? edge : null, EdgeStep);
                PlaceBody(true);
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
                    if (look.AtBottom && WordTop(ChosenIndex, Disc.style.left.value.value, Disc, DiscSize) is var word && !float.IsNaN(word)) discTop = Mathf.Min(discTop, word - WordGap - Seen(Disc, DiscSize));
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

        private float WordGap => ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(WordGapToken, out float gap) ? gap : 0f;

        public const string WordGapToken = "--ts-disc-label-gap";
        private const string TouchToken = "--ts-touch-target";

        private float WordTop(int index)
        {
            if (index < 0 || index >= _items.Count) return float.NaN;
            var label = _items[index].Label;
            if (label.resolvedStyle.display == DisplayStyle.None || label.panel == null) return float.NaN;
            float top = label.worldBound.yMin - worldBound.yMin; // as drawn: any wrapper or translate between the bar and its word counts
            return float.IsNaN(top) ? Row.layout.y + _items[index].Button.layout.y + label.layout.y : top;
        }

        // the highest word a risen disc could lie on: its own and every neighbour's word under its seen width (a chosen item whose word is
        // hidden, or a crowded row whose share is narrower than the disc, puts the neighbours' words under it)
        private float WordTop(int index, float left, TsIconButton disc, float box)
        {
            float top = WordTop(index);
            float seen = disc.DiscFace != null && !float.IsNaN(disc.DiscFace.layout.width) ? Mathf.Max(box, disc.DiscFace.layout.width) : box;
            left -= (seen - box) * 0.5f;
            float right = left + seen;
            for (int i = 0; i < _items.Count; i++)
            {
                var label = _items[i].Label;
                if (i == index || label.resolvedStyle.display == DisplayStyle.None || label.panel == null) continue;
                var drawn = label.worldBound;
                float l = drawn.xMin - worldBound.xMin, r = drawn.xMax - worldBound.xMin, t = drawn.yMin - worldBound.yMin;
                if (float.IsNaN(t) || r <= left || l >= right) continue;
                top = float.IsNaN(top) ? t : Mathf.Min(top, t);
            }
            return top;
        }

        // the height a disc is seen at: its face may be drawn larger than its box (centred on it), and the larger one is what must clear the word
        private static float Seen(TsIconButton disc, float box)
        {
            float face = disc.DiscFace != null ? disc.DiscFace.layout.height : float.NaN;
            return float.IsNaN(face) || face <= box ? box : (box + face) * 0.5f;
        }

        private void DrawHi(float centre)
        {
            bool shown = !float.IsNaN(centre);
            Hi.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown) return;
            Hi.style.left = centre - HiSize * 0.5f;
            float rise = HighlightChosen ? HiSize * 0.5f - NavBarShapeRule.Sink(Shown.Depth, HiSize * 0.5f) : Token(HiRiseToken);
            if (Shown.HiLook == HiRaised)
            {
                float top = Shown.AtBottom ? Room - rise : BarHeight - HiSize + rise;
                // the same rule as the chosen disc: the risen lead disc (and the badge at its foot) never lies on its own word
                if (Shown.AtBottom && WordTop(HighlightIndex, Hi.style.left.value.value, Hi, HiSize) is var word && !float.IsNaN(word)) top = Mathf.Min(top, word - WordGap - Seen(Hi, HiSize));
                Hi.style.top = top;
            }
            else
            {
                var button = _items[HighlightIndex].Button.layout;
                float iconCentre = Row.layout.y + button.y + _items[HighlightIndex].Icon.layout.center.y;
                Hi.style.top = float.IsNaN(iconCentre) ? Row.layout.y : iconCentre - HiSize * 0.5f;
            }
            Hi.MarkDirtyRepaint();
        }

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

        private Color Colour(string token) =>
            token != null && ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(token, out Color colour) ? colour : default;

        private float Token(CustomStyleProperty<float> token)
        {
            for (var e = (VisualElement)this; e != null; e = e.parent)
                if (e.customStyle.TryGetValue(token, out float value)) return value;
            return 0f;
        }

        private TsIconButton KitDisc(string part, Action tapped)
        {
            var disc = new TsIconButton("", clicked: tapped) { name = "nav-bar-" + part, Fixed = true };
            disc.AddToClassList(Block + "__" + part);
            disc.Glyph.AddToClassList(Block + "__disc-icon");
            return disc;
        }

        private VisualElement Part(string part, PickingMode picking)
        {
            var el = new VisualElement { name = "nav-bar-" + part, pickingMode = picking };
            el.AddToClassList(Block + "__" + part);
            return el;
        }
    }
}
