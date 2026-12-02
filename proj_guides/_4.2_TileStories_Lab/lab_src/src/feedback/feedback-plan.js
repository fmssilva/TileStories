/* The Feedback domain's pure rules (round The developer's notes, calls 225-226; Node-testable, no DOM, no state). What the visitor tells
   the museum and what the app measures, to "decided":
   - the readable message (fbMessageText): a content correction or addition as a person reads it in an email, the where (place › block
     › field), the current text, the proposed text, the language and the app's version; the developer applies it by hand in the POI
     Editor (no import, no Apply button: the developer, 30 Nov);
   - the one event schema (fbEvent): an anonymous id, the session, the event (open, complete, time, error, answer, consent), the
     feature, the audience, the look, the variant; every other field dropped (no name, no words typed, no place on the phone);
   - the anonymous id (fbAnonId) and the variant pick (fbPick): a hash of the id and the experiment, so a visitor keeps one option for
     the visit and the same id always gets the same one;
   - the standard questionnaires' scores: SUS (Brooke 1996, 0-100) and UEQ-S (Schrepp et al. 2017, pragmatic, hedonic, overall, -3..3);
   - the visitor's one row (fbSheetRow) and its CSV (fbCsv): what the Apps Script writes for the thesis, one row a visitor.
   Unity PROPOSED: FeedbackMessageRule, MetricsEventRule, ExperimentRule, QuestionnaireScoreRule, StudySheetRow (plain C#, EditMode-tested). */
var FB_RULES={schema:1,stars:5,id_len:10};
/* the event's fields, in order: everything else is dropped */
var FB_EVENT_FIELDS=["v","id","session","t","ev","feature","what","ms","n","aud","look","len","lang","adapt","cond","variant","study","app","build"];
/* the evs are the declared event list v1's (services/study-plan.js STUDY_EVENTS, round L2e): a pair it does not declare is dropped */
/* the standard instruments' words: fixed (a study compares to the published norms, so an author never edits them). The Portuguese is a
   draft until the validated versions are put in (SUS-PT, Martins et al. 2015; the UEQ's official Portuguese): the Unity backlog */
var FB_SUS=[T("I think that I would like to use this app frequently.","Acho que gostaria de usar esta app com frequência."),
  T("I found the app unnecessarily complex.","Achei a app desnecessariamente complexa."),T("I thought the app was easy to use.","Achei a app fácil de usar."),
  T("I think that I would need the support of a technical person to be able to use this app.","Acho que precisaria da ajuda de um técnico para conseguir usar esta app."),
  T("I found the various functions in this app were well integrated.","Achei que as várias funções desta app estavam bem integradas."),
  T("I thought there was too much inconsistency in this app.","Achei que havia demasiada inconsistência nesta app."),
  T("I would imagine that most people would learn to use this app very quickly.","Imagino que a maioria das pessoas aprenderia a usar esta app muito depressa."),
  T("I found the app very cumbersome to use.","Achei a app muito complicada de usar."),T("I felt very confident using the app.","Senti-me muito confiante a usar a app."),
  T("I needed to learn a lot of things before I could get going with this app.","Precisei de aprender muitas coisas antes de conseguir usar esta app.")];
/* UEQ-S: eight pairs, the first four pragmatic, the last four hedonic; 7 points between the two words */
var FB_UEQS=[[T("obstructive","obstrutiva"),T("supportive","condutora")],[T("complicated","complicada"),T("easy","fácil")],[T("inefficient","ineficiente"),T("efficient","eficiente")],
  [T("confusing","confusa"),T("clear","evidente")],[T("boring","aborrecida"),T("exciting","emocionante")],[T("not interesting","desinteressante"),T("interesting","interessante")],
  [T("conventional","convencional"),T("inventive","original")],[T("usual","comum"),T("leading edge","inovadora")]];

/* a correction or an addition as a person reads it. m: {kind: correction | addition, place, block, field, now, proposed, note, lang, app, at}
   -> the subject and the body (plain text, one fact a line) */
function fbMessageText(m){var add=m.kind==="addition",where=[m.place,m.block,m.field].filter(Boolean).join(" › ");
  var lines=[(add?"Add something":"Suggest a correction")+" · "+(where||"the app"),"",
    "Where: "+(where||"(not given)"),add?null:"Now: "+(m.now?"“"+m.now+"”":"(empty)"),(add?"To add: ":"Proposed: ")+"“"+(m.proposed||"")+"”",
    m.source?"Source: "+m.source:null,"Language: "+(m.lang||"")+" · App: "+(m.app||studyVersion()),m.at?"Sent: "+m.at:null,"","Apply it by hand in the POI Editor: "+(where||"the app")+"."];
  return{subject:"TileStories · "+(add?"an addition":"a correction")+" · "+(m.place||"the app"),body:lines.filter(function(x){return x!==null}).join("\n")}}

