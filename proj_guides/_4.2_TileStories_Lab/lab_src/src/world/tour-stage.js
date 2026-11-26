/* Where a tour step plays in the world (round P9.0, call 106 d; study _4.3 §4 b and §5 "One resolver for a step"): pure, Node-testable.
   The stage ladder, loudest first: Around you › Through the wall › Out of the wall › On the wall › In the balloon › Full screen › In the
   card. A block kind declares its default stage and the stages it allows once (src/blocks/registry.js, `stage`); a kind that declares
   none plays in the balloon. A step takes the first of: its own Where (when its kind allows it), its kind's default, the balloon. Then
   the limits, each only ever moving it quieter (right): a part the stage needs that the place lacks (Quick facts with no part on the
   wall) moves it one stage quieter (or to the stage its kind names, `fall`: the flip card's tile to the balloon) and says so; Reduce
   Motion takes Out of and Through the wall to On the wall.
   The balloon's size follows the stage: the wall acts -> Bead, the guide tells -> Caption, the step asks -> Panel (Guide › 7.2 › In the
   world, a table of three rows); a tap goes up one size, past Panel the card.
   Unity: TourStageResolver (plain C#, EditMode-tested), reading BlockKindDefinition's stage declaration. */
var STAGE_LADDER=["around","through","out","wall","balloon","full","card"];
/* the balloon's sizes, smallest first; past the last one is the card */
var BALLOON_SIZES=["bead","caption","panel"];
/* the stage one step quieter (the card is the quietest) */
function stageQuieter(s){var i=STAGE_LADDER.indexOf(s);return STAGE_LADDER[Math.min(STAGE_LADDER.length-1,i<0?4:i+1)]}
/* a step's stage. where: the step's own pick ("" = from its kind); decl: its kind's declaration {def, allow} or null; has(stage): false
   when the place lacks the part that stage needs; reduce: Reduce Motion. Returns {stage, from ("step" | "kind" | "default"), fell (the
   stage it fell from, "" when none)} */
function tourStageResolve(where,decl,has,reduce){var allow=decl?[decl.def].concat(decl.allow||[]):["balloon"],s,from;
  if(where&&allow.indexOf(where)>=0){s=where;from="step"}else if(decl){s=decl.def;from="kind"}else{s="balloon";from="default"}
  // a kind may name the stage it falls to (decl.fall: the flip card's tile falls to the balloon, never On the wall)
  var fell="";if(has&&has(s)===false){fell=s;s=decl&&decl.fall&&s===decl.def?decl.fall:stageQuieter(s)}
  if(reduce&&(s==="out"||s==="through"))s="wall";
  return{stage:s,from:from,fell:fell}}
/* the balloon's size for a stage: table {wall, tell, ask} of sizes; asks: the step asks the visitor (a Request or a Quiz). The wall's
   stages win: a step that asks on the wall (drag the wipe on the real wall) is asked there, the balloon a Bead beside it */
function balloonSizeFor(stage,asks,table){var i=STAGE_LADDER.indexOf(stage);return i>=0&&i<=3?table.wall:asks?table.ask:table.tell}
/* one size up (a tap on the balloon): bead -> caption -> panel -> "card" */
function balloonSizeUp(size){var i=BALLOON_SIZES.indexOf(size);return i<0?"caption":i>=BALLOON_SIZES.length-1?"card":BALLOON_SIZES[i+1]}
