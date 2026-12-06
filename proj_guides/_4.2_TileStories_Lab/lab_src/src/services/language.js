/* The language service (merge P2.3a, LANG_MOTION_MAP.md §3.1): the one home of the visitor's language and of everything that decides by
   language. The visitor's pick is P.profile.lang ("" = no pick: the wall decides), written through setProfile("lang") like every other
   choice (core/profile.js) and cleared by Forget; the wall's part is D.wall.langs (Languages & Terms). Nothing outside this file compares a
   language code to a literal ("pt", "en"): a word goes in the word table (core/words.js), a locale comes from langLocale(), a grammar rule
   from a pack (langPack), a number or a list from fmtNum / fmtList; check_structure.js counts both (0).
   Unity: LanguageService (plain C#: the language now, LanguageChanged) over CardLanguageRule.Shown (langResolve, given the phone's
   language, opens_in and near_region: proposed parameters), CardStrings.Find (wordFor), CultureInfo.GetCultureInfo(locale) (fmtNum). */

/* the languages an author may add (Languages & Terms › + Add language): code, name, its locales (the first the default). Right-to-left
   languages (Arabic, Hebrew) stay out until the app supports right-to-left (merge plan §5 call 13) */
var LANGPICK=[["en","English",["en-GB","en-US","en-IE","en-AU"]],["pt","Português (Portugal)",["pt-PT","pt-BR"]],["fr","Français",["fr-FR","fr-BE","fr-CA","fr-CH"]],
  ["es","Español",["es-ES","es-MX"]],["de","Deutsch",["de-DE","de-AT","de-CH"]],["it","Italiano",["it-IT","it-CH"]],["pt-BR","Português (Brasil)",["pt-BR"]],
  ["nl","Nederlands",["nl-NL","nl-BE"]],["sv","Svenska",["sv-SE"]],["da","Dansk",["da-DK"]],["nb","Norsk bokmål",["nb-NO"]],["fi","Suomi",["fi-FI"]],["pl","Polski",["pl-PL"]],
  ["cs","Čeština",["cs-CZ"]],["hu","Magyar",["hu-HU"]],["ro","Română",["ro-RO"]],["el","Ελληνικά",["el-GR"]],["tr","Türkçe",["tr-TR"]],["ru","Русский",["ru-RU"]],
  ["uk","Українська",["uk-UA"]],["hi","हिन्दी",["hi-IN"]],["zh-Hans","中文（简体）",["zh-CN","zh-SG"]],["zh-Hant","中文（繁體）",["zh-TW","zh-HK"]],["ja","日本語",["ja-JP"]],
  ["ko","한국어",["ko-KR"]],["ca","Català",["ca-ES"]],["gl","Galego",["gl-ES"]],["eu","Euskara",["eu-ES"]]];
/* the wall's languages (config.json WallConfigData: CardSettings.languages + the proposed language_locales, opens_in, near_region):
   list      each language: its code, its name, its locale (the BCP-47 tag the voices, speech recognition, the AI and the numbers use)
   fallback  the language the phone opens in when the visitor's is not one of the wall's (never a word's stand-in: an empty word
             shows nothing, call 37 b)
   opensIn   the first open: "phone" (the phone's language when the wall has it) | "fallback"
   near      a phone in the same language but another region (pt-BR, the wall pt-PT): "use" | "fallback" */
D.wall.langs={list:[{code:"en",name:"English",locale:"en-GB"},{code:"pt",name:"Português (Portugal)",locale:"pt-PT"}],fallback:"en",opensIn:"phone",near:"use"};

// A language's locales, its default first (from the Add list; a code it lacks is its own locale)
function langLocales(code){var r=LANGPICK.filter(function(x){return x[0]===code})[0];return r?r[2].slice():[String(code||"")]}
// A wall language's locale: its own, else its code's default
function langLocaleOf(l){return l&&(l.locale||langLocales(l.code)[0])||""}

/* ----- the resolver: which language the phone shows. Pure: every input is an argument (tests/test10o runs it in Node).
   pick = P.profile.lang ("phone": the visitor follows the phone's language, whatever Opens in says; "": no pick), langs = D.wall.langs, env = {phone: "pt-BR"} (the phone's language, a BCP-47 tag)
   returns {lang, locale, fallback, why}: why "picked" | "phone" | "phone, another region" | "fallback" ----- */
