/* The Languages & Terms tab (edWords): the words of each part, where each word is used, the term pages. */
/* ----- the fourth tab: Languages & Terms ----- */
/* ----- the one list of every word of the wall (merge P3.5b5, call 41 b): the interface's words (the word table, by their parts) and the
   content's (each family core/scope.js declares as words), each a reference to the ONE place it is stored. The scope bar's "⚠ n empty",
   the Texts check (8.3) and every word box's ⚠ read this list and the same rule (kWordsWarnLang): a content word is checked in every
   language and every audience, an interface word in every language. Each: {ref, kind: "Interface" | "Content", label, where, go (the
   way to its row), w (the word), opt: "required" (⚠ when empty), "optional" (⚠ only while another language has it), "inherit" (an empty
   box shows the part's own words: never ⚠)} ----- */
function locRefs(){var out=[],add=function(ref,kind,label,where,go,w,opt){if(w&&typeof w==="object")out.push({ref:ref,kind:kind,label:label,where:where,go:go,w:w,opt:opt||"required"})},
    place=pointName()||"This place",gs="node:3.3.8";
  Object.keys(TXO).forEach(function(o){TXO[o].forEach(function(k){add("tx:"+k,scopeField("D.words.tx."+k)[1]==="words"?"Content":"Interface",TXP[k],ownerName(o),o,D.words.tx[k])})});
  D.card.sections.forEach(function(s,i){add("sec:"+i,"Content","Section name","Sections › "+wordIn(s.name,"en"),"sec:"+s.id,s.name)});
  add("hero:title","Content","Title",place+" › Header","row:D.poi.hero.title",D.poi.hero.title);
  D.poi.story.forEach(function(r,i){var each=function(kind,c,slot){(FIELDS[kind]||[]).forEach(function(f){if((f[1]==="ltext"||f[1]==="litems")&&c&&c[f[0]])add("story:"+r.id+":"+slot+":"+f[0],"Content",(KIND[kind]?KIND[kind].n:kind)+" · "+f[2],place+" › Story page › row "+(i+1),"story:"+r.id,c[f[0]])})};
    if(r.pattern){var p=patternById(r.pattern);if(p)p.rows.forEach(function(pr,j){each(pr.kind,r.slots[j],"s"+j)})}else each(r.kind,r.c,"c")});
  termsOf("").forEach(function(t){add("term:"+t.id,"Content","Definition","Terms › "+(termWords(t)[0]||""),"term:"+t.id,t.def,"optional")});
  (ui.fullSteps||D.tour.guideSteps).forEach(function(st,j){var wh=place+" › Guide script › step "+(j+1);add("gstep:"+st.id,"Content","Says",wh,"gstep:"+st.id,st.text);
    add("gmore:"+st.id,"Content","Tell me more",wh,"gstep:"+st.id,st.more,"optional");add("gafter:"+st.id,"Content","After the gesture",wh,"gstep:"+st.id,st.after,"optional")});
  D.tour.guideAsks.forEach(function(q,i){add("gask:"+i,"Content","Suggested question "+(i+1),place+" › Guide script",gs,q)});
  Object.keys(D.guide.teQs||{}).forEach(function(poi){(D.guide.teQs[poi]||[]).forEach(function(q,i){add("teq:"+poi+":"+i,"Content","The tour's end · question "+(i+1),(POINTS[poi]&&POINTS[poi].label||poi)+" › Guide script",gs,q)})});
  Object.keys(D.tour.tourQ||{}).forEach(function(id){var q=D.tour.tourQ[id],wh=place+" › Guide script › the quiz";add("quiz:"+id+":q","Content","Question",wh,gs,q.q);
    (q.a||[]).forEach(function(a,k){add("quiz:"+id+":a:"+k,"Content","Answer "+(k+1),wh,gs,a)});add("quiz:"+id+":why","Content","Why",wh,gs,q.why);add("quiz:"+id+":hint","Content","Hint",wh,gs,q.hint,"optional")});
  Object.keys(D.tour.tourGuess||{}).forEach(function(id){add("guess:"+id,"Content","Guess the year · question",place+" › Guide script",gs,D.tour.tourGuess[id].q)});
  if(D.tour.tourFind)add("find:thing","Content","Find it on the wall · its name","Guide › Games on the tour","gd:i:findwall",D.tour.tourFind.thing);
  wallInterests().forEach(function(l,i){add("lens:"+i,"Content","Interest name","Terms › Interests","node:8.2",l.name)});
  return out}
