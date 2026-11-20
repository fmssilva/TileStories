/* The profile model (merge P1b.2, THEME_MAP.md §3): one model for who is visiting and how they read the app.
   P.profile: the visitor's choices, the ONE profile (merge P3.5b2a, call 32 D1): the Editor's scope bar and the phone's Settings show
   and write the same fields (Who's exploring too; Forget puts back the defaults). The five dimensions (call 33 d), then the two
   preview-only options:
     style     premium | playful                     (the theme's style options)
     mode      light | dark | phone (a follow pick: the phone's own light or dark)
     lang      a wall language's code | phone (a follow pick: the phone's language) | "" (no pick: the wall's Opens in decides)
     audience  family | explorer | expert            (the age band is derived: Family 7-11, Explorer and Expert 12+)
     length    quick | classic | deep                (the visit length)
     text      phone | s | m | l | xl                (phone = the phone's own size: the Lab previews it as m)
     motion    phone | reduced                       (the phone's Reduce Motion, or still; services/motion.js resolves it with the
                                                     wall's level follow | calm | reduced: reduceMotionFor)
     asked     the visitor answered Who's exploring (or skipped it)
   profileDefaults() is the start: each dimension's default option for the visitor (call 33 e: App › 1.1 Profiles › The visitor's
   defaults), plain values, nothing special stored (no base, no "All"). The dimensions are independent (call 36 c): each one resolves
   from the visitor's pick, else its own visitor default; an audience never sets the style nor the visit length.
   D.app: the author's definitions (config.json app settings, guess: AudienceSettings, TimeSettings): D.app.audiences.<a> picks
   named options (define, assign, place: never a value overridden one by one; its knob picks move into cells in P3.5b3), D.app.times.<k>
   (the visit lengths), D.app.onboarding.askAudience.
   profileOptions() resolves the visitor's options (the dimensions core/scope.js keys its cells by) and profileResolve() the whole
   profile, pure (tests/test10i runs them in Node): base -> style -> mode -> knobs -> text step. The
   phone applies it once per profileChanged (core/theme.js swaps one class per dimension on every marked root).
   Unity: the visitor's profile (PlayerPrefs, guess) and a plain C# ProfileResolver over AudienceSettings / TimeSettings. */
var PROFILE_AUDIENCES=["family","explorer","expert"],PROFILE_LENGTHS=["quick","classic","deep"],PROFILE_MODES=["phone","light","dark"],
  PROFILE_TEXTS=["phone","s","m","l","xl"],PROFILE_MOTIONS=["phone","reduced"];
/* the text steps, one multiplier each over every text, precomputed into the sizes (no calc() in USS) */
var TEXT_STEPS={s:0.9,m:1,l:1.2,xl:1.36};
/* each audience picks named options: "" = the wall's own (its roundness, its density) or the guide's own liveliness (Explorer: Guide ›
   the mascot › Liveliness decides). Never the style nor the visit length: those are dimensions of their own (call 36 c) */
D.app.audiences={
  family:{roundness:"",density:"",ornaments:"stickers",mascotLife:"lively",guidancePreset:"family",hidden:{}},
  explorer:{roundness:"",density:"",ornaments:"base",mascotLife:"",guidancePreset:"first",hidden:{}},
  expert:{roundness:"sharp",density:"",ornaments:"off",mascotLife:"calm",guidancePreset:"expert",hidden:{"b:b_quiz":1}}};
/* each visit length: about how long (shown to the visitor), the steps a Quick tour leaves out, the deep parts a Deep tour adds */
D.app.times={quick:{minutes:10,shortTour:true,deepDive:false},classic:{minutes:30,shortTour:false,deepDive:false},deep:{minutes:60,shortTour:false,deepDive:true}};
/* where Who's exploring is asked: at the app's start (the first pages), on the first card, or never (every visitor an Explorer) */
D.app.onboarding={askAudience:"card"};
/* the visitor's defaults that have no other home (App › 1.1 Profiles › The visitor's defaults; the style and the mode are the wall's
   theme picks D.app.theme.style / .mode with the wall's override, the language its Opens in, D.wall.langs.opensIn) */
D.app.defaultAudience="explorer";D.app.defaultLength="classic";
// The visitor's profile as a new visitor has it (Forget puts it back): each dimension's default option.
// d: the author's data to read them from (D when omitted; Undo reads the D it replaced)
function profileDefaults(d){d=d||D;var t=function(k){return d.wall.theme&&d.wall.theme[k]!==undefined?d.wall.theme[k]:d.app.theme[k]},l=d.wall.langs||{},m=t("mode");
  return{style:t("style"),mode:m==="follow"?"phone":m,lang:l.opensIn==="fallback"?l.fallback:"phone",audience:d.app.defaultAudience,length:d.app.defaultLength,
    text:"phone",motion:"phone",asked:false}}
P.profile=profileDefaults();P.profile.asked=true;   /* the Lab's visitor has answered: Try (App › Profiles) asks again */

