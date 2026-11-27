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
 {id:"art",kind:"interest",name:T("Art and tiles","Arte e azulejos")}];
/* the Terms of one kind: "" the glossary terms and the search's synonym groups (a row with words), "interest" the wall's interests */
function termsOf(kind){return(D.wall.terms||[]).filter(function(t){return(t.kind||"")===(kind||"")})}
function wallInterests(){return termsOf("interest")}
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
