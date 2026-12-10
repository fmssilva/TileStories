using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Guide
{
    // The way to a show target, as the visitor would go (DC-179, DC-216; dc3 DC5 §7, DC7 §2): from what is in view (`here`, the nodes of
    // its path) to the target (the nodes of its path), the steps are the target branch's reaches below the common ancestor, in order,
    // none-reaches skipped (a detail or an area sits in its picture). The card closed: its place's sheet stop first. Every kind a node
    // gives counts the same: bar_item, sub_row (a section in a «More» list: one step, its control the row), scroll, link (a preview opens
    // its page), tab, sheet_stop, marker and world_move (the wall's, U-DC11). The target itself is then shown (its frame or bar): never a
    // step. At most MaxVisible steps are shown; a longer way shows its first and its last and fades the middle with the path's label
    // («Media › Gallery»), the middle done at once under the fade. Pure.
    public static class ShowPathRule
    {
        public const int MaxVisible = 3;
        // The middle's fade in all (in, held, out), and the whole long way's bound (DC-179: ~3 s; two taps of 1.2 s, the fade, two pauses)
        public const float FadeS = 0.7f, LongWayMaxS = 3.6f;

        public enum StepKind { Reach, Fade }

        // One step the hand shows: a node's reach, or the fade that does the middle nodes' reaches at once under the path's label
        public sealed class Step
        {
            public StepKind Kind;
            public ShowNode Node;
            public ReachKind Reach;
            public IReadOnlyList<ShowNode> Middle = System.Array.Empty<ShowNode>();
            public string Label = "";

            public override string ToString() => Kind == StepKind.Fade ? "fade(" + Label + ")" : Reach + "(" + Node?.Id + ")";
        }

        // The steps from `here` to `target`, before any fold (both root first; `here` empty or another root: the target's whole branch)
        public static List<Step> Steps(IReadOnlyList<ShowNode> here, IReadOnlyList<ShowNode> target)
        {
            var steps = new List<Step>();
            if (target == null || target.Count == 0) return steps;
            int common = Common(here, target);
            for (int i = common; i < target.Count; i++)
            {
                var node = target[i];
                if (node?.Reach == null || node.Reach.Kind == ReachKind.None) continue;
                // - the target itself is shown, never reached by its own link (a picture shown in its preview stays there), nor is the
                //   picture of a point the guide names on it (an area: a point of what the visitor sees); a named detail opens its
                //   picture's page first
                if (node.Reach.Kind == ReachKind.Link && (i == target.Count - 1 || i == target.Count - 2 && IsArea(target[i + 1]))) continue;
                steps.Add(new Step { Kind = StepKind.Reach, Node = node, Reach = node.Reach.Kind });
            }
            return steps;
        }

        // An "@x,y,w,h" node (its path's last segment is an area)
        public static bool IsArea(ShowNode node)
        {
            string path = node?.Path ?? "";
            int slash = path.LastIndexOf('/');
            return path.Substring(slash + 1).StartsWith(ShowTarget.Area);
        }

        // How many nodes `here` and `target` share from the root (by path)
        public static int Common(IReadOnlyList<ShowNode> here, IReadOnlyList<ShowNode> target)
        {
            int n = 0;
            if (here == null || target == null) return 0;
            while (n < here.Count && n < target.Count && here[n] != null && target[n] != null && here[n].Path == target[n].Path) n++;
            return n;
        }

        // The steps shown: all of them up to MaxVisible, else the first, a fade over the middle with its label, the last
        public static List<Step> Visible(IReadOnlyList<Step> steps)
        {
            if (steps == null) return new List<Step>();
            if (steps.Count <= MaxVisible) return steps.ToList();
            var middle = steps.Skip(1).Take(steps.Count - 2).ToList();
            return new List<Step>
            {
                steps[0],
                new Step { Kind = StepKind.Fade, Middle = middle.Select(s => s.Node).ToList(), Label = Label(middle.Select(s => s.Node)) },
                steps[steps.Count - 1],
            };
        }

        // The path's label: the names along it joined by " › ", a name that only repeats the one before (a block's picture: «Gallery ·
        // picture 3» after «Gallery») and empty names left out, at most two
        public static string Label(IEnumerable<ShowNode> nodes)
        {
            var names = new List<string>();
            foreach (var n in nodes)
            {
                string name = (n?.Name ?? "").Trim();
                if (name == "" || names.Count > 0 && name.StartsWith(names[names.Count - 1])) continue;
                names.Add(name);
            }
            if (names.Count > 2) names = new List<string> { names[0], names[names.Count - 1] };
            return string.Join(" › ", names);
        }

        // The steps of a way, folded (Steps then Visible)
        public static List<Step> Way(IReadOnlyList<ShowNode> here, IReadOnlyList<ShowNode> target) => Visible(Steps(here, target));
    }
}