// One entry of the list by its ref (the Texts check's box)
function locRef(ref){return locRefs().filter(function(r){return r.ref===ref})[0]||null}
function refObj(ref){var r=locRef(ref);return r?r.w:null}
// The cells one entry is checked in: every language, and every audience for a content word ([{lang, audience}])
function locCells(r){var out=[];langCodes().forEach(function(l){if(r.kind==="Content")PROFILE_AUDIENCES.forEach(function(a){out.push({lang:l,audience:a})});else out.push({lang:l})});return out}
// One cell of an entry is an empty word, by the box's rule: required, empty; optional, empty while another language (the same audience)
// has words; inherit, never
function locCellEmpty(r,c){var e=function(l){var v=scopeWordCell(r.w,{lang:l,audience:c.audience});return v==null||(Array.isArray(v)?!v.length:String(v).trim()==="")};
  if(r.opt==="inherit"||!e(c.lang))return false;if(r.opt==="optional")return langCodes().some(function(l){return!e(l)});return true}
/* every empty word cell of the wall (the scope bar's "⚠ n empty"): [{lang, audience, go, name, ref}], each a link to its row on its options */
function wordsEmptyAll(){var out=[];locRefs().forEach(function(r){locCells(r).forEach(function(c){if(locCellEmpty(r,c))out.push({lang:c.lang,audience:c.audience,go:r.go,ref:r.ref,name:r.where+" › "+r.label})})});return out}
function goLoc(go){var p=go.split(":");if(p[0]==="node"){edGoNode(p.slice(1).join(":"));return}if(p[0]==="row"){var fr=edFindRow(p.slice(1).join(":")+"."+kWordsLang());if(!fr||!edOpenRow(fr))renderAll(true);return}if(p[0]==="sec"){goOwner("s2");ui.op["sec:"+p[1]]=true;renderEditor();return}
  if(p[0]==="story"){var sb=D.poi.card.filter(function(x){return x.kind==="story"})[0];ui.tab="places";ui.op.mcard=true;if(sb)ui.op["cb:"+sb.id]=true;ui.op["pg:story"]=true;ui.op["sr:"+p[1]]=true;ui.sel.row=p[1];renderEditor();show("story","r:"+p[1]);return}
  if(p[0]==="term"){ui.tab="words";ui.sel.term=p[1];renderEditor();return}if(p[0]==="gstep"){ui.tab="places";ui.op.m3=true;ui.op["gs:"+p[1]]=true;ui.sel.gstep=p[1];renderEditor();return}
  if(p[0]==="cb"){ui.tab="places";ui.op.mcard=true;ui.op["cb:"+p[1]]=true;ui.sel.cblock=p[1];renderEditor();return}goOwner(go)}
function tryWord(w){w=w.trim();if(!w)return "";var t=termFor(w);
  if(!t){var near=D.wall.terms.filter(function(x){return termWords(x).some(function(y){return y.toLowerCase().indexOf(w.toLowerCase())>=0})});
    return near.length?"Not a whole word of any row (close: "+near.map(function(x){return termWords(x)[0]}).join(", ")+").":"No row has this word: the search matches it only as written."}
  var ws=termWords(t),u=termUses(t),def=L(t.def);
  return "Search: a point holding any of "+ws.map(function(x){return "“"+x+"”"}).join(", ")+" is found by all of them. "+
   (def?(u.n?"Card: underlined in "+u.rows.length+" text"+(u.rows.length>1?"s":"")+" of the Ribeira Palace's story; a tap shows the definition"+(t.page.length?" and Read more opens its page. ":". "):"Card: no card text marks it yet (write [["+ws[0]+"]]). "):"No definition: search only. ")+"Guide: Ask (search) reads the same row."}
