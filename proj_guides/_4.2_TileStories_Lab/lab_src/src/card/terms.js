/* Terms: the glossary words in the text, their popups and pages (D.wall.terms, gloss, termScreen). */
/* ----- Terms: the glossary and the search's synonym groups, one list; a term may have its own small page ----- */
D.wall.terms=[{id:"t1",words:"Torreão, corner tower, torre de canto",def:T("The corner tower added to the river front in the 1580s.","A torre de canto acrescentada à frente ribeirinha na década de 1580."),
  page:[{kind:"picture",c:{img:"media:paco_gallery_3",cap:T("The Torreão at the corner of the river front, 1662.","O Torreão no canto da frente ribeirinha, 1662.")}},
   {kind:"paragraph",c:{text:T("Built for Philip I at the end of the 16th century, the tower stood at the corner of the palace, over the river. It fell with the palace in 1755.","Construído para Filipe I no fim do século XVI, o torreão erguia-se no canto do palácio, sobre o rio. Caiu com o palácio em 1755.")}}]},
 {id:"t2",words:"Pombaline, Pombalino, Pombal",def:T("The rebuilding of Lisbon after 1755, under the Marquis of Pombal.","A reconstrução de Lisboa depois de 1755, com o Marquês de Pombal."),page:[]},
 {id:"t3",words:"church, chapel, cathedral, igreja, capela, sé",def:T("",""),page:[]},
 /* round P10.7b: the synonym groups the search needs (a row with no definition is for the search only) */
 {id:"t4",words:"palace, paço, palácio",def:T("",""),page:[]},
 {id:"t5",words:"river, Tagus, rio, Tejo",def:T("",""),page:[]},
 {id:"t6",words:"castle, fortress, castelo, fortaleza",def:T("",""),page:[]},
 {id:"t7",words:"convent, monastery, convento, mosteiro",def:T("",""),page:[]},
 /* round P10.7t (call 145 g, 147 Q2; _4.7 §6.6): the wall's interests, a kind of Terms: what a visitor cares about (a category says what a
    place is: Marker Config › 2.1). Each block, story row and step says its own (its Interests row); a place's are the roll-up of its
    blocks' (world/visit-time.js placeInterests). The See it as chips, Settings, Choose and the planner's tie-break read them. Unity:
    TermEntry {key, kind: Interest, words} (PROPOSED) */
 {id:"architecture",kind:"interest",name:T("Architecture","Arquitetura")},
 {id:"daily",kind:"interest",name:T("Daily life","Vida quotidiana")},
 {id:"politics",kind:"interest",name:T("Power and politics","Poder e política")},
 {id:"faith",kind:"interest",name:T("Faith","Fé")},
 {id:"sea",kind:"interest",name:T("The sea and trade","O mar e o comércio")},
 {id:"quake",kind:"interest",name:T("The earthquake","O terramoto")},
 {id:"art",kind:"interest",name:T("Art and tiles","Arte e azulejos")},
 /* round P10.7f (call 145 g, 147 Q2; _4.7 §4.1, §6.6): the facets' vocabularies, kinds of Terms too. People (their words find them in a
    block's text: the block's Facts), styles (the same), eras (a span of years: a place's Built years fall in one), functions (each a short
    phrase Azu says: "a place to pray") and motifs (what a find or a place shows). A place picks its values (Places › 3.3.1 Its facts; a
    find its motif, 3.2); the suggestions' graph (world/suggest.js) and the medals read them. The Lab's are demo values (call 145 c).
    Unity: TermEntry {key, kind, words, span_from, span_to, phrase} (PROPOSED) */
 {id:"pe_manuel",kind:"person",name:T("Manuel I","D. Manuel I"),words:"Manuel I, King Manuel, D. Manuel"},
 {id:"pe_philip",kind:"person",name:T("Philip I","Filipe I"),words:"Philip I, Philip II of Spain, Filipe I, Filipe II"},
 {id:"pe_terzi",kind:"person",name:T("Filippo Terzi","Filippo Terzi"),words:"Filippo Terzi, Terzi"},
 {id:"st_gothic",kind:"style",name:T("Gothic","Gótico"),words:"Gothic, gótico, gótica"},
 {id:"st_medieval",kind:"style",name:T("Medieval","Medieval"),words:"medieval"},
 {id:"st_manueline",kind:"style",name:T("Manueline","Manuelino"),words:"Manueline, manuelino, manuelina"},
 {id:"st_mannerist",kind:"style",name:T("Mannerist","Maneirista"),words:"Mannerist, maneirista"},
 {id:"st_baroque",kind:"style",name:T("Baroque","Barroco"),words:"baroque, barroco, barroca"},
 {id:"er_medieval",kind:"era",name:T("Medieval","Medieval"),to:1495},
 {id:"er_manueline",kind:"era",name:T("Manueline","Manuelino"),short:T("Manu.","Manu."),from:1495,to:1580},
 {id:"er_philippine",kind:"era",name:T("Philippine","Filipino"),from:1580,to:1640},
 {id:"er_baroque",kind:"era",name:T("Baroque","Barroco"),from:1640,to:1755},
 {id:"er_pombaline",kind:"era",name:T("Pombaline","Pombalino"),from:1755},
 {id:"fn_worship",kind:"function",name:T("Worship","Culto"),phrase:T("a place to pray","um lugar de oração")},
 {id:"fn_home",kind:"function",name:T("A home","Habitação"),phrase:T("a home","uma casa")},
 {id:"fn_royal",kind:"function",name:T("The royal seat","Sede real"),phrase:T("a home of the king","uma casa do rei")},
 {id:"fn_defence",kind:"function",name:T("Defence","Defesa"),phrase:T("a fortress","uma fortaleza")},
 {id:"fn_trade",kind:"function",name:T("Trade","Comércio"),phrase:T("a place of trade","um lugar de comércio")},
 {id:"fn_wayin",kind:"function",name:T("A way in","Uma entrada"),phrase:T("a way into the city","uma entrada na cidade")},
 {id:"mo_people",kind:"motif",name:T("people at work","gente a trabalhar")},
 {id:"mo_bells",kind:"motif",name:T("bells","sinos")},
 {id:"mo_faith",kind:"motif",name:T("crosses and processions","cruzes e procissões")},
 {id:"mo_river",kind:"motif",name:T("boats on the river","barcos no rio")},
 {id:"mo_ships",kind:"motif",name:T("ships","navios")},
 {id:"mo_domes",kind:"motif",name:T("domes","cúpulas")}];
