/* Look-away and return (round P9.0, call 106 c; study _4.3 §4 F1): pure, Node-testable, no page. Five states:
   - In view: the place inside the screen's dead zone; the balloon by the place, Azu on the ledge, the tour plays.
   - Edging: the place out of the dead zone, within the leash; the balloon slides on its spring, the string stretching.
   - Away: past the leash, or the place off the screen for the grace (1 s) or more; the string lets go, a Bead docks at the screen's
     edge with an arrow, Azu leans there; a voice-only step goes on, a step that needs the wall waits at its sentence's end and asks.
   - Lowered: the phone tilted below the Lowered tilt (45 degrees under the horizon) for 1.5 s or more, or a tap on Rest; the rest view.
   - Lost: tracking lost while still pointing; as Away, relocalising waits.
   Return: from Away or Lost only once the place is back inside the dead zone (the string ties again, the step resumes from its
   sentence), so a place at the leash's edge never flickers between the two.
   A step needs the wall when its stage is On the wall or more (Out of, Through, Around): derived from the stage, never a switch.
   Unity: LookAwayRule (plain C#, EditMode-tested), fed by a MonoBehaviour: the place's screen point from the AR camera, the tilt from
   the Input System's GravitySensor, the AR session's tracking state. */
var LOOK_STATES=["in_view","edging","away","lowered","lost"];
/* how long the phone stays lowered before the rest view (s): a glance down is not a rest */
var LOWER_HOLD_S=1.5;
/* one frame of the rule. prev {state, off (s the place has been off the screen), low (s the phone has been lowered)}; inp {dt, dead
   (the place in the dead zone), leash (the look within the leash), onScreen, tracking, tilt (degrees under the horizon), rest (the Rest
   button held)}; cfg {grace (s), tilt (degrees)}. Returns the next {state, off, low} */
function lookAwayStep(prev,inp,cfg){prev=prev||{state:"in_view",off:0,low:0};var dt=inp.dt||0,off=inp.onScreen?0:(prev.off||0)+dt,low=inp.tilt>=cfg.tilt?(prev.low||0)+dt:0,st;
  if(inp.rest||low>=LOWER_HOLD_S)st="lowered";
  else if(inp.tracking===false)st="lost";
  else if(!inp.leash||off>=cfg.grace)st="away";
  else if((prev.state==="away"||prev.state==="lost"||prev.state==="lowered")&&!(inp.dead&&inp.onScreen))st=prev.state==="lowered"?"edging":prev.state==="lost"?"lost":"away";
  else st=inp.dead?"in_view":"edging";
  return{state:st,off:off,low:low}}
/* the stages that need the wall in view (the stage ladder's first four, world/tour-stage.js) */
function stageNeedsWall(stage){return stage==="around"||stage==="through"||stage==="out"||stage==="wall"}
/* whether the step waits at its sentence's end: the wall is out of sight and the step needs it */
function lookAwayWaits(state,stage){return(state==="away"||state==="lost")&&stageNeedsWall(stage)}
/* the string holds (the balloon tied to its place) */
function lookAwayTied(state){return state==="in_view"||state==="edging"}
