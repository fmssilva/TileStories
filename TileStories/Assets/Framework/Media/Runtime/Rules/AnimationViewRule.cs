using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // Animate in place on the item page (MD-116, 139, 140, 153, 559), pure: a tap on Animate keeps the same page and frame; only the kind row
    // swaps to the animation's commands, Animate shows Selected, the first animation in the author's order plays at once (the kit's
    // animate.plays_first) and the panel scrolls to the list (animate.scroll_to_list). An animation repeats as its record says ("on" / "off"),
    // else as its look says, else it repeats (ambient); one that does not repeat ends on "Again" (MD-140). The look's "repeats" is Wall Life's
    // (U-MD9): it comes in as an argument.
    public static class AnimationViewRule
    {
        // What a tap on Animate opens: the animation playing (its record id, "" none), the kind row turned to the animation's commands,
        // the panel scrolling to the list, Animate shown Selected
        public readonly struct Opened
        {
            public readonly string Playing;
            public readonly bool KindRowAnimation;
            public readonly bool ScrollToList;
            public readonly bool AnimateSelected;

            public Opened(string playing, bool kindRowAnimation, bool scrollToList, bool animateSelected)
            {
                Playing = playing ?? "";
                KindRowAnimation = kindRowAnimation;
                ScrollToList = scrollToList;
                AnimateSelected = animateSelected;
            }
        }

        // `animations`: the picture's animations in the author's order (none: Animate opens nothing)
        public static Opened OnAnimate(IReadOnlyList<MediaRecord> animations, bool playsFirst, bool scrollsToList)
        {
            string first = "";
            for (int i = 0; i < (animations?.Count ?? 0); i++)
                if (animations[i] != null && !string.IsNullOrEmpty(animations[i].id)) { first = animations[i].id; break; }
            if (first.Length == 0) return new Opened("", false, false, false);
            return new Opened(playsFirst ? first : "", true, scrollsToList, true);
        }

        // Whether an animation repeats: its record's "on" / "off" win; "" = its look's (`lookRepeats`); a look that says nothing = repeats
        public static bool Loops(string recordLoops, bool? lookRepeats)
        {
            if (recordLoops == "on") return true;
            if (recordLoops == "off") return false;
            return lookRepeats ?? true;
        }

        // A one-shot that reached its end shows "Again"
        public static bool ShowsAgain(bool loops, bool ended) => !loops && ended;
    }
}
