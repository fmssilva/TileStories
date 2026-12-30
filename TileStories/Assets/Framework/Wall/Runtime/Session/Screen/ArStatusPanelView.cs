// Out of the AR button: notice, mark, question, found or status panel.
// The question (U-WC2-8d): eyebrow, the action as its message, Continue as you are then Continue on screen, stacked soft; Found: Status ok with OK, no close.
using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class ArStatusPanelView
    {
        public const string PopClass = "ar-pop", PanelClass = "ar-panel", HeadClass = "ar-panel__head", CloseKey = "x";

        public VisualElement Root { get; } = new VisualElement { name = "ar-pop" };
        public TsNotice Notice { get; private set; }
        public TsPanel Panel { get; private set; }
        public event Action<string> Acted;

        public ArStatusPanelView()
        {
            Root.AddToClassList(PopClass);
            Root.pickingMode = PickingMode.Ignore;
        }

        public void ShowNotice(ArNotice n, bool pick)
        {
            Clear();
            Notice = new TsNotice(AppWords.Get(n.Title), "system", n.Ok ? "ok" : n.Warn ? "warn" : "info") { name = "ar-notice", Icon = n.Icon, Compact = n.Form == ArStatusRule.Mark };
            if (n.Eyebrow != "") Notice.Eyebrow = AppWords.Get(n.Eyebrow);
            if (n.Line != "") Notice.Sub = AppWords.Get(n.Line);
            if (n.Action == ArStatusRule.ActOk) Act(Notice.AddAction(AppWords.Get("ar_found_ok"), null), ArStatusRule.ActOk);
            if (n.Action == ArStatusRule.ActCamera) Act(Notice.AddAction(AppWords.Get("ar_nocam_on"), null), ArStatusRule.ActCamera);
            if (n.Action == ArStatusRule.ActLive) Act(Notice.AddAction(AppWords.Get("ar_back_on"), null), ArStatusRule.ActLive);
            if (pick)
            {
                Act(Notice.AddAction(AppWords.Get("ar_use_photo"), null), ArStatusRule.ActPhoto);
                Act(Notice.AddAction(AppWords.Get("ar_keep"), null), ArStatusRule.ActKeep);
            }
            if (n.Ask)
            {
                Act(Notice.AddAction(AppWords.Get("off_wall_continue"), null), ArStatusRule.ActContinue).Icon = TsIcons.Check;
                Act(Notice.AddAction(AppWords.Get("off_wall_screen"), null), ArStatusRule.ActScreen).Icon = TsIcons.ToScreen;
                Notice.Column = true;
            }
            else if (n.Form == ArStatusRule.Notice && !n.Ok)
            {
                Notice.Closed = () => Acted?.Invoke(CloseKey);
                Notice.CloseButton.name = "ar-close";
                Notice.CloseButton.tooltip = AppWords.Get("ar_close");
            }
            Root.Add(Notice);
        }

        public void ShowPanel(ArStatusPanel p)
        {
            Clear();
            Panel = new TsPanel() { name = "ar-panel" };
            Panel.AddToClassList(PanelClass);
            var head = new VisualElement { name = "ar-panel-head" };
            head.AddToClassList(HeadClass);
            head.style.flexDirection = FlexDirection.Row;
            head.style.alignItems = Align.Center;
            var badge = new TsStatusDot("disc") { name = "ar-panel-badge", Icon = TsIcons.Ar };
            badge.Add(new TsStatusDot { Status = p.Dot, Corner = true });
            head.Add(badge);
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.Add(new TsText(AppWords.Get("ar_panel_title"), "eyebrow") { name = "ar-panel-title", pickingMode = PickingMode.Ignore });
            words.Add(new TsText(Capital(AppWords.Get(p.State)), "heading") { name = "ar-panel-state", pickingMode = PickingMode.Ignore });
            words.Add(new TsText(AppWords.Get(p.Do), "caption") { name = "ar-panel-do", pickingMode = PickingMode.Ignore });
            head.Add(words);
            head.Add(Close());
            Panel.Add(head);
            var rows = new TsList { name = "ar-panel-rows" };
            foreach (var r in p.Rows) rows.Add(Row(r, false));
            foreach (var a in p.Actions) rows.Add(Row(a, true));
            if (p.Rows.Count + p.Actions.Count > 0) Panel.Add(rows);
            Root.Add(Panel);
        }

        public void Clear()
        {
            Root.Clear();
            Notice = null;
            Panel = null;
        }

        private TsListRow Row(ArPanelRow r, bool action)
        {
            var row = new TsListRow(AppWords.Get(r.Title), "", r.Icon) { name = "ar-row-" + (r.Key != "" ? r.Key : r.Title) };
            if (r.Value != "")
            {
                var value = new TsText(string.Join(" \u00b7 ", Array.ConvertAll(r.Value.Split('|'), AppWords.Get)), "caption") { pickingMode = PickingMode.Ignore };
                row.Trailing = value;
            }
            if (r.Button != "")
            {
                var b = new TsButton(AppWords.Get(r.Button)) { Act = TsButton.QuietAct, Minor = true };
                Act(b, r.Key);
                row.Trailing = b;
            }
            if (action)
            {
                string key = r.Key;
                row.Tapped += () => Acted?.Invoke(key);
                if (key == ArStatusRule.ActSettings) row.Trailing = TsChevron.Glyph(TsChevron.Right);
            }
            return row;
        }

        private TsIconButton Close()
        {
            var x = new TsIconButton(TsIcons.Close, clicked: () => Acted?.Invoke(CloseKey)) { Minor = true, name = "ar-close", tooltip = AppWords.Get("ar_close") };
            x.style.alignSelf = Align.FlexStart;
            x.style.marginLeft = StyleKeyword.Auto;
            return x;
        }

        private T Act<T>(T b, string key) where T : Button
        {
            b.name = ActName(key);
            b.clicked += () => Acted?.Invoke(key);
            return b;
        }

        public static string ActName(string key) => "ar-act-" + key;

        private static string Capital(string s) => string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
