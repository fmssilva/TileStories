/* The voice's coverage (merge P2.2, VOICE_MAP.md §2-3): the line registry, every line the guide can say, each added by the module that
   says it (the point voice.lines); how many lines each voice set has recorded; the sets offered to visitors (only those covering every
   line in every language, with the phone's voice). voicebench/export_script.js reads the same registry, and render.py renders what a
   set lacks. Unity: the POI Editor's Export voice script (GuideScript.Collect) and the VoiceSet's coverage in the Guide tab.

   A line's how:
     recorded  its words are fixed (or one of a bounded set of variants, each listed): it is recorded in every set
     live      its words are made as the visitor plays or asks (an answer, a year's distance, the points in view): never recorded, said
               by the live voice when its key is here, else the phone's voice, and Speaking now says so */

/* the points the registry speaks for: the Ribeira wall's points with a card (the demo wall) */
function vsPoints(){var W=typeof WALLS!=="undefined"&&WALLS.ribeira?WALLS.ribeira.pois:D.wall.wallPois;return(W||[]).filter(function(p){return p.card&&POINTS[p.id]})}
function vsName(id,lang){var p=pointOf(id);return String(wordIn(p&&p.hero&&p.hero.title,lang||"en")||id)}
/* every line: [{where, owner, lang, text, how, n}] (n: how many places say the same words); o.lang: one language only. Each owner joins
   voice.lines with function(R): R.lang, R.points, R.name(id), R.tx(key), R.add(owner, where, text, how, recipe), R.tours(fn), R.auds(fn)
   (recipe: a VOICE_RECIPES key, services/voice.js: the line rendered with its own settings, its own file) */
function voiceLines(o){o=o||{};var out=[],seen={},keep={aud:P.profile.audience,tm:G.tm},langs=o.lang?[o.lang]:langCodes();
  try{langs.forEach(function(l){withLang(l,function(){
    var R={lang:l,points:vsPoints(),name:function(id){return vsName(id,l)},tx:function(k){return nameFill(wordIn(D.words.tx[k],l),l)},
      add:function(owner,where,text,how,recipe){text=String(text==null?"":text).replace(/\s+/g," ").trim();if(!text)return;recipe=VOICE_RECIPES[recipe]?recipe:"";var k=l+"|"+(recipe?recipe+"|":"")+text;if(seen[k]){seen[k].n++;return}
        var x={where:where,owner:owner,lang:l,text:text,how:how||"recorded",n:1,recipe:recipe};seen[k]=x;out.push(x)},
      /* each tour of each point: the written one (as each audience hears it) and the one made from its card; fn(T) with the audience set */
      tours:function(fn){R.points.forEach(function(p){var nm=vsName(p.id),T=[];
        var w=p.id==="painting"?(atTour("painting").written||(!atIsGen(D.tour.guideSteps)?D.tour.guideSteps:null)):atTour(p.id).written;if(w)T.push({point:p,name:nm,steps:w,label:"The written tour of "+nm,aud:true});
        T.push({point:p,name:nm,steps:atSteps(p.id),label:"The tour of "+nm+" (from its card)",aud:false});
        T.forEach(function(t){(t.aud?PROFILE_AUDIENCES:[P.profile.audience]).forEach(function(a){P.profile.audience=a;t.an=t.aud&&a!==D.app.defaultAudience?" · "+AUDN[a]:"";fn(t)});P.profile.audience=keep.aud})})},
      /* each audience in turn, fn(a) with the audience set: a content word is heard in each audience's own cell (the guidance's lines) */
      auds:function(fn){PROFILE_AUDIENCES.forEach(function(a){P.profile.audience=a;fn(a)});P.profile.audience=keep.aud}};
    emit("voice.lines",R)})})}
  finally{P.profile.audience=keep.aud;G.tm=keep.tm}
  return out}
/* the registry is made again only when what it is made from changed (the words, the tours, the cards, the games' data, the guide's and
   the guidance's settings, the audiences, the medals and the places' facts and links: round P10.7f): the Editor draws the Guide tab often (the self-test's walk at each control) */
