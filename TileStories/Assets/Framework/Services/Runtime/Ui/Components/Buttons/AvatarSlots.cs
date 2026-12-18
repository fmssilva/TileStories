// The Avatar buttons of the app by slot (the guide's panel, floating, the card's bar, the Mini), so one owner can say which holds Azu.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class AvatarSlots
    {
        public const string Panel = "panel", Float = "float", Bar = "bar", Mini = "mini";

        private readonly List<(string Slot, TsAvatarButton Button)> _all = new();

        public IReadOnlyList<(string Slot, TsAvatarButton Button)> All => _all;

        public void Clear() => _all.Clear();

        public void Put(string slot, TsAvatarButton button)
        {
            if (button == null) return;
            foreach (var e in _all) if (e.Button == button) return;
            _all.Add((slot, button));
        }

        public TsAvatarButton FirstSeen(string slot)
        {
            foreach (var e in _all) if (e.Slot == slot && Seen(e.Button)) return e.Button;
            return null;
        }

        public bool AnySeen(string slot) => FirstSeen(slot) != null;

        public void Hold(TsAvatarButton holder)
        {
            foreach (var e in _all) e.Button.Out = e.Button != holder;
        }

        public static bool Seen(VisualElement e)
        {
            if (e?.panel == null) return false;
            var r = e.worldBound;
            if (float.IsNaN(r.width) || r.width < 1f || r.height < 1f) return false;
            for (var a = e; a != null; a = a.parent)
            {
                var s = a.resolvedStyle;
                if (s.display == DisplayStyle.None || s.visibility == Visibility.Hidden || s.opacity < 0.05f) return false;
                if (a != e && a.ClassListContains(ScrollView.viewportUssClassName) && !Overlaps(r, a.worldBound)) return false;
            }
            var root = e.panel.visualTree.worldBound;
            return Overlaps(r, root);
        }

        private static bool Overlaps(Rect a, Rect b) => a.xMax > b.xMin + 1f && a.xMin < b.xMax - 1f && a.yMax > b.yMin + 1f && a.yMin < b.yMax - 1f;
    }
}
