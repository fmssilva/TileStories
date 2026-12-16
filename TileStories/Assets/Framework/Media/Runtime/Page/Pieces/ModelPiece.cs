using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Media
{
    // A 3D item on the page (md-05).
    // The model on the stage glass, turned, its parts painted, its tour, its points (md-16).
    public sealed class ModelPiece
    {
        public const string Block = "md-model";
        public const string SeeThrough = "see_through", Solid = "solid";
        // The family dots the automatic part slots take, in order (MD-469: the section colours)
        public static readonly string[] Families = { "stories", "media", "play", "guides", "visit", "community" };
        // the stage's aspect and the parts' colours: theme rows (U-CL A5; the colours per look, read on the element)
        public const string AspectToken = "--ts-media-model-aspect", FadeToken = "--ts-media-part-fade";
        private static readonly string[] PartTokens = Families.Select((_, i) => "--ts-media-part-" + (i + 1)).ToArray();
        private const float DegreesPerUnit = 0.3f;
        private const float EaseShare = 0.25f;

        public MediaRecord Record { get; }
        public VisualElement Root { get; }
        public VisualElement Surface { get; }
        public TsButton Hint { get; }
        public VisualElement Chips { get; }
        public VisualElement Points { get; }
        public List<TsPointMarker> Markers { get; } = new();
        public PreviewSurface Gestures { get; }
        public TurntableState State { get; private set; }
        public TurntableState Entry { get; }
        public bool PartsOn { get; private set; }
        public string ChosenPart { get; private set; } = "";
        public int Stop { get; private set; } = -1;
        public IReadOnlyList<ModelTourRule.Stop> Stops { get; }
        public ICardPreviewSlot Slot { get; }
        public string Key { get; }
        public bool ShowsModel { get; private set; }
        public IReadOnlyList<MediaPart> Parts => Record?.model?.parts ?? new List<MediaPart>();

        // A part chosen (null: none), a tour stop shown (-1: the tour ended)
        public event Action<MediaPart> PartChosen;
        public event Action<int> StopShown;
        // A point tapped (its address, p:<id>)
        public event Action<string> PointTapped;

        private readonly ICardPreview _preview;
        private readonly Dictionary<string, TsChip> _chips = new();
        private readonly List<(string Address, MediaPoint Point)> _points = new();
        private IVisualElementScheduledItem _ease;
        private TurntableState _target;
        private float _aspect = KitTheme.Number(AspectToken);
        private float _width, _tallest;
        private bool _cover;

        public ModelPiece(ICardPreview preview, MediaRecord record, string stage, WordAt at)
        {
            _preview = preview;
            Record = record;
            Key = CardPreviewService.ItemPrefix + (record?.id ?? "");
            var entry = MediaViewRule.EntryOf(record);
            Entry = MediaViewRule.IsSet(entry) ? TurntableRule.From(entry) : TurntableState.Start;
            State = _target = Entry;
            Stops = ModelTourRule.Stops(record?.model, at);

            Root = new VisualElement { name = "model" };
            Root.AddToClassList(Block);
            Root.AddToClassList(Block + "--" + (stage == Solid ? Solid : SeeThrough).Replace('_', '-'));
            Surface = new VisualElement { name = "model-surface", pickingMode = PickingMode.Ignore };
            Surface.AddToClassList(Block + "__surface");
            Root.Add(Surface);
            Chips = new VisualElement { name = "part-chips", pickingMode = PickingMode.Ignore };
            Chips.AddToClassList(Block + "__chips");
            Root.Add(Chips);
            Points = new VisualElement { name = "model-points", pickingMode = PickingMode.Ignore };
            Points.AddToClassList(Block + "__points");
            Root.Add(Points);
            var all = MediaPointRule.All(record);
            for (int i = 0; i < all.Count; i++)
            {
                var (point, home) = all[i];
                var where = MediaPointRule.Where(point, home);
                if (home != MediaPointRule.Home.Model || (where != MediaPointRule.Place.At && where != MediaPointRule.Place.Part)) continue;
                string address = MediaPointRule.PrefixOf(home) + ":" + point.id;
                var marker = new TsPointMarker(i + 1, !string.IsNullOrEmpty(point.opens), () => PointTapped?.Invoke(address)) { name = "point-" + (i + 1) };
                marker.AddToClassList(Block + "__marker");
                marker.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
                Markers.Add(marker);
                _points.Add((address, point));
                Points.Add(marker);
            }
            Hint = new TsButton(AppWords.Get("md_drag_to_turn"), "glass", "s") { name = "drag-to-turn", Icon = "turn3d", pickingMode = PickingMode.Ignore };
            Hint.AddToClassList(Block + "__hint");
            // - a hint, not a key: the drag starts on it too
            Hint.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            Root.Add(Hint);

            Gestures = new PreviewSurface(Root) { Ready = () => IsReady };
            Gestures.Dragged += d => { Stopped(); State = _target = TurntableRule.Drag(State, d, DegreesPerUnit); Render(); };
            Gestures.Pinched += f => { Stopped(); State = _target = TurntableRule.Pinch(State, f); Render(); };
            Gestures.DoubleTapped += () => EaseTo(Entry);
            Gestures.Tapped += Tapped;
            Gestures.Resized += (w, h) => Resize(w, h);
            Root.RegisterCallback<CustomStyleResolvedEvent>(Restyled);

            if (_preview != null && record != null && !string.IsNullOrEmpty(record.file))
            {
                Slot = _preview.Request(Key, MediaKind.Model, record.file);
                _preview.Changed += Refresh;
            }
            Refresh();
        }

        public bool IsReady => Slot != null && !Slot.IsLoading && !Slot.Failed;

        // The stage's width, never taller than `tallest` (its aspect is the token's); Full: the whole page
        public void Fit(float width, float tallest) { _cover = false; _width = width; _tallest = tallest; Size(); }

        public void Cover(float width, float height) { _cover = true; _width = width; _tallest = height; Size(); }

        // Parts on: every part painted and named; off: the model's own colours
        public void UseParts(bool on)
        {
            PartsOn = on;
            if (!on) ChosenPart = "";
            Paint();
            Render();
        }

        // Choose a part (its id; "" lets it go): the others fade
        public void Choose(string id)
        {
            ChosenPart = id ?? "";
            Paint();
            Render();
            PartChosen?.Invoke(Parts.FirstOrDefault(p => p != null && p.id == ChosenPart));
        }

        // The chosen point ("" none): its marker ringed
        public void ChoosePoint(string address)
        {
            for (int i = 0; i < _points.Count; i++) Markers[i].Chosen = _points[i].Address == address;
        }

        // Show tour stop `index` (-1 ends the tour): its view eased in, its part lit
        public void Tour(int index)
        {
            Stop = Stops.Count == 0 || index < 0 ? -1 : Math.Min(index, Stops.Count - 1);
            if (Stop < 0) { ChosenPart = PartsOn ? ChosenPart : ""; Paint(); Render(); StopShown?.Invoke(-1); return; }
            var stop = Stops[Stop];
            ChosenPart = stop.Kind == "part" ? stop.Id : "";
            Paint();
            EaseTo(stop.View != null ? TurntableRule.From(stop.View) : Entry);
            StopShown?.Invoke(Stop);
        }

        // The page leaves: the slot goes back
        public void Leave()
        {
            _ease?.Pause();
            if (_preview == null) return;
            _preview.Changed -= Refresh;
            _preview.Release(Key);
        }

        // The colour a part shows with Parts on (its own key, else its slot's family); the fade for the rest
        public Color ColourOf(MediaPart part)
        {
            int slot = Math.Max(0, Parts.ToList().IndexOf(part));
            string family = Array.IndexOf(Families, part?.color ?? "") >= 0 ? part.color : Families[slot % Families.Length];
            return ThemeController.TryResolverFor(Root, out var theme) && theme.TryColour(PartTokens[Array.IndexOf(Families, family)], out var c) ? c : Color.clear;
        }

        public string FamilyOf(MediaPart part)
        {
            int slot = Math.Max(0, Parts.ToList().IndexOf(part));
            return Array.IndexOf(Families, part?.color ?? "") >= 0 ? part.color : Families[slot % Families.Length];
        }

        private void Tapped(Vector2 local)
        {
            if (!PartsOn || !IsReady || Slot.Parts == null) return;
            var size = Root.contentRect.size;
            if (!(size.x > 0f) || !(size.y > 0f)) return;
            var node = Slot.Parts.Pick(State, new Vector2(local.x / size.x, local.y / size.y));
            var part = node == null ? null : PartsOverlayRule.PartOf(Parts, node);
            Choose(part == null || part.id == ChosenPart ? "" : part.id);
        }

        private void Paint()
        {
            var parts = Slot?.Parts;
            if (parts == null) return;
            bool lit = PartsOn || ChosenPart != "";
            var fade = ThemeController.TryResolverFor(Root, out var theme) && theme.TryColour(FadeToken, out var f) ? f : default;
            parts.Paint(path =>
            {
                if (!lit) return null;
                var part = PartsOverlayRule.PartOf(Parts, path);
                if (ChosenPart != "") return part != null && part.id == ChosenPart ? ColourOf(part) : fade;
                return part == null ? null : ColourOf(part);
            });
            ShowChips();
        }

        private void ShowChips()
        {
            Chips.style.display = PartsOn ? DisplayStyle.Flex : DisplayStyle.None;
            if (!PartsOn) return;
            foreach (var part in Parts)
            {
                if (part == null || string.IsNullOrEmpty(part.id)) continue;
                if (!_chips.TryGetValue(part.id, out var chip))
                {
                    string id = part.id;
                    chip = new TsChip(PlaceText.Visitor.Of(part.name), "filter", false, () => Choose(ChosenPart == id ? "" : id)) { name = "part-" + id };
                    chip.AddToClassList(Block + "__chip");
                    chip.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
                    chip.Dot(true, "ts-dot--" + FamilyOf(part));
                    _chips[id] = chip;
                    Chips.Add(chip);
                }
                chip.On = ChosenPart == part.id;
            }
            PlaceChips();
        }

        // The points' markers where their place or part sits now (hidden behind the model's back or off the stage)
        private void PlacePoints()
        {
            var parts = Slot?.Parts;
            var size = Root.contentRect.size;
            for (int i = 0; i < _points.Count; i++)
            {
                var p = _points[i].Point;
                Vector2? at = parts == null || !(size.x > 0f) ? null
                    : p.at != null && p.at.Length >= 3 && string.IsNullOrEmpty(p.part) ? parts.PlaceAt(State, new Vector3(p.at[0], p.at[1], p.at[2]))
                    : parts.Place(State, path => PartsOverlayRule.PartOf(Parts, path)?.id == p.part);
                bool shown = at != null && at.Value.x >= 0f && at.Value.x <= 1f && at.Value.y >= 0f && at.Value.y <= 1f;
                Markers[i].style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
                if (!shown) continue;
                Markers[i].style.left = at.Value.x * size.x;
                Markers[i].style.top = at.Value.y * size.y;
            }
        }

        private void PlaceChips()
        {
            var parts = Slot?.Parts;
            var size = Root.contentRect.size;
            if (parts == null || !PartsOn || !(size.x > 0f)) return;
            foreach (var part in Parts)
            {
                if (part == null || !_chips.TryGetValue(part.id, out var chip)) continue;
                var at = parts.Place(State, path => PartsOverlayRule.PartOf(Parts, path) == part);
                chip.style.display = at == null ? DisplayStyle.None : DisplayStyle.Flex;
                if (at == null) continue;
                chip.style.left = at.Value.x * size.x;
                chip.style.top = at.Value.y * size.y;
            }
        }

        private void EaseTo(TurntableState target)
        {
            _target = target;
            _ease?.Pause();
            if (ThemeController.Motion == MotionLevel.Reduced) { State = target; Render(); return; }
            _ease = Root.schedule.Execute(Step).Every(16);
        }

        private void Step()
        {
            float yaw = Mathf.LerpAngle(State.Yaw, _target.Yaw, EaseShare), pitch = Mathf.Lerp(State.Pitch, _target.Pitch, EaseShare);
            float zoom = Mathf.Lerp(State.Zoom, _target.Zoom, EaseShare);
            bool there = Mathf.Abs(Mathf.DeltaAngle(yaw, _target.Yaw)) < 0.1f && Mathf.Abs(pitch - _target.Pitch) < 0.1f && Mathf.Abs(zoom - _target.Zoom) < 0.001f;
            State = there ? _target : new TurntableState(yaw, pitch, zoom, 0f);
            if (there) _ease?.Pause();
            Render();
        }

        private void Stopped() => _ease?.Pause();

        private void Refresh()
        {
            ShowsModel = IsReady && Slot.Texture != null;
            Surface.style.backgroundImage = ShowsModel ? new StyleBackground(Background.FromRenderTexture(Slot.Texture)) : StyleKeyword.Null;
            if (!ShowsModel) return;
            // - the item page's own light: the side the visitor looks at is lit (Q-A; the card keeps its fixed rig)
            if (Slot.Parts != null) Slot.Parts.ViewerLight = true;
            Paint();
            Render();
        }

        private void Render()
        {
            if (!IsReady) return;
            Slot.RenderNow(State, default);
            Surface.MarkDirtyRepaint();
            PlaceChips();
            PlacePoints();
        }

        private void Resize(float width, float height)
        {
            int w = Mathf.RoundToInt(width), h = Mathf.RoundToInt(height);
            if (Slot == null || w <= 0 || h <= 0) return;
            Slot.Resize(w, h);
            Refresh();
        }

        private void Size()
        {
            if (!(_width > 0f)) return;
            float height = _cover ? _tallest : _width / _aspect;
            if (!_cover && _tallest > 0f && height > _tallest) height = _tallest;
            Root.style.width = _width;
            Root.style.height = height;
        }

        private void Restyled(CustomStyleResolvedEvent _)
        {
            if (KitTheme.Number(AspectToken) is var a && a > 0f) _aspect = a;
            Size();
            Paint();
            Render();
        }
    }
}
