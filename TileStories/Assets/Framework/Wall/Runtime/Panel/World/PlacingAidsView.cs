// A laid piece's screen aids, asked of Helpers.Show, one set a piece.
// The target outline (Target), the carry arrow (CarryArrow), the flight's trail (Trail), the phone's light run glued to the piece (Turn: the true angle, the
// edge light, kept in the free area), the person's run (Walk, beside the phone's), the snapped corners, the celebration and the piece's bar (TsCommandRows world).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PlacingAidsView
    {
        public const string HostName = "placing-aids", PhoneIcon = TsIcons.TurnPhone, WalkIcon = TsIcons.You;

        private readonly VisualElement _host = new() { name = HostName, pickingMode = PickingMode.Ignore };
        private readonly VisualElement _party = new() { name = "placing-celebrate", pickingMode = PickingMode.Ignore };

        private readonly HelperHandle _frame, _arrow, _edge, _walk, _trail;

        public TsShowFrame Frame => _frame.Part<TsShowFrame>();
        public TsComet Arrow => _arrow.Part<TsComet>();
        public EdgeIndicatorView Edge => _edge.Part<EdgeIndicatorView>();
        public EdgeIndicatorView Walk => _walk.Part<EdgeIndicatorView>();
        public TsComet Trail => _trail.Part<TsComet>();
        public HelperHandle EdgeHelper => _edge;
        public const string CommandsName = "piece-commands";
        public TsCommandRows Commands { get; } = new() { name = CommandsName, Form = TsCommandRows.World };
        public VisualElement Party => _party;
        public VisualElement Host => _host;
        public int Celebrations { get; private set; }
        public int SoftCelebrations { get; private set; }

        internal PlacingAidsView(VisualElement root)
        {
            _host.StretchToParentSize();
            _party.style.position = Position.Absolute;
            Commands.style.position = Position.Absolute;
            Commands.style.display = DisplayStyle.None;
            _trail = Helpers.Show(HelperKind.Trail, HelperTarget.On(_host, "piece-trail"), this);
            _frame = Helpers.Show(HelperKind.Target, HelperTarget.On(_host), this);
            _arrow = Helpers.Show(HelperKind.CarryArrow, HelperTarget.On(_host), this);
            _edge = Helpers.Show(HelperKind.Turn, HelperTarget.On(_host), this);
            _walk = Helpers.Show(HelperKind.Walk, HelperTarget.On(_host, "walk-indicator"), this);
            Walk.Lead = Edge;
            _host.Add(_party);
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
                Anchor = EdgeIndicatorView.Direction(deg).y > 0.3f ? WithBar(piece, Edge.ChevronSize * 1.4f) : piece, Chevron = 1f, Glow = 1f, Plate = 1f,
            });
        }

        internal void ShowWalk(EdgeSide hint, Rect piece, Rect area, IReadOnlyList<Rect> avoid)
        {
            var side = hint == EdgeSide.None ? EdgeSide.None : Edge.Side != EdgeSide.None ? Edge.Side : hint;
            if (side == EdgeSide.Bottom) piece = WithBar(piece, Walk.ChevronSize * 1.4f);
            _walk.Move(new HelperTarget { Side = side, Point = piece.center, Area = area, Avoid = WithOwnBar(avoid), Anchor = piece, Chevron = 1f, Plate = 1f });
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

        public int Buttons
        {
            get
            {
                int n = 0;
                foreach (var c in Commands.Item.Children())
                    if (c.style.display != DisplayStyle.None) n++;
                return n;
            }
        }

        internal void Celebrate(Rect spot, SnapParty kind, bool party)
        {
            if (kind == SnapParty.None) return;
            if (kind == SnapParty.Soft)
            {
                SoftCelebrations++;
                UiEffects.Attention(Frame);
                UiCueService.Haptic(UiCueRule.Snapped, HapticKind.Light);
                return;
            }
            Celebrations++;
            _party.style.left = spot.x;
            _party.style.top = spot.y;
            _party.style.width = spot.width;
            _party.style.height = spot.height;
            if (party) UiEffects.Play(_party, EffectRoles.Celebrate);
            else UiEffects.Feedback(_party, UiCueRule.Snapped);
        }

        internal void Dispose()
        {
            foreach (var h in new[] { _trail, _frame, _arrow, _edge, _walk }) h.Dispose();
            _host.RemoveFromHierarchy();
        }
    }
}
