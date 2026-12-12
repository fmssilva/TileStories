using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The parts of a 3D (MD-48, 332, 469), pure. A part names the model's nodes it covers (a path root/…/node, or a bare node name anywhere
    // in the model); a node belongs to the first part that holds it or one of its ancestors. With Parts on, every part is painted in its
    // own colour (a role or token key) or, when the author gave none, an automatic slot by its order (the palette is the skin's, U-MD8b).
    public static class PartsOverlayRule
    {
        // One part's paint: the part, its colour key ("" = automatic) and its slot (its place in the list)
        public readonly struct Paint
        {
            public readonly MediaPart Part;
            public readonly string Color;
            public readonly int Slot;
            public Paint(MediaPart part, string color, int slot) { Part = part; Color = color ?? ""; Slot = slot; }
        }

        // What a tap on a part gives: its id, its words and what it opens ("" = only the text)
        public readonly struct Tapped
        {
            public readonly string Id, Text, Opens;
            public Tapped(string id, string text, string opens) { Id = id ?? ""; Text = text ?? ""; Opens = opens ?? ""; }
        }

        // The first part whose nodes hold the node or one of its ancestors (nodePath = names root to node); null: none
        public static MediaPart PartOf(IReadOnlyList<MediaPart> parts, IReadOnlyList<string> nodePath)
        {
            if (parts == null || nodePath == null || nodePath.Count == 0) return null;
            string path = string.Join("/", nodePath);
            foreach (var part in parts)
                foreach (string node in part?.nodes ?? new List<string>())
                    if (Holds(node, path, nodePath)) return part;
            return null;
        }

        private static bool Holds(string node, string path, IReadOnlyList<string> nodePath)
        {
            node = (node ?? "").Trim().Trim('/');
            if (node == "") return false;
            if (path == node || path.StartsWith(node + "/")) return true;
            if (node.Contains("/")) return false;
            foreach (string name in nodePath) if (name == node) return true;
            return false;
        }

        // Every part with its paint when Parts is on; none when off
        public static List<Paint> Painted(IReadOnlyList<MediaPart> parts, bool on)
        {
            var list = new List<Paint>();
            if (!on || parts == null) return list;
            for (int i = 0; i < parts.Count; i++)
                if (parts[i] != null) list.Add(new Paint(parts[i], parts[i].color?.Trim(), i));
            return list;
        }

        // A tap on a part: its text (read at `at`) and what it opens
        public static Tapped Tap(MediaPart part, WordAt at) =>
            part == null ? new Tapped("", "", "") : new Tapped(part.id, at.Of(part.text), Opens(part));

        // The show path a part opens ("" = only its text; a path that does not parse opens nothing)
        public static string Opens(MediaPart part)
        {
            string path = (part?.opens ?? "").Trim();
            return path != "" && ShowTarget.Parse(path) != null ? path : "";
        }
    }
}
