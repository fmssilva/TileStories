using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The kind rows of the time kinds (md-03, 04): KindCommandsRule's ids as the screen's keys.
    // A video or an audio: 1x (a pill; gone with the Speeds kit field Off) · -10 · play/pause (the accent disc) · +10 · CC on a video
    // with captions, Words on an audio with a transcript (MD-288; a pill with a check while on). Keys is pure (TimeRowsTests); Build makes
    // the buttons in a row and hands each tap back by its id. The animation's row is AnimationOverlay's.
    public static class TimeRows
    {
        // One key of the row: its command id, its icon ("" none), its words ("" none), a pill (words) or a disc (icon), the row's main
        public readonly struct Key
        {
            public readonly string Id;
            public readonly string Icon;
            public readonly string Words;
            public readonly bool Pill;
            public readonly bool Main;

            public Key(string id, string icon, string words, bool pill, bool main)
            {
                Id = id;
                Icon = icon;
                Words = words;
                Pill = pill;
                Main = main;
            }
        }

        // The keys of a video or audio record in order; `speeds` = the kit's item.speeds (off = no 1x); `speed` = the speed now
        public static List<Key> Keys(MediaRecord record, string speeds, float speed)
        {
            var keys = new List<Key>();
            string kind = MediaKindsRule.KindOf(record);
            if (kind != MediaRecordKinds.Video && kind != MediaRecordKinds.Audio) return keys;
            foreach (var command in KindCommandsRule.Of(record))
            {
                switch (command.Id)
                {
                    case KindCommandsRule.Speed:
                        if (AudioSpeedRule.OffersChoice(speeds)) keys.Add(new Key(command.Id, "", AudioSpeedRule.Label(speed), true, false));
                        break;
                    case KindCommandsRule.Back10: keys.Add(new Key(command.Id, "back10", "", false, false)); break;
                    case KindCommandsRule.Play: keys.Add(new Key(command.Id, "play", "", false, true)); break;
                    case KindCommandsRule.Forward10: keys.Add(new Key(command.Id, "fwd10", "", false, false)); break;
                    case KindCommandsRule.Captions: keys.Add(new Key(command.Id, "check", AppWords.Get("md_cc"), true, false)); break;
                    case KindCommandsRule.Words: keys.Add(new Key(command.Id, "check", AppWords.Get("md_words"), true, false)); break;
                }
            }
            return keys;
        }

        // The keys' buttons in `row` (cleared first), each tap handed back by id; the returned map finds a key's button by id
        public static Dictionary<string, VisualElement> Build(VisualElement row, IReadOnlyList<Key> keys, Action<string> tapped)
        {
            row.Clear();
            var made = new Dictionary<string, VisualElement>();
            foreach (var key in keys)
            {
                string id = key.Id;
                VisualElement button;
                if (key.Pill)
                {
                    // - md-03/04: 1x an outlined pill; CC / Words glass while off (ShowOn)
                    var pill = new TsButton(key.Words, id == KindCommandsRule.Speed ? "outline" : "glass", "s", () => tapped?.Invoke(id)) { name = "key-" + id };
                    if (key.Icon != "") pill.Icon = key.Icon;
                    button = pill;
                }
                else
                {
                    var disc = new TsIconButton(key.Icon, key.Main ? "main" : "glass", key.Main ? "l" : "m", () => tapped?.Invoke(id))
                        { name = "key-" + id, tooltip = AppWords.Get("md_key_" + id) };
                    button = disc;
                }
                button.AddToClassList(MediaItemPage.Block + "__key");
                // - a tapped key never keeps the focus ring (md-03: the play disc stays plain after a tap)
                button.focusable = false;
                if (key.Main) button.AddToClassList(MediaItemPage.Block + "__key--main");
                row.Add(button);
                made[id] = button;
            }
            return made;
        }

        // A pill's on state (CC, Words: its check shows while on; 1x: never)
        public const string On = "md-page__key--on";

        public static void ShowOn(VisualElement button, bool on)
        {
            if (!(button is TsButton pill)) return;
            pill.Kind = on ? "outline" : "glass";
            pill.Icon = on ? "check" : "";
            // - on = the chosen look (md-03/04: the accent's ring on its light fill), the page's own class over the outline
            pill.EnableInClassList(On, on);
        }
    }
}
