/* Ask's pure rules (round P10.7e, study _4.6 S9, _4.6.1 §9; Unity PROPOSED: AskIntentRules, plain C#, EditMode-tested on the same
   fixtures): what a typed or spoken ask means for the visit, with no drawing and no state. tests/test13u runs them in Node.
   - The time asked (askMinutes): "Make me a 20-minute route", "only 30 more minutes", "half an hour", "meia hora", "mais 20 minutos": the
     minutes, and whether the visitor asked for more time on top of where they are ("more": a route already playing reads every time asked
     as its time left). Digits or the number words up to an hour, EN and PT, accents folded (world/find-plan.js foldText). The minutes are
     only a target: the visitor's time panel takes the nearest notch (route-plan.js routeNotchFor), nothing is cut for it.
   - The places for a list (askPlaces): the places a story can be told at, the nearest the view's middle first (the ones in view, then
     the nearest along the wall), at most ASK_RULES.listMax (the agent's pick); the offline route chip's fill to the minutes asked (askFill,
     at most ASK_RULES.listMax; ASK_RULES.offline with no minutes); the planner orders them later (Go), never this rule (the Rijksmuseum principle: the visitor or the agent picks
     what, the planner picks the order). */
var ASK_RULES={listMax:5,offline:3,minMin:1,maxMin:240};
/* number words, folded (EN, PT), up to an hour */
var ASK_NUMS={one:1,two:2,three:3,four:4,five:5,ten:10,fifteen:15,twenty:20,thirty:30,forty:40,fortyfive:45,fifty:50,sixty:60,
  um:1,uma:1,dois:2,duas:2,tres:3,quatro:4,cinco:5,dez:10,quinze:15,vinte:20,trinta:30,quarenta:40,quarentaecinco:45,cinquenta:50,sessenta:60};
/* the minutes a text asks for: {min, more} or null. "half an hour" 30, "an hour" 60, "an hour and a half" 90, "a quarter of an hour" 15;
   a number before min / minute(s) / minuto(s) / mins (or "20-minute"); a number before hour(s) / hora(s) in hours */
function askMinutes(q){var t=" "+foldText(q).replace(/\s+/g," ").trim()+" ",min=null;if(!t.trim())return null;
  t=t.replace(/ forty five /g," fortyfive ").replace(/ quarenta e cinco /g," quarentaecinco ");
  var num="([0-9]+|"+Object.keys(ASK_NUMS).join("|")+")",val=function(s){return/^\d/.test(s)?parseFloat(s.replace(",",".")):ASK_NUMS[s]};
  var mm=new RegExp(" "+num+" ?(?:(?:more|extra|other) )?(?:min|mins|minute|minutes|minuto|minutos) ").exec(t),hh=new RegExp(" "+num+" (?:hour|hours|hora|horas) ").exec(t);
  if(/ (half an hour|half hour|meia hora|meia-hora) /.test(t))min=30;
  else if(/ (quarter of an hour|quarter hour|quarto de hora) /.test(t))min=15;
  else if(/ (an|one|uma) (hour|hora) and a half | (an|one|uma) (hour|hora) e meia | hora e meia /.test(t))min=90;
  else if(mm)min=val(mm[1]);else if(hh)min=val(hh[1])*60;else if(/ (an|one|uma) (hour|hora) /.test(t))min=60;
  if(min==null||!(min>=ASK_RULES.minMin)||min>ASK_RULES.maxMin)return null;
  return{min:Math.round(min),more:/ (more|another|extra|left|mais|outros|outras|restam|resta) /.test(t)}}
/* the places for a list: view [{id, d (from the view's middle, px), ok (a story can be told there)}], at most max (ASK_RULES.listMax) */
function askPlaces(view,max){return(view||[]).filter(function(v){return v.ok}).slice().sort(function(a,b){return a.d-b.d}).slice(0,max==null?ASK_RULES.listMax:max).map(function(v){return v.id})}
/* the places for a time asked (round P10.7f, P10.7e's default, call 162): the nearest places a story can be told at, added one by one
   until their Normal times reach the minutes asked, at most ASK_RULES.listMax; with no minutes, ASK_RULES.offline of them. secs(id): a
   place's Normal time in seconds */
function askFill(view,min,secs,max){var ids=askPlaces(view,max==null?ASK_RULES.listMax:max);if(!(min>0))return ids.slice(0,ASK_RULES.offline);var out=[],t=0;
  for(var i=0;i<ids.length&&t<min*60;i++){out.push(ids[i]);t+=+secs(ids[i])||0}return out}