function langResolve(pick,langs,env){langs=langs||{};var list=(langs.list||[]).filter(function(l){return l&&l.code}),
    find=function(c){return list.filter(function(l){return l.code===c})[0]||null},fb=find(langs.fallback)||list[0]||null,
    out=function(l,why){return{lang:l?l.code:"",locale:langLocaleOf(l),fallback:fb?fb.code:"",why:l?why:"no language"}};
  /* 1. the visitor's pick, when the wall offers it */
  var follow=pick==="phone";if(pick&&!follow&&find(pick))return out(find(pick),"picked");
  /* 2. the phone's language: the wall's exact locale or code; with near "use", the same language in another region */
  var ph=String(env&&env.phone||"").replace("_","-").toLowerCase();
  if((follow||langs.opensIn!=="fallback")&&ph){
    var ex=list.filter(function(l){return l.code.toLowerCase()===ph||langLocaleOf(l).toLowerCase()===ph})[0];if(ex)return out(ex,"phone");
    var base=ph.split("-")[0],nr=langs.near!=="fallback"&&list.filter(function(l){return l.code.toLowerCase().split("-")[0]===base||langLocaleOf(l).toLowerCase().split("-")[0]===base})[0];
    if(nr)return out(nr,"phone, another region")}
  /* 3. the fallback, else the first language */
  return out(fb,"fallback")}

/* ----- the page's side ----- */
var LANG_FORCE=null;
// The phone's language as the browser gives it (the preview bar's stand-in first)
function langEnv(){var n=typeof navigator!=="undefined"?navigator.language||"":"";return{phone:LAB.phone&&LAB.phone.lang||n}}
// The language now: {lang, locale, why} (a Lab tool rendering another language for a moment: withLang)
function langNow(){if(LANG_FORCE)return{lang:LANG_FORCE,locale:langLocale(LANG_FORCE),fallback:D.wall.langs.fallback,why:"for a moment"};return langResolve(P.profile.lang,D.wall.langs,langEnv())}
// A language's locale (the language now when none is named)
function langLocale(code){code=code||langNow().lang;var l=(D.wall.langs.list||[]).filter(function(x){return x.code===code})[0];return l?langLocaleOf(l):langLocales(code)[0]}
// A language's name: the wall's, else the Add list's, else its code
function langName(code){code=code||langNow().lang;var l=(D.wall.langs.list||[]).filter(function(x){return x.code===code})[0],r=LANGPICK.filter(function(x){return x[0]===code})[0];return l&&l.name||r&&r[1]||String(code||"")}
// A language's name as the visitor reads it (the language segments of Onboarding and Settings): the wall's name, its region in brackets
// dropped when no other wall language shares its base ("Português", unless the wall also has Brazilian Portuguese; V3 #2)
function langShown(code){var n=langName(code),l=(D.wall.langs.list||[]).filter(function(x){return x.code===code})[0],base=function(x){return String(langLocaleOf(x)||x.code).split("-")[0]};
  if(!l||(D.wall.langs.list||[]).some(function(x){return x!==l&&base(x)===base(l)}))return n;return n.replace(/\s*\([^)]*\)\s*$/,"")}
// The wall's languages, each with its readiness for visitors (Languages & Terms › Ready for visitors): its words (have of all, a content word in every audience; the
// retired ones left out; an audience a word leaves empty in every language says nothing there by design, e.g. Expert's show beat), each published
// voice set's lines in it, the grammar pack's missing parts
function langsOffered(){var keys=Object.keys(D.words.tx).filter(function(k){return typeof TXOWN==="undefined"||TXOWN[k]!=="retired"}),ok=function(v){return v!=null&&String(v).trim()!==""},
    none=function(k,a){return(D.wall.langs.list||[]).every(function(l){return!ok(scopeWordCell(D.words.tx[k],{lang:l.code,audience:a}))})};
  return(D.wall.langs.list||[]).map(function(l){return{code:l.code,name:l.name,locale:langLocaleOf(l),
    words:{have:keys.filter(function(k){return PROFILE_AUDIENCES.every(function(a){return ok(scopeWordCell(D.words.tx[k],{lang:l.code,audience:a}))||none(k,a)})}).length,all:keys.length},
    voices:voiceSets().filter(function(s){return!s.private&&!VOICE_DEV_ONLY[s.provider]}).map(function(s){var c=voiceCoverageIn(s.id,l.code);return{id:s.id,name:voiceSetVoices(s.id),have:c.have,all:c.all}}),
    pack:langPackMissing(l.code)}})}
