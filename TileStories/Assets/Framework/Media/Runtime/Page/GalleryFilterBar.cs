using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The gallery's one filter panel (md-22, MD-481; U-MD4b): the body under the page's top line, the line being the panel's head (the
    // page draws the panel's glass round both while it is open). Its rows are one SubRowView in the App tab's Sub-row default (MD-145:
    // never a second bar; MD-649: its one design, DC-82, never overridden here):
    //   - the kinds rail (GalleryFilterRule.Kinds, All first; All is the chosen one while no kind is; the place's highlight kind = CTA gold;
    //     a kind tapped again = All; MD-128/149/155); Fit = the kinds that fit whole and the next one half under the fade (SubRowFitRule,
    //     MD-322), measured once laid out;
    //   - the When block (MD-147/166/185): the era keys (PeriodBarRule.Eras), the points (PeriodBarRule.Points) with their dates under
    //     them, the chosen in accent; a point with a moment (MomentOf) wears the CTA gold and a chevron, and once chosen its second line
    //     shows the moment's zoom stops (open at once when the kit says Open: periods.inner_open);
    //   - the foot (MD-639): the order button stepping Story order -> Oldest first -> Newest first (MD-449), "N shown" and the close
    //     chevron (the Secondary chevron, MD-483).
    // A tap hands the next filter to Picked (the page filters and moves the wall's clock). Plain C#: the page adds Root.
    public sealed class GalleryFilterBar
    {
        public const string Block = "md-filters";

        public VisualElement Root { get; }
        public SubRowView Rows { get; private set; }
        public VisualElement Foot { get; }
        public TsButton Order { get; }
        public TsText Shown { get; }
        public TsChevron Close { get; }
        // The rail's kinds by index ("" = All), the When block's era keys and points by index
        public IReadOnlyList<string> KindKeys => _kinds;
        public IReadOnlyList<string> EraKeys => _eras;
        public IReadOnlyList<TimeStop> Points => _points;
        // The moment's zoom stops in the second line (empty while it is closed)
        public IReadOnlyList<Button> MomentStops => _momentStops;
        public (int Whole, bool Half) Fit { get; private set; }

        public event Action<GalleryFilter> Picked;
        public event Action Closed;

        private readonly List<string> _kinds = new();
        private readonly List<string> _eras = new();
        private readonly List<TimeStop> _points = new();
        private readonly List<Button> _momentStops = new();
        private GalleryFilter _filter = new();

        public GalleryFilterBar()
        {
            Root = new VisualElement { name = Block };
            Root.AddToClassList(Block);
            Foot = new VisualElement { name = "foot" };
            Foot.AddToClassList(Block + "__foot");
            Order = new TsButton("", "outline", "s", StepOrder) { name = "order", Icon = "lines" };
            Order.AddToClassList(Block + "__order");
            Shown = new TsText("", "caption") { name = "shown", pickingMode = PickingMode.Ignore };
            Shown.AddToClassList(Block + "__shown");
            Close = new TsChevron(TsChevron.Up, TsChevron.Secondary, () => Closed?.Invoke()) { name = "close" };
            Close.AddToClassList(Block + "__close");
            Foot.Add(Order);
            Foot.Add(Shown);
            Foot.Add(Close);
            Root.Add(Foot);
        }

        // Draw the panel for `set` under `filter`: `ctaKind` the place's highlight kind, `shown` the filtered count
        public void Show(MediaSet set, GalleryFilter filter, TimeRule time, IReadOnlyList<string> kindsOrder, string ctaKind, int shown, bool innerOpen)
        {
            _filter = filter ?? new GalleryFilter();
            Rows?.RemoveFromHierarchy();
            _kinds.Clear();
            _eras.Clear();
            _points.Clear();
            _momentStops.Clear();
            Rows = new SubRowView { Alone = true, Shown = true, Head = true, name = "rows" };
            Rows.AddToClassList(Block + "__rows");
            Root.Insert(0, Rows);
            string lang = AppWords.Language, audience = AppWords.Audience;

            AddKind("", AppWords.Get("md_gal_all"), "grid");
            foreach (var (kind, _) in GalleryFilterRule.Kinds(set, kindsOrder)) AddKind(kind, AppWords.Get("md_rail_" + kind), RailIcon(kind));
            int chosenKind = _kinds.IndexOf(_filter.Kind ?? "");
            Rows.ChosenKind = chosenKind < 0 ? 0 : chosenKind;
            int cta = string.IsNullOrEmpty(ctaKind) ? -1 : _kinds.IndexOf(ctaKind);
            if (cta > 0) Rows.Kinds[cta].Cta = true;

            foreach (var era in PeriodBarRule.Eras(set, time))
            {
                string key = era.key;
                _eras.Add(key);
                Rows.AddPeriodKey(EraRule.ShortName(era, lang), () => Pick(PeriodBarRule.Tap(_filter, PeriodBarRule.Era(key))));
            }
            Rows.ChosenKey = _filter.Period != null && !string.IsNullOrEmpty(_filter.Period.era) ? _eras.IndexOf(_filter.Period.era) : -1;

            string axis = time?.YearsId ?? "";
            string chosenStop = _filter.Period != null && string.IsNullOrEmpty(_filter.Period.era) && string.IsNullOrEmpty(_filter.Period.zoom)
                ? _filter.Period.stops?.FirstOrDefault() ?? "" : "";
            TimeHighlight chosenMoment = null;
            TimeStop momentStop = null;
            int momentDot = -1;
            foreach (var stop in PeriodBarRule.Points(set, time, audience, Length()))
            {
                var moment = PeriodBarRule.MomentOf(stop, time);
                string id = stop.id;
                _points.Add(stop);
                string words = time != null ? TimeControlRule.TickWord(time, stop, lang, audience) : stop.date;
                var dot = Rows.AddPeriodDot(words, () => Pick(PeriodBarRule.Tap(_filter, PeriodBarRule.Stop(axis, id))));
                if (moment == null) continue;
                if (momentDot < 0) momentDot = _points.Count - 1;
                dot.AddToClassList(Block + "__stop--inner");
                bool open = id == chosenStop || MomentChosen(moment);
                dot.EnableInClassList(Block + "__stop--open", open);
                if (open) { chosenMoment = moment; momentStop = stop; }
            }
            Rows.MomentDot = momentDot;
            int chosenDot = _points.FindIndex(s => s.id == chosenStop);
            if (chosenDot < 0 && chosenMoment != null) chosenDot = _points.IndexOf(momentStop);
            Rows.ChosenDot = chosenDot;
            if (chosenMoment != null || (innerOpen && momentDot >= 0)) AddMoment(set, time, chosenMoment ?? PeriodBarRule.MomentOf(_points[momentDot], time),
                momentStop ?? _points[momentDot], axis, lang, audience);

            Order.Words = AppWords.Get("md_order_" + _filter.Order);
            Shown.text = string.Format(AppWords.Get("md_gal_shown"), shown);
            Rows.RegisterCallback<GeometryChangedEvent>(MeasureFit);
        }

        private bool MomentChosen(TimeHighlight moment) => _filter.Period != null && _filter.Period.zoom == moment.id;

        // The moment's second line: its day and count, its zoom stops as discs (the chosen in accent)
        private void AddMoment(MediaSet set, TimeRule time, TimeHighlight moment, TimeStop stop, string axis, string lang, string audience)
        {
            var stops = moment?.zoom?.stops;
            if (stops == null || stops.Count == 0) return;
            int count = (set?.Items ?? new List<MediaRecord>()).Count(r => r != null && GalleryFilterRule.Fits(r, PeriodBarRule.Stop(axis, stop.id), time));
            string day = TimeWords.Ui(stops[0].day, lang);
            var body = Rows.AddInner(string.Format(AppWords.Get("md_count"), day.Length > 0 ? day : TimeWords.Name(moment.name, lang, audience), count));
            body.AddToClassList(Block + "__moment");
            string chosen = MomentChosen(moment) ? _filter.Period.stops?.FirstOrDefault() ?? "" : "";
            foreach (var z in stops)
            {
                string id = z.id;
                var dot = new Button(() => Pick(PeriodBarRule.Tap(_filter, PeriodBarRule.Moment(moment.id, id)))) { name = "moment-" + id };
                dot.RemoveFromClassList(Button.ussClassName);
                dot.AddToClassList(SubRowView.Block + "__stop");
                dot.EnableInClassList(SubRowView.Block + "__stop--on", id == chosen);
                var disc = new VisualElement { pickingMode = PickingMode.Ignore };
                disc.AddToClassList(SubRowView.Block + "__dot");
                disc.Add(new TsRing());
                dot.Add(disc);
                var label = new Label(TimeWords.Ui(z.at, lang)) { pickingMode = PickingMode.Ignore };
                label.AddToClassList(SubRowView.Block + "__stop-words");
                dot.Add(label);
                body.Add(dot);
                _momentStops.Add(dot);
            }
        }

        private void AddKind(string kind, string words, string icon)
        {
            _kinds.Add(kind);
            Rows.AddKind(words, icon, () => Pick(new GalleryFilter { Kind = _filter.Kind == kind ? "" : kind, Period = _filter.Period, Order = _filter.Order }));
        }

        private void StepOrder()
        {
            string next = _filter.Order == GalleryFilterRule.Story ? GalleryFilterRule.Oldest
                : _filter.Order == GalleryFilterRule.Oldest ? GalleryFilterRule.Newest : GalleryFilterRule.Story;
            Pick(new GalleryFilter { Kind = _filter.Kind, Period = _filter.Period, Order = next });
        }

        private void Pick(GalleryFilter next) => Picked?.Invoke(next);

        // The rail's fit from its kinds' widths (MD-322): logged once laid out
        private void MeasureFit(GeometryChangedEvent e)
        {
            var kinds = Rows?.Kinds;
            if (kinds == null || kinds.Count < 2 || kinds[0].parent == null) return;
            float width = kinds[0].parent.parent?.contentRect.width ?? kinds[0].parent.contentRect.width;
            if (float.IsNaN(width) || width <= 0f || kinds.Any(k => float.IsNaN(k.layout.width))) return;
            float gap = Mathf.Max(0f, kinds[1].layout.xMin - kinds[0].layout.xMax);
            var widths = kinds.Select(k => k.layout.width).ToList();
            var fit = SubRowFitRule.Fits(widths, width, gap);
            if (fit == Fit) return;
            Fit = fit;
            Debug.Log("[U-MD4b] rail fit: " + widths.Count + " kinds [" + string.Join(", ", widths.Select(w => w.ToString("0"))) + "] gap " + gap.ToString("0")
                + " in " + width.ToString("0") + " -> whole " + fit.Whole + ", half " + fit.Half);
        }

        private static string Length() => AppProfile.Service != null ? AppProfile.Service.Resolved.Options.Length ?? "" : "";

        public static string RailIcon(string kind) => kind switch
        {
            MediaRecordKinds.Picture => "image",
            MediaRecordKinds.Audio => "headphones",
            _ => MediaTileView.IconOf(kind) is { Length: > 0 } icon ? icon : "image",
        };
    }
}
