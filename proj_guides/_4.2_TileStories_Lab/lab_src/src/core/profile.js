/* The profile model (merge P1b.2, THEME_MAP.md §3): one model for who is visiting and how they read the app.
   P.profile: the visitor's choices (the profile bar, Settings, Who's exploring write the same fields; Forget clears them):
     audience  family | explorer | expert            (the age band is derived: Family 7-11, Explorer and Expert 12+)
     time      "" (the audience's own) | quick | classic | deep   (Expert forces deep: its content is denser and longer)
     look      auto (the audience's look) | premium | playful
     mode      phone | light | dark                  (phone = the wall's Default Mode, then the theme's)
     text      phone | s | m | l | xl                (phone = the phone's own size: the Lab previews it as m)
     motion    phone | reduced                       (the phone's Reduce Motion, or still; services/motion.js resolves it with the
                                                     wall's level follow | calm | reduced: reduceMotionFor)
     lang      "" (no pick: the wall's Opens in decides) | a wall language's code   (services/language.js resolves it: langNow)
     asked     the visitor answered Who's exploring (or skipped it)
   D.app: the author's definitions (config.json app settings, guess: AudienceSettings, TimeSettings): D.app.audiences.<a> picks
   named options (define, assign, place: never a value overridden one by one), D.app.times.<k>, D.app.onboarding.askAudience.
   profileResolve() is the one resolution, pure (tests/test10i runs it in Node): base -> look -> mode -> knobs -> text step. The
   phone applies it once per profileChanged (core/theme.js swaps one class per dimension on every marked root).
   Unity: the visitor's profile (PlayerPrefs, guess) and a plain C# ProfileResolver over AudienceSettings / TimeSettings. */
var PROFILE_AUDIENCES=["family","explorer","expert"],PROFILE_TIMES=["quick","classic","deep"],PROFILE_MODES=["phone","light","dark"],
  PROFILE_TEXTS=["phone","s","m","l","xl"],PROFILE_MOTIONS=["phone","reduced"];
/* the text steps, one multiplier each over every text, precomputed into the sizes (no calc() in USS) */
var TEXT_STEPS={s:0.9,m:1,l:1.2,xl:1.36};
/* each audience picks named options: "" = the wall's own (its look, its roundness, its density) or the guide's own liveliness (Explorer:
   Guide › the mascot › Liveliness decides) */
D.app.audiences={
  family:{look:"playful",time:"quick",roundness:"",density:"",ornaments:"stickers",mascotLife:"lively",character:"",guidancePreset:"family",hidden:{}},
  explorer:{look:"",time:"classic",roundness:"",density:"",ornaments:"base",mascotLife:"",character:"",guidancePreset:"first",hidden:{}},
  expert:{look:"",time:"deep",roundness:"sharp",density:"",ornaments:"off",mascotLife:"calm",character:"",guidancePreset:"expert",hidden:{"b:b_quiz":1}}};
/* each time: about how long (shown to the visitor), the steps a Quick tour leaves out, the deep parts a Deep tour adds */
D.app.times={quick:{minutes:10,shortTour:true,deepDive:false},classic:{minutes:30,shortTour:false,deepDive:false},deep:{minutes:60,shortTour:false,deepDive:true}};
/* where Who's exploring is asked: at the app's start (the first pages), on the first card, or never (every visitor an Explorer) */
D.app.onboarding={askAudience:"card"};
// The visitor's profile as a new visitor has it (Forget puts it back)
function profileDefaults(){return{audience:"explorer",time:"",look:"auto",mode:"phone",text:"phone",motion:"phone",lang:"",asked:false}}
P.profile=profileDefaults();P.profile.asked=true;   /* the Lab's visitor has answered: Try (App › Profiles) asks again */