function vsSig(){try{return JSON.stringify([D.wall.langs.list,D.words.tx,D.tour,ui.fullSteps,D.poi.card,D.poi.story,D.guide,D.guidance.items,D.guidance.kinds,D.app.audiences,D.wall.zones,D.wall.games,D.wall.medals,D.wall.terms,D.wall.facts,D.wall.pois.map(function(p){return[p.facts,p.links,p.today,p.built,p.ints]})])}catch(e){return String(Math.random())}}
function vsScript(){var k=vsSig();if(!G.vsMemo||G.vsMemo.k!==k)G.vsMemo={k:k,sc:voiceLines()};return G.vsMemo.sc}
/* a line recorded in a set: found by what it says in its language */
function vsCovered(x,set){return!!(set&&set.files&&set.files[voiceKey(x.lang,x.text,x.recipe)])}
/* a set's coverage: {set, have, all, miss: [{where, owner, lang, text}], composed: [{where, owner, how}]}; setId "" = the set in force */
function voiceCoverage(setId){var set=setId?voiceSets().filter(function(s){return s.id===setId})[0]||null:currentSet(),sc=vsScript(),rec=sc.filter(function(x){return x.how!=="live"}),
    miss=rec.filter(function(x){return!vsCovered(x,set)});
  return{set:set,all:rec.length,have:rec.length-miss.length,miss:miss.map(function(x){return{where:x.where,owner:x.owner,lang:x.lang,text:x.text}}),
    composed:sc.filter(function(x){return x.how==="live"&&x.lang===(langCodes()[0]||"en")}).map(function(x){return{where:x.where,owner:x.owner,how:x.how}})}}
/* a set's lines in one language: {have, all} (Languages & Terms › Ready for visitors) */
function voiceCoverageIn(setId,lang){var set=voiceSets().filter(function(s){return s.id===setId})[0]||null,rec=vsScript().filter(function(x){return x.how!=="live"&&x.lang===lang});
  return{have:rec.filter(function(x){return vsCovered(x,set)}).length,all:rec.length}}
/* a set visitors may be offered: published (not this computer's private Edge sets), not developer-only (ElevenLabs and Gemini: merge
   plan §5 call 2), and covering every line in every language; the phone's voice is always offered */
var VOICE_DEV_ONLY={eleven:"ElevenLabs is a developer option (Creator plan credits)",gemini:"Gemini is developer-only (10 requests a day)",edge:"Edge is this computer's only (no licence to publish)"};
/* the sets kept on this computer, never published nor offered (call 161 e: only Ryan · Duarte is rendered and published; the same list as
   tools/publish.py HOME_ONLY_SETS, tests/test10q checks both) */
var VOICE_HOME_ONLY=["azure-sonia-raquel"];
function voiceOfferWhy(s){var c=voiceCoverage(s.id);if(s.private||VOICE_DEV_ONLY[s.provider]||VOICE_HOME_ONLY.indexOf(s.id)>=0)return{ok:false,c:c,why:VOICE_DEV_ONLY[s.provider]||"this computer only"};
  return c.have<c.all?{ok:false,c:c,why:c.have+" of "+c.all+" lines"}:{ok:true,c:c,why:""}}
function voicesOffered(){var k=vsSig()+"|"+voiceSets().map(function(s){return s.id+":"+Object.keys(s.files||{}).length}).join(",");
  if(!G.vsOffer||G.vsOffer.k!==k)G.vsOffer={k:k,ids:voiceSets().filter(function(s){return voiceOfferWhy(s).ok}).map(function(s){return s.id}).concat(["device"])};return G.vsOffer.ids}
/* a set in words for the Editor: "513 of 513 lines · offered to visitors", or "52 of 513 lines · developer-only, not offered" */
function voiceOfferWords(id){var s=voiceSets().filter(function(x){return x.id===id})[0];if(!s)return"";var o=voiceOfferWhy(s);
  return o.c.have+" of "+o.c.all+" lines · "+(o.ok?"offered to visitors":(VOICE_DEV_ONLY[s.provider]||s.private?"developer-only, ":"")+"not offered to visitors")}
/* a set as the visitor reads it: its voices only ("Sonia · Raquel") */
function voiceSetVoices(id){return voiceIdName(id).replace(/\s*\(.*\)\s*$/,"")}