function txRows(){var ans=firstAnswer("txRows.answer");if(ans!==undefined)return ans;var q=ui.txq.trim().toLowerCase(),out="",f=ui.txf;
  if(f==="retired")return TXRET.map(function(k){return'<tr><td>'+esc(D.words.tx[k].en)+'</td><td colspan="'+D.wall.langs.list.length+'" class="uses">'+esc(TXF[k])+'</td><td></td></tr>'}).join("");
  locRefs().forEach(function(r){var k=r.ref.slice(3);if(f==="new"&&!(r.kind==="Interface"&&TXNEW[k]))return;if(f==="interface"&&r.kind!=="Interface")return;if(f==="content"&&r.kind!=="Content")return;
    (r.kind==="Content"?PROFILE_AUDIENCES:[""]).forEach(function(a){var cell=function(l){var x=scopeWordCell(r.w,{lang:l,audience:a});return Array.isArray(x)?x.join("\n"):x==null?"":String(x)},
        miss=locCells(r).filter(function(c){return(c.audience||"")===a&&locCellEmpty(r,c)}).length;
      if(f==="missing"&&!miss)return;if(q&&(langCodes().map(cell).join(" ")+" "+r.label+" "+r.where).toLowerCase().indexOf(q)<0)return;
      var ai=a&&r.w.ai&&langCodes().some(function(l){return r.w.ai[l+"|"+a]});
      out+='<tr><td title="'+esc(r.where)+'"><span class="kt '+(r.kind==="Interface"?"i":"c")+'">'+(r.kind==="Interface"?"UI":"Content")+'</span> '+esc(r.label)+(a?' <span class="kt a">'+esc(AUDN[a])+'</span>':"")+(ai?' '+badge("warn","AI draft · to review"):"")+'<span class="fate2">'+esc(r.where)+'</span></td>'+
       D.wall.langs.list.map(function(l){var v=cell(l.code);return'<td>'+kFieldCls((locCellEmpty(r,{lang:l.code,audience:a||undefined})?'miss':'')+'" data-loc="'+r.ref+'|'+l.code+(a?'|'+a:'')+'" value="'+esc(v)+'"')+'</td>'}).join("")+
       '<td><button class="del" type="button" data-goloc="'+esc(r.go)+'">Go to</button>'+(a?'<button class="del" type="button" data-locai="'+esc(r.ref+"|"+a)+'" title="Draft '+esc(AUDN[a])+'\'s words with AI from the other audience\'s, then review them on the word\'s box">'+(ui.locAiBusy===r.ref+"|"+a?"Drafting…":"Draft with AI")+'</button>':"")+'</td></tr>'})});
  return out||'<tr><td colspan="'+(D.wall.langs.list.length+2)+'" class="uses">No text matches.</td></tr>'}
function wordsJson(){return{languages:langCodes(),fallback_language:D.wall.langs.fallback,
  terms:termsOf("").map(function(t){var o={words:termWords(t)};if(langCodes().some(function(l){return wordFor(t.def,l)}))o.definition=t.def;if(t.page.length)o.page=t.page.map(function(r){return{element:r.kind,content:r.c}});return o}),strings_changed:changedTexts()}}
function termPageEditor(t){var h='<div class="sub2">Its page (optional) · opened by Read more under the definition</div><table class="tbl"><thead><tr><th style="width:22px">#</th><th style="width:28%">Element</th><th>Content</th><th style="width:30px"></th></tr></thead><tbody>';
  t.page.forEach(function(r,i){h+='<tr><td class="uses">'+(i+1)+'</td><td><span class="kicon">'+KIND[r.kind].ab+'</span>'+KIND[r.kind].n+'</td><td style="white-space:normal">'+fieldsFor(r.kind,r.c,"termpage:"+t.id+":"+i)+'</td><td><button class="del" type="button" data-tprm="'+t.id+'|'+i+'">&#128465;</button></td></tr>'});
  return h+'</tbody></table><div class="btnrow">'+["paragraph","picture","carousel","video","pull_quote","before_after"].map(function(k){return'<button class="ubtn sm" type="button" data-tpadd="'+t.id+'|'+k+'">+ '+KIND[k].n+'</button>'}).join("")+'</div>'}
