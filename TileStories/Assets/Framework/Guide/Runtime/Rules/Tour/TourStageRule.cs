// Where a tour step plays in the world and the balloon's size.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Guide
{
    // Where a tour step plays in the world and the balloon's size.
    // Where a tour step plays in the world (the Lab's src/world/tour-stage.js tourStageResolve, stageQuieter, balloonSizeFor,
    // balloonSizeUp; study _4.3 section 4 b and section 5 "One resolver for a step"; Unity TourStageResolver). Editor rows
    // guide.the-tour.in-the-world (the balloon's size per stage) and places.a-poi.guide-script.a-step-s-where-and-on-the-wall.
    //   - The ladder, loudest first: Around you > Through the wall > Out of the wall > On the wall > In the balloon > Full screen >
    //     In the card.
    //   - A step takes its own Where when its kind allows it, else its kind's default, else the balloon.
    //   - A part the stage needs that the place lacks moves it one stage quieter (or to the stage its kind names, Fall), and says so.
    //   - Reduce Motion takes Out of and Through the wall to On the wall.
    //   - The balloon: the wall acts -> Bead, the guide tells -> Caption, the step asks -> Panel (asked on the wall: the wall wins); a
    //     tap goes one size up, past Panel the card.
    // A step whose stage needs the wall waits for it through M3's LookAwayRule.Waits (StageNeedsWall), never a copy. Pure.
    public static class TourStageRule
    {
        public static readonly IReadOnlyList<string> Ladder = new[] { "around", "through", "out", "wall", "balloon", "full", "card" };
        public static readonly IReadOnlyList<string> BalloonSizes = new[] { "bead", "caption", "panel" };

        // The stage one step quieter (the card is the quietest; a stage the ladder lacks is the balloon)
        public static string Quieter(string stage)
        {
            int i = Ladder.ToList().IndexOf(stage);
            return Ladder[Math.Min(Ladder.Count - 1, i < 0 ? 4 : i + 1)];
        }

        // A step's stage. has(stage): false when the place lacks the part that stage needs (null: it has every part)
        public static TourStage Resolve(string where, StageDecl decl, Func<string, bool> has, bool reduceMotion)
        {
            var allow = decl != null ? new List<string> { decl.Def }.Concat(decl.Allow ?? new List<string>()).ToList() : new List<string> { "balloon" };
            string s, from;
            if (!string.IsNullOrEmpty(where) && allow.Contains(where)) { s = where; from = "step"; }
            else if (decl != null) { s = decl.Def; from = "kind"; }
            else { s = "balloon"; from = "default"; }
            string fell = "";
            if (has != null && !has(s))
            {
                fell = s;
                s = decl != null && !string.IsNullOrEmpty(decl.Fall) && s == decl.Def ? decl.Fall : Quieter(s);
            }
            if (reduceMotion && (s == "out" || s == "through")) s = "wall";
            return new TourStage(s, from, fell);
        }

        // The balloon's size for a stage (the table: the wall acts, the guide tells, the step asks)
        public static string SizeFor(string stage, bool asks, string wall, string tell, string ask)
        {
            int i = Ladder.ToList().IndexOf(stage);
            return i >= 0 && i <= 3 ? wall : asks ? ask : tell;
        }

        // One size up (a tap on the balloon): bead -> caption -> panel -> "card"
        public static string SizeUp(string size)
        {
            int i = BalloonSizes.ToList().IndexOf(size);
            return i < 0 ? "caption" : i >= BalloonSizes.Count - 1 ? "card" : BalloonSizes[i + 1];
        }
    }
}