/* the Terms of one kind: "" the glossary terms and the search's synonym groups (a row with words), "interest" the wall's interests, and
   the facets' kinds (TERM_FACET_KINDS) */
function termsOf(kind){return(D.wall.terms||[]).filter(function(t){return(t.kind||"")===(kind||"")})}
function wallInterests(){return termsOf("interest")}
/* the facets' kinds of Terms (8.2's Kind), each with the facet it feeds and its names in the Editor */
var TERM_FACET_KINDS=[{kind:"person",facet:"people",name:"Person",many:"People",add:"+ Add a person"},{kind:"style",facet:"style",name:"Style",many:"Styles",add:"+ Add a style"},
  {kind:"era",facet:"era",name:"Era",many:"Eras",add:"+ Add an era"},{kind:"function",facet:"fn",name:"Function",many:"Functions",add:"+ Add a function"},
  {kind:"motif",facet:"motif",name:"Motif",many:"Motifs",add:"+ Add a motif"}];
/* the era a year falls in (its span: from inclusive, to exclusive; an open end has no bound), or null */
function termEraOf(year){var y=+year;if(!isFinite(y))return null;return termsOf("era").filter(function(t){return(t.from==null||y>=t.from)&&(t.to==null||y<t.to)})[0]||null}
scopeDeclare("D.wall.terms.*.phrase","words");
ui.sel.term=null;ui.termOpen="t1";ui.txf="all";ui.txq="";
function termWords(t){return String(t&&t.words||"").split(",").map(function(w){return w.trim()}).filter(Boolean)}
function termFor(word){var w=String(word).trim().toLowerCase(),G=termsOf("");for(var i=0;i<G.length;i++)if(termWords(G[i]).some(function(x){return x.toLowerCase()===w}))return G[i];return null}
var TERM_RE=/\[\[([^\[\]]+?)\]\]/g;
function markupTerm(inner){var bar=inner.indexOf("|");return{shown:(bar>=0?inner.slice(0,bar):inner).trim(),term:(bar>=0?inner.slice(bar+1):inner).trim()}}
function gloss(text){return pipe("gloss.html",esc(text).replace(TERM_RE,function(m,inner){var x=markupTerm(inner);if(!x.shown||!x.term)return m;var t=termFor(x.term),def=t?L(t.def):"";
  return def?'<span class="gterm" tabindex="0" data-gterm="'+t.id+'" data-gdef="'+esc(def)+'">'+x.shown+'</span>':x.shown}))}