// The AI's language: how a museum guide speaks it (the agent's pack), else its name and its locale
function aiLanguage(code){code=code||langNow().lang;return langPack("ai.language",code)||langName(code)+" ("+langLocale(code)+")"}
// A language's name in English, for the Editor's own words ("no game in Portuguese")
function langNameEn(code){try{return new Intl.DisplayNames(["en"],{type:"language"}).of(code)||String(code)}catch(e){return String(code)}}
// Render something in another language for a moment (the voice script, the self-test, the guidance's checks): put back even on an
// error, nothing emitted
function withLang(code,fn){var keep=LANG_FORCE;LANG_FORCE=code||null;try{return fn()}finally{LANG_FORCE=keep}}

/* ----- words: a word's cell for the language and the audience, or nothing (merge P3.5b4-b5, calls 37 b, 41 a: an empty word shows the
   visitor nothing; the Editor's word box marks it ⚠ so the author confirms it, editor/kit.js kWords). The cell is core/scope.js's
   scopeWordCell: a content word's language · audience cell, an interface word's language cell; no other language or audience stands in for
   it, and no key of the word is looked at but that cell's. A blank text (only spaces) is empty; a list per cell (a block's items) comes
   back as its list, an empty one as []. No entry at all (a word the code names that the table lacks): the key, so the gap shows.
   aud: the audience (the visitor's now when omitted). Unity: CardStrings.Get / the content table, the fallback chain off (PROPOSED) ----- */
function wordFor(o,lang,key,aud){if(o==null)return key||"";if(typeof o!=="object")return String(o);
  var v=scopeWordCell(o,{lang:lang||langNow().lang,audience:aud||audienceNow()});if(Array.isArray(v))return v;return v!=null&&String(v).trim()!==""?v:""}

/* ----- numbers and lists in the language's own form (merge plan §5 call 13: always, no Editor row) ----- */
// A number: o.decimals (at most), o.lang (the language now)
function fmtNum(n,o){o=o||{};try{return new Intl.NumberFormat(langLocale(o.lang),{maximumFractionDigits:o.decimals!=null?o.decimals:2}).format(+n)}catch(e){return String(n)}}
// A list "A, B and C": o.lang; o.and an authored word ({en, pt}) used where it has the language (else the language's own); the comma
// before the last item where the language's pack asks for it (English: the serial comma)
function fmtList(items,o){o=o||{};items=(items||[]).map(String);var lang=o.lang||langNow().lang;if(items.length<2)return items.join("");
  var and=o.and&&o.and[lang]!=null&&String(o.and[lang]).trim()?String(o.and[lang]).trim():"";
  if(!and){try{return new Intl.ListFormat(langLocale(lang),{type:"conjunction"}).format(items)}catch(e){return items.join(", ")}}
  return items.slice(0,-1).join(", ")+(items.length>2&&langPack("list.serial",lang)?", ":" ")+and+" "+items[items.length-1]}

/* ----- grammar packs: each owner registers its per-language rules and their plain form (emit("lang.packs", R): R.add(part, {en, pt},
   plain, what)). A language with no pack gets the plain form (the name as written, no reading of dates), never English's (call 13) ----- */
var LANG_PACKS=null;
function langPacks(){var n=extPoint("lang.packs").length;if(LANG_PACKS&&LANG_PACKS.n===n)return LANG_PACKS.parts;
  var R={parts:{},add:function(part,by,plain,what){R.parts[part]={by:by,plain:plain,what:what||part}}};emit("lang.packs",R);LANG_PACKS={n:n,parts:R.parts};return R.parts}
// One part of a language's pack, or its plain form
function langPack(part,lang){var p=langPacks()[part];lang=lang||langNow().lang;if(!p)return undefined;return p.by.hasOwnProperty(lang)?p.by[lang]:p.plain}
// What a language's pack lacks, for the Editor (Ready for visitors): [{part, what}]
function langPackMissing(code){var ps=langPacks();return Object.keys(ps).filter(function(k){return!ps[k].by.hasOwnProperty(code)}).map(function(k){return{part:k,what:ps[k].what}})}
on("lang.packs",function(R){R.add("list.serial",{en:true,pt:false},false,"the comma before a list's last item")});

/* ----- the phone's language for screen readers and hyphenation: lang and dir on the phone's root ----- */
function langMark(){if(typeof ph==="undefined"||!ph)return;var n=langNow();ph.setAttribute("lang",n.locale||n.lang);ph.setAttribute("dir","ltr")}
on("renderPhone.after",langMark);on("profileChanged",langMark);on("configChanged",langMark);
