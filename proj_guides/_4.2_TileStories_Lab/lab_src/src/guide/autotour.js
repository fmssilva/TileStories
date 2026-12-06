/* The guide's automatic tour (guidance round 16): a tour made from a Detail Card's blocks, the default of every point with no written tour,
   which the Editor can switch to, compare, make its own and edit. tourFromCard(card, story, lang, opts) is one pure function: it returns
   steps in the written tour's own shape ({id, view, ref, act, wait, text}), so every part of the guide plays it unchanged (the captions, the
   focus, Azu, the panel, the games on the tour, Audiences, the scheduler, Ask Azu, the voices). Step 0 is always the teaser at the hero
   (the point's name, one hook from the card, what the tour covers and its minutes); then one step per block in the card's order by its
   kind's rule (AT_RULES: Guide › 7.2 The tour › Tour from the card › What each block says); links between the steps made from each
   block's own words, never the same twice in a row (round 16b); never a fact twice (round 16b: atFactKeys); the end step a line of recap
   and "Ask me anything". It says the card's own words and the link words only (atCheck proves it, with the word caps, no sentence twice,
   no fact twice and the links). A tour under 2 minutes is "a short tour" (round 16b). A point's tour: D.tour.tours[point] (src: written | card; the
   written tour once it exists; made: copied by Make it mine; dismissed: blocks the notice no longer names; ai: the stored lines of
   Make it more fluid… with AI). D.tour.guideSteps is the open point's tour: its written one, or the one made from its card, made again from
   the card whenever the phone is drawn and no tour plays.
   Unity: GuideTourBuilder.FromCard(DetailCard, language, rules) in plain C# (EditMode tests on the same cards), run by the POI Editor and
   at load for a marker with no GuideScript asset; its link words are CardStrings keys (at_*); the AI lines are stored in the marker's
   GuideScript asset by the Editor; a line with no recorded clip goes to the TTS path Ask Azu's answers take (the device voice or
   ElevenLabs, as the voice settings say) */
/* atLong (call 42 b): a first sentence over the step's word limit is Kept whole (said in full, its step marked ⚠ "runs long" in the
   list: the guide never stops mid-sentence; the default) or Cut with "…" at the limit */
D.guide.autoAI=false;D.guide.atCap=40;D.guide.atLong="whole";D.guide.atTeaserCap=45;D.guide.atStoryMax=6;D.guide.atHook="auto";
/* each block kind's rule: what the guide does at a block of that kind (the first value the default; a kind with nothing to tell skips) */
var AT_RULES={
 "inline":{opts:[["read","Read its words (a flip card: try it)"],["show","Say its first sentence"],["skip","Skip"]]},
 "story":{opts:[["read","Open it, then read its pages"],["show","Open it and say its title"],["skip","Skip"]]},
 "quick_facts":{opts:[["facts","The two or three strongest, as one sentence"],["skip","Skip"]]},
 "status":{opts:[["say","Say its condition"],["skip","Skip"]]},
 "actions":{opts:[["skip","Skip (buttons, nothing to tell)"],["show","Show it"]]},
 "timeline":{opts:[["ends","Its first and last dates"],["all","Every date"],["skip","Skip"]]},
 "compare_points":{opts:[["show","Say the two points it compares"],["skip","Skip"]]},
 "dialogue":{opts:[["show","Say its first line"],["skip","Skip"]]},
 "gallery":{opts:[["show","Show it with its caption"],["skip","Skip"]]},
 "before_after":{opts:[["try","Try it: the visitor drags"],["show","Show it with its two labels"],["skip","Skip"]]},
 "hotspot_image":{opts:[["show","Show it: tap a spot"],["skip","Skip"]]},
 "video":{opts:[["show","Show it with its caption"],["skip","Skip"]]},
 "model_3d":{opts:[["show","Show it: turn it with a finger"],["skip","Skip"]]},
 "panorama_360":{opts:[["show","Show it: drag to look around"],["skip","Skip"]]},
 "audio_guide":{opts:[["skip","Skip (the guide already speaks)"],["show","Show it"]]},
 "place_in_ar":{opts:[["skip","Skip (an action)"],["show","Show it"]]},
 "knowledge_check":{opts:[["try","Try it: the visitor answers"],["show","Say the question"],["skip","Skip"]]},
 "poll":{opts:[["show","Say its question"],["skip","Skip"]]},
 "collect":{opts:[["skip","Skip (a stamp, nothing to tell)"],["show","Show it"]]},
 "feedback":{opts:[["skip","Skip (asks the visitor)"],["show","Show it"]]},
 "wall_locator":{opts:[["skip","Skip (navigation)"],["show","Show it"]]},
 "today_map":{opts:[["skip","Skip (navigation)"],["show","Show it"]]},
 "related":{opts:[["skip","Skip (links)"],["show","Show it"]]},
 "practical_info":{opts:[["skip","Skip (visit details, not the story)"],["show","Say its first row"]]},
 "sources":{opts:[["skip","Skip (credits)"],["show","Show it"]]},
 "nav_contents":{opts:[["skip","Skip (navigation)"],["show","Show it"]]}};
D.guide.atRule={};Object.keys(AT_RULES).forEach(function(k){D.guide.atRule[k]=AT_RULES[k].opts[0][0]});
var AT_HOOKS=[["auto","Automatic: the story's first sentence, else the subtitle, else the first fact"],["line","The subtitle"],["fact","The first fact"],["story","The story's first sentence"]];
D.tour.tours={painting:{src:"written"}};
COMP.s7auto=["Guide","Tour from the card"];FOCUS.s7auto=["main",".hero","full"];

/* ----- the pure parts: words, sentences, caps ----- */
function atWords(t){return(String(t||"").match(/\S+/g)||[]).length}
/* a sentence ends at . ! ? …, never after a title's abbreviation ("D. Manuel I", "St. George") or c. (circa) */
function atSentences(t){return String(t||"").trim().split(/(?<=[.!?…])(?<!\b(?:D|Dr|St|Sta|Sto|Mr|Mrs|c)\.)\s+(?=[^\s])/).filter(Boolean)}
function atNorm(s){return String(s).toLowerCase().replace(/[^\p{L}\p{N}]+/gu," ").trim()}
function atEnd(t){t=String(t||"").trim();return!t||/[.!?…]$/.test(t)?t:t+"."}
/* the first word in lower case, mid-sentence, when it is a common word (not a name): the base list or a word the card writes in lower case */
var AT_LOWER={en:"the a an for in on at by from with about around over under almost nearly some its it this that there here where when what later then today one two three four five six seven eight nine ten hundred",
  pt:"o a os as um uma uns umas durante em no na nos nas por para com de do da cerca quase mais hoje depois antes quando onde dois duas três quatro cinco cem"};
function atLowerFirst(t,lang,ok){var m=/^(\S+)/.exec(t||"");if(!m)return t;var w=m[1].replace(/[^\p{L}]/gu,""),lw=w.toLowerCase();
  if(!w||w===w.toLowerCase()||w.length>1&&w===w.toUpperCase())return t;if((" "+langPack("at.lower",lang)+" ").indexOf(" "+lw+" ")<0&&!(ok&&ok(w)))return t;return t.charAt(0).toLowerCase()+t.slice(1)}
