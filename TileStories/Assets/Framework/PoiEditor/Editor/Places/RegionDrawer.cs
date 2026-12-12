using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The region drawer (DC-212, DC-181; the Lab's guide/focus.js "drawing a spot"): a picture's named details, drawn on the picture.
    // One reusable IMGUI control: hosted today by 3.3.6 Card › a picture field › Details (POIEditorToolWindow.CardContent.cs), later by
    // 5.1 All media › a picture › Details with no change.
    //   - The picture fills the row's width (at most MaxPreviewHeight tall, its shape kept); each detail is outlined on it with its
    //     number and name.
    //   - Press on the picture and drag: a new detail (RegionRectRule: inside the picture, at least 0.04, 3 decimals). Press inside a
    //     detail and drag: it moves; press on one of its corners and drag: it resizes. A press without a drag changes nothing. Each
    //     gesture is ONE undo step (the window groups a drag by its hot control).
    //   - The gesture is keyed by the picture (Host.Key, MD-413, 429), never by the control's place in the window: a row opened above
    //     the picture mid-drag shifts every control id after it, and the drag still lands (the press point is kept in the picture's 0-1
    //     space, so the picture may move under it).
    //   - Under the picture, edit in place: one row per detail (its number and name, the Play button, the red delete: no question, Undo
    //     brings it back), a name field per wall language, its box as read-only numbers.
    //   - Play shows the detail on the Game view (the guide's show action: the card at the picture, the mark on the detail); greyed
    //     with its reason outside Play Mode.
    public static class RegionDrawer
    {
        public const float MaxPreviewHeight = 360f, HandleSize = 9f, Outline = 2f, MinDragPixels = 3f;
        // The outline of a detail and of the one being drawn (the CTA gold the guide's frame uses) and its name's backing
        public static readonly Color Line = new Color(0.97f, 0.75f, 0.26f, 1f), Under = new Color(0f, 0f, 0f, 0.65f);

        public const string EmptyHint = "Drag a box on the picture to add a detail.";
        public const string PlayTip = "Show this detail on the Game view, as the guide shows it";
        public const string PlayNeedsPlayMode = "Press Play first: the Game view shows the detail as the guide does";

        // Test seam: each drawn part's rect in the window's GUI space ("picture", "detail 1 play", "detail 1 delete", "detail 1 en"...)
        internal static Action<string, Rect> RectProbe;

        // What a host hands the drawer: the picture, its details (null: no record yet), how to add one (makes the record the first time),
        // the wall's languages, and how to show one on the Game view
        public sealed class Host
        {
            public Texture Picture;
            // The picture's key (RegionLookupRule.Key of its file): the gesture's key
            public string Key = "";
            public List<MediaRegion> Regions;
            public Func<Rect, MediaRegion> Add;
            public IReadOnlyList<string> Languages = new List<string>();
            public Action<MediaRegion> Play;
            public bool CanPlay;
            public float Indent;
            // How much deeper than the rows around it the drawer sits: its fields' values stay in their column
            public float Nest;
        }

        private enum Mode { None, New, Move, Resize }

        // The one gesture in progress (one mouse at a time): its picture's key, the control that holds the mouse, the press point in the
        // picture's 0-1 space
        private static string _dragKey;
        private static int _hot;
        private static Mode _mode;
        private static Vector2 _from;
        private static Rect _start;
        private static MediaRegion _region;

        public static void Draw(Host host)
        {
            if (host?.Picture == null) return;
            var regions = host.Regions ?? new List<MediaRegion>();
            var picture = PictureRect(host);
            int control = GUIUtility.GetControlID(("region:" + host.Key).GetHashCode(), FocusType.Passive, picture);
            Report("picture", picture);
            if (Event.current.type == EventType.Repaint) Paint(host.Picture, picture, regions);
            Handle(host, regions, picture, control);

            if (regions.Count == 0) DrawHint(host.Indent);
            int delete = -1;
            for (int i = 0; i < regions.Count; i++)
                if (DrawDetail(host, regions[i], i)) delete = i;
            // - applied after the rows: a row is never left half-drawn
            if (delete >= 0) regions.RemoveAt(delete);
        }

        // The picture's rect: the row's width from the indent, its shape kept, at most MaxPreviewHeight tall
        private static Rect PictureRect(Host host)
        {
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _, host.Indent);
            float aspect = host.Picture.height > 0 ? (float)host.Picture.width / host.Picture.height : 1f;
            float width = Mathf.Max(40f, rowWidth), height = width / aspect;
            if (height > MaxPreviewHeight) { height = MaxPreviewHeight; width = height * aspect; }
            var rect = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height), GUILayout.ExpandWidth(false));
            POIEditorToolWindow.EditorRowEnd();
            return rect;
        }

        private static void Paint(Texture picture, Rect at, List<MediaRegion> regions)
        {
            GUI.DrawTexture(at, picture, ScaleMode.StretchToFill);
            for (int i = 0; i < regions.Count; i++)
            {
                var r = OnScreen(at, RegionRectRule.Of(regions[i]));
                Box(r, Under, Outline + 2f);
                Box(r, Line, Outline);
                foreach (var corner in Corners(r)) { EditorGUI.DrawRect(corner, Under); EditorGUI.DrawRect(Shrink(corner, 1f), Line); }
                var label = new GUIContent(Title(regions[i], i));
                var size = EditorStyles.miniBoldLabel.CalcSize(label);
                // - the name may run past a small box, never past the picture
                var tag = new Rect(r.x + Outline, r.y + Outline, Mathf.Min(size.x + 6f, Mathf.Max(0f, at.xMax - r.x - 2 * Outline)), size.y);
                EditorGUI.DrawRect(tag, Under);
                GUI.Label(new Rect(tag.x + 3f, tag.y, tag.width - 3f, tag.height), label, NameStyle);
            }
        }

        private static GUIStyle NameStyle => _nameStyle ??= new GUIStyle(EditorStyles.miniBoldLabel) { normal = { textColor = Color.white }, clipping = TextClipping.Clip };
        private static GUIStyle _nameStyle;

        // The mouse on the picture: a new detail, a move or a resize (writes only while dragging, so a gesture is one undo step)
        private static void Handle(Host host, List<MediaRegion> regions, Rect picture, int control)
        {
            var e = Event.current;
            // - a drag and its let-go follow the gesture's key while its control holds the mouse (never the id's place this frame)
            bool mine = _dragKey == (host.Key ?? "") && _hot != 0 && GUIUtility.hotControl == _hot;
            switch (e.type == EventType.MouseDown ? EventType.MouseDown : e.rawType)
            {
                case EventType.MouseDown:
                    if (e.GetTypeForControl(control) != EventType.MouseDown) return;
                    if (e.button != 0 || !picture.Contains(e.mousePosition) || !GUI.enabled) return;
                    _dragKey = host.Key ?? "";
                    _hot = control;
                    _from = InPicture(picture, e.mousePosition);
                    _region = null;
                    _mode = Mode.New;
                    // - the topmost detail under the press: a corner resizes it, its inside moves it
                    for (int i = regions.Count - 1; i >= 0 && _region == null; i--)
                    {
                        var r = OnScreen(picture, RegionRectRule.Of(regions[i]));
                        var corners = Corners(r);
                        for (int c = 0; c < corners.Length; c++)
                            if (Grow(corners[c], 3f).Contains(e.mousePosition))
                            {
                                _region = regions[i];
                                _mode = Mode.Resize;
                                // - the corner that stays: the opposite one
                                var o = RegionRectRule.Of(regions[i]);
                                _start = o;
                                _from = new Vector2(c % 2 == 0 ? o.xMax : o.x, c < 2 ? o.yMax : o.y);
                                break;
                            }
                        if (_region == null && r.Contains(e.mousePosition)) { _region = regions[i]; _mode = Mode.Move; _start = RegionRectRule.Of(regions[i]); }
                    }
                    GUIUtility.hotControl = control;
                    e.Use();
                    return;
                case EventType.MouseDrag:
                    if (!mine) return;
                    Drag(host, picture, e.mousePosition);
                    e.Use();
                    return;
                case EventType.MouseUp:
                    if (!mine) return;
                    GUIUtility.hotControl = 0;
                    _hot = 0;
                    _dragKey = null;
                    _mode = Mode.None;
                    _region = null;
                    e.Use();
                    return;
            }
        }

        private static void Drag(Host host, Rect picture, Vector2 mouse)
        {
            switch (_mode)
            {
                case Mode.New:
                    if (_region == null)
                    {
                        if ((mouse - OnScreen(picture, new Rect(_from, Vector2.zero)).position).magnitude < MinDragPixels || host.Add == null) return;
                        _region = host.Add(RegionRectRule.FromDrag(_from, InPicture(picture, mouse)));
                        return;
                    }
                    _region.rect = RegionRectRule.Stored(RegionRectRule.FromDrag(_from, InPicture(picture, mouse)));
                    return;
                case Mode.Move:
                    var d = InPicture(picture, mouse) - _from;
                    _region.rect = RegionRectRule.Stored(new Rect(_start.x + d.x, _start.y + d.y, _start.width, _start.height));
                    return;
                case Mode.Resize:
                    _region.rect = RegionRectRule.Stored(RegionRectRule.FromDrag(_from, InPicture(picture, mouse)));
                    return;
            }
        }

        private static void DrawHint(float indent)
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _, indent);
            GUILayout.Label(EmptyHint, EditorStyles.miniLabel);
            POIEditorToolWindow.EditorRowEnd();
        }

        // One detail, edited in place: its title row (number and name, Play, delete), a name per language, its box. True: delete it
        private static bool DrawDetail(Host host, MediaRegion region, int i)
        {
            float labelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = Mathf.Max(60f, labelWidth - host.Nest);
            try { return DrawDetailRows(host, region, i); }
            finally { EditorGUIUtility.labelWidth = labelWidth; }
        }

        private static bool DrawDetailRows(Host host, MediaRegion region, int i)
        {
            string tag = "detail " + (i + 1);
            bool delete;
            POIEditorToolWindow.DrawEditorRow(out _, out _, host.Indent);
            GUILayout.Label(Title(region, i), EditorStyles.miniBoldLabel, GUILayout.Width(Mathf.Max(60f, EditorGUIUtility.labelWidth - 4f)));
            using (new EditorGUI.DisabledScope(!host.CanPlay || host.Play == null))
                if (GUILayout.Button(EditorGUIUtility.TrIconContent("PlayButton", host.CanPlay ? PlayTip : PlayNeedsPlayMode), EditorStyles.miniButton,
                        GUILayout.Width(28f)))
                    host.Play?.Invoke(region);
            Report(tag + " play", GUILayoutUtility.GetLastRect());
            GUILayout.Space(6f);
            delete = DeleteButton.DrawLayout("Delete " + Title(region, i) + " (Undo brings it back)");
            Report(tag + " delete", GUILayoutUtility.GetLastRect());
            GUILayout.FlexibleSpace();
            POIEditorToolWindow.EditorRowEnd();

            foreach (string lang in host.Languages)
            {
                POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _, host.Indent);
                EditorGUILayout.PrefixLabel("Name (" + lang + ")");
                string current = WordAt.OwnCell(region.name, lang) ?? "";
                string typed = EditorGUILayout.TextField(current, GUILayout.Width(Mathf.Max(40f, rowWidth - EditorGUIUtility.labelWidth)),
                    GUILayout.ExpandWidth(false));
                Report(tag + " " + lang, GUILayoutUtility.GetLastRect());
                POIEditorToolWindow.EditorRowEnd();
                // - write only a real change: drawing an unnamed language never makes an empty cell
                if (typed != current) SetName(region, lang, typed);
            }

            var r = RegionRectRule.Of(region);
            POIEditorToolWindow.DrawEditorRow(out _, out _, host.Indent);
            EditorGUILayout.PrefixLabel("Box (0-1)");
            GUILayout.Label(BoxText(r), EditorStyles.miniLabel);
            POIEditorToolWindow.EditorRowEnd();
            return delete;
        }

        // "1. the tower" (the Editor's language, else the first name with words), "2. (no name)"
        public static string Title(MediaRegion region, int i)
        {
            string name = PlaceText.Editor(region?.name);
            return (i + 1) + ". " + (string.IsNullOrWhiteSpace(name) ? "(no name)" : name);
        }

        // "x 0.2  y 0.42  w 0.8  h 0.2"
        public static string BoxText(Rect r) =>
            "x " + N(r.x) + "   y " + N(r.y) + "   w " + N(r.width) + "   h " + N(r.height);

        // Write one language's name (a blank text removes the cell)
        public static void SetName(MediaRegion region, string lang, string text)
        {
            region.name ??= new List<ScopeCell>();
            int at = region.name.FindIndex(c => c != null && c.key == lang);
            if (string.IsNullOrWhiteSpace(text)) { if (at >= 0) region.name.RemoveAt(at); return; }
            if (at >= 0) region.name[at].value = text;
            else region.name.Add(new ScopeCell(lang, text));
        }

        // ---- geometry: the picture's 0-1 space <-> the window ----

        public static Rect OnScreen(Rect picture, Rect r) =>
            new Rect(picture.x + r.x * picture.width, picture.y + r.y * picture.height, r.width * picture.width, r.height * picture.height);

        public static Vector2 InPicture(Rect picture, Vector2 p) =>
            new Vector2(Mathf.Clamp01((p.x - picture.x) / Mathf.Max(1f, picture.width)), Mathf.Clamp01((p.y - picture.y) / Mathf.Max(1f, picture.height)));

        // The corner handles: top-left, top-right, bottom-left, bottom-right
        public static Rect[] Corners(Rect r)
        {
            float h = HandleSize / 2f;
            return new[]
            {
                new Rect(r.xMin - h, r.yMin - h, HandleSize, HandleSize), new Rect(r.xMax - h, r.yMin - h, HandleSize, HandleSize),
                new Rect(r.xMin - h, r.yMax - h, HandleSize, HandleSize), new Rect(r.xMax - h, r.yMax - h, HandleSize, HandleSize),
            };
        }

        private static void Box(Rect r, Color c, float t)
        {
            EditorGUI.DrawRect(new Rect(r.xMin - t / 2f, r.yMin - t / 2f, r.width + t, t), c);
            EditorGUI.DrawRect(new Rect(r.xMin - t / 2f, r.yMax - t / 2f, r.width + t, t), c);
            EditorGUI.DrawRect(new Rect(r.xMin - t / 2f, r.yMin - t / 2f, t, r.height + t), c);
            EditorGUI.DrawRect(new Rect(r.xMax - t / 2f, r.yMin - t / 2f, t, r.height + t), c);
        }

        private static Rect Shrink(Rect r, float by) => new Rect(r.x + by, r.y + by, r.width - 2 * by, r.height - 2 * by);
        private static Rect Grow(Rect r, float by) => new Rect(r.x - by, r.y - by, r.width + 2 * by, r.height + 2 * by);

        private static string N(float v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

        private static void Report(string part, Rect rect)
        {
            if (RectProbe != null && Event.current.type == EventType.Repaint) RectProbe(part, rect);
        }
    }
}