function plainTerms(text){return String(text).replace(TERM_RE,function(m,inner){return markupTerm(inner).shown||m})}
/* every language and audience a text is read in (a term marked in any one of them is used) */
function termCells(){var out=[];langCodes().forEach(function(l){PROFILE_AUDIENCES.forEach(function(a){out.push({lang:l,audience:a})})});return out}
function termUses(t){var n=0,rows=[];D.poi.story.forEach(function(r){var txts=[];if(r.c&&r.c.text)txts.push(r.c.text);(r.slots||[]).forEach(function(s){if(s&&s.text)txts.push(s.text)});
  txts.forEach(function(x){termCells().forEach(function(c){var s=String(wordFor(x,c.lang,"",c.audience)),m;TERM_RE.lastIndex=0;while((m=TERM_RE.exec(s))){if(termFor(markupTerm(m[1]).term)===t){n++;if(rows.indexOf(r.id)<0)rows.push(r.id)}}})})});return{n:n,rows:rows}}
function termScreen(){var t=byId(termsOf(""),ui.termOpen)||termsOf("")[0];if(!t)return "";var ws=termWords(t);
  var h=topbar(TXH("term_crumb")+" &#8250; <b>"+esc(ws[0]||"")+"</b>")+'<div class="pg"><div class="blk"><div class="el-eyebrow">'+TXH("term_eyebrow")+'</div><h3 class="el-title">'+esc(ws[0]||"")+'</h3><p class="el-lede">'+esc(L(t.def))+'</p>';
  (t.page||[]).forEach(function(r,i){h+='<div class="item" data-ref="tp:'+i+'">'+renderEl(r.kind,defStyle(r.kind),r.c,i)+'</div>'});return h+'</div></div>'}
on("corpus.list",function(l){return l.map(function(c){return Object.assign({},c,{text:plainTerms(c.text)})})});
on("searchAnswer.q",function(q){var extra=[];termsOf("").forEach(function(t){var ws=termWords(t);if(ws.some(function(w){return q.toLowerCase().indexOf(w.toLowerCase())>=0}))extra=extra.concat(ws)});return q+" "+extra.join(" ")});
ph.addEventListener("click",function(e){var old=ph.querySelector(".gpop"),o=e.target.closest("[data-termopen]");
  if(o){e.stopPropagation();if(old)old.remove();ui.termOpen=o.dataset.termopen;goScreen("term");renderPhone(false);return}
  var g=e.target.closest(".gterm");if(!g){if(old)old.remove();return}
  /* the popup: the Panel, solid and anchored under the word (terms.css says why a panel) */
  e.stopPropagation();if(old)old.remove();var t=byId(D.wall.terms,g.dataset.gterm),w=document.createElement("div");
  w.innerHTML=compHtml("panel",{kind:"solid",anchor:true,title:g.textContent,body:g.dataset.gdef,attrs:' role="note"',
    html:t&&t.page&&t.page.length?compHtml("button",{label:TXT("term_read_more"),kind:"text",size:"s",attrs:' data-termopen="'+t.id+'"'}):""});
  var p=w.firstChild;p.classList.add("gpop");
  var r=g.getBoundingClientRect(),pr=ph.getBoundingClientRect(),sc=pr.width/ph.offsetWidth||1;p.style.top=Math.round((r.bottom-pr.top)/sc+parseFloat(themeVar("--ts-space-1")))+"px";ph.appendChild(p)},true);

screenDef("term",{name:"A term's page",draw:termScreen});