function edWords(){var h="";
  var lg=note("One foldout per language: its line shows its code, name, locale, role and whether it is ready for visitors; open it to set its locale, move it or delete it.")+wordsLangFolds()+
   row("Fallback language",pseg("D.wall.langs.fallback",langCodes(),langCodes().map(function(c){return c.toUpperCase()})),"The language the phone opens in when the visitor's is not one of the wall's. An empty word shows nothing in any language: the Editor marks it ⚠.")+appSetRow("language")+
   edRefRow("Opens in","D.wall.langs.opensIn","1.1","ap:defaults")+
   (D.wall.langs.opensIn!=="fallback"?row("Same language, another region",pseg("D.wall.langs.near",["use","fallback"],["Use it","The fallback"]),"A phone in the same language but another region (a Brazilian phone, the wall in European Portuguese): Use it (Portuguese reads better than English for that visitor) or The fallback.",true):"")+
   '<div class="btnrow">'+kSelectTag('id="langpick" style="width:auto"')+LANGPICK.filter(function(x){return langCodes().indexOf(x[0])<0}).map(function(x){return'<option value="'+x[0]+'">'+x[1]+'</option>'}).join("")+'</select><button class="ubtn sm" type="button" data-langadd="1">+ Add language</button></div>'+
   '<div class="note">A new language adds a box to every text of every part, every content field and every term, all empty (the visitor in it sees nothing there until they are written; each shows its ⚠), and a column to the Texts check.</div>'+mediaA11yRow();
  h+=fo("w1",'Languages <span class="sub">· the wall\'s languages, for every text</span>',["ext","EXTENDED"],lg,1);
  var tb='<div class="note">One row = one idea. Its words are equal in the search: a point holding any of them is found by all of them (Synonym Groups). A row with a definition is also a glossary term: a card text that writes <code>[[any of its words]]</code> shows it underlined, and a tap shows the definition. A term may have its own small page, built from the same elements as a block\'s page (Read more). The Guide\'s Ask reads the same rows.</div>'+
   '';
  /* one foldout per term (call 75 d, edit in place): its line its words, its definition and who uses it; opened, its fields */
  termsOf("").forEach(function(t){var u=termUses(t),def=L(t.def),ws=termWords(t);
    tb+=fo("term:"+t.id,'<b>'+esc(ws[0]||"(empty)")+'</b>'+(ws.length>1?' <span class="uses">· '+esc(ws.slice(1).join(", "))+'</span>':'')+' <span class="sub">· '+(def?esc(def.slice(0,60))+(def.length>60?"…":""):"search only")+'</span> <span class="used"><span class="chip2">Search</span>'+(def?'<span class="chip2'+(u.n?'':' off')+'">Card · '+u.rows.length+'</span>':'')+(t.page.length?'<span class="chip2">Page</span>':'')+'<span class="chip2">Guide</span></span>',null,
      '<div class="fields">'+row("Words",kField('data-term="'+t.id+'|words" value="'+esc(t.words)+'"'),"Comma-separated, in any language. The first is the row's name; every word links and searches alike.")+
      row("Definition",kWords(t.def,function(l){return'data-term="'+t.id+'|def|'+l+'"'},{rows:2,kind:"optional"}),"What a tap on the underlined word shows, in the bar's language. Empty in every language: the row is for the search only.")+
      (L(t.def)?termPageEditor(t):'')+
      '<div class="btnrow"><button class="del" type="button" data-termdel="'+t.id+'" '+(u.n?'disabled title="A card text still links it"':'')+'>Delete</button></div></div>',2,ui.sel.term===t.id)});
  tb+='<div class="btnrow"><button class="ubtn sm" type="button" data-termadd="1">+ Add term</button></div>'+interestRowsHtml()+facetTermRowsHtml()+
   row("Try a word",kField('data-termtry="1" placeholder="e.g. corner tower"'),"Shows what the search, the card and the Guide do with it.")+'<div class="note" id="termtry" aria-live="polite"></div>';
  h+=fo("w2",'Terms <span class="sub">· the glossary, the search\'s synonyms, the interests and the facets, one list</span>',["new","NEW"],tb,1);
  var refs=locRefs(),miss=wordsEmptyAll().length,uiN=refs.filter(function(r){return r.kind==="Interface"}).length;
  var ck='<div class="note"><b>'+refs.length+'</b> words: '+uiN+' interface words (one row, by language) and '+(refs.length-uiN)+' content words (a row per audience) · <b'+(miss?' class="missing"':'')+'>'+miss+'</b> empty (the scope bar\'s count). Every row is the same value its part edits: change it here or there, both show it. Go to opens it in its part; Draft with AI writes an audience\'s words from the other audience\'s, marked on the word\'s box until reviewed.</div>'+(ui.locAiNote?note(esc(ui.locAiNote),"warn"):"")+
   '<div class="filters">'+kField('data-txq="1" placeholder="Find a text..." value="'+esc(ui.txq)+'"')+[["all","All"],["interface","Interface"],["content","Content"],["missing","Empty"],["new","New"],["retired","Retired ("+TXRET.length+")"],["app","App texts"]].map(function(f){return'<button class="chip" type="button" data-txf="'+f[0]+'" aria-pressed="'+(ui.txf===f[0])+'">'+f[1]+'</button>'}).join("")+'</div>'+
   '<div class="txscroll"><table class="tbl txt"><thead><tr><th style="width:32%">Text · lives in</th>'+langHead()+'<th style="width:150px"></th></tr></thead><tbody id="txrows">'+txRows()+'</tbody></table></div>'+
   '<div class="note">Outside the Editor: export / import the same rows for a translator (CSV or XLIFF), with a status per text (machine draft, reviewed).</div>';
  h+=fo("w3",'Texts check <span class="sub">· every text of the wall in one list, for translators</span>',["new","NEW"],ck,1);
  h+=jsonBox("config.json · wall level (languages, terms)",wordsJson());
  return pipe("edWords.html",h)}
