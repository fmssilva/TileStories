using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The step the visitor takes to reach a node from its parent (DC-211; dc3 DC7 §2): the card at Half, a bar item, a sub-row, a scroll
    // to the block, a link (a preview opens its page), a tab, a marker, a move in the world, or none (it is in its parent already)
    public enum ReachKind { BarItem, SubRow, Scroll, Link, Tab, SheetStop, Marker, WorldMove, None }

    // How a node is reached: its kind, the control a demo hand taps (U-DC17; null: none drawn yet) and doing it for real (false: it could
    // not now, e.g. the card is not laid out yet)
    public sealed class Reach
    {
        public static readonly Reach None = new Reach(ReachKind.None);

        public readonly ReachKind Kind;
        public readonly Func<VisualElement> Control;
        public readonly Func<bool> Go;
        // The same, landing at once (a step done under the guide's fade, or skipped by the visitor's tap): Go when the domain gives none
        public readonly Func<bool> GoAtOnce;

        public Reach(ReachKind kind, Func<VisualElement> control = null, Func<bool> go = null, Func<bool> goAtOnce = null)
        {
            Kind = kind;
            Control = control ?? (() => null);
            Go = go ?? (() => kind == ReachKind.None);
            GoAtOnce = goAtOnce ?? Go;
        }
    }

    // One showable thing, as its domain's resolver gives it (ShowTargetRegistry): its full path, its prefix and id, its kind (place,
    // section, block, media, detail, area...), its name in the visitor's words, how it is reached, its live rect (panel space; null: not
    // on screen), its live quad (world, U-DC11), whether it is in view now, and what showing it does (Show: the words said with it;
    // false = it could not) and undoes (Clear).
    //   - Asset: the media file the node shows (RegionLookupRule.Key form; "" none): Media finds the points of that file's record under it
    //     (d:, MD-425).
    //   - Within(prefix, id, name, rect01): the child for a 0-1 box of this node, built by whoever built the node (the card's picture: a
    //     detail "d" or an area "@" with its corners); null = this node draws no sub-box (the resolver then gives a plain node).
    public sealed class ShowNode
    {
        public string Path = "", Prefix = "", Id = "", Kind = "", Name = "";
        public Reach Reach = Reach.None;
        public Func<Rect?> Rect = () => null;
        public Func<Vector2[]> Quad = () => null;
        public bool InView;
        public Func<string, bool> Show = _ => false;
        public Action Clear = () => { };
        public string Asset = "";
        public Func<string, string, string, Rect, ShowNode> Within = (prefix, id, name, rect01) => null;

        public override string ToString() => Path;
    }

    // The nearest that exists for a path (MD-409, 426; ShowTargetRegistry.Nearest): Found = the nodes from the root to the deepest that
    // resolved (empty when the root itself is missing), Missing = the segment that is not there ("" when the whole path resolves), Why =
    // the resolver's words. Links, the guide, tours and the hand fall back to Found's last node.
    public sealed class ShowNearest
    {
        public readonly IReadOnlyList<ShowNode> Found;
        public readonly string Missing;
        public readonly string Why;

        public ShowNearest(IReadOnlyList<ShowNode> found, string missing, string why)
        {
            Found = found ?? Array.Empty<ShowNode>();
            Missing = missing ?? "";
            Why = why ?? "";
        }

        public bool Whole => Missing == "" && Found.Count > 0;
        public ShowNode Deepest => Found.Count > 0 ? Found[Found.Count - 1] : null;
    }

    // A domain's resolver for its prefixes: the node a segment names under `parent` (null for a root segment), or null with the reason
    // (an empty reason: the registry lists the names that exist at that level); and the nodes under a node (what list_targets walks)
    public interface IShowResolver
    {
        ShowNode Resolve(ShowNode parent, ShowTarget.Segment segment, out string error);
        IReadOnlyList<ShowNode> Children(ShowNode node);
    }
}
