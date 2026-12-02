/* The study's instruments: the pure rules (round L2e; Unity: Services SessionIdRule, AppVersion, EventListV1, plain C#, EditMode-tested).
   - The app's version and build (APP_VERSION; Unity: Application.version + the build number), in Help and about and in every event.
   - The session id: short and readable (studySessionId: 6 letters and digits from an alphabet with no look-alikes, shown as K7M-3PQ),
     written on each paper form, in Help and about, on the Preview strip and in every event.
   - The declared event list v1 (STUDY_EVENTS, _6.0 section 4.6): each event is a feature and an ev; a block adds its own when it is built.
     fbEvent (feedback/feedback-plan.js) keeps only a declared pair and the schema's fields.
   - One event, one line of the session's file (studyLine: JSON lines; Unity: one file per session in persistentDataPath, pulled by
     Export sessions through Android's share sheet). */
var APP_VERSION={version:"0.99",build:212,name:"TileStories Lab"};
var STUDY_RULES={id_len:6,alphabet:"ABCDEFGHJKMNPQRSTUVWXYZ23456789"};
/* the event list v1: feature -> its evs, its fields beyond the schema's base, the block that emits it (Lab stand-ins named) */
var STUDY_EVENTS=[
  {feature:"session",evs:["start","end"],fields:"start: the profile (audience, depth, style, language), the adaptation switch, the condition; end: the minutes",block:"M2a"},
  {feature:"app",evs:["consent","error"],fields:"consent: yes / no, who (adult / guardian + assent); error: its first 40 characters",block:"M2a"},
  {feature:"profile",evs:["change"],fields:"what: the field = its value, where from (Settings, the scope bar, the tour)",block:"M2a"},
  {feature:"card",evs:["open","close"],fields:"what: the place; close: ms = the dwell, n = the blocks reached",block:"M2a"},
  {feature:"tour",evs:["start","step","skip","stop","complete"],fields:"what: the step; skip = a step left before its line ended",block:"M5a"},
  {feature:"route",evs:["open","complete","time","skip","stop"],fields:"what: the route; ms its time",block:"M10"},
  {feature:"time",evs:["change"],fields:"what: the axis = the year, by whom",block:"M4"},
  {feature:"search",evs:["use"],fields:"what: text / voice / filter (never the words typed)",block:"M2a"},
  {feature:"ar",evs:["state"],fields:"what: the session's state (Lab stand-in: tracking / away / flat / no camera)",block:"M3"},
  {feature:"frame",evs:["perf"],fields:"ms: the frame time's p95 over the last minute (Lab stand-in: the page's frames); what: the thermal state",block:"M2a"},
  {feature:"study",evs:["mark"],fields:"what: the researcher's mark (its number)",block:"M2b"},
  {feature:"unprompted",evs:["shown","taken","notnow","ignored"],fields:"what: the thing (services/unprompted.js), for features found unprompted",block:"M2a"},
  {feature:"scene",evs:["open","complete"],fields:"what: the scene; ms its time",block:"M6"},
  {feature:"keepsake",evs:["complete"],fields:"what: its kind",block:"M11"},
  {feature:"learn_more",evs:["open"],fields:"what: the link's kind",block:"M12b"},
  {feature:"stars",evs:["answer"],fields:"what: the visit's stars",block:"M13"},{feature:"sus",evs:["answer"],fields:"what: the SUS score",block:"M13"},
  {feature:"ueq_p",evs:["answer"],fields:"what: UEQ-S pragmatic",block:"M13"},{feature:"ueq_h",evs:["answer"],fields:"what: UEQ-S hedonic",block:"M13"}];
// Is this pair declared in the list?
function studyEventOk(feature,ev){var f=STUDY_EVENTS.filter(function(x){return x.feature===feature})[0];return!!f&&f.evs.indexOf(ev)>=0}
// A readable session id (r: a function giving 0..1): six of the alphabet, as AAA-AAA
function studySessionId(r){var A=STUDY_RULES.alphabet,s="";for(var i=0;i<STUDY_RULES.id_len;i++)s+=A[Math.floor((r||Math.random)()*A.length)%A.length];return s.slice(0,3)+"-"+s.slice(3)}
// Is this a readable session id?
function studyIdOk(id){return new RegExp("^["+STUDY_RULES.alphabet+"]{3}-["+STUDY_RULES.alphabet+"]{3}$").test(String(id||""))}
// The app's version as people read it: 0.99 (212)
function studyVersion(){return APP_VERSION.version+" ("+APP_VERSION.build+")"}
// One event as one line of the session's file
function studyLine(e){return JSON.stringify(e)}