/* ----- 1 · Languages: the wall's languages (services/language.js holds D.wall.langs and resolves the language now) ----- */
// The table: code, name, locale, role, order and delete (the first two stay)
/* 8.1's languages (call 75 d, edit in place): one foldout per language, its line the table's (its code, name, locale, role and whether it
   is ready for visitors); opened, its locale (the voices, speech recognition, the AI and the numbers read it), what it still misses, and
   Earlier / Later / Delete. Unity: WallConfigData's languages, a ReorderableList */
function wordsLangFolds(){var off={};langsOffered().forEach(function(o,i){off[o.code]={o:o,i:i}});
  return D.wall.langs.list.map(function(l,i){var c=l.code.toUpperCase(),of=off[l.code],o=of&&of.o,miss=[];
    if(o){if(o.words.have<o.words.all)miss.push("words "+o.words.have+" of "+o.words.all);if(!o.voices.some(function(v){return v.have===v.all&&v.all>0}))miss.push("no recorded voice covers it");if(o.pack.length)miss.push("no grammar pack")}
    var ready=o?(miss.length?badge("bro","Not ready"):badge("new","Ready")):"";
    return fo("lang:"+l.code,'<b>'+esc(c)+'</b> '+esc(l.name)+' <span class="uses">· '+esc(langLocaleOf(l))+(l.code===D.wall.langs.fallback?" · fallback":"")+'</span> '+ready,null,function(){
      var det=o?"Words "+o.words.have+" of "+o.words.all+" · voice: "+(o.voices.length?o.voices.map(function(v){return v.name+" "+v.have+" of "+v.all}).join(", "):"no recorded set")+" · grammar pack: "+(o.pack.length?"none ("+o.pack.length+" rules: the automatic tour speaks in plain sentences)":"yes"):"";
      return row("Locale",psel("D.wall.langs.list."+i+".locale",langLocales(l.code).map(function(x){return[x,x]})),"The language's region (BCP-47): the phone's voice speaks with its accent, speech recognition hears it, the AI answers in it, numbers are written its way (1.5× or 1,5×). The phone's language matches it exactly first.")+
        (o?row("Ready for visitors",ready+' <span class="uses langready">'+esc(det)+'</span>',"Read only: every word has this language, a voice set offered to visitors covers every line in it, and its grammar pack exists (a point's name in a sentence, the automatic tour's dates and facts). A language without a pack speaks the plain form, never English's rules."+(o.pack.length?" Missing: "+o.pack.map(function(p){return p.what}).join("; ")+".":"")):"")+
        '<div class="btnrow"><button class="del" type="button" data-lmove="'+i+'|-1">&#8593; Earlier</button><button class="del" type="button" data-lmove="'+i+'|1">&#8595; Later</button>'+(i>1?'<button class="del" type="button" data-langdel="'+esc(l.code)+'">Delete</button>':'')+'</div>'},2)}).join("")}