// The visitor's options resolved, in Unity's order (the dimensions only, never a value of a field): the audience, its age band, the
// visit length, the style, the mode, the text step. Each dimension on its own (call 36 c): the visitor's pick, else that dimension's
// visitor default (App › 1.1). Pure: every input is an argument. wall = the wall's own defaults (wallThemeAt(null): its style and its Default Mode)
function profileOptions(prof,app,wall,env){var r={},one=function(list,pick,def){return list.indexOf(pick)>=0?pick:list.indexOf(def)>=0?def:list[0]};
  r.audience=one(PROFILE_AUDIENCES,prof.audience,app.defaultAudience);
  r.ageBand=r.audience==="family"?"7-11":"12+";
  r.length=one(PROFILE_LENGTHS,prof.length,app.defaultLength);
  r.style=one(Object.keys(env.looks),prof.style,wall.style);
  /* the mode (ThemeModeRule.Shown): the visitor's, Phone = the phone's own; no pick: the wall's Default Mode (follow = the phone's), then the theme's */
  var wm=wall.mode==="follow"?env.phoneMode:wall.mode,picks=[prof.mode==="phone"?env.phoneMode:prof.mode,wm,env.themeMode];r.mode=env.modes[0];
  for(var i=0;i<picks.length;i++)if(env.modes.indexOf(picks[i])>=0){r.mode=picks[i];break}
  r.text=prof.text==="phone"||!TEXT_STEPS[prof.text]?"m":prof.text;r.step=TEXT_STEPS[r.text];
  return r}
// The whole profile resolved, in Unity's order: base -> style -> mode -> knobs -> text step. Pure: every input is an argument.
// prof = P.profile, app = D.app, wallAt(options) = the theme's picks for those options (wallThemeAt: the app's default, the wall's
// override over it, each knob the cell of the options; wallAt(null) = the wall's own defaults only), env = {looks: {key: {picks}}, modes:
// [keys], themeMode, phoneMode, phoneReduce}
function profileResolve(prof,app,wallAt,env){var r=profileOptions(prof,app,wallAt(null),env),A=app.audiences[r.audience]||{},W=wallAt({style:r.style,mode:r.mode});
  /* the knobs: the cell of the visitor's style and mode, the audience's named option over it, the style's own picks over both (the
     style's and the audience's picks leave R1 together in P3.5b3: in cells, Expert's Sharp would beat Playful's Round) */
  r.picks={};SCOPE_KNOB_SLOTS.forEach(function(k){var lp=env.looks[r.style].picks||{};r.picks[k]=lp[k]||A[k]||W[k]});r.picks.style=r.style;
  /* the motion: the rule's home is the motion service (reduceMotionFor): {reduce, calm, why} */
  r.motion=reduceMotionFor(prof.motion,r.picks.motion,!!env.phoneReduce);
  return r}
// The environment the browser gives the resolver: the theme's looks and modes, the phone's appearance and Reduce Motion (the preview
// bar's stand-in first, LAB.phone.reduce: null = this computer's own)
function profileEnv(){var looks={};themeOptions("style").forEach(function(o){looks[o.option]={picks:o.picks||{}}});var W=typeof window!=="undefined"?window:{};
  var mm=function(q){return!!(W.matchMedia&&W.matchMedia(q).matches)};
  return{looks:looks,modes:D.theme.modes.map(function(m){return m.key}),themeMode:D.theme.defaultMode,phoneMode:mm("(prefers-color-scheme: dark)")?"dark":"light",phoneReduce:LAB.phone&&LAB.phone.reduce!=null?!!LAB.phone.reduce:mm("(prefers-reduced-motion: reduce)")}}
// The profile the phone shows now (cheap: about 6 ms for 1000 calls, measured in the page)
function profileNow(){return profileResolve(P.profile,D.app,wallThemeAt,profileEnv())}
// The audience now, its definition, the visit length now, its definition (Reduce Motion as resolved: services/motion.js, motionNow)
function audienceNow(){return profileNow().audience}
function audienceDef(){return D.app.audiences[audienceNow()]}
function lengthNow(){return profileNow().length}
function lengthDef(){return D.app.times[lengthNow()]}
// The mascot's liveliness: the audience's named pick, else the guide's own (Guide › the mascot)
function guideLife(){return audienceDef().mascotLife||D.guide.life}
// One visitor choice (the bar, Settings, Who's exploring): written to P.profile, then one profileChanged. src "settings": a pick in the
// phone's Settings (the Editor's bar may hold its own options then: editor/kit.js, profileChanging). One dimension changes alone
function setProfile(k,v,src){emit("profileChanging",k,v,src);P.profile[k]=v;emit("profileChanged",k,src)}
// The options of a profile on the five dimensions (the bar's tabs): the resolved style, mode, language, audience and visit length
function profileDims(prof){var o=profileOptions(prof,D.app,wallThemeAt(null),profileEnv());return{style:o.style,mode:o.mode,lang:langResolve(prof.lang,D.wall.langs,langEnv()).lang,audience:o.audience,length:o.length}}
// Forget: every field of the visitor's profile back to a new visitor's (the visitor's defaults), and nothing in D
function profileForget(){P.profile=profileDefaults();emit("profileChanged","forget")}
