using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The points drawer (DC-212, DC-181, MD-412, 438, 439): a media's points with a link, drawn on its picture and edited in one table.
    // One reusable IMGUI control, hosted by 5.1 All media › a record › Points & links (MediaRecordRows) and 3.3.6 Card › a picture ›
    // Details (POIEditorToolWindow.CardContent.cs) with the same columns.
    //   - The picture fills the row's width (at most MaxPreviewHeight tall, its shape kept). On a photo (Home Regions) each point with a
    //     box is outlined with its number and name; on a 360's equirectangular picture (Home Panorama) each is a numbered dot.
    //   - Press on the photo and drag: a new box (RegionRectRule: inside the picture, at least 0.04, 3 decimals); a press without a drag
    //     on empty picture is a point = that minimum box centred on the press (MD-438). On a 360 a press without a drag is a direction
    //     point (yaw, pitch). Press inside a box and drag: it moves; on a corner: it resizes; on a dot: it moves. Each gesture is ONE
    //     undo step (the window groups a drag by its hot control).
    //   - The gesture is keyed by the picture (Host.Key, MD-413, 429), never by the control's place in the window: a row opened above
    //     the picture mid-drag shifts every control id after it, and the drag still lands (the press point is kept in the picture's 0-1
    //     space, so the picture may move under it).
    //   - Under the picture (or alone: Rows, for a record with no picture to draw on), edit in place: one block per point (its number and
    //     name, a warning when its link is broken, the Play button, the red delete: no question, Undo brings it back), a name and a text
    //     per wall language, where it sits as read-only words, and what it Opens (a menu of the 7.5 targets by name; Play shows it).
    //   - Play shows the point or its target on the Game view (the guide's show action); greyed with its reason outside Play Mode.
    public static class RegionDrawer
    {
        public const float MaxPreviewHeight = 360f, HandleSize = 9f, Outline = 2f, MinDragPixels = 3f, DotRadius = 8f;
        // The outline of a point and of the one being drawn (the CTA gold the guide's frame uses) and its name's backing
        public static readonly Color Line = new Color(0.97f, 0.75f, 0.26f, 1f), Under = new Color(0f, 0f, 0f, 0.65f);

        public const string EmptyHint = "Click the picture to add a point, or drag to draw its box.";
        public const string EmptyHintPanorama = "Click the picture to add a direction.";
        public const string PlayTip = "Show this on the Game view, as the guide shows it";
        public const string PlayNeedsPlayMode = "Press Play first: the Game view shows it as the guide does";

        // Test seam: each drawn part's rect in the window's GUI space ("picture", "detail 1 play", "detail 1 delete", "detail 1 en",
        // "detail 1 text en", "detail 1 opens", "detail 1 opens play"...)
        internal static Action<string, Rect> RectProbe;

        // What a host hands the drawer: the picture (null: rows only), the record's points in table order, what a click makes, how to add
        // and remove one (the host makes the record the first time), the wall's languages, how to show on the Game view, and the Opens menu
        public sealed class Host
        {
            public Texture Picture;
            // The picture's key (RegionLookupRule.Key of its file): the gesture's key
            public string Key = "";
            // The points, in MediaPointRule.All order: their numbers are the table's, the Publish line's and the Linked from's
            public IReadOnlyList<MediaPoint> Points = new List<MediaPoint>();
            // What the points are: boxes on a photo, directions on a 360, rows only for a 3D
            public MediaPointRule.Home Home = MediaPointRule.Home.Regions;
            // A new point for a box (a click: the minimum box; a 360 click: a rect at the press, 0 wide); the host gives it its id
            public Func<Rect, MediaPoint> Add;
            public Action<MediaPoint> Remove;
            public IReadOnlyList<string> Languages = new List<string>();
            // Show a point on the Game view (the row's Play); show a target path (the Opens Play)
            public Action<MediaPoint> Play;
            public Action<string> PlayPath;
            public bool CanPlay;
            // The Opens menu (null: no Opens column), the home its relative paths are read under, and the broken link's words ("" none)
            public IReadOnlyList<RegionPicker.Target> Targets;
            public string OpensHome = "";
            public Func<MediaPoint, string> Broken;
            // A 3D part's name by id (null: «a part»)
            public Func<string, string> PartName;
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
        private static MediaPoint _point;

        public static void Draw(Host host)
        {
            if (host?.Picture == null) return;
            var points = host.Points ?? new List<MediaPoint>();
            var picture = PictureRect(host);
            int control = GUIUtility.GetControlID(("region:" + host.Key).GetHashCode(), FocusType.Passive, picture);
            Report("picture", picture);
            if (Event.current.type == EventType.Repaint) Paint(host, picture, points);
            Handle(host, points, picture, control);
            Rows(host);
        }

        // The table alone, for a record with no picture to draw on (a 3D, a video, a sound, a 360 whose file is not in the project)
        public static void Rows(Host host)
        {
            var points = host?.Points ?? new List<MediaPoint>();
            if (points.Count == 0) DrawHint(host);
            MediaPoint delete = null;
            for (int i = 0; i < points.Count; i++)
                if (DrawPoint(host, points[i], i)) delete = points[i];
            // - applied after the rows: a row is never left half-drawn
            if (delete != null) host.Remove?.Invoke(delete);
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

        private static void Paint(Host host, Rect at, IReadOnlyList<MediaPoint> points)
        {
            GUI.DrawTexture(at, host.Picture, ScaleMode.StretchToFill);
            for (int i = 0; i < points.Count; i++)
            {
                var p = points[i];
                switch (MediaPointRule.Where(p, host.Home))
                {
                    case MediaPointRule.Place.Rect: PaintBox(at, p, i); break;
                    case MediaPointRule.Place.Direction: PaintDot(at, p, i); break;
                }
            }
        }

        private static void PaintBox(Rect at, MediaPoint p, int i)
        {
            var r = OnScreen(at, MediaPointRule.RectOf(p));
            Box(r, Under, Outline + 2f);
            Box(r, Line, Outline);
            // - a point's minimum box has no room for handles: it is moved, not resized
            if (!Small(r)) foreach (var corner in Corners(r)) { EditorGUI.DrawRect(corner, Under); EditorGUI.DrawRect(Shrink(corner, 1f), Line); }
            var label = new GUIContent(Title(p, i));
            var size = EditorStyles.miniBoldLabel.CalcSize(label);
            // - the name may run past a small box, never past the picture
            var tag = new Rect(r.x + Outline, r.y + Outline, Mathf.Min(size.x + 6f, Mathf.Max(0f, at.xMax - r.x - 2 * Outline)), size.y);
            EditorGUI.DrawRect(tag, Under);
            GUI.Label(new Rect(tag.x + 3f, tag.y, tag.width - 3f, tag.height), label, NameStyle);
        }

        // A numbered dot at the point's direction (the Line gold over an Under ring)
        private static void PaintDot(Rect at, MediaPoint p, int i)
        {
            var c = DotCentre(at, p);
            Handles.BeginGUI();
            Handles.color = Under;
            Handles.DrawSolidDisc(c, Vector3.forward, DotRadius + 2f);
            Handles.color = Line;
            Handles.DrawSolidDisc(c, Vector3.forward, DotRadius);
            Handles.EndGUI();
            GUI.Label(new Rect(c.x - DotRadius, c.y - 8f, DotRadius * 2f, 16f), (i + 1).ToString(), DotStyle);
        }

        private static Vector2 DotCentre(Rect at, MediaPoint p)
        {
            var uv = MediaPointRule.UvOf(p.yaw, p.pitch);
            return new Vector2(at.x + uv.x * at.width, at.y + uv.y * at.height);
        }

        private static GUIStyle NameStyle => _nameStyle ??= new GUIStyle(EditorStyles.miniBoldLabel) { normal = { textColor = Color.white }, clipping = TextClipping.Clip };
        private static GUIStyle _nameStyle;
        private static GUIStyle DotStyle => _dotStyle ??= new GUIStyle(EditorStyles.miniBoldLabel) { normal = { textColor = Color.black }, alignment = TextAnchor.MiddleCenter };
        private static GUIStyle _dotStyle;

        // The mouse on the picture: a new point, a move or a resize (writes only while dragging or at the let-go of a click, so a
        // gesture is one undo step)
        private static void Handle(Host host, IReadOnlyList<MediaPoint> points, Rect picture, int control)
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
                    _point = null;
                    _mode = Mode.New;
                    // - the topmost point under the press: a box's corner resizes it, its inside moves it, a dot moves
                    for (int i = points.Count - 1; i >= 0 && _point == null; i--)
                    {
                        var p = points[i];
                        switch (MediaPointRule.Where(p, host.Home))
                        {
                            case MediaPointRule.Place.Rect:
                                var r = OnScreen(picture, MediaPointRule.RectOf(p));
                                var corners = Corners(r);
                                for (int c = 0; !Small(r) && c < corners.Length; c++)
                                    if (Grow(corners[c], 3f).Contains(e.mousePosition))
                                    {
                                        _point = p;
                                        _mode = Mode.Resize;
                                        // - the corner that stays: the opposite one
                                        var o = MediaPointRule.RectOf(p);
                                        _start = o;
                                        _from = new Vector2(c % 2 == 0 ? o.xMax : o.x, c < 2 ? o.yMax : o.y);
                                        break;
                                    }
                                if (_point == null && r.Contains(e.mousePosition)) { _point = p; _mode = Mode.Move; _start = MediaPointRule.RectOf(p); }
                                break;
                            case MediaPointRule.Place.Direction:
                                if ((DotCentre(picture, p) - e.mousePosition).magnitude <= DotRadius + 2f) { _point = p; _mode = Mode.Move; }
                                break;
                        }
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
                    // - a press that never dragged on empty picture is a point (MD-438): written now, still inside the one gesture
                    if (_mode == Mode.New && _point == null && host.Add != null) Click(host);
                    GUIUtility.hotControl = 0;
                    _hot = 0;
                    _dragKey = null;
                    _mode = Mode.None;
                    _point = null;
                    e.Use();
                    return;
            }
        }

        // A click on empty picture: a point (on a photo the minimum box centred on it; on a 360 its direction)
        private static void Click(Host host)
        {
            if (host.Home == MediaPointRule.Home.Panorama)
            {
                var p = host.Add(new Rect(_from, Vector2.zero));
                if (p == null) return;
                (p.yaw, p.pitch) = MediaPointRule.DirectionOf(_from);
                return;
            }
            float s = RegionRectRule.MinSide;
            host.Add(RegionRectRule.Clean(new Rect(_from.x - s / 2f, _from.y - s / 2f, s, s)));
        }

        private static void Drag(Host host, Rect picture, Vector2 mouse)
        {
            switch (_mode)
            {
                case Mode.New:
                    // - a 360 draws no boxes: a drag on empty picture does nothing (and is no click)
                    if (host.Home == MediaPointRule.Home.Panorama)
                    {
                        if ((mouse - OnScreen(picture, new Rect(_from, Vector2.zero)).position).magnitude >= MinDragPixels) _mode = Mode.None;
                        return;
                    }
                    if (_point == null)
                    {
                        if ((mouse - OnScreen(picture, new Rect(_from, Vector2.zero)).position).magnitude < MinDragPixels || host.Add == null) return;
                        _point = host.Add(RegionRectRule.FromDrag(_from, InPicture(picture, mouse)));
                        return;
                    }
                    if (_point != null) _point.rect = RegionRectRule.Stored(RegionRectRule.FromDrag(_from, InPicture(picture, mouse)));
                    return;
                case Mode.Move:
                    if (_point == null) return;
                    if (host.Home == MediaPointRule.Home.Panorama && MediaPointRule.Where(_point, host.Home) == MediaPointRule.Place.Direction)
                    {
                        (_point.yaw, _point.pitch) = MediaPointRule.DirectionOf(InPicture(picture, mouse));
                        return;
                    }
                    var d = InPicture(picture, mouse) - _from;
                    _point.rect = RegionRectRule.Stored(new Rect(_start.x + d.x, _start.y + d.y, _start.width, _start.height));
                    return;
                case Mode.Resize:
                    if (_point != null) _point.rect = RegionRectRule.Stored(RegionRectRule.FromDrag(_from, InPicture(picture, mouse)));
                    return;
            }
        }

        private static void DrawHint(Host host)
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _, host.Indent);
            GUILayout.Label(host.Picture == null ? "No points yet." : host.Home == MediaPointRule.Home.Panorama ? EmptyHintPanorama : EmptyHint, EditorStyles.miniLabel);
            POIEditorToolWindow.EditorRowEnd();
        }

        // One point, edited in place: its title row (number and name, the warning, Play, delete), a name and a text per language, where it
        // sits, what it opens. True: delete it
        private static bool DrawPoint(Host host, MediaPoint point, int i)
        {
            float labelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = Mathf.Max(60f, labelWidth - host.Nest);
            try { return DrawPointRows(host, point, i); }
            finally { EditorGUIUtility.labelWidth = labelWidth; }
        }

        private static bool DrawPointRows(Host host, MediaPoint point, int i)
        {
            string tag = "detail " + (i + 1), broken = host.Broken?.Invoke(point) ?? "";
            bool delete;
            if (i > 0) GUILayout.Space(6f);
            POIEditorToolWindow.DrawEditorRow(out _, out _, host.Indent);
            GUILayout.Label((broken == "" ? "" : "⚠ ") + Title(point, i), EditorStyles.miniBoldLabel, GUILayout.Width(Mathf.Max(60f, EditorGUIUtility.labelWidth - 4f)));
            using (new EditorGUI.DisabledScope(!host.CanPlay || host.Play == null))
                if (GUILayout.Button(EditorGUIUtility.TrIconContent("PlayButton", host.CanPlay ? PlayTip : PlayNeedsPlayMode), EditorStyles.miniButton,
                        GUILayout.Width(28f)))
                    host.Play?.Invoke(point);
            Report(tag + " play", GUILayoutUtility.GetLastRect());
            GUILayout.Space(6f);
            delete = DeleteButton.DrawLayout("Delete " + Title(point, i) + " (Undo brings it back)");
            Report(tag + " delete", GUILayoutUtility.GetLastRect());
            GUILayout.FlexibleSpace();
            POIEditorToolWindow.EditorRowEnd();

            foreach (string lang in host.Languages)
            {
                POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _, host.Indent);
                EditorGUILayout.PrefixLabel("Name (" + lang + ")");
                string current = WordAt.OwnCell(point.name, lang) ?? "";
                string typed = EditorGUILayout.TextField(current, GUILayout.Width(Mathf.Max(40f, rowWidth - EditorGUIUtility.labelWidth)),
                    GUILayout.ExpandWidth(false));
                Report(tag + " " + lang, GUILayoutUtility.GetLastRect());
                POIEditorToolWindow.EditorRowEnd();
                // - write only a real change: drawing an unnamed language never makes an empty cell
                if (typed != current) SetName(point, lang, typed);
            }
            foreach (string lang in host.Languages)
            {
                POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _, host.Indent);
                EditorGUILayout.PrefixLabel("Text (" + lang + ")");
                string current = WordAt.OwnCell(point.text, lang) ?? "";
                string typed = EditorGUILayout.TextField(current, GUILayout.Width(Mathf.Max(40f, rowWidth - EditorGUIUtility.labelWidth)),
                    GUILayout.ExpandWidth(false));
                Report(tag + " text " + lang, GUILayoutUtility.GetLastRect());
                POIEditorToolWindow.EditorRowEnd();
                if (typed != current) SetText(point, lang, typed);
            }

            POIEditorToolWindow.DrawEditorRow(out _, out _, host.Indent);
            EditorGUILayout.PrefixLabel("Where");
            GUILayout.Label(WhereText(point, host.Home, host.PartName), EditorStyles.miniLabel);
            POIEditorToolWindow.EditorRowEnd();

            if (host.Targets != null) DrawOpens(host, point, tag, broken);
            return delete;
        }

        // «Opens»: the menu of the 7.5 targets by name and Play; a broken link says why under it
        private static void DrawOpens(Host host, MediaPoint point, string tag, string broken)
        {
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _, host.Indent);
            EditorGUILayout.PrefixLabel("Opens");
            string shown = RegionPicker.Label(host.Targets, point.opens, host.OpensHome, (broken == "" ? "" : "⚠ "));
            string picked = RegionPicker.Draw(shown, point.opens, host.OpensHome, host.Targets, tag + " opens",
                Mathf.Max(40f, rowWidth - EditorGUIUtility.labelWidth - 34f), out Rect at);
            Report(tag + " opens", at);
            using (new EditorGUI.DisabledScope(!host.CanPlay || host.PlayPath == null || string.IsNullOrWhiteSpace(point.opens)))
                if (GUILayout.Button(EditorGUIUtility.TrIconContent("PlayButton", host.CanPlay ? PlayTip : PlayNeedsPlayMode), EditorStyles.miniButton,
                        GUILayout.Width(28f)))
                    host.PlayPath?.Invoke(RegionPicker.Absolute(point.opens, host.OpensHome));
            Report(tag + " opens play", GUILayoutUtility.GetLastRect());
            POIEditorToolWindow.EditorRowEnd();
            if (picked != null && picked != point.opens) point.opens = picked;
            if (broken != "")
            {
                POIEditorToolWindow.DrawEditorRow(out float warnWidth, out _, host.Indent);
                GUILayout.Space(EditorGUIUtility.labelWidth);
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(Mathf.Max(80f, warnWidth - EditorGUIUtility.labelWidth - 6f))))
                    EditorGUILayout.HelpBox(broken, MessageType.Warning);
                POIEditorToolWindow.EditorRowEnd();
            }
        }

        // "1. the tower" (the Editor's language, else the first name with words), "2. (no name)"
        public static string Title(MediaPoint point, int i)
        {
            string name = PlaceText.Editor(point?.name);
            return (i + 1) + ". " + (string.IsNullOrWhiteSpace(name) ? "(no name)" : name);
        }

        // "x 0.2   y 0.42   w 0.8   h 0.2"
        public static string BoxText(Rect r) =>
            "x " + N(r.x) + "   y " + N(r.y) + "   w " + N(r.width) + "   h " + N(r.height);

        // Where a point sits, as read-only words: a box, a moment or a span, a direction, a part by its name, a place in the model, or a
        // label only
        public static string WhereText(MediaPoint p, MediaPointRule.Home home, Func<string, string> partName = null)
        {
            switch (MediaPointRule.Where(p, home))
            {
                case MediaPointRule.Place.Rect: return "box " + BoxText(MediaPointRule.RectOf(p));
                case MediaPointRule.Place.Time:
                    var t = MediaPointRule.Time(p).Value;
                    return t.From == t.To ? "at " + N(t.From) + " s" : N(t.From) + "-" + N(t.To) + " s";
                case MediaPointRule.Place.Direction: return "yaw " + N(p.yaw) + "  pitch " + N(p.pitch);
                case MediaPointRule.Place.Part:
                    string name = partName?.Invoke(p.part);
                    return "part: " + (string.IsNullOrWhiteSpace(name) ? "a part" : name);
                case MediaPointRule.Place.At: return "x " + N(p.at[0]) + "  y " + N(p.at[1]) + "  z " + N(p.at[2]);
                default: return "a label only";
            }
        }

        // Write one language's name (a blank text removes the cell)
        public static void SetName(MediaPoint point, string lang, string text) { point.name ??= new List<ScopeCell>(); SetCell(point.name, lang, text); }

        // Write one language's text (a blank text removes the cell)
        public static void SetText(MediaPoint point, string lang, string text) { point.text ??= new List<ScopeCell>(); SetCell(point.text, lang, text); }

        private static void SetCell(List<ScopeCell> cells, string lang, string text)
        {
            int at = cells.FindIndex(c => c != null && c.key == lang);
            if (string.IsNullOrWhiteSpace(text)) { if (at >= 0) cells.RemoveAt(at); return; }
            if (at >= 0) cells[at].value = text;
            else cells.Add(new ScopeCell(lang, text));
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

        private static bool Small(Rect r) => r.width < 3f * HandleSize || r.height < 3f * HandleSize;

        private static Rect Shrink(Rect r, float by) => new Rect(r.x + by, r.y + by, r.width - 2 * by, r.height - 2 * by);
        private static Rect Grow(Rect r, float by) => new Rect(r.x - by, r.y - by, r.width + 2 * by, r.height + 2 * by);

        private static string N(float v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

        private static void Report(string part, Rect rect)
        {
            if (RectProbe != null && Event.current.type == EventType.Repaint) RectProbe(part, rect);
        }
    }
}