/* the Texts check's App texts (an app's own block kinds), each word back to the framework's wording (↺) */
on("txRows.answer",function(){if(ui.txf==="app")return '<tr><td colspan="9" class="uses">This wall\'s app adds no blocks of its own. An app\'s own block kinds bring their words here, each on its block.</td></tr>'});
var TXDEF=JSON.parse(TX0);
on("txPanel.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  d.querySelectorAll("tbody tr").forEach(function(r){var inp=r.querySelector("[data-tx]");if(!inp)return;var k=inp.dataset.tx.split("|")[0];
    if(JSON.stringify(D.words.tx[k])!==JSON.stringify(TXDEF[k])){var c=r.lastElementChild;if(c)c.insertAdjacentHTML("afterbegin",'<button class="del" type="button" data-txreset="'+k+'" title="Back to the framework\'s wording">&#8634;</button>')}});return d.innerHTML});
/* ----- Draft with AI (8.3, a content row of one audience; it was 3.3.9's, merge P3.5b5): the audience's words in every language, rewritten
   from the other audience's by the model (its facts only), written into that audience's cells and marked on each word's box "AI draft ·
   to review" with the words the draft has that the source has not (names, dates, numbers: newTokens); Still right on the box clears the
   mark. The model runs inside the published Lab only ----- */
