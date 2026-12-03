using System;
using System.Globalization;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Settings' Downloads area: the visit pack's size, its state and its one button.
    // Settings' Downloads area (the Lab's services/packs.js packRowHtml in its section: the area's title with the cloud, one row, the line
    // under it) on the kit's components: a list row "The visit · <size>" with the state line under it (PackRule.StateWord: the share's
    // percent while it downloads or pauses, what is left and the free space when there is no room) and its button at the row's end
    // (Download and Try again tonal, Remove soft; none while it waits, downloads or pauses, none when every medium ships with the app).
    // Redrawn when the pack or the words change. Words only through AppWords. M2b5's Settings mounts it; until then the dev panel and the
    // component gallery show it.
    public sealed class DownloadsView : VisualElement
    {
        public const string Block = "ts-downloads";

        private readonly Func<PackService> _service;
        private readonly TsText _title = new TsText("", "heading") { name = "title" };
        private readonly TsText _under = new TsText("", "caption") { name = "line" };
        private PackService _heard;

        // The visit pack's row (its words: the name and size; its line: the state)
        public TsListRow Row { get; } = new TsListRow("") { name = "visit-pack" };

        // The row's button now (null: none in this state)
        public TsButton Button { get; private set; }

        // service: the pack it shows (null: the app's, AppPacks.Service, read at each draw)
        public DownloadsView(Func<PackService> service = null)
        {
            _service = service ?? (() => AppPacks.Service);
            name = "downloads";
            AddToClassList(Block);
            var head = new VisualElement { name = "head", pickingMode = PickingMode.Ignore };
            head.AddToClassList(Block + "__head");
            var icon = new TsIcon("cloud") { pickingMode = PickingMode.Ignore };
            icon.AddToClassList(Block + "__icon");
            head.Add(icon);
            // - the area's title in the display face (the theme's display element class: no sheet sets a font)
            _title.AddToClassList("ts-el--display");
            head.Add(_title);
            Add(head);
            Row.AddToClassList(Block + "__row");
            Add(Row);
            _under.AddToClassList(Block + "__line");
            Add(_under);
            RegisterCallback<AttachToPanelEvent>(_ => { AppWords.Changed += Draw; Draw(); });
            RegisterCallback<DetachFromPanelEvent>(_ => { AppWords.Changed -= Draw; Listen(null); });
            Draw();
        }

        // The first area of its screen: no hairline and less room over its title (the Lab's first area)
        public bool First { get => ClassListContains(Block + "--first"); set => EnableInClassList(Block + "--first", value); }

        // The state line now
        public string StateText => Row.Line;

        // Draw the pack as it is now
        public void Draw()
        {
            var pack = _service();
            Listen(pack);
            _title.Words = AppWords.Get("settings_a_downloads");
            _under.Words = AppWords.Get("pack_line");
            var state = pack != null ? pack.State : PackState.None;
            long full = pack != null ? pack.FullBytes : 0;
            Row.Words = AppWords.Get("pack_visit") + (full > 0 ? " · " + Mb(full) : "");
            Row.Line = StateLine(pack);
            foreach (PackState s in Enum.GetValues(typeof(PackState))) Row.EnableInClassList(Block + "__row--" + PackRule.Name(s), s == state);
            string word = pack == null || pack.Installed ? "" : PackRule.ButtonWord(state);
            if (word == "")
            {
                Row.Trailing = null;
                Button = null;
                return;
            }
            if (Button == null || (string)Button.userData != word)
            {
                Button = new TsButton(AppWords.Get(word), state == PackState.Done ? "soft" : "tonal", "s", () => Press(word)) { name = "pack-button", userData = word };
                Row.Trailing = Button;
            }
            else Button.Words = AppWords.Get(word);
        }

        // The state in the visitor's words (the Lab's packState)
        public static string StateLine(PackService pack)
        {
            var state = pack != null ? pack.State : PackState.None;
            string word = AppWords.Get(PackRule.StateWord(state));
            int pct = pack != null ? PackRule.Percent(pack.Got) : 0;
            if (state == PackState.Paused) return Format(word, pct.ToString(CultureInfo.InvariantCulture));
            // - downloading: its share beside the words (the words carry no number)
            if (state == PackState.Loading) return word + " " + pct.ToString(CultureInfo.InvariantCulture) + " %";
            if (state == PackState.Storage) return Format(word, Mb(pack.NeedBytes), Mb(pack.FreeBytes ?? 0));
            return word;
        }

        // A size as the Lab writes it: MB with one decimal (two under 1 MB)
        public static string Mb(double bytes)
        {
            double mb = bytes / 1048576.0;
            return mb.ToString(bytes < 1048576 ? "0.00" : "0.0", CultureInfo.InvariantCulture) + " MB";
        }

        private void Press(string word)
        {
            var pack = _service();
            if (pack == null) return;
            if (word == "pack_remove") pack.Remove();
            else pack.Ask();
            Draw();
        }

        private void Listen(PackService pack)
        {
            if (ReferenceEquals(pack, _heard)) return;
            if (_heard != null) _heard.Changed -= Draw;
            _heard = panel != null ? pack : null;
            if (_heard != null) _heard.Changed += Draw;
        }

        private static string Format(string word, params object[] args)
        {
            try { return string.Format(CultureInfo.InvariantCulture, word, args); }
            catch (FormatException) { return word; }
        }
    }
}
