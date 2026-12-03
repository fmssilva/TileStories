using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The system notices' dock under the search: one column, each notice by its unprompted record's id.
    // The system notices' dock (the Lab's components/messages.js sysNotice, .ts-sysdock--top): a column on the app's notices layer,
    // under the wall's search and as wide as it (the phone portrait place; M2b4 places it per format), each item one record's notice in
    // UnpromptedRule.Dock order (its class, then its priority). A host only hands its notice in (Put); the dock never draws its own.
    // Only the notices take touches: the dock and the layer pass every other tap to the wall. An item comes and goes at once (the Lab's
    // dock has no entrance); the same record's next notice takes its place (the banner -> the mark -> Back online).
    public sealed class SystemNoticeDock : VisualElement
    {
        public const string DockClass = "app-notices__dock", ItemClass = "app-notices__item";

        private readonly Dictionary<string, VisualElement> _items = new Dictionary<string, VisualElement>();
        private readonly UnpromptedRegistry _registry;

        public SystemNoticeDock(UnpromptedRegistry registry)
        {
            _registry = registry;
            name = "system-notices";
            AddToClassList(DockClass);
            pickingMode = PickingMode.Ignore;
        }

        // The record ids docked now, in the dock's order
        public List<string> Ids
        {
            get
            {
                var ids = new List<string>();
                foreach (var child in Children())
                    if (child.ClassListContains(ItemClass) && _items.ContainsKey(child.name)) ids.Add(child.name);
                return ids;
            }
        }

        // One record's item now (null: none)
        public VisualElement Of(string id) => _items.TryGetValue(id, out var item) ? item : null;

        // Put one record's notice in the dock (null takes it out)
        public void Put(string id, VisualElement notice)
        {
            var old = Of(id);
            _items.Remove(id);
            if (notice == null)
            {
                old?.RemoveFromHierarchy();
                return;
            }
            notice.name = id;
            notice.AddToClassList(ItemClass);
            _items[id] = notice;
            if (old != null)
            {
                // - the same record's next form, in its place
                Insert(IndexOf(old), notice);
                old.RemoveFromHierarchy();
                return;
            }
            int at = 0;
            foreach (var child in Children())
            {
                if (_items.ContainsKey(child.name) && child != notice && UnpromptedRule.DockOrder(_registry, child.name, id) <= 0) at = IndexOf(child) + 1;
            }
            Insert(at, notice);
        }

        // Under the search: its left edge, its width, the dock's own gap below it (the USS margin); `layer` the dock's parent
        public void Under(Rect search, VisualElement layer)
        {
            if (search.width <= 0 || layer == null) return;
            var origin = layer.worldBound.position;
            style.top = search.yMax - origin.y;
            style.left = search.x - origin.x;
            style.width = search.width;
            style.right = StyleKeyword.Auto;
        }
    }
}