var AUDBRIEF={fun:"a family with children of about 6 to 12: warm and playful, short sentences, simple words",expert:"an expert visitor (a historian): precise and sober, dense, with the period's proper terms"};
// The words of a draft that its source does not have: a number anywhere, or a capitalised word that does not start its sentence
function newTokens(draft,base){var have=(" "+base+" ").toLowerCase(),out=[];
  String(draft).split(/(?<=[.!?])\s+/).forEach(function(sen){(sen.match(/[\p{L}\p{N}][\p{L}\p{N}'’-]*/gu)||[]).forEach(function(w,i){if((/^\d/.test(w)||(i>0&&/^\p{Lu}/u.test(w)))&&have.indexOf(w.toLowerCase())<0&&out.indexOf(w)<0)out.push(w)})});return out}
function locAiDraft(ref,a){var r=locRef(ref);if(!r||r.kind!=="Content")return;var from=PROFILE_AUDIENCES.filter(function(x){return x!==a})[0],ls=langCodes(),
    src={};ls.forEach(function(l){src[l]=String(wordFor(r.w,l,"",from))});
  if(!sampleFn){ui.locAiNote="AI is not available here (it runs inside the published Lab).";renderEditor();return}
  ui.locAiNote="";ui.locAiBusy=ref+"|"+a;renderEditor();
  var prompt="Rewrite this heritage text for "+(AUDBRIEF[a]||a)+". Use ONLY facts that are in the text: add no names, dates, numbers, places or events. Keep it about the same length or shorter. Return JSON only, one key per language code ("+ls.join(", ")+"), each in that language.\n\n"+ls.map(function(l){return l.toUpperCase()+" ("+aiLanguage(l)+"): "+src[l]}).join("\n");
  sampleFn(prompt,{modelTier:"quick"}).then(function(res){var j=null;try{j=JSON.parse(String(res.text).replace(/^[^{]*/,"").replace(/[^}]*$/,""))}catch(x){}ui.locAiBusy=null;
    if(!j){ui.locAiNote="The draft could not be read; try again.";renderEditor();return}
    var all=ls.map(function(l){return src[l]}).join(" ");ls.forEach(function(l){if(!j[l])return;scopeWordSet(r.w,{lang:l,audience:a},String(j[l]),false);r.w.ai=r.w.ai||{};r.w.ai[l+"|"+a]={flags:newTokens(j[l],all)}});renderAll(true)})
   .catch(function(){ui.locAiBusy=null;ui.locAiNote="The AI could not answer; try again.";renderEditor()})}
ed.addEventListener("click",function(e){var t=e.target;
  var la=t.closest("[data-locai]");if(la){e.stopPropagation();var qa=la.dataset.locai.split("|");locAiDraft(qa.slice(0,-1).join("|"),qa[qa.length-1]);return}
  var lm=t.closest("[data-lmove]");if(lm){e.stopPropagation();var q=lm.dataset.lmove.split("|"),i=+q[0],j=i+(+q[1]),a=D.wall.langs.list;if(j<0||j>=a.length)return;var x=a[i];a[i]=a[j];a[j]=x;renderAll(true);return}
  var tr=t.closest("[data-txreset]");if(tr){e.stopPropagation();var k=tr.dataset.txreset;D.words.tx[k]=JSON.parse(JSON.stringify(TXDEF[k]));renderAll(true);return}},true);
/* each row's demo: a first open (no pick) in the language Opens in gives; a Brazilian phone (the preview bar at pt-BR); a language's
   locale: the guide speaking it, its speed chip written its way */
rowDemos({"D.wall.langs.opensIn":{stop:"half",wait:0,act:function(){setProfile("lang","");renderAll(false)},ring:".hero"},
  "D.wall.langs.near":{stop:"half",wait:0,act:function(){LAB.phone.lang="pt-BR";setProfile("lang","");renderAll(false)},ring:".hero|#ptool"}});
rowDemos(function(key){var m=/^D\.wall\.langs\.list\.(\d+)\.locale$/.exec(key);if(!m)return;return{tour:"g1",act:function(){var l=D.wall.langs.list[+m[1]];if(l)setProfile("lang",l.code);renderGuide()},ring:".gd-speed|.gdock"}});
on("refreshJsonV4.answer",function(){if(ui.tab==="words"){var pre=ed.querySelector(".json pre");if(pre)pre.textContent=JSON.stringify(wordsJson(),null,2);return true}});
/* ----- self-test: every text, demo field, term and term page must reach the phone (or say why not) ----- */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.langs\\.(opensIn|fallback|near|list\\.\\d+\\.locale)$|D\\.app\\.settings\\.language$|"));
/* ----- Languages & Terms › 8.2 Terms: the facets' kinds (round P10.7f, call 145 g, 147 Q2; _4.7 §6.4, §6.6) ----- */
/* how many places (or finds, for a motif) hold a facet term: "Used by n places" */
function facetTermUses(t){var k=(TERM_FACET_KINDS.filter(function(x){return x.kind===t.kind})[0]||{}).facet;if(!k)return 0;return sgPlaces().filter(function(p){return(p.vals[k]||[]).indexOf(t.id)>=0}).length}
/* one group a kind (People, Styles, Eras, Functions, Motifs): each term one foldout, its line its kind, its name in EN · PT and its use;
   opened: its Kind, its name, its words (a person's or a style's: how a block's text names it), an era's span, a function's phrase,
   Remove; and the kind's + Add */
function facetTermRowsHtml(){var h='<div class="note">The facets: the facts that link places (Places › 3.3.1 Its facts and Built; a find\'s motif, 3.2). One list each, defined here once; the suggestions\' graph and the medals read them. A category says what a place is (Marker Config › 2.1); an interest what a visitor cares about.</div>';
  TERM_FACET_KINDS.forEach(function(K){var ts=termsOf(K.kind);h+='<div class="sub2 gth">'+esc(K.many)+' <span class="sub">· '+ts.length+' · kind '+esc(K.name)+'</span></div>';
    ts.forEach(function(t){var i=D.wall.terms.indexOf(t),n=facetTermUses(t);
      h+=fo("fterm:"+t.id,'<span class="tagchip">'+esc(K.name)+'</span> <b>'+esc(wordIn(t.name,"en"))+'</b> <span class="uses">· '+esc(wordIn(t.name,"pt"))+'</span> <span class="sub">· '+(n?"used by "+n+(n===1?" place":" places"):"not used yet")+(t.kind==="era"?" · "+(t.from!=null?t.from:"…")+"–"+(t.to!=null?t.to:"…"):"")+'</span>',null,function(){
        var x=row("Kind",psel("D.wall.terms."+i+".kind",TERM_FACET_KINDS.map(function(k){return[k.kind,k.name]}).concat([["interest","Interest"]])),"What kind of fact it is: each kind is its own list on the places.")+
          row("Its name",kWords(t.name,function(c){return'data-ftname="'+i+'|'+c+'" aria-label="'+esc(K.name+" "+t.id+" ("+c+")")+'"'}),"Its words for the visitor, in every language (a chip in the Editor, Azu's line: \"by the same architect, Filippo Terzi\").");
        if(t.kind==="person"||t.kind==="style")x+=row("Found in the text by",kField('data-ftwords="'+i+'" value="'+esc(t.words||"")+'"'),"Comma-separated words a block's text may name it by (any language): a block that says one proposes it in its Facts row, as the glossary finds its terms.");
        if(t.kind==="era")x+=row("Short name",kWords(t.short,function(c){return'data-ftshort="'+i+'|'+c+'" placeholder="'+esc(eraShort(wordIn(t.name,c)))+' (by the rule)" aria-label="'+esc(K.name+" "+t.id+" short name ("+c+")")+'"'},{kind:"inherit"}),"Optional: the era's own short form on Expert's ruler (Through time), when its whole name does not fit its span of years. Empty: the rule's cut, its first three or four letters and a full stop (Medieval Med., Philippine Phil.). Still too long: its initial.")+row("From",kField('data-ftspan="'+i+'|from" value="'+esc(t.from==null?"":t.from)+'" inputmode="numeric"'),"Its first year (empty: open).")+row("To",kField('data-ftspan="'+i+'|to" value="'+esc(t.to==null?"":t.to)+'" inputmode="numeric"'),"The year after its last (empty: open). A place's Built years fall in one era each.");
        if(t.kind==="function")x+=row("Azu's phrase",kWords(t.phrase,function(c){return'data-ftphrase="'+i+'|'+c+'" aria-label="'+esc("The phrase ("+c+")")+'"'}),"What Azu says: \"{place} was a place to pray too\" (every language).");
        return x+'<div class="btnrow"><button class="del" type="button" data-ftdel="'+i+'">Remove</button></div>'},3)});
    h+='<div class="btnrow"><button class="ubtn sm" type="button" data-ftadd="'+K.kind+'">'+esc(K.add)+'</button></div>'});return h}
ed.addEventListener("input",function(e){var t=e.target,d=t.dataset||{};if(!d.ftname&&!d.ftwords&&!d.ftspan&&!d.ftphrase&&!d.ftshort)return;e.stopImmediatePropagation();
  if(d.ftname){var q=d.ftname.split("|");kWordSet(D.wall.terms[+q[0]].name,q[1],t.value)}
  else if(d.ftshort){var r2=d.ftshort.split("|"),ts=D.wall.terms[+r2[0]];ts.short=ts.short||T("","");kWordSet(ts.short,r2[1],t.value);
    // its demo: Expert's ruler (the time control) open on the wall, the era's words as they now fit
    if(!ui.tc&&worldOn()&&typeof tcShow==="function")tcShow({host:"menu"})}else if(d.ftphrase){var r=d.ftphrase.split("|"),tf=D.wall.terms[+r[0]];tf.phrase=tf.phrase||T("","");kWordSet(tf.phrase,r[1],t.value)}
  else if(d.ftwords)D.wall.terms[+d.ftwords].words=t.value;else{var sp=d.ftspan.split("|"),v=parseInt(t.value,10),te=D.wall.terms[+sp[0]];if(isFinite(v))te[sp[1]]=v;else delete te[sp[1]]}
  // the open ruler redraws too (an era's name, span or short form: its words refitted)
  clearTimeout(ui.ftT);ui.ftT=setTimeout(function(){renderPhone(true);if(ui.tc&&typeof tcDraw==="function")tcDraw()},250)},true);
/* + Add (a new term of that kind) and Remove (the term, and every pick of it on the places, the finds, the blocks and the medals) */
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-ftadd],[data-ftdel]");if(!b)return;e.stopPropagation();
  if(b.dataset.ftadd){var k=b.dataset.ftadd,K=TERM_FACET_KINDS.filter(function(x){return x.kind===k})[0],n=termsOf(k).length+1,t={id:nid(k.slice(0,2)),kind:k,name:T(K.name+" "+n,K.name+" "+n)};
    if(k==="person"||k==="style")t.words="";if(k==="function")t.phrase=T("","");D.wall.terms.push(t);ui.op["fterm:"+t.id]=true}
  else{var gone=D.wall.terms.splice(+b.dataset.ftdel,1)[0],id=gone&&gone.id;D.wall.pois.forEach(function(p){var f=p.facts||{};if(f.people)f.people=f.people.filter(function(x){return x.t!==id});["style","fn","motif"].forEach(function(k2){if(f[k2])f[k2]=f[k2].filter(function(x){return x!==id})})});
    (D.wall.zones||[]).forEach(function(z){if(z.motif===id)z.motif=""});Object.keys(D.wall.facts||{}).forEach(function(r){D.wall.facts[r]=D.wall.facts[r].filter(function(x){return x!==id})});
    (D.wall.medals||[]).forEach(function(m){if(m.value===id)m.value=""})}
  renderAll(true)},true);
