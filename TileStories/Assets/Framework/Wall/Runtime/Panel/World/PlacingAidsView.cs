// A laid piece's screen aids, asked of Helpers.Show, one set a piece.
// The target outline (Target), the carry arrow (CarryArrow), the flight's trail (Trail), the phone's light run glued to the piece (Turn: the true angle, the edge light, kept in
// the free area), the visitor figure in the world (Walk, 3D Helpers), the snapped corners, the snap celebration (Helpers.Celebrate: Full = Snap, Soft = Resnap), the bar (ButtonsWidth: its keys as laid out) and the Over box on the piece (a page's parts lent to it, U-MD11).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PlacingAidsView
    {
        public const string HostName = "placing-aids", PhoneIcon = TsIcons.TurnPhone;

        private readonly VisualElement _host = new() { name = HostName, pickingMode = PickingMode.Ignore };

        private readonly HelperHandle _frame, _arrow, _edge, _walk, _trail;

        public TsShowFrame Frame => _frame.Part<TsShowFrame>();
        public TsComet Arrow => _arrow.Part<TsComet>();
        public EdgeIndicatorView Edge => _edge.Part<EdgeIndicatorView>();
        public TsHelperFigure Figure => _walk.Body3D<TsHelperFigure>();
        public HelperHandle WalkHelper => _walk;
        public TsComet Trail => _trail.Part<TsComet>();
        public HelperHandle EdgeHelper => _edge;
        public const string CommandsName = "piece-commands";
        public TsCommandRows Commands { get; } = new() { name = CommandsName, Form = TsCommandRows.World };
        public const string OverName = "piece-over";
        public VisualElement Over { get; } = new() { name = OverName, pickingMode = PickingMode.Ignore };
        public const string PartyName = "placing-celebrate";
        public HelperHandle Party { get; private set; }
        public VisualElement Host => _host;
        public int Celebrations { get; private set; }
        public int SoftCelebrations { get; private set; }

        internal PlacingAidsView(VisualElement root, Transform world, int layer)
        {
            _host.StretchToParentSize();
            Commands.style.position = Position.Absolute;
            Commands.style.display = DisplayStyle.None;
            Over.style.position = Position.Absolute;
            Over.style.display = DisplayStyle.None;
            _trail = Helpers.Show(HelperKind.Trail, HelperTarget.On(_host, "piece-trail"), this);
            _frame = Helpers.Show(HelperKind.Target, HelperTarget.On(_host), this);
            _arrow = Helpers.Show(HelperKind.CarryArrow, HelperTarget.On(_host), this);
            _edge = Helpers.Show(HelperKind.Turn, HelperTarget.On(_host), this);
            _walk = Helpers.Show(HelperKind.Walk, new HelperTarget
            {
                Host = _host, Name = "Visitor figure", World = world, Layer = layer, Seat = (r, under) => WorldLayers.Seat(r, WorldLayerId.Helpers3D, under: under),
            }, this);
            _host.Add(Over);
            _host.Add(Commands);
            AttachTo(root);
        }

        public bool Attached => _host.panel != null;

        internal void AttachTo(VisualElement root)
        {
            if (root == null || _host.parent == root) return;
            root.Insert(0, _host);
        }

        internal void Show(PlacingShow show, Vector2[] spot, IReadOnlyList<Vector2> arrow, EdgeSide side, float deg, Rect piece, Rect area, IReadOnlyList<Rect> avoid)
        {
            if (show.Corners) Frame.Look = TsShowFrame.ShowLook;
            else if (show.Outline) Frame.Look = TsShowFrame.TargetLook;
            if ((show.Outline || show.Corners) && spot != null) Frame.SetQuad(spot);
            else Frame.Clear();
            if (show.Arrow && arrow != null && arrow.Count > 1) Arrow.Draw(arrow);
            else Arrow.Clear();
            bool on = show.Edge && side != EdgeSide.None;
            _edge.Move(new HelperTarget
            {
                Side = on ? side : EdgeSide.None, Deg = deg, Point = piece.center, Area = area, Avoid = WithOwnBar(avoid),
                Anchor = EdgeIndicatorView.Direction(deg).y > 0.3f ? WithBar(piece, Edge.ChevronSize * KitTheme.Number(BarRoomToken)) : piece, Chevron = 1f, Glow = 1f, Plate = 1f,
            });
        }

        public const string BarRoomToken = "--ts-cmp-edge-chevron-bar-room";

        internal void ShowWalk(HelperTarget figure)
        {
            figure.Host = _host;
            _walk.Move(figure);
        }

        public Rect? BarBox
        {
            get
            {
                var bar = Commands.layout;
                return Commands.resolvedStyle.display == DisplayStyle.Flex && !float.IsNaN(bar.height) && bar.height > 0f ? bar : (Rect?)null;
            }
        }

        private IReadOnlyList<Rect> WithOwnBar(IReadOnlyList<Rect> avoid)
        {
            var o = avoid != null ? new List<Rect>(avoid) : new List<Rect>();
            if (BarBox is Rect bar) o.Add(bar);
            return o;
        }

        private Rect WithBar(Rect piece, float disc)
        {
            if (BarBox is not Rect bar) return piece;
            float m = disc / 2f;
            return Rect.MinMaxRect(Mathf.Min(piece.xMin, bar.xMin - m), piece.yMin, Mathf.Max(piece.xMax, bar.xMax + m), Mathf.Max(piece.yMax, bar.yMax + m));
        }

        internal void Bar(Rect? at)
        {
            Commands.style.display = at.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!at.HasValue) return;
            Commands.style.left = at.Value.x;
            Commands.style.top = at.Value.y;
            Commands.style.width = at.Value.width;
        }

        internal void Cover(Rect? at)
        {
            bool on = at.HasValue && Over.childCount > 0;
            Over.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (!on) return;
            Over.style.left = at.Value.x;
            Over.style.top = at.Value.y;
            Over.style.width = at.Value.width;
            Over.style.height = at.Value.height;
        }

        public int Buttons
        {
            get
            {
                int n = 0;
                foreach (var c in Commands.Item.Children())
                    if (c.style.display != DisplayStyle.None && !c.ClassListContains(TsCommandRows.DroppedClass)) n++;
                return n;
            }
        }

        public float ButtonsWidth
        {
            get
            {
                float w = 0f;
                foreach (var c in Commands.Item.Children())
                {
                    if (c.style.display == DisplayStyle.None || c.resolvedStyle.display == DisplayStyle.None || float.IsNaN(c.layout.width)) continue;
                    w += c.layout.width + c.resolvedStyle.marginLeft + c.resolvedStyle.marginRight;
                }
                return w;
            }
        }

        internal void Celebrate(HelperTarget spot, SnapParty kind, bool party)
        {
            if (kind == SnapParty.None) return;
            bool soft = kind == SnapParty.Soft;
            if (soft) SoftCelebrations++;
            else Celebrations++;
            if (!party)
            {
                if (soft) UiCueService.Haptic(UiCueRule.Snapped, HapticKind.Light);
                else UiEffects.Feedback(_host, UiCueRule.Snapped);
                return;
            }
            Party?.Dispose();
            spot.Host = _host;
            spot.Name = PartyName;
            Party = Helpers.Celebrate(soft ? CelebrateKind.Resnap : CelebrateKind.Snap, spot, this);
        }

        internal void Dispose()
        {
            foreach (var h in new[] { _trail, _frame, _arrow, _edge, _walk, Party }) h?.Dispose();
            _host.RemoveFromHierarchy();
        }
    }
}
