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
    //   - Titled sections (1.2.12 Filter bar look, MD-150/682): the titles Kind / When / Order over the rail, the When block and the foot,
    //     nothing else changes (the order stays one button in the foot, MD-639); the era keys' layout = 1.2.12 Periods look (header: each
    //     key over its own points, md-22; tabs);
    //   - the foot (MD-639): the order button stepping Story order -> Oldest first -> Newest first (MD-449), "N shown" and the close
    //     chevron (the Primary chevron: it closes a panel, MD-483, MD-392); the order button the kit's outline pill (md-22, AT-105).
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
        private readonly List<TsText> _titles = new();
        public IReadOnlyList<TsText> Titles => _titles;
        private GalleryFilter _filter = new();

        public GalleryFilterBar()
        {
            Root = new VisualElement { name = Block };
            Root.AddToClassList(Block);
            Foot = new VisualElement { name = "foot" };
            Foot.AddToClassList(Block + "__foot");
            Order = new TsButton("", "outline", "s", StepOrder) { name = "order", Icon = "order" };
            Order.AddToClassList(Block + "__order");
            Shown = new TsText("", "caption") { name = "shown", pickingMode = PickingMode.Ignore };
            Shown.AddToClassList(Block + "__shown");
            Close = new TsChevron(TsChevron.Up, TsChevron.Primary, () => Closed?.Invoke()) { name = "close" };
            Close.AddToClassList(Block + "__close");
            Foot.Add(Order);
            Foot.Add(Shown);
            Foot.Add(Close);
            Root.Add(Foot);
        }

        // Draw the panel for `set` under `filter`: `ctaKind` the place's highlight kind, `shown` the filtered count
        // `look`: the Filter bar look (subrow, titled: MD-682 the titles Kind / When / Order only); `periodsLook`: header (each era key
        // over its own points, md-22) or tabs
        public void Show(MediaSet set, GalleryFilter filter, TimeRule time, IReadOnlyList<string> kindsOrder, string ctaKind, int shown, bool innerOpen,
            string look = MediaKitDefaults.FilterBarLook, string periodsLook = MediaKitDefaults.PeriodsLook)
        {
            _filter = filter ?? new GalleryFilter();
            Rows?.RemoveFromHierarchy();
            foreach (var title in _titles) title.RemoveFromHierarchy();
            _titles.Clear();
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
            Rows.UseKeyLayout(periodsLook);
            for (int e = 0; e < _eras.Count; e++)
            {
                var era = PeriodBarRule.Era(_eras[e]);
                Rows.SpanKey(e, _points.Count(p => (set?.Items ?? new List<MediaRecord>()).Any(r => r != null
                    && GalleryFilterRule.Fits(r, era, time) && GalleryFilterRule.Fits(r, PeriodBarRule.Stop(axis, p.id), time))));
            }
            Rows.MomentDot = momentDot;
            int chosenDot = _points.FindIndex(s => s.id == chosenStop);
            if (chosenDot < 0 && chosenMoment != null) chosenDot = _points.IndexOf(momentStop);
            Rows.ChosenDot = chosenDot;
            if (chosenMoment != null || (innerOpen && momentDot >= 0)) AddMoment(set, time, chosenMoment ?? PeriodBarRule.MomentOf(_points[momentDot], time),
                momentStop ?? _points[momentDot], axis, lang, audience);

            if (look == "titled")
            {
                Title(Rows.SecondRow, 0, "md_gal_title_kind");
                Title(Rows.SecondRow, Rows.SecondRow.IndexOf(Rows.Periods), "md_gal_title_when");
                Title(Root, Root.IndexOf(Foot), "md_gal_title_order");
            }
            Order.Words = AppWords.Get("md_order_" + _filter.Order);
            Shown.text = string.Format(AppWords.Get("md_gal_shown"), shown);
            Rows.RegisterCallback<GeometryChangedEvent>(MeasureFit);
        }

        private void Title(VisualElement into, int at, string key)
        {
            var title = new TsText(AppWords.Get(key), "eyebrow") { name = key, pickingMode = PickingMode.Ignore };
            title.AddToClassList(Block + "__title");
            into.Insert(at < 0 ? 0 : at, title);
            _titles.Add(title);
        }

        private bool MomentChosen(TimeHighlight moment) => _filter.Period != null && _filter.Period.zoom == moment.id;

        // The moment's second line: its day and count, its zoom stops as discs on their track (the chosen in accent; SubRowView.AddInnerDot)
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
                var dot = Rows.AddInnerDot(body, TimeWords.Ui(z.at, lang), id == chosen, () => Pick(PeriodBarRule.Tap(_filter, PeriodBarRule.Moment(moment.id, id))));
                dot.name = "moment-" + id;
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
            if (DevLog.IsOn(LogDomain.Card))
                DevLog.Detail(LogDomain.Card, "[Media] rail fit: " + widths.Count + " kinds [" + string.Join(", ", widths.Select(w => w.ToString("0"))) + "] gap " + gap.ToString("0")
                    + " in " + width.ToString("0") + " -> whole " + fit.Whole + ", half " + fit.Half);
        }

        private static string Length() => AppProfile.Service != null ? AppProfile.Service.Resolved.Options.Length ?? "" : "";

        public static string RailIcon(string kind) => kind switch
        {
            MediaRecordKinds.Picture => "image",
            _ => MediaTileView.MarkOf(kind) is { Length: > 0 } icon ? icon : "image",
        };
    }
}
