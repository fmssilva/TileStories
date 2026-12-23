// A laid piece's screen aids: kit parts only, one set each.
// The target outline (TsShowFrame target), the arrow (TsComet Ribbon), the flight's trail (TsComet), the phone chevron glued to the piece (EdgeIndicatorView Icon + Anchor + Angle: the true angle, the glow ellipse, kept in the free area), the person chevron (Icon user, Pair: beside the phone's, else at the piece's side the hint names), the snapped corners, the celebration (Full; Soft: the corners flash + a light haptic, no sound) and the piece's bar (TsCommandRows world, Folded to its tab).
// WorldPiece drives it each frame (SnapAidRule decides what shows); it never decides itself. Its host sits in the world's own document under the screen UI (WorldLayer.WorldRoot); the block and the person chevron keep inside the free area, clear of the screen rows, Azu and the piece's own bar.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PlacingAidsView
    {
        public const string HostName = "placing-aids", PhoneIcon = "phone", WalkIcon = "user";

        private readonly VisualElement _host = new() { name = HostName, pickingMode = PickingMode.Ignore };
        private readonly VisualElement _party = new() { name = "placing-celebrate", pickingMode = PickingMode.Ignore };

        public TsShowFrame Frame { get; } = new();
        public TsComet Arrow { get; } = new() { Ribbon = true };
        public EdgeIndicatorView Edge { get; } = new() { Icon = PhoneIcon, Angle = true };
        public EdgeIndicatorView Walk { get; } = new() { name = "walk-indicator", Icon = WalkIcon, Pair = true };
        public TsComet Trail { get; } = new() { name = "piece-trail" };
        public TsCommandRows Commands { get; } = new() { name = "piece-commands", Form = TsCommandRows.World };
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
            _host.Add(Trail);
            _host.Add(Frame);
            _host.Add(Arrow);
            _host.Add(Edge);
            _host.Add(Walk);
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

        internal void Show(PlacingShow show, Vector2[] spot, IReadOnlyList<Vector2> arrow, EdgeSide side, float deg, Rect piece, Rect area, IReadOnlyList<Rect> avoid, float chevron, float glow, float plate)
        {
            if (show.Corners) Frame.Look = TsShowFrame.ShowLook;
            else if (show.Outline) Frame.Look = TsShowFrame.TargetLook;
            if ((show.Outline || show.Corners) && spot != null) Frame.SetQuad(spot);
            else Frame.Clear();
            if (show.Arrow && arrow != null && arrow.Count > 1) Arrow.Draw(arrow);
            else Arrow.Clear();
            Edge.Anchor = EdgeIndicatorView.Direction(deg).y > 0.3f ? WithBar(piece, Edge.ChevronSize * 1.4f) : piece;
            Edge.Area = area;
            Edge.Avoid = WithOwnBar(avoid);
            if (show.Edge && side != EdgeSide.None) Edge.ShowAngle(side, deg, piece.center, chevron, glow, plate);
            else Edge.Show(EdgeSide.None, Vector2.zero, 0, 0, false);
        }

        internal void ShowWalk(EdgeSide hint, Rect piece, Rect area, IReadOnlyList<Rect> avoid, float chevron)
        {
            Walk.Area = area;
            Walk.Avoid = WithOwnBar(avoid);
            var side = hint == EdgeSide.None ? EdgeSide.None : Edge.Side != EdgeSide.None ? Edge.Side : hint;
            if (side == EdgeSide.Bottom) piece = WithBar(piece, Walk.ChevronSize * 1.4f);
            Walk.Anchor = piece;
            Walk.Show(side, piece.center, chevron, 0f, false, 1f);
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
                var tick = UiCueRule.Decide(UiCueService.Settings, UiCueRule.Snapped, false, UiCueService.VibrationOn, null, HapticKind.Light);
                if (tick.Haptic != HapticKind.None) UiCueService.Haptics.Play(tick.Haptic, tick.Level * AppSettings.Service.Float(ServicesSettings.HapticStrength));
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

        internal void Dispose() => _host.RemoveFromHierarchy();
    }
}