/* one event, cleaned to the schema. base: the visit's {id, session, aud, look, len, lang, variant, study}; e: {ev, feature, what, ms} */
function fbEvent(base,e){var out={};if(!e||!studyEventOk(e.feature,e.ev))return null;var src=Object.assign({v:FB_RULES.schema,app:APP_VERSION.version,build:APP_VERSION.build},base||{},e||{});
  FB_EVENT_FIELDS.forEach(function(k){if(src[k]!==undefined&&src[k]!==null&&src[k]!=="")out[k]=src[k]});if(out.what!=null)out.what=String(out.what).slice(0,40);
  if(out.variant)out.variant=Object.assign({},out.variant);if(out.ms!=null)out.ms=Math.max(0,Math.round(+out.ms||0));return out}

/* the anonymous id: random letters and digits, never derived from the phone or the visitor (r: a function giving 0..1) */
function fbAnonId(r){var A="abcdefghjkmnpqrstuvwxyz23456789",s="";for(var i=0;i<FB_RULES.id_len;i++)s+=A[Math.floor((r||Math.random)()*A.length)%A.length];return"v-"+s}
/* FNV-1a, 32 bits */
function fbHash(s){var h=0x811c9dc5;s=String(s);for(var i=0;i<s.length;i++){h^=s.charCodeAt(i);h=Math.imul(h,0x01000193)>>>0}return h>>>0}
/* the option a visitor gets in an experiment: the same id and experiment always the same option */
function fbPick(id,exp){var o=exp&&exp.options||[];if(!o.length)return null;return o[fbHash(id+"|"+exp.id)%o.length]}

/* SUS: ten answers 1-5 -> 0-100 (odd items: answer - 1, even items: 5 - answer, the sum x 2.5); null when one is missing */
function susScore(a){if(!a||a.length!==10||a.some(function(x){return!(x>=1&&x<=5)}))return null;var s=0;a.forEach(function(x,i){s+=i%2===0?x-1:5-x});return s*2.5}
/* UEQ-S: eight answers 1-7 (the left word 1) -> {pragmatic, hedonic, overall} on -3..3 */
function ueqsScore(a){if(!a||a.length!==8||a.some(function(x){return!(x>=1&&x<=7)}))return null;var v=a.map(function(x){return x-4}),m=function(L){return Math.round(L.reduce(function(s,x){return s+x},0)/L.length*100)/100};
  return{pragmatic:m(v.slice(0,4)),hedonic:m(v.slice(4)),overall:m(v)}}

/* the visitor's one row (the study sheet): events of one id -> {id, session, first, last, minutes, opened, completed, errors, variant, stars, sus, ueq_p, ueq_h} */
function fbSheetRow(events){var E=(events||[]).filter(Boolean);if(!E.length)return null;var t=E.map(function(e){return Date.parse(e.t)||0}).filter(Boolean),c=function(k){return E.filter(function(e){return e.ev===k}).length},
    ans=function(f){var x=E.filter(function(e){return e.ev==="answer"&&e.feature===f}).pop();return x?x.what:""},v=E.filter(function(e){return e.variant}).map(function(e){return e.variant}).pop()||{};
  return{id:E[0].id,session:E[0].session||"",first:t.length?new Date(Math.min.apply(null,t)).toISOString():"",last:t.length?new Date(Math.max.apply(null,t)).toISOString():"",
    minutes:t.length?Math.round((Math.max.apply(null,t)-Math.min.apply(null,t))/60000):0,opened:c("open"),completed:c("complete"),errors:c("error"),
    variant:Object.keys(v).sort().map(function(k){return k+"="+v[k]}).join(";"),stars:ans("stars"),sus:ans("sus"),ueq_p:ans("ueq_p"),ueq_h:ans("ueq_h")}}
var FB_SHEET_COLS=["id","session","first","last","minutes","opened","completed","errors","variant","stars","sus","ueq_p","ueq_h"];
function fbCsv(rows){var q=function(v){v=String(v==null?"":v);return/[",\n]/.test(v)?'"'+v.replace(/"/g,'""')+'"':v};
  return[FB_SHEET_COLS.join(",")].concat((rows||[]).filter(Boolean).map(function(r){return FB_SHEET_COLS.map(function(k){return q(r[k])}).join(",")})).join("\n")}