/* a name the card writes with a capital mid-sentence (Philip, Tagus, Praça) stays as written; any other word may go lower case mid-sentence */
function atProper(parts){var p={};parts.forEach(function(x){atSentences(x).forEach(function(sen){(sen.match(/[\p{L}][\p{L}'’-]*/gu)||[]).forEach(function(w,i){if(i>0&&/^\p{Lu}/u.test(w))p[w]=1})})});return p}
/* a fact as words: its label and its value joined as a phrase when the label leads into it (a preposition, a participle: "Royal home for
   about 250 years", "Built in the 1580s", "Lost 1 November 1755"), else with a colon ("River: the Tagus") */
var AT_LEAD={en:/(\b(for|in|on|at|by|under|since|until|from|of|out|with)|ed|lost|built)$/i,pt:/(\b(durante|em|no|na|nos|nas|de|do|da|desde|até|com|por)|ado|ada|ido|ida|ído|to|ta)$/i};
function atFact(f,lang,lf,first){var lab=first?f[0]:lf(f[0]),re=langPack("at.lead",lang);return re.test(f[0].trim())?lab+" "+lf(f[1]):lab+": "+lf(f[1])}
/* round 17 (the developer): a single fact left to tell is said as a sentence: a label that is a participle (Lost, Built, Laid out) becomes
   "it was lost on 1 November 1755" ("foi perdido a 1 de novembro de 1755"); any other is the fact as a phrase ("In the paintings: …") */
var AT_PART={en:/^(?:lost|built|laid|made|founded|begun|rebuilt|opened|finished|\p{L}+ed)\b/iu,pt:/^\p{L}+(?:ad[oa]s?|id[oa]s?|íd[oa]s?|t[oa]s?)$/iu};
var AT_DAY={en:/^\d{1,2}\s+\p{L}+\s+\d{3,4}$/u,pt:/^\d{1,2}\s+de\s+\p{L}+\s+de\s+\d{3,4}$/u};
function atOneFact(f,lang,lf,W){var lab=String(f[0]).trim(),val=String(f[1]).trim(),first=(lab.match(/^\S+/)||[""])[0];
  if(langPack("at.part",lang).test(langPack("at.partFirst",lang)?first:lab)){var v=langPack("at.day",lang).test(val)?fmt(W("at_fact_on"),val):lf(val);return fmt(W("at_fact_was"),lab.charAt(0).toLowerCase()+lab.slice(1)+" "+v)}
  /* a label that starts with a preposition goes on with a comma ("in the paintings, ships at anchor off the palace"), any other as a phrase */
  if(langPack("at.prep",lang).test(lab))return lab+", "+lf(val);return atFact(f,lang,lf,true)}
var AT_PREP={en:/^(in|on|at|by|under|from|near|inside|outside|during)\b/i,pt:/^(em|no|na|nos|nas|sob|junto|durante|perto|dentro|fora)\b/i};
/* round 17: a step's deep part in words (Tell me more): a text's further sentences as they are, the facts left out ("A few more: …"),
   a gallery's pictures; units already in the tour's case.
   Round 17b (the Architect, from the developer's rule that Azu is a warm storyteller, never a list): a gallery's deep part is a warm lead from
   its set (Azu's intro lines › A gallery's Tell me more, d.lead: {0} the pictures) and the captions said as a guide would, one after another
   ("Swipe through and you'll find the square with the palace and its corner tower by the river, then the ruins the earthquake left…"): each
   caption without its medium ("A painting of", "Uma gravura das": atPicPhrase), joined by "then" and "and" (at_then, at_and). With no line
   in the set, at_more_pics. Only the card's words and the lead. Unity: GuideTourBuilder.DeepPictures, the same rule */
var AT_MEDIUM={en:/^(?:a|an|the)\s+(?:painting|engraving|drawing|photo|photograph|picture|print|map|plan|sketch|watercolou?r|illustration|etching)\s+of\s+/i,
  pt:/^(?:uma?|o|a)\s+(?:pintura|gravura|desenho|fotografia|foto|imagem|ilustração|mapa|planta|esboço|aguarela)\s+(de|da|do|das|dos)\s+/i};
function atPicPhrase(c,lang){var re=langPack("at.medium",lang),m=re.exec(c);if(!m)return c;var art={da:"a ",do:"o ",das:"as ",dos:"os "}[(m[1]||"").toLowerCase()]||"";return art+c.slice(m[0].length)}
function atPicsSay(u,W,lang){if(u.length<2)return u.join("");return u[0]+", "+W("at_then")+" "+atJoin(u.slice(1),lang)}
function atDeepText(d,lang,W){if(!d||!d.units||!d.units.length)return"";var u=d.units.map(function(x){return x.t});
  if(d.kind==="pics"){var ph=atPicsSay(u,W,lang),l=d.lead&&d.lead.t?String(d.lead.t).trim():"",t=!l?fmt(W("at_more_pics"),ph):/\{0\}/.test(l)?fmt(l,ph):/[:,]$/.test(l)?l+" "+ph+".":l+" "+ph.charAt(0).toUpperCase()+ph.slice(1)+".";
    return t.charAt(0).toUpperCase()+t.slice(1)}
  if(d.kind==="facts")return fmt(W("at_more_facts"),u.join(", "));return u.join(" ")}
/* a long text in its first sentences, up to the cap; a first sentence over it: whole (Kept whole), said in full, over = the words over
   the cap; else cut at the cap with … (Cut with "…") */
function atCapText(t,cap,whole){var ss=atSentences(t),out=[],n=0,over=0;for(var i=0;i<ss.length;i++){var w=atWords(ss[i]);if(out.length&&n+w>cap)break;out.push(ss[i]);n+=w}
  var r=out.join(" ");if(atWords(r)>cap){if(whole)over=atWords(r)-cap;else r=(r.match(/\S+/g)||[]).slice(0,cap-1).join(" ").replace(/[,;:]$/,"")+"…"}return{text:r,cut:r!==String(t).trim(),over:over}}
/* a list "A, B and C" in the language's own form, with the tour's own word for "and" where it has the language (services/language.js) */
function atJoin(items,lang){return fmtList(items,{lang:lang,and:D.words.tx.at_and})}
/* the automatic tour's grammar, per language (services/language.js's langPack): a language with none reads its facts plainly */
on("lang.packs",function(R){var NEVER=/(?!)/;
  R.add("at.lower",AT_LOWER,"","the automatic tour: the words a fact's label may start with in lower case");R.add("at.lead",AT_LEAD,NEVER,"a fact's label that leads into its value with no colon");
  R.add("at.part",AT_PART,NEVER,"a fact's label that is a participle (Lost, Built)");R.add("at.partFirst",{en:false,pt:true},false,"the participle read on the label's first word");
  R.add("at.day",AT_DAY,NEVER,"a date read as a day");R.add("at.prep",AT_PREP,NEVER,"a fact's label that is a place phrase");R.add("at.medium",AT_MEDIUM,NEVER,"a picture's caption naming its medium");
  R.add("at.months",AT_MONTHS,[],"the months, for the dates in the facts");R.add("at.monthDe",{en:"",pt:"\\s+de"},"","the word between a day, a month and a year");
  R.add("at.numw",AT_NUMW,{},"numbers in words");R.add("at.ref",AT_REF,NEVER,"a year after before or after");
  R.add("at.this",{en:[],pt:[[/\b([Dd])e este\b/g,"$1este"],[/\bem este\b/g,"neste"],[/\bEm este\b/g,"Neste"]]},[],"a preposition joined to this");
  R.add("at.decadeYear",{en:false,pt:true},false,"a decade read by its year");R.add("at.linkWords",{en:"",pt:" deste neste"},"","the link words' joined forms")});
/* a tour's seconds at a voice's speed, the lines in language lang (the text's own, never the visitor's: one length in every language): each line by the one estimator (services/voice.js lineSecs: its rendered words, else 170 a minute) */
function atSecs(texts,speed,lang){return texts.reduce(function(a,t){return a+lineSecs(t||" ",speed||1,lang)},0)}
function atMins(secs){return Math.max(1,Math.ceil(secs/60-.15))}
/* a story row's words, in one language: a paragraph, a heading, a before and after, or what it shows (its short title, its text, a caption) */
function atRowSays(r,lang){var x=function(o){var t=wordIn(o,lang);return typeof plainTerms==="function"?plainTerms(t):t};
  if(r.kind==="paragraph")return{kind:"par",text:x(r.c&&r.c.text)};if(r.kind==="heading")return{kind:"head",text:x(r.c&&r.c.text)};
  var parts=r.pattern?(r.slots||[]):[r.c||{}],texts=[],caps=[],ba=false;
  parts.forEach(function(p){if(!p)return;if(p.before&&p.after)ba=true;if(p.title)texts.push(x(p.title));if(p.text)texts.push(x(p.text));if(p.cap)caps.push(x(p.cap))});
  if(r.kind==="before_after")ba=true;texts=texts.filter(Boolean);caps=caps.filter(Boolean).map(function(c){return c.replace(/\s*·\s*\d+:\d+\s*$/,"")});
  var short=function(t){return atWords(t)<=6&&!/[.!?…]$/.test(t)},lead=texts.filter(short)[0]||"",body=texts.filter(function(t){return!short(t)}).sort(function(a,b){return atWords(b)-atWords(a)})[0]||"";
  return{kind:ba?"ba":body?"show":caps.length?"cap":"none",lead:lead,text:body,cap:caps[0]||"",title:texts.filter(short).slice(-1)[0]||""}}

/* ----- guidance round 16b (the developer, 2026-11-12): never a fact twice. A fact's keys, from each sentence or each item of a list (a
   fact, an event): its numbers (a year, a decade, a date, a number in digits or in words: "about 250 years" and "Two hundred and fifty
   years" are the same key, n:250) and its proper names (a run of capitalized words, the first word of a sentence only when the card writes
   it with a capital mid-sentence; a title such as King or D. left out: "King Manuel I" and "Manuel I" are p:manuel i). A year after
   before, after, since or until is a reference, not a fact; a bare year repeats a date of that year (1755 after 1 November 1755). A
   sentence, a fact or an event whose keys were all said already is not said again (one with a new fact stays); the point's own name is
   no sentence's fact (every line is about it) but it is a fact item's (River: the Tagus, after the teaser named the Tagus). A fact of the
   Quick Facts that a later sentence of the tour tells (all its keys in one sentence) is left to that sentence: the fuller telling wins,
   as the teaser's hook takes the strongest. Unity: the same keys in GuideTourBuilder (FactKeys), EditMode-tested on the same cards ----- */
var AT_MONTHS={en:"january february march april may june july august september october november december".split(" "),pt:"janeiro fevereiro março abril maio junho julho agosto setembro outubro novembro dezembro".split(" ")};
var AT_NUMW={en:{one:1,two:2,three:3,four:4,five:5,six:6,seven:7,eight:8,nine:9,ten:10,eleven:11,twelve:12,thirteen:13,fourteen:14,fifteen:15,sixteen:16,seventeen:17,eighteen:18,nineteen:19,twenty:20,thirty:30,forty:40,fifty:50,sixty:60,seventy:70,eighty:80,ninety:90,hundred:100,thousand:1000},
  pt:{um:1,uma:1,dois:2,duas:2,"três":3,quatro:4,cinco:5,seis:6,sete:7,oito:8,nove:9,dez:10,onze:11,doze:12,treze:13,catorze:14,quatorze:14,quinze:15,dezasseis:16,dezesseis:16,dezassete:17,dezessete:17,dezoito:18,dezanove:19,dezenove:19,vinte:20,trinta:30,quarenta:40,cinquenta:50,sessenta:60,setenta:70,oitenta:80,noventa:90,cem:100,cento:100,duzentos:200,duzentas:200,trezentos:300,trezentas:300,quatrocentos:400,quatrocentas:400,quinhentos:500,quinhentas:500,seiscentos:600,setecentos:700,oitocentos:800,novecentos:900,mil:1000}};
var AT_REF={en:/\b(before|after|since|until|till)\s+$/i,pt:/\b(antes\s+de|depois\s+de|desde|até|após)\s+$/i};
var AT_TITLES=/^(king|queen|prince|princess|saint|st|lord|lady|rei|rainha|príncipe|princesa|d|dom|dona|são|santo|santa|sto|sta)$/i,AT_ARTS=/^(the|a|an|o|os|as|um|uma)$/i;
/* a text's fact keys. o: proper (the words the card writes with a capital mid-sentence), all (every capitalized word: a name), not (keys
   left out: the point's name, for a sentence) */
function atFactKeys(t,lang,o){o=o||{};var s=String(t||""),keys=[],add=function(k){if(keys.indexOf(k)<0)keys.push(k)},mo=langPack("at.months",lang),de=langPack("at.monthDe",lang),mre=mo.length?"("+mo.join("|")+")":"(?!)";
  var blank=function(m){return m.replace(/\S/g,"§")};
  s=s.replace(new RegExp("\\b(\\d{1,2})"+de+"\\s+"+mre+de+"\\s+(\\d{3,4})\\b","gi"),function(m,d,mn,y){add("d:"+(+d)+"-"+(mo.indexOf(mn.toLowerCase())+1)+"-"+y);return blank(m)});
  s=s.replace(new RegExp("\\b"+mre+de+"\\s+(\\d{3,4})\\b","gi"),function(m,mn,y){add("m:"+(mo.indexOf(mn.toLowerCase())+1)+"-"+y);return blank(m)});
  s=s.replace(/\b(\d{3}0)s\b|\bdécada\s+de\s+(\d{3}0)\b/gi,function(m,a,b){add("c:"+(a||b));return blank(m)});
  s.replace(/\b\d{1,3}(?:[,\u00a0\u202f ]\d{3})+\b|\b\d+\b/g,function(m,at){var v=+m.replace(/\D/g,"");if(v>=1000&&v<=2100){if(!langPack("at.ref",lang).test(s.slice(0,at)))add("y:"+v)}else if(v>=10)add("n:"+v);return m});
  var nw=langPack("at.numw",lang),toks=[],re=/[\p{L}\p{N}]+(?:['’-][\p{L}\p{N}]+)*/gu,m;while((m=re.exec(String(t||""))))toks.push({w:m[0],at:m.index});
  /* a number in words: a run of number words (and / e between them) */
  for(var i=0;i<toks.length;i++){var lw=toks[i].w.toLowerCase();if(nw[lw]==null)continue;var tot=0,cur=0,j=i;
    for(;j<toks.length;j++){var x=toks[j].w.toLowerCase();if((x==="and"||x==="e")&&j>i&&j+1<toks.length&&nw[toks[j+1].w.toLowerCase()]!=null)continue;var v=nw[x];if(v==null)break;
      if(v===100&&(x==="hundred"))cur=(cur||1)*100;else if(v===1000){tot+=(cur||1)*1000;cur=0}else cur+=v}
    var val=tot+cur;if(val>=20)add("n:"+val);i=j-1}
  /* a proper name: a run of capitalized words (do, da, de, of between them; a roman numeral after a name), its title and article left out */
  var start=function(k){var b=String(t).slice(0,toks[k].at).replace(/["“‘'«(¿¡\s]+$/,"");return!b||/[.!?…]$/.test(b)&&!/\b(D|Dr|St|Sta|Sto|Mr|Mrs|c)\.$/.test(b)};
  var cap=function(k){var w=toks[k].w;if(!/^\p{Lu}/u.test(w)||mo.indexOf(w.toLowerCase())>=0)return false;if(start(k)&&!o.all&&!(o.proper&&o.proper[w]))return false;return true};
  for(var a=0;a<toks.length;a++){if(!cap(a))continue;var run=[toks[a].w],b=a+1;
    for(;b<toks.length;b++){var y=toks[b].w;if(cap(b)||/^[IVX]+$/.test(y)&&run.length){run.push(y);continue}if(/^(do|da|dos|das|de|of)$/.test(y)&&b+1<toks.length&&cap(b+1)){run.push(y);continue}break}
    a=b-1;while(run.length&&(AT_TITLES.test(run[0])||AT_ARTS.test(run[0])))run.shift();while(run.length&&/^(do|da|dos|das|de|of)$/.test(run[run.length-1]))run.pop();
    if(!run.length||run.length===1&&run[0].length<2)continue;var key="p:"+run.join(" ").toLowerCase();
    if(o.not&&o.not.some(function(n){var nw=n.slice(2).split(" ");return key.slice(2).split(" ").every(function(x){return nw.indexOf(x)>=0})}))continue;add(key)}
  return keys}
/* a key already said: the same key, or a bare year said as a date of that year */
function atKnown(said,k){if(said[k])return true;var m=/^y:(\d+)$/.exec(k);return!!m&&Object.keys(said).some(function(x){return/^[dm]:/.test(x)&&x.split("-").pop()===m[1]})}
/* the points's name as keys (its proper names) */
function atNameKeys(name,lang){return atFactKeys(name,lang,{all:true}).filter(function(k){return/^p:/.test(k)})}

/* ----- guidance round 16c (the developer, 2026-11-12): warm, motivating intro lines, not a robot presenting blocks ("Now the story." is
   now "Let's get to know the story of the Ribeira Palace: there's a lot to discover."). Each kind of block that opens a step has a set of
   lines in Azu's voice, a warm storyteller's, EN and PT (AT_INTRO_SETS; the words at_in_<set>_<n>, owner s7auto; D.guide.atIntro[set]
   the keys in force, edited in Guide › 7.2 The tour › Tour from the card › What each block says › Azu's intro lines: add, edit, remove,
   back to the defaults). Deterministic, no AI: a line is picked by the point and the step (the point's place among POINTS plus the set's
   place, then the next line of the set: stable for a point, different across the points), never the same line twice in a tour, the
   point's name ({point}, through nameIn and nameJoin) in at most two intro lines of a tour (a third says at_name_it, "this place"), each
   line under its cap (D.guide.atIntroCap, 20 words; a longer one is never picked and its row says so). A line ending with : or , leads
   into the block's own words, which keep their content ("Here's something I love: the square through three centuries."; a timeline's
   date, a callout's heading), any other line is a sentence before them ("I love this part. What was inside: …"); a story's paragraphs go
   on with no line. Round 16b's link words (at_link_*) are gone. Unity: the sets are CardStrings keys (at_in_*) in a GuideIntroSets asset,
   GuideTourBuilder.PickIntro(set, pointIndex, used), EditMode-tested on the same cards ----- */
var AT_INTRO_SETS=[["facts","The facts","Quick Facts"],["story","The story, as it opens","Story"],["text","A text","Inline, read in its own words"],["flip","A flip card","Inline with a back"],
  ["callout","A callout","a heading and its words: a story row, an Inline shown with its title"],["pics","A gallery or a picture","Gallery, a story row's picture"],["dates","A timeline","Timeline"],
  ["ba","A before and after","Before and After, a story row's"],["quiz","The quiz","Knowledge Check"],["back","Back on the card","the first block after the story, whatever its kind"],
  ["other","Any other block","Dialogue, Poll, Status, Compare Points, Video, a story row with no heading…"],["end","The end","the tour's last words, after its recap: a thank-you and what to do next on the wall"],
  ["fact1","One fact","Quick Facts with a single fact left to tell: a line that leads into the fact, said as a sentence (“One thing worth knowing: it was lost on 1 November 1755.”)"],
  ["teaser","The teaser's opening","the teaser's second sentence, after the hook: {time} the tour's length (“short tour” under 2 minutes, else “tour of about N minutes”), {0} what the tour covers"],
  ["morepics","A gallery's Tell me more","a gallery's deep part (Tell me more, round 17b): the warm lead into its pictures, {0} the pictures' own captions said one after another (“the square with the palace…, then the ruins the earthquake left and…”)"],
  ["after","After the tour","The mascot's question beside the What next? panel once the tour has ended (round 17c, guide/tour-end.js): warm, never a menu read out; {point} the point's name"],
  ["gameback","Back to the game","The mascot's line when the visitor goes back to a game after asking during it (round 18, guide/game-ask.js): short and warm, picked by the point, never the same twice in a row; {point} the point's name"]];
/* the Editor's order of the sets (round 17: the teaser's opening first, one fact after the facts) */
var AT_INTRO_SHOW=["teaser","facts","fact1","story","text","flip","callout","pics","morepics","dates","ba","quiz","back","other","end","after","gameback"];
var AT_INTRO_DEF={};AT_INTRO_SETS.forEach(function(x){AT_INTRO_DEF[x[0]]=Object.keys(D.words.tx).filter(function(k){return k.indexOf("at_in_"+x[0]+"_")===0}).sort(function(p,q){return+p.split("_").pop()-+q.split("_").pop()})});
D.guide.atIntro=JSON.parse(JSON.stringify(AT_INTRO_DEF));D.guide.atIntroCap=20;
function atIntroSalt(set){var i=AT_INTRO_SETS.findIndex(function(x){return x[0]===set});return i<0?0:i}
/* where a tour's k-th line of a set starts (P6.6): its point's seed and the set's place, then a stride of one line per point with a
   card, so the points' first lines differ and a second use takes a line no other point's first use takes (seed + k: the next
   point's first line, "Look closely at the pictures:" said in two tours). A set has at least as many lines as the tours use */
function atIntroStart(seed,set,k){return seed+atIntroSalt(set)+k*Math.max(1,Object.keys(POINTS).length)}
function atIntroLabel(set){var x=AT_INTRO_SETS.filter(function(y){return y[0]===set})[0];return x?x[1]:set}
/* a set's lines in one language (its key, its words, its place in the set, whether a language names the point, its most words in any
   language: a line over the cap in one language is left out in all, so EN and PT pick the same line): empty lines left out */
function atIntroLines(set,lang){return(D.guide.atIntro[set]||[]).map(function(k,i){var o=D.words.tx[k]||{};return{key:k,i:i,text:String(wordIn(o,lang)).trim(),name:langCodes().some(function(l){return/\{point\}/.test(wordIn(o,l))}),max:Math.max.apply(null,langCodes().map(function(l){return atIntroWords(wordIn(o,l))}))}}).filter(function(x){return x.text})}
/* an intro line's words, the name counted as one word (its cap) */
function atIntroWords(t){return atWords(String(t||"").replace(/\{point\}/g,"X"))}
/* the point's seed: its place among the points with a card (else a number from its id) */
function atSeed(poi){var i=Object.keys(POINTS).indexOf(poi);if(i>=0)return i;var h=0;String(poi||"").split("").forEach(function(c){h=(h*31+c.charCodeAt(0))%997});return h}
/* the name a third time: "this place" / "este lugar" (de este: deste, em este: neste) */
function atNoName(t,it,lang){var r=nameIn(t,"{point}",it,lang);langPack("at.this",lang).forEach(function(x){r=r.replace(x[0],x[1])});return r}
/* where a fact was said, for the step list's skipped blocks (round 16c) */
function atPlace(kind){return kind?"by the "+kind:"in the teaser"}

/* the tour from a card, in one language. card: its blocks in order; story: the story's rows; opts: name (the point's), line (its
   subtitle), says(block) (its words in this language: blockSays), W(key) (a word of the tour in this language), rules, cap, teaserCap,
   storyMax, hook, speed, lowerOk(word), proper (the card's words written with a capital mid-sentence); round 16c: intro(set) (its lines in
   this language: atIntroLines), introCap, seed (the point's), introForce ({set, key}: a demo's line). Returns the steps, each with at:
   {key, block, kind, rule, lk (its intro's set), ik (its line's key), ii (its place in the set), link (the intro as said), ls (where it
   comes from), lw (the block's own words it leads into), body, units (each fact unit: its words t and keys k), cut}; steps.said: each
   block with nothing new and why (round 16c: it has no step). A first pass without the Quick Facts finds the facts a later sentence
   tells (o.later) */
function tourFromCard(card,story,lang,o){
  if(!o.pre&&!o.later){var pre=tourFromCard(card,story,lang,Object.assign({},o,{pre:true})),fi=card.findIndex(function(b){return b.kind==="quick_facts"}),later=[];
    if(fi>=0)pre.forEach(function(s){var bi=s.at&&s.at.block?card.findIndex(function(b){return b.id===s.at.block}):-1;if(bi>fi&&s.at.kind!=="timeline")(s.at.units||[]).forEach(function(u){if(u.k.length)later.push({k:u.k,at:atPlace(s.at.kind)})})});
    o=Object.assign({},o,{later:later})}
  var W=o.W,steps=[],said={},facts={},skipped=[],hookSrc="",lf=function(t){return atLowerFirst(t,lang,o.lowerOk)},nameKeys=atNameKeys(o.name,lang);
  var keysOf=function(t,item){return atFactKeys(t,lang,{proper:o.proper,not:item?null:nameKeys})};
  var old=function(t,item){var k=keysOf(t,item);return k.length>0&&k.every(function(x){return atKnown(facts,x)})};
  var fresh=function(t){return atSentences(t).filter(function(x){var n=atNorm(x);return n&&!said[n]&&!old(x)}).join(" ")};
  /* each fact key keeps where it was first said (the teaser, or a block), for the reason a block has no step */
  var mark=function(t,item,at){atSentences(t).forEach(function(x){said[atNorm(x)]=1});keysOf(t,item).forEach(function(k){if(!facts[k])facts[k]=at||"in the teaser"})};
  /* round 16c (the developer): a block with nothing new has no step; the Editor's list names it and says why (its facts said where) */
  var whyOf=function(keys,what){var was=[],later=[];keys.forEach(function(k){var p=facts[k],m=/^y:(\d+)$/.exec(k);
      if(!p&&m)Object.keys(facts).some(function(x){if(/^[dm]:/.test(x)&&x.split("-").pop()===m[1]){p=facts[x];return true}return false});
      if(p){if(was.indexOf(p)<0)was.push(p);return}(o.later||[]).some(function(L){if(L.k.indexOf(k)>=0){if(later.indexOf(L.at)<0)later.push(L.at);return true}return false})});
    return"nothing new: its "+(what||"words")+(was.length?" were said "+atJoin(was,"en"):"")+(later.length?(was.length?" and":"")+" are told later "+atJoin(later,"en"):"")+(was.length||later.length?"":" were said already")};
  /* a step: its words with what was said left out; the story's opening may be its intro line alone */
  var dup={},add=function(st,set,body,b,rule,x){x=x||{};var raw=body;body=fresh(body);var lone=!body&&set==="story"&&st.act==="open";
    if(!body&&!lone){if(b&&!dup[b.id])dup[b.id]=whyOf(keysOf(raw,x.items),x.what);return null}var at=atPlace(b?b.kind:null);
    var units=x.units||atSentences(body).map(function(s){return{t:s,k:keysOf(s)}});units.forEach(function(u){mark(u.t,x.items,at)});mark(body,false,at);
    st.at={key:st.id,block:b?b.id:null,kind:b?b.kind:null,rule:rule||"",lk:set||null,lw:x.lw||"",ls:"",body:body,units:units,gen:true};steps.push(st);return st};
  /* round 17: Tell me more: a step's deep part, the words its rule left out, each unit with its fact keys; candidates now (no sentence
     said, no unit whose facts were all said), checked against the later steps at the end (deep pass); never in the first pass */
  var deepOf=function(st,kind,units){if(o.pre||!st||!st.at)return;var u=(units||[]).filter(function(x){var n=atNorm(x.t);return n&&!said[n]&&!(x.k.length&&x.k.every(function(k){return atKnown(facts,k)}))});if(u.length)st.at.deep={kind:kind,units:u}};
  var restOf=function(full,shown){if(/…$/.test(shown))return[];return atSentences(full).slice(atSentences(shown).length).map(function(x){return{t:x,k:keysOf(x)}})};
  var rules=o.rules||{},rule=function(k){var r=AT_RULES[k];return r?(rules[k]||r.opts[0][0]):"skip"};
  /* the hook: the subtitle, the story's first sentence or the first fact, by the Editor's Hook */
  var storyB=card.filter(function(b){return b.kind==="story"&&rule("story")!=="skip"})[0],factsB=card.filter(function(b){return b.kind==="quick_facts"})[0];
  var storyFirst=storyB?atSentences(o.says(storyB).text)[0]||"":"",ff=factsB?(o.says(factsB).facts||[])[0]:null,firstFact=ff?atFact(ff,lang,lf,true):"";
  var pick=o.hook==="line"?["line"]:o.hook==="fact"?["fact"]:o.hook==="story"?["story"]:["story","line","fact"],hook="";
  pick.some(function(k){var v=k==="line"?o.line:k==="story"?storyFirst:firstFact;if(v&&(k!=="story"||atWords(v)<=o.teaserCap-14)){hook=atSentences(v)[0];hookSrc=k;return true}return false});
  if(hook)mark(hook,hookSrc==="fact","in the teaser");nameKeys.forEach(function(k){facts[k]="in the teaser"});var teaser={id:"a0",view:"main",ref:"hero",act:"teaser"};steps.push(teaser);
  /* one step per block, in the card's order; each opens with its kind's intro set (after the story: Back on the card's) */
  var lastView="main";
  card.forEach(function(b){var k=b.kind,rl=rule(k),w=o.says(b);if(rl==="skip"){skipped.push({block:b.id,kind:k,why:(AT_RULES[k]?AT_RULES[k].opts.filter(function(x){return x[0]==="skip"})[0][1]:"Skip")});return}
    var id="a:"+b.id,base={id:id,view:"main",ref:"b:"+b.id},back=lastView==="story",st=null;
    var mk=function(act,set,body,extra,x){st=add(Object.assign({},base,{act:act},extra||{}),back?"back":set,body,b,rl,x);if(st)lastView=st.view;return st};
    var bare=function(t){return String(t||"").replace(/[.:!?…]+$/,"").trim()};
    if(k==="story"){var rows=story||[],first=rows[0];var open=add({id:id,view:first?"story":"main",ref:first?"r:"+first.id:"b:"+b.id,act:"open"},"story",atEnd(w.title),b,rl);if(open)lastView=open.view;
      if(rl!=="read"||!first)return;var n=0,lead="";
      rows.slice(1).forEach(function(r){if(n>=o.storyMax)return;var rs=atRowSays(r,lang),rid="a:r:"+r.id,rb={id:rid,view:"story",ref:"r:"+r.id},s2=null;
        if(rs.kind==="head"){lead=rs.text;return}
        /* a paragraph goes on with the story, with no intro line */
        if(rs.kind==="par"){var c=atCapText(rs.text,o.cap,o.whole);s2=add(Object.assign(rb,{act:"read"}),null,c.text,b,rl);if(s2){s2.at.cut=c.cut;if(c.over)s2.at.over=c.over;deepOf(s2,"sents",restOf(rs.text,c.text))}}
        else if(rs.kind==="ba"){var hd=rs.lead||lead,tx=fresh(atEnd(rs.text));s2=add(Object.assign(rb,{act:"show",kind:"request",request:{act:"drag",on:"compare"}}),"ba",(hd?atEnd(hd)+" ":"")+tx+(/drag|arraste/i.test(tx)?"":" "+W("at_try_drag")),b,rl)}
        else if(rs.kind==="show"){var l2=bare(rs.lead||lead),cc=atCapText(rs.text,o.cap-8,o.whole);
          s2=l2?add(Object.assign(rb,{act:"show"}),"callout",atEnd(l2+": "+lf(cc.text)),b,rl,{lw:"its heading “"+l2+"”"}):add(Object.assign(rb,{act:"show"}),"other",atEnd(cc.text),b,rl);if(s2){s2.at.cut=cc.cut;if(cc.over)s2.at.over=cc.over;deepOf(s2,"sents",restOf(rs.text,cc.text))}}
        else if(rs.kind==="cap"){var cp=atEnd(rs.cap),l3=bare(lead);s2=l3?add(Object.assign(rb,{act:"show"}),"callout",atEnd(l3+": "+lf(cp)),b,rl,{lw:"its heading “"+l3+"”"}):add(Object.assign(rb,{act:"show"}),"pics",cp,b,rl,{lw:"its caption"})}
        if(s2){s2.at.key=rid;n++;lead="";lastView="story"}});return}
    if(k==="quick_facts"){if(o.pre)return;var all=(w.facts||[]).filter(function(f){return f[0]&&f[1]}),fs=hookSrc==="fact"?all.slice(1):all.slice(),gone=hookSrc==="fact"&&all[0]?keysOf(atFact(all[0],lang,lf,true),true):[];
      /* a fact said already, or told later by a sentence of the tour (all its keys in one), is left out */
      fs=fs.filter(function(f){var kk=keysOf(atFact(f,lang,lf,true),true),out=kk.length&&(kk.every(function(x){return atKnown(facts,x)})||(o.later||[]).some(function(L){return kk.every(function(x){return L.k.indexOf(x)>=0})}));if(out)gone=gone.concat(kk);return!out});
      /* round 17: the facts beyond three are the step's deep part (Tell me more) */
      var moreF=fs.slice(3).map(function(f){var t=atFact(f,lang,lf,false);return{t:t,k:keysOf(t,true)}});
      fs=fs.slice(0,3);if(w.cat&&fs.length<3&&!old(atFact(w.cat,lang,lf,true),true))fs.push(w.cat);
      if(!fs.length){dup[b.id]=whyOf(gone,"facts");return}
      /* round 17 (the developer): one fact left has its own lines (One fact) and is said as a sentence */
      if(fs.length===1){var one=atOneFact(fs[0],lang,lf,W);mk("show","fact1",atEnd(one.charAt(0).toUpperCase()+one.slice(1)),null,{units:[{t:one,k:keysOf(one,true)}],items:true,what:"facts"});deepOf(st,"facts",moreF);return}
      var ps=fs.map(function(f,i){return atFact(f,lang,lf,!i)}),sen=ps.join(ps.some(function(x){return x.indexOf(": ")>=0})?"; ":", "),units=ps.map(function(x){return{t:x,k:keysOf(x,true)}});
      mk("show","facts",atEnd(sen.charAt(0).toUpperCase()+sen.slice(1)),null,{units:units,items:true,what:"facts"});deepOf(st,"facts",moreF);return}
    if(k==="inline"){if(w.flip&&rl==="read"){mk("show","flip",(w.title?atEnd(w.title)+" ":"")+atEnd(w.text)+" "+W("at_try_flip"),{kind:"request",request:{act:"tap",on:"flip"}});return}
      if(rl==="read"&&b.c&&w.text){var ct=atCapText(w.text,o.cap,o.whole);if(mk("read","text",ct.text)){st.at.cut=ct.cut;if(ct.over)st.at.over=ct.over;deepOf(st,"sents",restOf(w.text,ct.text))}return}
      var th=bare(w.title),fs1=atSentences(w.text)[0]||"";if(mk("show",th?"callout":"other",th?atEnd(th+": "+lf(fs1)):atEnd(fs1),null,{lw:th?"its title “"+th+"”":""}))deepOf(st,"sents",restOf(w.text,fs1));return}
    if(k==="timeline"){/* its first and last events (or all, by its rule), less those whose fact was said, each with its date as said (around 1500, in 1755, in the 1580s) */
      var ev=(w.events||[]).filter(function(e){return e[0]&&e[1]}),gn=[];if(rl==="ends"&&ev.length>2)ev=[ev[0],ev[ev.length-1]];
      ev=ev.map(function(e){var c=/^c\.\s*/.test(e[0]),d=String(e[0]).replace(/^c\.\s*/,""),dec=/^(\d{3}0)s$/.exec(d),
          ds=c?fmt(W("at_date_circa"),d):/^\d{3,4}$/.test(d)?fmt(W("at_date_year"),d):dec?fmt(W("at_date_decade"),langPack("at.decadeYear",lang)?dec[1]:d):d,t=atEnd(ds+", "+lf(e[1]));return{t:t,k:keysOf(t,true)}})
        .filter(function(u){var out=u.k.length&&u.k.every(function(x){return atKnown(facts,x)});if(out)gn=gn.concat(u.k);return!out});
      if(!ev.length){dup[b.id]=whyOf(gn,"dates");return}
      mk("show","dates",atEnd(ev.map(function(u){return u.t.replace(/[.!?…]+$/,"")}).join("; ")),null,{units:ev.map(function(u){return{t:u.t,k:u.k}}),items:true,lw:ev.length>1?"its dates":"its date",what:"dates"});return}
    if(k==="gallery"){var gc=w.cap?fresh(atEnd(w.cap)):"";if(mk("show","pics",gc||fmt(W("at_pics"),w.n||""),null,{lw:gc?"its caption":""}))
        /* round 17: its deep part, the other pictures' captions */
        deepOf(st,"pics",(w.caps||[]).filter(Boolean).map(function(c){var t=lf(atPicPhrase(String(c).replace(/[.!?…]+$/,"").trim(),lang));return{t:t,k:keysOf(t)}}));return}
    if(k==="before_after"){var lb=(w.labels||[]).filter(Boolean),pair=lb.length===2?fresh(atEnd(lb[0]+" "+W("at_and")+" "+lf(lb[1]))):"";
      if(rl==="try")mk("show","ba",(pair?pair+" ":"")+W("at_try_drag"),{kind:"request",request:{act:"drag",on:"compare"}});else mk("show","ba",pair||W("at_show_look"));return}
    if(k==="knowledge_check"){if(!w.q)return;if(rl==="try")mk("show","quiz",atEnd(w.q)+" "+W("at_try_answer"),{kind:"quiz"});else mk("show","quiz",atEnd(w.q));return}
    if(k==="poll"){if(w.q)mk("show","other",atEnd(w.q));return}
    if(k==="status"){if(w.text)mk("show","other",fmt(W("at_status"),lf(w.text)));return}
    if(k==="compare_points"){var p=w.points||[];if(p.length>1)mk("show","other",fmt(W("at_compare"),p[0],p[1]));return}
    if(k==="dialogue"){if(w.lines&&w.lines[0])mk("show","other",atEnd(w.lines[0]));return}
    if(k==="video"){mk("show","pics",(w.cap?atEnd(w.cap)+" ":"")+W("at_show_video"),null,{lw:w.cap?"its caption":""});return}
    if(k==="audio_guide"){mk("show","other",(w.cap?atEnd(w.cap)+" ":"")+W("at_show_look"));return}
    if(k==="hotspot_image"){mk("show","pics",W("at_show_spots"));return}
    if(k==="model_3d"){mk("show","other",W("at_show_model"));return}
    if(k==="panorama_360"){mk("show","pics",W("at_show_360"));return}
    if(k==="practical_info"){var r0=(w.rows||[])[0];mk("show","other",r0?atEnd(r0[0]+": "+r0[1]):W("at_show_look"));return}
    mk("show","other",W("at_show_look"))});
  /* the end: one line of recap (the subtitle, else the story's title, else the first fact: one not said yet, no fact said), then the end's
     line (round 16c: a set too, picked by the point: a thank-you and what to do next on the wall) */
  var recap=[hookSrc!=="line"?o.line:"",storyB?o.says(storyB).title:"",hookSrc!=="fact"?firstFact:""].filter(function(r,i){return r&&r.indexOf(":")<0&&!said[atNorm(r)]&&!old(r,i===2)})[0]||"";
  var endLine=recap?nameIn(fmt(W("at_recap"),"{0}",lf(recap.replace(/[.!?…]+$/,""))),"{0}",o.name,lang):"";
  steps.push({id:"aend",view:"main",ref:"hero",act:"end",at:{key:"aend",block:null,kind:null,rule:"",lk:null,body:endLine,units:[],gen:true}});
  /* round 17: the deep pass. Tell me more never makes a later fact a second telling: a deep unit is kept only when, with it and the deep
     parts kept before it heard, every later unit of the short tour still brings a fact of its own; and no deep unit is a sentence the short
     tour says later. The deep parts never change the short tour (its words, its facts, its minutes) */
  if(!o.pre){var flat=[],nk0={};nameKeys.forEach(function(k){nk0[k]=1});
    var unitsOf=function(s,j){if(j===0)return hook?[{t:hook,k:keysOf(hook,hookSrc==="fact")}]:[];if(s.act==="end")return atSentences(s.at.body).map(function(x){return{t:x,k:keysOf(x)}});return(s.at&&s.at.units)||[]};
    steps.forEach(function(s,j){unitsOf(s,j).forEach(function(u){flat.push({j:j,k:u.k||[],n:atNorm(u.t)})})});
    /* round 17b: a gallery's deep part opens with a line of its set (by the point, like the intro lines; a demo's line forced) */
    var mls=(o.intro?o.intro("morepics"):[]).filter(function(x){return x.max<=(+o.introCap||20)}),nM=0,mLead=function(){if(!mls.length)return null;
      var f=o.introForce&&o.introForce.set==="morepics"?mls.filter(function(x){return x.key===o.introForce.key})[0]:null,x=f||mls[atIntroStart(+o.seed||0,"morepics",nM++)%mls.length];
      return{key:x.key,i:x.i,t:/\{point\}/.test(x.text)?nameIn(x.text,"{point}",o.name,lang):x.text}};
    var Dt={};steps.forEach(function(s,j){var d=s.at&&s.at.deep;if(!d)return;var keep=[];
      d.units.forEach(function(u){if(flat.some(function(x){return x.j>j&&x.n===atNorm(u.t)}))return;var heard=Object.assign({},nk0,Dt);u.k.forEach(function(k){heard[k]=1});
        var kn=Object.assign({},heard),bad=false;flat.forEach(function(x){if(bad)return;if(x.j>j&&x.k.length&&x.k.every(function(k){return atKnown(kn,k)}))bad=true;x.k.forEach(function(k){kn[k]=1})});
        if(bad)return;keep.push(u);u.k.forEach(function(k){Dt[k]=1})});
      if(keep.length){d.units=keep;if(d.kind==="pics")d.lead=mLead();s.at.deepText=atDeepText(d,lang,W)}else delete s.at.deep})}
  /* round 16c: each step's intro line, in the tour's order: from its set, picked by the point and the step (atIntroStart: the seed, the
     set's place, the set's lines used so far, one stride per point), never twice, the name in at most two (a third: "this place"), under its cap */
  var used={},nUsed={},names=0,icap=+o.introCap||20,seed=+o.seed||0;
  var intro=function(set,free){var ls=(o.intro?o.intro(set):[]).filter(function(x){return x.max<=icap}),n=ls.length;if(!n)return null;
    var start=atIntroStart(seed,set,nUsed[set]||0)%n,f=o.introForce&&o.introForce.set===set&&!nUsed[set]?ls.filter(function(x){return x.key===o.introForce.key})[0]:null,p=f&&!used[f.key]?f:null,noname=false,i;
    for(i=0;i<n&&!p;i++){var x=ls[(start+i)%n];if(!used[x.key]&&!(x.name&&names>=2&&!free))p=x}
    for(i=0;i<n&&!p;i++){var y=ls[(start+i)%n];if(!used[y.key]){p=y;noname=true}}
    if(!p)return null;used[p.key]=1;nUsed[set]=(nUsed[set]||0)+1;if(p.name&&!noname&&!free)names++;
    var t=/\{point\}/.test(p.text)?(noname?atNoName(p.text,W("at_name_it"),lang):nameIn(p.text,"{point}",o.name,lang)):p.text;
    return{key:p.key,i:p.i,set:set,text:t.charAt(0).toUpperCase()+t.slice(1),noname:noname}};
  steps.forEach(function(s){if(!s.at||!s.at.lk)return;var it=intro(s.at.lk);if(!it){s.at.lk=null;return}
    s.at.ik=it.key;s.at.ii=it.i;s.at.noname=it.noname;s.at.link=it.text;var lb=atIntroLabel(it.set);s.at.ls=lb.charAt(0).toLowerCase()+lb.slice(1)+", line "+(it.i+1)+(s.at.lw?" · with "+s.at.lw:"")+(it.noname?" · “"+W("at_name_it")+"” for the name, said twice already":"")});
  /* the words: a line ending with : or , leads into the block's own words (lower case), any other line is a sentence before them; a leading
     line before a heading's own colon, or with nothing after it, ends with a full stop */
  steps.forEach(function(s){if(!s.at)return;var l=s.at.link,bd=s.at.body,cap1=function(t){return t.charAt(0).toUpperCase()+t.slice(1)};if(!l){s.text=cap1(bd);return}
    var lead=/[:,]$/.test(l);if(lead&&(!bd||/^[^.!?…:]{1,60}:\s/.test(bd))){l=l.replace(/[:,]$/,".");lead=false}s.at.link=l;
    s.text=l+(bd?" "+(lead?lf(bd):cap1(bd)):"")});
  /* the end's line, after the recap (the name as it comes: the end is not an intro line) */
  var es=steps[steps.length-1],el=es&&es.act==="end"?intro("end",true):null;if(el){es.at.ek=el.key;es.at.ei=el.i;es.text=(es.text?es.text+" ":"")+el.text;es.at.body=es.text}
  /* the teaser: the name, the hook, what the tour covers and how long (its minutes from the whole tour's words at the voice's speed) */
  var has=function(f){return steps.some(f)},cover=[];
  if(has(function(s){return s.at&&s.at.kind==="story"}))cover.push(W("at_cover_story"));
  /* the steps that ask the visitor (their Kind): a Request on a before and after or a flip card, a Quiz */
  var asks=function(on){return function(s){return s.kind==="request"&&(s.request||{}).on===on}};
  if(has(asks("compare")))cover.push(W("at_cover_ba"));
  if(has(asks("flip")))cover.push(W("at_cover_flip"));
  if(has(function(s){return s.at&&s.at.kind==="timeline"}))cover.push(W("at_cover_dates"));
  if(has(function(s){return s.at&&s.at.kind==="gallery"}))cover.push(W("at_cover_pics"));
  if(has(function(s){return s.at&&s.at.kind==="quick_facts"&&s.at.body}))cover.push(W("at_cover_facts"));
  var quiz=has(function(s){return s.kind==="quiz"});cover=cover.slice(0,quiz?2:3);if(quiz)cover.push(W("at_cover_quiz"));
  var nameLine=nameIn("{0}","{0}",o.name,lang),head=hook?atEnd(nameLine+": "+lf(hook).replace(/[.!?…]+$/,"")):atEnd(nameLine);
  if(atWords(head)>o.teaserCap-12)head=atCapText(head,o.teaserCap-12).text;
  /* round 16b (the developer): a tour under 2 minutes is "a short tour" (round 16c: Come along on a short tour: …), from 2 minutes its minutes (Come along for about 3 minutes: …);
     the minutes from the words as said, the teaser's own included (made again until they agree) */
  /* round 17 (the developer): the teaser's opening is a set of Azu's lines too, picked by the point (the four tours open differently);
     {time} its length (under 2 minutes "short tour", else "tour of about N minutes"), {0} what it covers */
  var tlx=function(t,n){var tw=n<2?W("at_time_short"):fmt(W("at_time_min"),n),ln=t.split("{time}").join(tw).split("{0}").join(atJoin(cover,lang));return ln.charAt(0).toUpperCase()+ln.slice(1)};
  var tls=(o.intro?o.intro("teaser"):[]).filter(function(x){return x.max<=icap}),tf=o.introForce&&o.introForce.set==="teaser"?tls.filter(function(x){return x.key===o.introForce.key})[0]:null,tl=tf||null;
  for(var ti=0;ti<tls.length&&!tl;ti++){var tx=tls[(seed+atIntroSalt("teaser")+ti)%tls.length];if(!cover.length||atWords(head+" "+tlx(tx.text,10))<=o.teaserCap)tl=tx}
  if(!tl)tl=tls[(seed+atIntroSalt("teaser"))%Math.max(1,tls.length)]||{key:null,i:-1,text:wordIn(atTxDef("at_in_teaser_1")||{en:"{time}: {0}.",pt:"{time}: {0}."},lang)};
  var tease=function(n){if(!cover.length)return head;return head+" "+tlx(tl.text,n)};
  var rest=steps.slice(1).map(function(s){return s.text}),mins=o.mins||atMins(atSecs([tease(2)].concat(rest),o.speed,lang));
  for(var it=0;it<3&&!o.mins;it++){var m2=atMins(atSecs([tease(mins)].concat(rest),o.speed,lang));if(m2===mins)break;mins=m2}
  teaser.text=tease(mins);teaser.at={key:"a0",block:null,kind:"header",rule:"teaser",lk:null,body:teaser.text,gen:true,hook:hookSrc,mins:mins,tk:tl.key,ti:tl.i};
  steps.skipped=skipped;steps.said=dup;return steps}

/* ----- the quality rules, checked (the Editor's line under the tour, and the tests): the teaser first at the hero (two sentences at most,
   the name, the minutes), each line under its cap, no sentence twice, no two links in a row the same, each block with something to tell
   in the card's order, and nothing said that is not on the card (each word of a line is the card's, the name's or the link words') ----- */
function atCardWords(card,story,hero,lang,parts){var out=[];var push=function(v){if(v==null)return;if(Array.isArray(v))v.forEach(push);else if(typeof v==="object")Object.keys(v).forEach(function(k){if(k!=="id")push(v[k])});else out.push(String(v))};
  card.forEach(function(b){push(blockSays(b,lang))});(story||[]).forEach(function(r){var s=atRowSays(r,lang);push([s.text,s.lead,s.cap,s.title])});if(hero)push([wordIn(hero.title,lang),wordIn(hero.line||UI.line,lang)]);
  return parts?out:out.join(" ")}
function atLinkWords(lang){return Object.keys(D.words.tx).filter(function(k){return/^at_/.test(k)}).map(function(k){return wordIn(D.words.tx[k],lang)}).join(" ")+langPack("at.linkWords",lang)}
/* a step's intro line in one language (a tour from atSteps keeps each language's, at.links) */
function atLinkIn(s,lang){return s.at?(s.at.links&&s.at.links[lang]!=null?s.at.links[lang]:s.at.link||""):""}
function atCheck(steps,lang,src){var r=[],ok=function(name,cond,why){r.push({rule:name,ok:!!cond,why:cond?"":why})},cap=src.cap,tc=src.teaserCap,t0=steps[0]||{},tt=t0.text||"";
  var name=src.name||"";ok("teaser",t0.act==="teaser"&&t0.ref==="hero"&&atSentences(tt).length<=2&&atNorm(tt).indexOf(atNorm(name.replace(/^(the|o|a|os|as)\s+/i,"")))>=0&&/\d|minute|minuto|short|curta/i.test(tt),"step 0 is not the teaser at the hero, with the name and the minutes (or a short tour) in two sentences at most");
  var icap=+src.introCap||20,over=steps.filter(function(s,i){return atWords(s.text)>(i===0?tc:cap+12+icap)});ok("cap",!over.length,over.length+" line"+(over.length>1?"s":"")+" over the cap: "+over.map(function(s){return"“"+String(s.text).slice(0,40)+"…”"}).join(", "));
  var seen={},twice=[];steps.forEach(function(s){atSentences(s.text).forEach(function(x){var k=atNorm(x);if(k&&seen[k])twice.push(x);seen[k]=1})});ok("twice",!twice.length,"said twice: “"+twice.join("”, “")+"”");
  /* round 16c: each intro line from its set (the Editor's lines), at the start of its step, never twice, under its cap; the name in at most two */
  var seenI={},nm=0,badI=[];steps.forEach(function(s){var ln=atLinkIn(s,lang);if(!ln)return;var x=(src.intro?src.intro(s.at.lk):[]).filter(function(y){return y.key===s.at.ik})[0];
    if(!x){badI.push("“"+ln+"” is not a line of "+atIntroLabel(s.at.lk));return}if(seenI[x.key])badI.push("“"+ln+"” said twice");seenI[x.key]=1;if(x.name&&!s.at.noname)nm++;
    if(x.max>icap)badI.push("“"+ln+"” over "+icap+" words");if(String(s.text).indexOf(ln)!==0)badI.push("“"+ln+"” not at its step's start")});
  var se=steps[steps.length-1];if(se&&se.act==="end"&&se.at&&se.at.ek&&!(src.intro?src.intro("end"):[]).some(function(y){return y.key===se.at.ek}))badI.push("the end's line is not a line of The end");
  if(nm>2)badI.push("the name in "+nm+" intro lines (at most 2)");ok("intro",!badI.length,badI.join("; "));
  var want=src.card.filter(function(b){var k=AT_RULES[b.kind];return k&&(src.rules[b.kind]||k.opts[0][0])!=="skip"}).map(function(b){return b.id}),got=[];steps.forEach(function(s){if(s.at&&s.at.block&&got.indexOf(s.at.block)<0)got.push(s.at.block)});
  var miss=want.filter(function(id){return got.indexOf(id)<0&&!(steps.said||{})[id]}),order=got.filter(function(id){return want.indexOf(id)>=0}).join()===want.filter(function(id){return got.indexOf(id)>=0}).join();
  var skipT=steps.filter(function(s){return s.at&&s.at.block&&want.indexOf(s.at.block)<0});
  ok("blocks",!miss.length&&order&&!skipT.length,(miss.length?"no step for "+miss.map(function(id){return atBlockName(byId(src.card,id))}).join(", "):"")+(order?"":" not in the card's order")+(skipT.length?" a skipped kind told: "+skipT.map(function(s){return blockKindName(s.at.kind)}).join(", "):""));
  var have=" "+atNorm(atCardWords(src.card,src.story,src.hero,lang)+" "+name+" "+atLinkWords(lang))+" ",stray=[];
  // a step's time lead-in (world/step-onwall.js: the move and the stop's date, the guide's own words) is not the card's
  steps.forEach(function(s){var tx=String(s.text||""),ld=s.at&&s.at.timeLead&&s.at.timeLead[lang];if(ld&&tx.indexOf(ld)===0)tx=tx.slice(ld.length);atNorm(tx).split(" ").forEach(function(w){if(w&&!/^\d+$/.test(w)&&have.indexOf(" "+w+" ")<0&&stray.indexOf(w)<0)stray.push(w)})});
  ok("card",!stray.length,"words not on the card: "+stray.slice(0,8).join(", "));
  /* round 16b: no fact twice. Each sentence (a list's facts and events each, split at , and ;) with fact keys must bring one not said
     before (the point's name counts as said by the teaser, for a list's item); a Quick Facts item's keys must not all come again in one
     later unit (the fuller telling is the later one's) */
  var nk=atNameKeys(name,lang),known={},units=[],twiceF=[],again=[];
  steps.forEach(function(s,i){var item=s.at&&(s.at.kind==="quick_facts"||s.at.kind==="timeline"),ln=atLinkIn(s,lang),tx=ln&&String(s.text).indexOf(ln)===0?String(s.text).slice(ln.length).trim():s.text;atSentences(tx).forEach(function(x){(item?x.split(/[;,]\s+/):[x]).forEach(function(u){units.push({i:i,t:u,qf:item&&s.at.kind==="quick_facts",k:atFactKeys(u,lang,{proper:src.proper,not:item?null:nk})})})})});
  nk.forEach(function(k){known[k]=1});units.forEach(function(u){if(u.i>0&&u.k.length&&u.k.every(function(k){return atKnown(known,k)}))twiceF.push(u.t);u.k.forEach(function(k){known[k]=1})});
  units.forEach(function(u,j){if(!u.qf||!u.k.length)return;if(units.slice(j+1).some(function(v){return v.i>u.i&&u.k.every(function(k){return v.k.indexOf(k)>=0})}))again.push(u.t)});
  ok("facts",!twiceF.length&&!again.length,(twiceF.length?"a fact said twice: “"+twiceF.join("”, “")+"”":"")+(again.length?(twiceF.length?"; ":"")+"a fact told again later: “"+again.join("”, “")+"”":""));return r}

/* ----- a point's tour: its source, the steps made from its card (with the stored AI lines), its minutes ----- */
function atTour(poi){poi=poi||ui.m&&ui.m.poi||"painting";return D.tour.tours[poi]=D.tour.tours[poi]||{src:"card"}}
function atSrc(poi){poi=poi||ui.m&&ui.m.poi||"painting";var t=atTour(poi);return t.src==="written"&&(t.written||poi===(ui.m&&ui.m.poi||"painting")&&!atIsGen(D.tour.guideSteps))?"written":"card"}
function atIsGen(a){return!!(a&&a.length&&a.every(function(s){return s.act==="intro"||s.at&&s.at.gen}))}
/* a block named for the Editor by its kind's name ("the Before and After"), never its key */
function atBlockName(b){return b?"the "+blockKindName(b.kind):"a block no longer on the card"}
function atOpts(poi,lang){var p=pointOf(poi),hero=p.hero||{},cfg=D.guide,proper=atProper(atCardWords(p.card||[],p.story||[],hero,lang,true)),pid=poi||ui.m&&ui.m.poi||"painting";
  return{name:wordIn(hero.title,lang),line:wordIn(hero.line||(poi==="painting"?UI.line:null),lang),says:function(b){return blockSays(b,lang)},W:function(k){return wordIn(D.words.tx[k],lang)},
    rules:cfg.atRule,cap:+cfg.atCap,whole:cfg.atLong!=="cut",teaserCap:+cfg.atTeaserCap,storyMax:+cfg.atStoryMax,hook:cfg.atHook,speed:typeof guideSpeed==="function"?guideSpeed():1,lowerOk:function(w){return!proper[w]},proper:proper,
    card:p.card||[],story:p.story||[],hero:hero,intro:function(set){return atIntroLines(set,lang)},introCap:+cfg.atIntroCap||20,seed:atSeed(pid),introForce:G.atIntroForce||null}}
/* a made line's words in every language, as one number (the AI's rewrite is kept while the made line it rewrote is the same) */
function atHash(t){var s=langCodes().map(function(l){return String(t&&t[l]||"")}).join(""),h=0;for(var i=0;i<s.length;i++)h=(h*31+s.charCodeAt(i))|0;return String(h)}
/* the tour made from a point's card, in every language (EN's steps, each language's line), with its stored AI lines while the box is ticked */
function atSteps(poi,raw){poi=poi||ui.m&&ui.m.poi||"painting";var p=pointOf(poi),langs=langCodes(),by={};
  langs.forEach(function(l){by[l]=tourFromCard(p.card||[],p.story||[],l,atOpts(poi,l))});
  /* round V7d: one length in every language, the tour's own sum (the longest language's: never promise less than is said); each
     language's teaser says it, and the hero, the menu and the invitation read it (tourMinutes.answer), never a second sum */
  var mx=Math.max.apply(null,langs.map(function(l){return by[l][0]&&by[l][0].at&&by[l][0].at.mins||0}));
  if(mx)langs.forEach(function(l){if(by[l][0].at.mins!==mx)by[l]=tourFromCard(p.card||[],p.story||[],l,Object.assign(atOpts(poi,l),{mins:mx}))});
  var base=by.en||by[langs[0]],ai=atTour(poi).ai||{};
  var out=base.map(function(st){var t={},lk={},dp={},hasD=false;langs.forEach(function(l){var m=by[l].filter(function(x){return x.id===st.id})[0];t[l]=m?m.text:st.text;lk[l]=m&&m.at?m.at.link||"":"";
      /* round 17: each language's deep part (Tell me more), its units with their fact keys */
      dp[l]=m&&m.at&&m.at.deep?{kind:m.at.deep.kind,units:m.at.deep.units,text:m.at.deepText||"",lead:m.at.deep.lead||null}:null;if(dp[l])hasD=true});
    var s=Object.assign({},st,{text:t,at:Object.assign({},st.at,{tpl:t,links:lk,deeps:hasD?dp:null})}),a=ai[st.id],tw=(atTour(poi).time||{})[st.ref];
    /* round Time 80 % (_4.8 J4): a step's Go to a time (3.3.8 › a step › On the wall), kept by its content's ref in the point's tour */
    if(tw)s.onWallTime=tw;
    if(!raw&&D.guide.autoAI&&a&&!a.off&&a.base===atHash(t)&&langs.some(function(l){return a[l]&&a[l]!==t[l]})){s.text={};langs.forEach(function(l){s.text[l]=a[l]||t[l]});s.at.ai=true;if(s.act==="read")s.act="show"}return s});
  /* a module adds to the made steps (atSteps.out: world/step-onwall.js the lead-in of a step that moves time) */
  out=pipe("atSteps.out",out,poi);out.skipped=base.skipped;out.said=base.said;return out}
/* the open point's tour as the phone plays it: its written tour, or the one made from its card (made again when no tour plays) */
function atActivate(){if(G.on||ui.fullSteps||ui.howSaved)return;var poi=ui.m&&ui.m.poi||"painting",t=atTour(poi);
  if(!atIsGen(D.tour.guideSteps))t.written=D.tour.guideSteps;
  if(t.src==="written"&&t.written){if(D.tour.guideSteps!==t.written)D.tour.guideSteps=t.written}else D.tour.guideSteps=atSteps(poi)}
on("point.opened",function(id,from){var ft=atTour(from);if(!atIsGen(D.tour.guideSteps))ft.written=D.tour.guideSteps;var t=atTour(id);if(!t.written&&t.src==="written")t.src="card";
  D.tour.guideSteps=t.src==="written"&&t.written?t.written:atSteps(id);ui.sel.gstep=null});
on("renderPhone.before",function(){atActivate()});
on("tourMinutes.answer",function(id){var poi=id||ui.m&&ui.m.poi||"painting";if(!POINTS[poi])return;if(poi===(ui.m&&ui.m.poi||"painting")?atSrc(poi)==="written":atTour(poi).src==="written"&&atTour(poi).written)return;
  var st=atSteps(poi);return st[0]&&st[0].at&&st[0].at.mins||atMins(atSecs(st.map(function(s){return L(s.text)}),typeof guideSpeed==="function"?guideSpeed():1))});
/* a demo plays the tour made from the card even where the written one is the point's: for that tour only */
on("startTour.before",function(){if(!G.atForce||ui.howSaved)return;var poi=ui.m&&ui.m.poi||"painting";if(!atIsGen(D.tour.guideSteps)){atTour(poi).written=D.tour.guideSteps;D.tour.guideSteps=atSteps(poi);G.atSwapped=true}});
on("stopTour.after",function(){G.atForce=false;G.atIntroForce=null;if(G.atSwapped){G.atSwapped=false;var t=atTour();if(t.written)D.tour.guideSteps=t.written}});
/* Ask Azu and a step's name on another point's card: its blocks' own words (the demo point keeps its corpus) */
on("corpus.list",function(out){var poi=ui.m&&ui.m.poi||"painting";if(poi==="painting")return out;
  return out.filter(function(c){return c.view!=="main"&&c.view!=="story"}).concat(D.poi.card.map(function(b){var w=blockSays(b,langNow().lang),bits=[];(function walk(v){if(v==null)return;if(Array.isArray(v))v.forEach(walk);else if(typeof v==="object")Object.keys(v).forEach(function(k){walk(v[k])});else if(typeof v==="string")bits.push(v)})(w);
    return{ref:"b:"+b.id,view:"main",title:b.kind,text:bits.join(" ")}}))});

/* ----- Make it mine, Regenerate this step, the changed blocks, Use the template line ----- */
/* round 17: a made step's deep part as a written step's Tell me more words ({en, pt}), editable in Places › Guide script */
function atMoreOf(s){var d=s&&s.at&&s.at.deeps;if(!d)return null;var m={};langCodes().forEach(function(l){m[l]=d[l]&&d[l].text||""});return m}
function atMine(go){var poi=ui.m&&ui.m.poi||"painting",t=atTour(poi),has=t.written&&t.written.length&&!atIsGen(t.written);
  if(has&&!go){ui.atDecide=poi;renderEditor();return}ui.atDecide=null;var gen=atSteps(poi);
  var w=gen.map(function(s){var c=JSON.parse(JSON.stringify(s));c.at.gen=false;c.at.base=JSON.parse(JSON.stringify(c.text));delete c.at.ai;var mo=atMoreOf(c);if(mo)c.more=mo;return c});t.written=w;t.src="written";t.made=true;t.dismissed=[];D.tour.guideSteps=w;ui.sel.gstep=null;renderAll(true)}
function atRegen(id){var st=byId(D.tour.guideSteps,id);if(!st||!st.at)return;var g=atSteps().filter(function(x){return x.at.key===st.at.key})[0];
  if(!g){ui.atNote="“"+(L(st.text)||"").slice(0,30)+"…”: its block is no longer told by the card's rules, so the step stays as it is.";renderEditor();return}
  st.text=JSON.parse(JSON.stringify(g.text));st.act=g.act;st.view=g.view;st.ref=g.ref;["kind","request"].forEach(function(k){if(g[k])st[k]=JSON.parse(JSON.stringify(g[k]));else delete st[k]});var mo=atMoreOf(g);if(mo)st.more=mo;else delete st.more;st.at.base=JSON.parse(JSON.stringify(st.text));ui.atNote=null;renderAll(true)}
function atEdited(st){return!!(st.at&&st.at.base&&langCodes().some(function(l){return wordFor(st.text,l)!==wordFor(st.at.base,l)}))}
/* the blocks with something to tell that a made tour does not hold (and were not dismissed) */
function atNewBlocks(){var poi=ui.m&&ui.m.poi||"painting",t=atTour(poi);if(!t.made||atSrc(poi)!=="written")return[];var w=D.tour.guideSteps,dis=t.dismissed||[];
  var inT=function(id){return w.some(function(s){return s.at&&s.at.block===id||s.ref==="b:"+id})};
  var gen=atSteps(poi,true),ids=[];gen.forEach(function(s){var b=s.at&&s.at.block;if(b&&ids.indexOf(b)<0&&!inT(b)&&dis.indexOf(b)<0)ids.push(b)});return ids.map(function(id){return byId(D.poi.card,id)}).filter(Boolean)}
function atAddNew(){var add=atNewBlocks(),gen=atSteps(null,true),w=D.tour.guideSteps,order=D.poi.card.map(function(b){return b.id});
  add.forEach(function(b){var mine=gen.filter(function(s){return s.at.block===b.id}).map(function(s){var c=JSON.parse(JSON.stringify(s));c.at.gen=false;c.at.base=JSON.parse(JSON.stringify(c.text));var mo=atMoreOf(c);if(mo)c.more=mo;return c});
    var at=order.indexOf(b.id),j=-1;w.forEach(function(s,i){var bi=s.at&&s.at.block?order.indexOf(s.at.block):s.ref&&s.ref.indexOf("b:")===0?order.indexOf(s.ref.slice(2)):-1;if(bi>=0&&bi<at)j=i});
    if(j<0)j=0;var end=w.findIndex(function(s){return s.act==="end"});var ins=Math.min(j+1,end<0?w.length:end);Array.prototype.splice.apply(w,[ins,0].concat(mine))});renderAll(true)}

/* ----- Make it more fluid, entertaining and human with AI (the developer, 2026-11-12): one box for every automatic tour. The Editor (never the
   app) asks the model Ask Azu is set to for each tour's teaser, links and long summaries in Azu's voice, from the card's words only; the
   answer is stored as that tour's lines (D.tour.tours[point].ai, each with the template line it rewrote: a changed card brings the template
   back), so the visitor hears stored words. A line with a new name or number, or over its cap, keeps the template. No model: the row
   says so and the template stays ----- */
function atAIWant(st){return st.act==="teaser"||st.act==="end"||!!(st.at&&(st.at.link||st.at.cut))}
function atAIRun(){if(!D.guide.autoAI)return;if(typeof sampleFn!=="function"||!sampleFn){ui.atAINote="No model on this page (offline, or no key for Ask the mascot's model): the template tours stay.";renderEditor();return}
  var pts=Object.keys(POINTS),left=pts.length,res={lines:0,kept:0,why:[]};ui.atAINote="Asking the model for "+pts.length+" tours…";ui.atAIBusy=true;renderEditor();
  pts.forEach(function(poi){var gen=atSteps(poi,true),p=pointOf(poi),want=gen.filter(atAIWant),src={en:atCardWords(p.card||[],p.story||[],p.hero,"en"),pt:atCardWords(p.card||[],p.story||[],p.hero,"pt")};
    var prompt="You are "+mascotName()+", the warm, lively guide of a heritage app. Rewrite these lines of a narrated tour of "+wordIn((p.hero||{}).title,"en")+" so they sound fluid, entertaining and human, spoken aloud. Use ONLY the facts in the CARD below: never add a name, a date, a number or a fact it does not have. Keep each line's meaning, its instructions to the visitor (tap, drag) and its length (at most "+D.guide.atCap+" words; the teaser "+D.guide.atTeaserCap+", two sentences, with the minutes it says). European Portuguese for pt. Answer with JSON only: {\"steps\":[{\"id\":\"…\",\"en\":\"…\",\"pt\":\"…\"}]}.\n\nCARD (en): "+src.en+"\nCARD (pt): "+src.pt+"\n\nLINES:\n"+JSON.stringify(want.map(function(s){return{id:s.id,en:s.text.en,pt:s.text.pt}}));
    var done=function(){if(--left>0)return;ui.atAIBusy=false;ui.atAINote="Rewritten by the model: "+res.lines+" line"+(res.lines===1?"":"s")+" in "+pts.length+" tours"+(res.kept?"; "+res.kept+" kept as the template ("+res.why.slice(0,3).join("; ")+")":"")+". Each step shows its template line beside it.";renderAll(true)};
    Promise.resolve().then(function(){return sampleFn(prompt,{modelTier:"quick"})}).then(function(r){var txt=String(r&&r.text||""),m=txt.indexOf("{"),j=JSON.parse(txt.slice(m,txt.lastIndexOf("}")+1)),ai={};
      (j.steps||[]).forEach(function(x){var st=byId(want,x.id);if(!st||!x.en||!x.pt)return;var cap=st.act==="teaser"?+D.guide.atTeaserCap:+D.guide.atCap+12,nw=newTokens([x.en,x.pt].join(" "),[src.en,st.text.en,atLinkWords("en"),src.pt,st.text.pt,atLinkWords("pt")].join(" "));
        if(nw.length||atWords(x.en)>cap||atWords(x.pt)>cap){res.kept++;res.why.push((nw.length?"new words: "+nw.slice(0,3).join(", "):"over its cap"));return}ai[x.id]={base:atHash(st.text),en:String(x.en),pt:String(x.pt)};res.lines++});
      atTour(poi).ai=ai;done()}).catch(function(e){res.why.push("the model did not answer for "+(POINTS[poi].label||poi)+" ("+(e&&e.code||e&&e.message||"error")+")");res.kept+=want.length;done()})})}
on("setOpt.answer",function(key,v){if(key==="@D.guide.autoAI"){D.guide.autoAI=v==="true";if(D.guide.autoAI)atAIRun();else ui.atAINote=null;renderAll(true);return true}
  var m=/^@D\.tour\.tours\.([^.]+)\.src$/.exec(key);if(!m)return;var t=atTour(m[1]);if(v==="written"&&!t.written&&atIsGen(D.tour.guideSteps)){ui.atNote="This point has no written tour yet: Make it mine copies the one from its card.";renderEditor();return true}
  if(m[1]===(ui.m&&ui.m.poi||"painting")&&!atIsGen(D.tour.guideSteps))t.written=D.tour.guideSteps;t.src=v;ui.atNote=null;atActivate();renderAll(true);return true});

/* ----- the Editor: Guide › 7.2 The tour › Tour from the card; the same list in Places › Guide script ----- */
function atRuleLabel(k,v){var o=(AT_RULES[k]||{opts:[]}).opts.filter(function(x){return x[0]===v})[0];return o?o[1]:v}
function atStepBlock(st){if(st.ref==="hero")return st.act==="end"?"The end (on the hero)":"The hero · the teaser";var b=st.at&&st.at.block&&byId(D.poi.card,st.at.block);
  if(st.ref.indexOf("r:")===0){var r=byId(D.poi.story,st.ref.slice(2)),i=D.poi.story.indexOf(r);return"The Story · page row "+(i+1)}return b?b.kind:st.ref}
function atChecksHtml(poi){var gen=atSteps(poi,true),rows=langCodes().map(function(l){var st=gen.map(function(s){return Object.assign({},s,{text:s.text[l]})});st.said=gen.said;return{l:l,r:atCheck(st,l,Object.assign(atOpts(poi,l),{rules:D.guide.atRule}))}});
  var bad=[];rows.forEach(function(x){x.r.forEach(function(c){if(!c.ok)bad.push(x.l.toUpperCase()+" · "+c.why)})});
  return'<div class="note '+(bad.length?"warn":"atok")+'">'+(bad.length?"<b>Checks:</b> "+bad.map(esc).join("<br>"):"<b>Checks, EN and PT:</b> the teaser first, at the hero · every line under its cap · no sentence twice · no fact twice · each intro line from its set, never twice, under its cap, the name in at most two · every block with something to tell, in the card's order · only the card's words and the link words.")+'</div>'}
function atListHtml(where){var poi=ui.m&&ui.m.poi||"painting",gen=atSteps(poi),secs=0,nm=POINTS[poi]&&POINTS[poi].label||poi,t=atTour(poi),spd=typeof guideSpeed==="function"?guideSpeed():1;
  /* round 17: both lengths, the short version's (the tour's length everywhere) and with every Tell me more heard */
  var deepT=function(st){var d=st.at&&st.at.deeps&&st.at.deeps[langNow().lang];return d&&d.text||""},nD=gen.filter(deepT).length,deepMin=atMins(atSecs(gen.map(function(s){return L(s.text)}).concat(gen.map(deepT).filter(Boolean)),spd));
  var h='<div class="note">The tour made from '+esc(nameMid(L(pointOf(poi).hero.title)))+'\'s card: '+gen.length+' steps, '+(tourMinutes(poi)<2?"a short tour (under 2 minutes)":"about "+tourMinutes(poi)+" min")+(nD?'; with every Tell me more ('+nD+' step'+(nD===1?"":"s")+') about '+deepMin+' min':"")+'. Read only: <b>Make it mine</b> copies it into the written tour, to edit each step\'s words, what it does, where it is shown, and its order.</div>';
  if(ui.atDecide===poi){var n=(t.written||[]).length;h+='<div class="decide"><b>Replace the '+n+' written steps of '+esc(nameMid(L(pointOf(poi).hero.title)))+' with the '+gen.length+' made from its card?</b><span>The written tour is kept nowhere else; the card\'s tour stays here, made again from the card.</span><div class="btnrow"><button class="ubtn sm" type="button" data-at="mine-go">Replace the written tour</button><button class="del" type="button" data-at="mine-no">Keep the written tour</button></div></div>'}
  h+='<div class="btnrow"><button class="ubtn sm" type="button" data-at="mine">Make it mine</button></div>';
  h+='<table class="tbl attbl"><thead><tr><th style="width:22px">#</th><th style="width:24%">Block</th><th style="width:62px">Does</th><th>Says</th><th style="width:58px">Length</th></tr></thead><tbody>'+gen.map(function(st,j){var tx=L(st.text),w=atWords(tx),s=Math.round(atSecs([tx],typeof guideSpeed==="function"?guideSpeed():1));
    var ai=st.at.ai?'<div class="atai-was"><small>Template line</small> '+esc(L(st.at.tpl))+' <button class="del" type="button" data-at="tpl|'+esc(st.id)+'">Use the template line</button></div>':"";
    var lk=st.at.link?'<div class="atlnk"><small>Intro</small> “'+esc(atLinkIn(st,langNow().lang))+'” <span>· '+esc(st.at.ls||"from its set")+'</span></div>':st.at.ek?'<div class="atlnk"><small>End line</small> <span>the end, line '+(st.at.ei+1)+'</span></div>':st.at.tk?'<div class="atlnk"><small>Opening</small> <span>the teaser\'s opening, line '+(st.at.ti+1)+'</span></div>':"";
    var dt=deepT(st),dw=atWords(dt),ds=Math.round(atSecs([dt],spd)),dm=dt?'<div class="atmore" data-atmore="'+esc(st.id)+'"><small>Tell me more</small> '+esc(dt)+'</div>':"";
    return atSkipRows(gen,st,j)+'<tr data-atstep="'+esc(st.id)+'"><td class="uses">'+(j+1)+'</td><td>'+esc(atStepBlock(st))+'</td><td class="uses">'+st.act+(st.kind?" · "+st.kind:"")+'</td><td>'+(st.at.ai?'<small class="atai-tag">AI</small> ':"")+esc(tx)+(st.at.over?'<div class="atlong" title="Its first sentence is over the limit of '+esc(D.guide.atCap)+' words (Words a step): said whole, as A first sentence over the limit says">&#9888; runs long: '+st.at.over+' word'+(st.at.over===1?"":"s")+' over the limit</div>':"")+lk+dm+ai+'</td><td class="uses">'+w+' w · '+s+' s'+(dt?'<br><span class="atmorelen">+'+dw+' w · '+ds+' s</span>':"")+'</td></tr>'}).join("")+'</tbody></table>';
  var sk=gen.skipped||[];if(sk.length)h+='<div class="note">Not in the tour: '+sk.map(function(x){return esc(blockKindName(x.kind))+" ("+esc(x.why.replace(/^Skip \(?|\)$/g,"")||"skipped")+")"}).join(" · ")+'. Their rule is in Guide › 7.2 The tour › What each block says.</div>';
  return h+atChecksHtml(poi)}
/* round 16c (the developer): a block with nothing new has no step; the list shows it, where the card has it, as skipped, named, with why */
function atSkipRows(gen,st,j){var sd=gen.said||{},order=D.poi.card.map(function(b){return b.id}),at=function(s){return s.act==="teaser"?-1:s.act==="end"?1e9:order.indexOf(s.at&&s.at.block||"")};
  var prev=j>0?at(gen[j-1]):-2,here=at(st);return Object.keys(sd).map(function(id){return{id:id,i:order.indexOf(id)}}).filter(function(x){return x.i>=0&&x.i>prev&&x.i<here}).sort(function(a,b){return a.i-b.i}).map(function(x){var b=byId(D.poi.card,x.id),w=String(sd[x.id]||"nothing new");
    return'<tr class="atskip" data-atskip="'+esc(x.id)+'"><td class="uses">–</td><td>'+esc(blockKindName(b.kind))+'</td><td class="uses">skipped</td><td>No step: '+esc(w)+'.</td><td class="uses">0 w</td></tr>'}).join("")}
function atGoneSteps(){var poi=ui.m&&ui.m.poi||"painting",t=atTour(poi);if(!t.made||atSrc(poi)!=="written")return[];return D.tour.guideSteps.filter(function(s){var id=s.at&&s.at.block||(s.ref&&s.ref.indexOf("b:")===0?s.ref.slice(2):null);return id&&!byId(D.poi.card,id)&&scopeShownSome(s)})}
function atNoticeHtml(){var nb=atNewBlocks(),gone=atGoneSteps(),gh=gone.length?'<div class="note warn">'+gone.length+' step'+(gone.length===1?"'s block is":"s' blocks are")+' no longer on the card: '+gone.map(function(s){return esc(s.at&&s.at.kind?"the "+blockKindName(s.at.kind):"a block")}).join(", ")+'. '+(gone.length===1?"It stays":"They stay")+' in the tour until you skip '+(gone.length===1?"it":"them")+' (Keep › Skip) or Regenerate.</div>':"";if(!nb.length)return gh;return'<div class="decide atnew"><b>'+nb.length+' new block'+(nb.length===1?"":"s")+' not in the tour: '+nb.map(function(b){return esc(atBlockName(b).replace(/^the /,"the "))}).join(", ")+'.</b><span>The card changed after Make it mine. Add them puts their steps where the card has them.</span><div class="btnrow"><button class="ubtn sm" type="button" data-at="addnew">Add them</button><button class="del" type="button" data-at="dismiss">Dismiss</button></div></div>'+gh}
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var at=d.querySelector('[data-fo="s7voice"]');if(!at)return d.innerHTML;var poi=ui.m&&ui.m.poi||"painting",src=atSrc(poi),nm=L(pointOf(poi).hero.title),c=D.guide;
  var ai=!!c.autoAI,noModel=typeof sampleFn!=="function"||!sampleFn;
  var body='<div class="note atbase">Every Detail Card gets an automatic tour made from its blocks, with no AI needed.</div>'+
    row("With AI",pseg("D.guide.autoAI",["true","false"],["On","Off"])+'<span class="atchk"> Make it more fluid, entertaining and human with AI</span>'+(ui.atAINote||noModel?'<span class="uses atainote">'+esc(ui.atAINote||"No model on this page (offline, or no key for Ask the mascot's model): ticking it keeps the template tours.")+'</span>':""),
      "Off: every automatic tour is the template made from the card's blocks (the base quality: it reads well on its own) and no model is ever called. On: the Editor asks the model Ask the mascot is set to (5 · Ask the mascot › The engine) to rewrite each automatic tour's teaser, links and long summaries in the mascot's voice, from the card's words only; the answer is stored as that tour's lines, so a visitor hears stored words and the app never calls a model for the tour. Ticking it is the acceptance; each step keeps its template line beside it, with Use the template line. A line with a new name or number, or over its cap, keeps the template. With no key or offline, it says so here and the template tours stay.")+
    row("Tour of "+nameMid(nm),pseg("D.tour.tours."+poi+".src",["written","card"],["Written","From the card (automatic)"]),"Written: the tour written for this point (Places › Guide script); a written tour always wins. From the card: the tour made from the card's blocks, the default of a point with no written tour; switch to it to compare. A point keeps its own choice.")+
    (ui.atNote?'<div class="note warn">'+esc(ui.atNote)+'</div>':"")+
    (src==="card"?atListHtml("guide"):'<div class="note">'+esc(nm)+' plays its written tour ('+D.tour.guideSteps.length+' steps, Places › Guide script). From the card shows the tour made from its blocks.</div>'+atNoticeHtml())+
    fo("at:rules",'What each block says <span class="sub">· one rule a kind of block, in the card\'s order; the blocks with nothing to tell are skipped</span>',null,
      row("Header · the teaser",psel("D.guide.atHook",AT_HOOKS),"Step 0, always, said while the hero shows, before the first block: the point's name, one hook from the card and what the tour covers with its minutes in a line of the mascot's intro lines › The teaser's opening, picked by the point (\"Join me for a tour of about 2 minutes: its story, a before and after, and a question to finish.\"; under 2 minutes \"a short tour\"; the length's words in Aa, Teaser · length and Teaser · short tour). Two sentences at most. The hook's facts are said here first: no later step says them again.")+
      atIntroRowsHtml()+
      Object.keys(AT_RULES).map(function(k){return row(k,psel("D.guide.atRule."+k,AT_RULES[k].opts),atRuleHelp(k),true)}).join(""),3)+
    row("Words a step",pslider("D.guide.atCap",20,60,1),"The longest a step's own words may be (40): a long text is said in its first sentences up to it (a first sentence longer than it: A first sentence over the limit); a link adds a few words.")+
    row("A first sentence over the limit",pseg("D.guide.atLong",["whole","cut"],["Kept whole","Cut with “…”"]),"Kept whole (the default): a first sentence longer than Words a step is said in full, so the guide never stops mid-sentence; its step in the list says ⚠ runs long, with how many words over. Cut with “…”: it is cut at the limit and ends with …; the rest is its Tell me more.")+
    row("Teaser words",pslider("D.guide.atTeaserCap",25,60,1),"The longest the teaser may be (45 words), its two sentences together.")+
    row("Story pages",pslider("D.guide.atStoryMax",2,12,1),"How many of the story's rows the tour tells (6), in order: the paragraphs read, a picture or a callout shown, a before and after tried; a heading leads the row after it.")+
    '<div class="note">Unity: GuideTourBuilder.FromCard(card, language, rules), plain C#, run by the POI Editor and at load for a marker with no Guide Script; its link words are CardStrings (at_*). A line with no recorded clip is spoken by the TTS path Ask the mascot\'s answers take (this device\'s voice, or ElevenLabs as Ask the mascot › Voice of the answers says); Narration › Speaking now says which.</div>';
  at.insertAdjacentHTML("beforebegin",comp("s7auto","the tour made from each point's card: the default with no written tour",body));
  var f=innerOf(d,"s7auto");if(f)f.insertAdjacentHTML("beforeend",ownbar("s7auto")+ownPanels("s7auto"));return d.innerHTML});
/* ----- round 16c: Azu's intro lines in the Editor: one row a set (its lines EN | PT side by side, the same words as Languages & Terms;
   ▸ plays the tour at that kind's step with that line said; Remove; + Add a line; Back to the defaults) ----- */
var TXDEF0=null;function atTxDef(k){if(!TXDEF0)TXDEF0=JSON.parse(TX0);return TXDEF0[k]||null}
function atIntroIsDef(set){var ks=D.guide.atIntro[set]||[];return JSON.stringify(ks)===JSON.stringify(AT_INTRO_DEF[set])&&ks.every(function(k){return JSON.stringify(D.words.tx[k])===JSON.stringify(atTxDef(k))})}
function atIntroHtml(set){var ks=D.guide.atIntro[set]||[],cap=+D.guide.atIntroCap||20;
  return'<div class="atin" data-atinset="'+set+'"><table class="tbl txt atint"><thead><tr><th style="width:22px">#</th>'+kWordsHead()+'<th style="width:96px"></th></tr></thead><tbody>'+ks.map(function(k,i){
    var over=langCodes().filter(function(l){return atIntroWords(wordIn(D.words.tx[k]||{},l))>cap}).map(function(l){return l.toUpperCase()});
    return'<tr data-atink="'+esc(k)+'"><td class="gdvn">'+(i+1)+'</td>'+(D.words.tx[k]?txInputs(k):'<td></td>')+'<td class="gdva"><button class="atplay" type="button" data-atin="say|'+set+'|'+esc(k)+'" title="Play the tour at this step, this line said" aria-label="Show line '+(i+1)+' of '+esc(atIntroLabel(set))+' said on the phone">&#9656;</button>'+
      (ks.length>1?'<button class="del" type="button" data-atin="del|'+set+'|'+i+'">Remove</button>':"")+'</td></tr>'+(over.length?'<tr class="atinover"><td></td><td colspan="2"><span class="note warn">Over '+cap+' words in '+over.join(" and ")+': never said. Make it shorter.</span></td></tr>':"")}).join("")+'</tbody></table>'+
    '<div class="btnrow">'+(ks.length<8?'<button class="ubtn sm" type="button" data-atin="add|'+set+'">+ Add a line</button>':'<span class="uses">8 lines: the most</span>')+(atIntroIsDef(set)?'':'<button class="del" type="button" data-atin="reset|'+set+'">Back to the defaults</button>')+'</div></div>'}
function atIntroRowsHtml(){return'<div class="note atinhead"><b>The mascot\'s intro lines.</b> The first words at each block, in the mascot\'s voice: a warm storyteller, curious and inviting. Every tour made from a card picks its line from the set of the block\'s kind, by the point and the step (the same tour always says the same line; the points say different ones), never the same line twice in a tour, the point\'s name ({point}) in at most two lines of a tour, each line at most '+(+D.guide.atIntroCap||20)+' words. A line ending with : leads into the block\'s own words (\"Here\'s something I love: the square through three centuries.\"), any other is a sentence before them. Make it mine copies the lines said into the written tour, to edit one by one.</div>'+
  AT_INTRO_SHOW.map(function(id){return AT_INTRO_SETS.filter(function(x){return x[0]===id})[0]}).filter(Boolean).map(function(x){return row(x[1],atIntroHtml(x[0]),"The mascot's lines for "+x[2]+". The ▸ plays the tour made from the open point's card at that step, that line said.",true)}).join("")}
function atIntroAdd(set){var ks=D.guide.atIntro[set]=(D.guide.atIntro[set]||[]).slice();if(ks.length>=8)return;var n=1,k;while(D.words.tx[k="at_in_"+set+"_"+n])n++;
  D.words.tx[k]={en:"",pt:""};(TXO.s7auto=TXO.s7auto||[]).push(k);TXOWN[k]="s7auto";TXP[k]="Intro · "+set+" "+n;TXW[k]="The mascot's intro line for "+atIntroLabel(set).toLowerCase()+", added in the Editor (round 16c).";TXF[k]="";ks.push(k);renderEditor()}
function atIntroReset(set){D.guide.atIntro[set]=AT_INTRO_DEF[set].slice();AT_INTRO_DEF[set].forEach(function(k){var d=atTxDef(k);if(d)D.words.tx[k]=JSON.parse(JSON.stringify(d))});renderAll(true)}
/* the demo of a line: the tour made from the open point's card, at the first step of that set, the line said there; none on this card: a chip says so */
function atIntroDemo(set,key){var poi=ui.m&&ui.m.poi||"painting";/* round 17c: After the tour plays the tour's end with that line (guide/tour-end.js) */if(set==="after"){teDemo("asks",{line:key});return}G.atIntroForce={set:set,key:key};var gen=atSteps(poi),st=set==="morepics"?gen.filter(function(x){var d=x.at&&x.at.deeps&&x.at.deeps[langNow().lang];return d&&d.kind==="pics"})[0]:gen.filter(function(x){return x.at&&x.at.lk===set})[0]||(set==="teaser"?gen[0]:null);G.atIntroForce=null;
  if(!st){if(G.on)stopTour();goScreen("main",{stop:"full"});renderPhone(false);if(typeof gdChip==="function"){gdChip("No step of "+nameMid(L(pointOf(poi).hero.title))+"'s tour opens with "+atIntroLabel(set).toLowerCase()+": its lines apply where one does");clearTimeout(G.atChipT);G.atChipT=setTimeout(function(){gdChip(null)},3200)}return}
  atDemoAt(null,st.id,{set:set,key:key});if(set==="morepics"&&G.on&&D.guide.tmOn){ui.dockH="mini";renderGuide();stopSpeech();G.tm.want=G.i;next()}}
ed.addEventListener("click",function(e){var b=e.target.closest("[data-atin]");if(!b)return;e.stopPropagation();var q=b.dataset.atin.split("|");
  if(q[0]==="add"){atIntroAdd(q[1]);return}if(q[0]==="reset"){atIntroReset(q[1]);return}if(q[0]==="say"){atIntroDemo(q[1],q[2]);return}
  if(q[0]==="del"){var ks=(D.guide.atIntro[q[1]]||[]).slice();if(ks.length<2)return;ks.splice(+q[2],1);D.guide.atIntro[q[1]]=ks;renderAll(true);return}},true);
function atRuleHelp(k){var o=AT_RULES[k].opts;return{"inline":"A text block is read in its own words, the words lit as they are said (a long one in its first sentences); a flip card becomes a Request: the mascot says its front and asks for a tap on the flip card (the ladder, then I'll show you), then reads its back.",
  "story":"The story opens with one of the mascot's story lines (\"Let's get to know the story of the Ribeira Palace: there's a lot to discover.\") and its title when not said yet, then its rows are told in order, up to Story pages: a paragraph goes on with no intro line, a callout, a picture or a before and after with its own.","quick_facts":"The facts as one sentence after the mascot's facts line: the first two or three pairs, label and value (\"Royal home for about 250 years, lost 1 November 1755.\"), each fact not said yet and not told later by a sentence of the tour; one fact left: a line of One fact and the fact as a sentence (\"One thing worth knowing: it was lost on 1 November 1755.\"); the facts beyond three are its Tell me more; with none left, no step at all (the list says why).",
  "timeline":"Its first and last events (Every date: all of them), each with its date as said (around 1500, in 1755, in the 1580s), less those whose fact the tour said already, after the mascot's timeline line (\"The dates tell their own story: around 1500, …\"); none left: no step.","before_after":"A Request: the mascot's before-and-after line, its two labels, then \"Drag across the picture and watch it change.\"; the guide asks for the drag (the ladder, then I'll show you).",
  "knowledge_check":"A Quiz: the mascot's quiz line (\"Let me ask you something.\"), the question and \"Tap the answer you think is right.\"; the guide waits for the visitor's own answer (A quiz's wait)."}[k]||(o[0][0]==="skip"?"Nothing to tell by default: "+o[0][1].replace(/^Skip \(|\)$/g,"")+". Show it: the mascot's line and its words.":"Shown with its own words: "+o[0][1].toLowerCase()+", after the mascot's line for its kind.")}
/* the Guide script (guide/tour.js, its foldouts by name): a point that plays the tour made from its card lists that tour instead of its
   written steps; a written one says what Make it mine left, each step made from the card shows Regenerate and "edited" on its line */
on("gscript.note",function(n){return atSrc(ui.m&&ui.m.poi||"painting")==="card"?"":n});
on("gscript.top",function(t){var poi=ui.m&&ui.m.poi||"painting";return atSrc(poi)==="card"?t:(ui.atNote?'<div class="note warn">'+esc(ui.atNote)+'</div>':"")+atNoticeHtml()+t});
on("gscript.list",function(l){var poi=ui.m&&ui.m.poi||"painting";return atSrc(poi)==="card"?'<div class="atlist"><div class="note">This point plays the tour made from its card (Guide › 7.2 The tour › Tour from the card).</div>'+atListHtml("marker")+'</div>':l});
on("gstep.line",function(h,st){return st.at&&atEdited(st)?h+' <span class="uses">· edited</span>':h});
on("gstep.first",function(h,st){return st.at?h+row("From the card",'<button class="del" type="button" data-at="regen|'+esc(st.id)+'">Regenerate this step</button>'+(atEdited(st)?' <span class="uses">edited</span>':""),"Made from "+atStepBlock(st)+" by Make it mine. Regenerate this step makes it again from the card as it is now (its words, what it does); the other steps keep their edits."):h});
ed.addEventListener("click",function(e){var b=e.target.closest("[data-at]");if(!b)return;e.stopPropagation();var q=b.dataset.at.split("|"),t=atTour();
  if(q[0]==="mine"){atMine(false);return}if(q[0]==="mine-go"){atMine(true);return}if(q[0]==="mine-no"){ui.atDecide=null;renderEditor();return}
  if(q[0]==="regen"){atRegen(q[1]);return}if(q[0]==="addnew"){atAddNew();return}
  if(q[0]==="dismiss"){t.dismissed=(t.dismissed||[]).concat(atNewBlocks().map(function(x){return x.id}));renderEditor();return}
  if(q[0]==="tpl"){var a=(t.ai||{})[q[1]];if(a)a.off=true;renderAll(true);return}},true);
/* the tour's state reaches the phone's signature: the open point's tour as it would play, and the demo card's tour (every kind's rule);
   for the self-test's walk of a tour row, every other point's tour made from its card too (a rule or a cap may change only another
   point's: Kept whole leaves the open card's as it is under Words a step) */
on("modelSig.sig",function(h){if(!sigWant(/D\.guide\.(at|autoAI)|^@?D\.tour\.tours\./))return h;var a=function(st){return st.map(function(s){return s.id+":"+s.act+":"+L(s.text)}).join("|")};
  var src=atSrc(),cur=src==="card"?atSteps():D.tour.guideSteps,dc=tourFromCard(LAB.demoCard,POINTS.painting.story||D.poi.story,langNow().lang,atOpts(null,langNow().lang)),d0=tourFromCard(LAB.demoCard,[],langNow().lang,atOpts(null,langNow().lang));
  /* round 16b: the demo card's tour without the story's rows too (the story tells most dates, so a Timeline's rule shows only there), and what each leaves out */
  var lo=function(st){return(st.skipped||[]).map(function(x){return x.kind}).join()+"/"+Object.keys(st.said||{}).join()};
  var ins=AT_INTRO_SETS.map(function(x){return atIntroLines(x[0],langNow().lang).map(function(y){return y.text}).join("/")}).join("|");
  var others=!LAB._stKey?"":Object.keys(POINTS).filter(function(p){return p!==(ui.m&&ui.m.poi||"painting")}).map(function(p){return p+":"+a(atSteps(p))}).join("#");
  return h+"#at:"+src+"#"+a(cur)+"#"+tourMinutes()+"#points:"+others+"#intro:"+ins+"#demo:"+a(dc)+"#"+lo(dc)+"#demo0:"+a(d0)+"#"+lo(d0)});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.autoAI|"));
/* each row's demo: the tour made from the card at that block's step, the block ringed (a demo plays it where the written tour is the
   point's); a kind not on this card or skipped: the card, and a chip saying why */
function atRing(){var st=G.on&&D.tour.guideSteps[G.i];return st?(st.ref==="hero"?".hero":'[data-ref="'+st.ref+'"]'):".hero"}
function atDemoAt(kind,id,force){if(G.on)stopTour();G.atIntroForce=force||null;var gen=atSteps(),j=id?gen.findIndex(function(s){return s.id===id}):!kind||kind==="header"?0:gen.findIndex(function(s){return s.at&&s.at.kind===kind});
  if(j<0){var b=D.poi.card.filter(function(x){return x.kind===kind})[0];goScreen("main",{stop:"full"});renderPhone(false);if(b){var e=scr.querySelector('[data-ref="b:'+b.id+'"]');if(e)scr.scrollTop=Math.max(0,e.offsetTop-160)}
    if(typeof gdChip==="function"){gdChip(b?kind+": skipped by its rule (nothing to tell)":"No "+kind+" on this card: its rule applies where one is");clearTimeout(G.atChipT);G.atChipT=setTimeout(function(){gdChip(null)},3200)}return}
  G.atForce=true;goScreen("main",{stop:"full"});P.introSeen=true;if(force&&atIsGen(D.tour.guideSteps))D.tour.guideSteps=gen;startTour();var want=gen[j].id,k=D.tour.guideSteps.findIndex(function(s){return s.id===want});if(k>0){stopSpeech();G.i=k;runStep()}}
rowDemos(function(key){var m=/^D\.guide\.atRule\.(.+)$/.exec(key);if(m)return{act:function(){atDemoAt(m[1])},ringAfter:400,ring:function(){return G.on?atRing():'[data-ref^="b:"]'}};
  if(key==="D.guide.atHook")return{act:function(){atDemoAt("header")},ring:".hero"};
  if(key==="D.guide.atTeaserCap")return{act:function(){atDemoAt("header")},ring:".gdock|.gcap|.hero"};
  if(key==="D.guide.atStoryMax")return{act:function(){atDemoAt("story")},ringAfter:400,ring:function(){return atRing()}};
  if(key==="D.guide.atLong")return{act:function(){var g=atSteps(),lg=g.filter(function(s){return s.at&&(s.at.over||/…$/.test(L(s.text)))})[0]||g.slice(1).sort(function(a,b){return atWords(L(b.text))-atWords(L(a.text))})[0];atDemoAt(null,lg&&lg.id)},ringAfter:400,ring:function(){return atRing()}};
  if(key==="D.guide.atCap"){return{act:function(){var g=atSteps(),best=g.slice(1).sort(function(a,b){return atWords(L(b.text))-atWords(L(a.text))})[0];atDemoAt(null,best&&best.id)},ringAfter:400,ring:function(){return atRing()}}}
  if(key==="D.guide.autoAI")return{act:function(){atDemoAt("header")},ring:".gdock|.gcap"};
  if(/^D\.tour\.tours\.[^.]+\.src$/.test(key))return{act:function(){if(G.on)stopTour();goScreen("main",{stop:"full"});P.introSeen=true;startTour()},ring:".gdock|.gcap"}});
