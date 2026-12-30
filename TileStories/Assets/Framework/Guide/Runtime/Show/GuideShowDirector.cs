using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Guide
{
    // Plays a show the visitor's way (DC-164, DC-179; dc3 DC5 §7): the way ShowPathRule gives, step by step with the App tab's demo hand
    // (TsDemoHand), then the target shown. A tap step: the hand glides in (0.62 s), presses (0.12 s), the ring, the visitor's own tap on
    // the real control 0.14 s later (Reach.Go: the same event a finger fires), the lift; a scroll: the card's reading jump timed by its
    // distance, the pill showing the way; a long way's middle: done at once under a veil with the path's label; 0.25 s between steps, each
    // waiting for its landing (what comes next stands still on the screen). Reduce Motion (the motion kind "hand" off): no glide, no
    // trail: the ring and the tap per step. The hand Off (guide.json focus.hand): 0.2 s, then the tap alone.
    // The visitor wins (DC-179, DC-199): a real press anywhere on the screen jumps to the end (the steps left done at once, the target
    // shown, the hand gone); a press where Stops says (the guide's Mini's Up) stops instead. The hand's own presses never count (Sending).
    // Plain C#, owned by the guide's host (GuideTourHost.Shows), ticked by it every frame.
    public sealed class GuideShowDirector
    {
        public enum Phase { Idle, Wait, Glide, Press, Up, Lift, Land, Fade, Between }

        public Func<bool> HandOn { get; set; } = () => true;
        public Func<MotionForm> HandMotion { get; set; } = () => MotionForm.Play;
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;
        // A visitor's press on this element stops the show (back to the chat) instead of jumping to its end
        public Func<VisualElement, bool> Stops { get; set; } = _ => false;
        // The boxes of the words being read (the hand comes from the side that covers none)
        public Func<IReadOnlyList<Rect>> Words { get; set; } = () => null;

        public bool Playing => _steps != null;
        public Phase Now { get; private set; } = Phase.Idle;
        // Seconds since the phase began
        public float PhaseTime => Clock() - _t0;
        public IReadOnlyList<ShowPathRule.Step> Steps => _steps ?? (IReadOnlyList<ShowPathRule.Step>)Array.Empty<ShowPathRule.Step>();
        public int Index { get; private set; } = -1;
        // True while the hand sends its own events (never the visitor's)
        public bool Sending { get; private set; }
        public TsDemoHand Hand { get; private set; }
        // What the last show did, in order ("tap BarItem stories", "scroll b_gal", "fade Media › Gallery", "skip", "show", "stop")
        public List<string> Log { get; } = new List<string>();

        // A show's end: true = the target shown, false = stopped
        public event Action<bool> Ended;

        public const float LandMaxS = 1.6f, LandMinS = 0.1f, LinkLandMinS = 0.45f;
        // A scroll shorter than this shows no pill
        public static float PillFrom => KitTheme.Number("--ts-cmp-guide-pill-from");

        private List<ShowPathRule.Step> _steps;
        private ShowNode _leaf;
        private string _says = "";
        private bool _showIt = true;
        private float _t0;
        private bool _acted;
        private DemoHandRule.Start _from;
        private Vector2 _tip;
        private readonly List<(Vector2 at, float t)> _trail = new List<(Vector2, float)>();
        private Rect? _lastRect;
        private int _still;
        private VisualElement _listening;

        // Play the way from `here` to `target` (both resolved, root first) and show the target with `says`; a show playing is ended
        // first (the new one wins). False when there is no target
        // `showIt` false: the way alone, the target left as it lands (a tour's step: its own words and light follow)
        public bool Play(IReadOnlyList<ShowNode> here, IReadOnlyList<ShowNode> target, string says, bool showIt = true)
        {
            if (target == null || target.Count == 0) return false;
            if (Playing) Finish(false, "replaced");
            Log.Clear();
            _steps = ShowPathRule.Way(here, target);
            _leaf = target[target.Count - 1];
            _says = says ?? "";
            _showIt = showIt;
            Index = -1;
            // - the pages the hand opens until the end are one landing line on the app's path (NB-67, MD-551)
            ScreenRouter.Current?.BeginGuide();
            Next();
            return true;
        }

        // The visitor's press: the steps left done at once, the target shown
        public void SkipToEnd()
        {
            if (!Playing) return;
            Log.Add("skip");
            Hand?.Off();
            for (int i = Mathf.Max(0, Index); i < _steps.Count; i++)
            {
                if (i == Index && _acted) continue;
                var s = _steps[i];
                if (s.Kind == ShowPathRule.StepKind.Fade) foreach (var n in s.Middle) Go(n, true);
                else Go(s.Node, true);
            }
            ShowLeaf();
        }

        // Stop where it is (the Mini's Up: back to the chat); the target is not shown
        public void Stop()
        {
            if (Playing) Finish(false, "stop");
        }

        public void Tick()
        {
            if (!Playing) return;
            float now = Clock();
            Hand?.Tick(now);
            // - over whatever the screen added since (the card rising, a page opening)
            if (Hand?.parent != null && Hand.parent.IndexOf(Hand) != Hand.parent.childCount - 1) Hand.BringToFront();
            float t = now - _t0;
            var step = Index >= 0 && Index < _steps.Count ? _steps[Index] : null;
            switch (Now)
            {
                case Phase.Wait:
                    if (t >= DemoHandRule.HandOffS) Act(step);
                    break;
                case Phase.Glide:
                {
                    float u = Mathf.Clamp01(t / DemoHandRule.GlideS);
                    var at = DemoHandRule.Glide(_from.From, _tip, u);
                    Hand.PutHand(at, _from.Turn, 1f, DemoHandRule.GlideOpacity(u));
                    _trail.Add((at, now));
                    _trail.RemoveAll(p => now - p.t > DemoHandRule.TrailS);
                    Hand.Trail(_trail[0].at, at);
                    if (u >= 1f) { Hand.Trail(_tip, _tip); Enter(Phase.Press); }
                    break;
                }
                case Phase.Press:
                {
                    float u = Mathf.Clamp01(t / DemoHandRule.PressS);
                    Hand.PutHand(_tip, _from.Turn, DemoHandRule.PressScaleAt(u), DemoHandRule.MaxOpacity);
                    if (u >= 1f) { Hand.Ripple(_tip, now); Enter(Phase.Up); }
                    break;
                }
                case Phase.Up:
                    if (t >= DemoHandRule.UpS) Act(step);
                    break;
                case Phase.Lift:
                {
                    float u = Mathf.Clamp01((t - DemoHandRule.WaitS) / DemoHandRule.LiftS);
                    if (Hand != null && Hand.HandShown || u <= 0f)
                        Hand?.PutHand(DemoHandRule.Lift(_from.From, _tip, u), _from.Turn, DemoHandRule.PressScale + (1f - DemoHandRule.PressScale) * u,
                            DemoHandRule.LiftOpacity(u));
                    if (u >= 1f) { Hand?.HideHand(); Enter(Phase.Land); }
                    break;
                }
                case Phase.Fade:
                {
                    float u = Mathf.Clamp01(t / ShowPathRule.FadeS);
                    Hand?.Fade(step.Label, u < 0.3f ? u / 0.3f : u > 0.75f ? (1f - u) / 0.25f : 1f);
                    if (!_acted && u >= 0.3f)
                    {
                        _acted = true;
                        foreach (var n in step.Middle) Go(n, true);
                    }
                    if (u >= 1f) { Hand?.Fade("", 0f); Enter(Phase.Land); }
                    break;
                }
                case Phase.Land:
                {
                    var r = NextRect();
                    bool same = r.HasValue && _lastRect.HasValue && Vector2.Distance(r.Value.position, _lastRect.Value.position) < 0.5f
                        && Mathf.Abs(r.Value.height - _lastRect.Value.height) < 0.5f;
                    _still = same ? _still + 1 : 0;
                    _lastRect = r;
                    float min = step != null && step.Reach == ReachKind.Link ? LinkLandMinS : LandMinS;
                    if (t >= min && _still >= 3 || t >= LandMaxS)
                    {
                        Hand?.HidePill();
                        // - the last step landed: the target at once (no pause before the show)
                        if (Index + 1 >= _steps.Count) Next();
                        else Enter(Phase.Between);
                    }
                    break;
                }
                case Phase.Between:
                    if (t >= DemoHandRule.BetweenS) Next();
                    break;
            }
        }

        // ---- the steps ----

        private void Next()
        {
            Index++;
            _acted = false;
            if (Index >= _steps.Count) { ShowLeaf(); return; }
            var step = _steps[Index];
            if (step.Kind == ShowPathRule.StepKind.Fade)
            {
                Mount(Control(step.Middle.Count > 0 ? step.Middle[0] : null) ?? _leaf.Reach.Control());
                Log.Add("fade " + step.Label);
                Enter(Phase.Fade);
                return;
            }
            var control = Control(step.Node);
            Mount(control);
            if (!Taps(step.Reach) || control == null) { Act(step); return; }
            if (!HandOn()) { Enter(Phase.Wait); return; }
            var tip = Hand.Here(TsDemoHand.TapPoint(control));
            if (HandMotion() != MotionForm.Play)
            {
                // - Reduce Motion: no glide, no trail: the ring, then the tap
                _tip = tip;
                Hand.Ripple(tip, Clock());
                Enter(Phase.Up);
                return;
            }
            _tip = tip;
            _from = DemoHandRule.Approach(tip, Hand.contentRect, WordsHere());
            _trail.Clear();
            Enter(Phase.Glide);
        }

        // The step's real action (Reach.Go), then its lift or its landing
        private void Act(ShowPathRule.Step step)
        {
            if (step == null) { Next(); return; }
            _acted = true;
            if (step.Reach == ReachKind.Scroll) Pill(step.Node);
            Log.Add((Taps(step.Reach) ? "tap " : "") + step.Reach + " " + step.Node.Id);
            Go(step.Node);
            Enter(Hand != null && Hand.HandShown ? Phase.Lift : Phase.Land);
        }

        private bool Go(ShowNode node, bool atOnce = false)
        {
            if (node == null) return false;
            Sending = true;
            try { return atOnce ? node.Reach.GoAtOnce() : node.Reach.Go(); }
            finally { Sending = false; }
        }

        private void ShowLeaf()
        {
            var leaf = _leaf;
            string says = _says;
            Log.Add("show");
            Hand?.Off();
            if (_showIt) leaf?.Show(says);
            Finish(true, null);
        }

        private void Finish(bool shown, string why)
        {
            if (why != null) Log.Add(why);
            Hand?.Off();
            _listening?.UnregisterCallback<PointerDownEvent>(OnVisitorPress, TrickleDown.TrickleDown);
            _listening = null;
            _steps = null;
            _leaf = null;
            Index = -1;
            Now = Phase.Idle;
            ScreenRouter.Current?.EndGuide();
            Ended?.Invoke(shown);
        }

        private void Enter(Phase phase)
        {
            Now = phase;
            _t0 = Clock();
            if (phase == Phase.Land) { _lastRect = null; _still = 0; }
        }

        // The hand's layer on the screen the control is on, and the visitor's presses listened to there
        private void Mount(VisualElement control)
        {
            var layer = TsDemoHand.On(control);
            if (layer == null) return;
            Hand = layer;
            var root = layer.panel?.visualTree;
            if (root == null || root == _listening) return;
            _listening?.UnregisterCallback<PointerDownEvent>(OnVisitorPress, TrickleDown.TrickleDown);
            _listening = root;
            root.RegisterCallback<PointerDownEvent>(OnVisitorPress, TrickleDown.TrickleDown);
        }

        private void OnVisitorPress(PointerDownEvent e)
        {
            if (Sending || !Playing) return;
            if (Stops(e.target as VisualElement)) Stop();
            else SkipToEnd();
        }

        // The scroll's pill in the view that scrolls, the way the page moves
        private void Pill(ShowNode node)
        {
            var slot = Control(node);
            if (Hand == null || slot == null || !HandOn()) return;
            var view = slot.GetFirstAncestorOfType<ScrollView>();
            var area = view != null ? view.contentViewport.worldBound : Hand.worldBound;
            // - already where it lands (a bar's tap brought it): nothing moves, no pill
            if (Mathf.Abs(slot.worldBound.yMin - area.yMin) < PillFrom) return;
            Hand.ShowPill(new Rect(Hand.Here(area.position), area.size), slot.worldBound.yMin > area.yMin);
        }

        // Where the next thing stands (the next step's control, else the target's rect): its landing is when it holds still
        private Rect? NextRect()
        {
            int next = Index + 1;
            if (next < _steps.Count)
            {
                var s = _steps[next];
                var c = Control(s.Kind == ShowPathRule.StepKind.Fade ? (s.Middle.Count > 0 ? s.Middle[0] : null) : s.Node);
                if (c != null) return c.worldBound;
            }
            return _leaf?.Rect();
        }

        private IReadOnlyList<Rect> WordsHere()
        {
            var words = Words?.Invoke();
            if (words == null || Hand == null) return words;
            var list = new List<Rect>();
            foreach (var w in words) list.Add(new Rect(Hand.Here(w.position), w.size));
            return list;
        }

        private static VisualElement Control(ShowNode node)
        {
            var c = node?.Reach.Control();
            return c != null && c.panel != null && c.worldBound.width > 0f && !float.IsNaN(c.worldBound.x) ? c : null;
        }

        // The reaches the hand taps (a scroll, a sheet stop or a move in the world are the app's own motion)
        public static bool Taps(ReachKind kind) =>
            kind == ReachKind.BarItem || kind == ReachKind.SubRow || kind == ReachKind.Link || kind == ReachKind.Tab || kind == ReachKind.Marker;
    }
}
