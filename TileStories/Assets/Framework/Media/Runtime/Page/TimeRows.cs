// The time kinds' rows (md-03, 04): KindCommandsRule's ids as keys.
// A video or audio: speed pill · -10 · play/pause (accent disc) · +10 · CC or Words (MD-288).
// Keys is pure (TimeRowsTests); Build makes the buttons and hands each tap back by its id.
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    public static class TimeRows
    {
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
                    case KindCommandsRule.Back10: keys.Add(new Key(command.Id, TsIcons.Back10, "", false, false)); break;
                    case KindCommandsRule.Play: keys.Add(new Key(command.Id, TsIcons.Play, "", false, true)); break;
                    case KindCommandsRule.Forward10: keys.Add(new Key(command.Id, TsIcons.Fwd10, "", false, false)); break;
                    case KindCommandsRule.Captions: keys.Add(new Key(command.Id, "", AppWords.Get("md_cc"), true, false)); break;
                    case KindCommandsRule.Words: keys.Add(new Key(command.Id, "", AppWords.Get("md_words"), true, false)); break;
                }
            }
            return keys;
        }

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
                    var pill = new TsButton(key.Words, id == KindCommandsRule.Speed ? "outline" : "glass", "s", () => tapped?.Invoke(id)) { name = "key-" + id };
                    if (key.Icon != "") pill.Icon = key.Icon;
                    button = pill;
                }
                else
                {
                    var disc = TsTransport.Key(key.Icon, () => tapped?.Invoke(id), "m");
                    disc.name = "key-" + id;
                    disc.tooltip = AppWords.Get("md_key_" + id);
                    button = disc;
                }
                button.AddToClassList(MediaItemPage.Block + "__key");
                button.focusable = false;
                if (key.Main) button.AddToClassList(MediaItemPage.Block + "__key--main");
                row.Add(button);
                made[id] = button;
            }
            return made;
        }

        public static void ShowOn(VisualElement button, bool on)
        {
            if (!(button is TsButton pill)) return;
            pill.Form = ButtonStateRule.FormChecked;
            pill.Kind = on ? "outline" : "glass";
            pill.Strong = on;
        }
    }
}