// The whole profile resolved, in Unity's order: base -> look -> mode -> knobs -> text step. Pure: every input is an argument.
// prof = P.profile, app = D.app, wall = the theme's picks (wallTheme(): the app's default, the wall's override over it), env = {looks: {key: {picks}}, modes: [keys], themeMode, phoneMode, phoneReduce}
function profileResolve(prof,app,wall,env){var r={},A,look;
  r.audience=PROFILE_AUDIENCES.indexOf(prof.audience)>=0?prof.audience:"explorer";A=app.audiences[r.audience]||{};
  r.ageBand=r.audience==="family"?"7-11":"12+";
  r.timeLocked=r.audience==="expert";
  r.time=r.timeLocked?"deep":PROFILE_TIMES.indexOf(prof.time)>=0?prof.time:PROFILE_TIMES.indexOf(A.time)>=0?A.time:"classic";
  /* the look: the visitor's pick, else (auto) the audience's, else the wall's */
  look=prof.look!=="auto"&&env.looks[prof.look]?prof.look:env.looks[A.look]?A.look:env.looks[wall.look]?wall.look:Object.keys(env.looks)[0];r.look=look;
  /* the mode (ThemeModeRule.Shown): the visitor's, then the wall's Default Mode (follow = the phone's), then the theme's */
  var wm=wall.mode==="follow"?env.phoneMode:wall.mode,picks=[prof.mode,wm,env.themeMode];r.mode=env.modes[0];
  for(var i=0;i<picks.length;i++)if(env.modes.indexOf(picks[i])>=0){r.mode=picks[i];break}
  /* the knobs: the wall's option, the audience's named option over it, the look's own picks over both */
  r.picks={};["accent","roundness","density","glass","motion","edges","cards","shadows","focus"].forEach(function(k){var lp=env.looks[look].picks||{};r.picks[k]=lp[k]||A[k]||wall[k]});r.picks.look=look;
  r.text=prof.text==="phone"||!TEXT_STEPS[prof.text]?"m":prof.text;r.step=TEXT_STEPS[r.text];
  /* the motion: the rule's home is the motion service (reduceMotionFor): {reduce, calm, why} */
  r.motion=reduceMotionFor(prof.motion,r.picks.motion,!!env.phoneReduce);
  return r}
// The environment the browser gives the resolver: the theme's looks and modes, the phone's appearance and Reduce Motion (the preview
// bar's stand-in first, LAB.phone.reduce: null = this computer's own)
function profileEnv(){var looks={};themeOptions("look").forEach(function(o){looks[o.option]={picks:o.picks||{}}});var W=typeof window!=="undefined"?window:{};
  var mm=function(q){return!!(W.matchMedia&&W.matchMedia(q).matches)};
  return{looks:looks,modes:D.theme.modes.map(function(m){return m.key}),themeMode:D.theme.defaultMode,phoneMode:mm("(prefers-color-scheme: dark)")?"dark":"light",phoneReduce:LAB.phone&&LAB.phone.reduce!=null?!!LAB.phone.reduce:mm("(prefers-reduced-motion: reduce)")}}
// The profile the phone shows now (cheap: about 6 ms for 1000 calls, measured in the page)
function profileNow(){return profileResolve(P.profile,D.app,wallTheme(),profileEnv())}
// The audience now, its definition, the time now, its definition (Reduce Motion as resolved: services/motion.js, motionNow)
function audienceNow(){return profileNow().audience}
function audienceDef(){return D.app.audiences[audienceNow()]}
function timeNow(){return profileNow().time}
function timeDef(){return D.app.times[timeNow()]}
// The mascot's liveliness: the audience's named pick, else the guide's own (Guide › the mascot)
function guideLife(){return audienceDef().mascotLife||D.guide.life}
// One visitor choice (the bar, Settings, Who's exploring): written to P.profile, then one profileChanged
function setProfile(k,v){P.profile[k]=v;if(k==="audience")P.profile.time="";emit("profileChanged",k)}
// Forget: every field of the visitor's profile back to a new visitor's, and nothing in D
function profileForget(){P.profile=profileDefaults();emit("profileChanged","forget")}
