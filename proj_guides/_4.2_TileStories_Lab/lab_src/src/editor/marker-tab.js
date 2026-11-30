/* The Places tab (edMarker): its lists (the wall, the POIs: EDITOR_INDEX §4.3, the outline §0.1), the point's card and pages, the
   starters, the card's warnings, the preview rows. */
/* the Story's page (call 75 d, edit in place): one foldout per row of the page, its line the element (or block layout), its style and its
   words; opened, its style (picked by its picture) and its content fields (EN / PT), Move earlier / later and Delete. Drawn inside the Story
   block's own foldout on 3.3.7, never in a second place */
function storyRowsHtml(){var t=note("The Story's page · "+D.poi.story.length+" rows. Each row's line shows its element, its style and its words; open it for its style and its content fields (EN / PT).");
  /* each row's tags (EDITOR_INDEX §1.4 "Shown"): its Shown row first in its foldout, the passive chip on its line, the line dimmed with
     its reason when the scope bar leaves it out (editor/kit.js kTags) */
  var tagged=function(r,h){var it=tagItem("r:"+r.id);return it&&kTagWhy(it)?kTagDimFo(h):h},marks=function(r){var it=tagItem("r:"+r.id);return it?(r.kind==="heading"?"":kImp(it,"r:"+r.id,{secs:vtRefSecsLabel("r:"+r.id)}))+" "+kTagMarks(it):""},
    shown=function(r){var it=tagItem("r:"+r.id);return(it?kTagsRow(it,"r:"+r.id):"")+(r.kind==="heading"?"":kTopicsRow("r:"+r.id)+kFactsRow("r:"+r.id)+twlWhenRow(r,"r:"+r.id))+pipe("sr.beat","",r,D.poi.story.indexOf(r))};
  D.poi.story.forEach(function(r,i){
   if(r.pattern){var p=patternById(r.pattern);
     t+=tagged(r,fo("sr:"+r.id,(i+1)+'. <span class="kicon p">Pt</span><b>'+(p?esc(p.name):'<span class="missing">(missing)</span>')+'</b> <span class="sub">· block layout · '+(p?p.rows.length:0)+' slots</span>'+marks(r),null,function(){
       return shown(r)+'<div class="btnrow">'+mv2("smove",i)+'</div>'+(p?p.rows.map(function(pr,j){var st=styleById(pr.style)||defStyle(pr.kind);r.slots[j]=r.slots[j]||{};
         return'<div class="sub2">'+KIND[pr.kind].n+' · '+esc(st?st.name:"(missing)")+' · the block layout\'s style</div>'+fieldsFor(pr.kind,r.slots[j],r.id+".s"+j)}).join(""):"")},3,ui.sel.row===r.id))}
   else{var st2=(r.style&&styleById(r.style))||defStyle(r.kind),words=C(r.c,"text")||C(r.c,"cap");
     t+=tagged(r,fo("sr:"+r.id,(i+1)+'. <span class="kicon">'+KIND[r.kind].ab+'</span><b>'+KIND[r.kind].n+'</b> <span class="uses">· '+esc(st2.name)+(r.style?"":" (default)")+'</span>'+(words?' <span class="sub">· '+esc(String(words).slice(0,48))+(String(words).length>48?"…":"")+'</span>':"")+marks(r),null,function(){
       return shown(r)+row("Style",'<button class="ubtn sm" type="button" data-openpicker="'+r.id+'" style="height:auto;padding:2px 6px;display:flex;align-items:center;max-width:100%">'+thumb(r.kind,st2,"sm")+'<span style="overflow:hidden;text-overflow:ellipsis">'+esc(st2.name)+(r.style?"":" (default)")+' &#9662;</span></button>',"Its look: a named style of the "+KIND[r.kind].n+" element (Detail Card › Blocks › Elements).")+
         (ui.sel.picker===r.id?'<div class="picker"><div class="thumbs">'+[{id:"",name:defStyle(r.kind).name+" (default)"}].concat(D.blocks.styles[r.kind]).map(function(s){var real=s.id?s:defStyle(r.kind);return'<button class="sc" type="button" data-setstyle="'+r.id+'|'+s.id+'" aria-pressed="'+((r.style||"")===s.id)+'">'+thumb(r.kind,real)+'<span class="nm"><span>'+esc(s.name)+'</span></span></button>'}).join("")+'</div></div>':"")+
         fieldsFor(r.kind,r.c,r.id+".c")+'<div class="btnrow">'+mv2("smove",i)+'</div>'},3,ui.sel.row===r.id))}});
  t+='<div class="note">+ Add element</div><div class="btnrow">'+KINDS.map(function(K){return'<button class="ubtn sm" type="button" data-sadd="'+K.k+'">'+K.n+'</button>'}).join("")+'</div>';
  t+='<div class="note">+ Add block layout</div><div class="thumbs">'+D.blocks.patterns.filter(function(p){return!p.host}).map(function(p){return'<button class="sc" type="button" data-spadd="'+p.id+'">'+patThumb(p)+'<span class="nm"><span>'+esc(p.name)+'</span></span></button>'}).join("")+'</div>';
  return t}
/* an embedded block's words, filled in place (call 68, call 75 d): a placed block whose layout embeds another block (a Story ending with a
   quiz) holds that block's own words in b.nest[row]; its foldout sits inside the host block's. The quiz's: its question, its answers, the
   right one and the line that explains it. Unity: the host BlockView's child block, its serialized fields */
function nestWordsHtml(b){var p=b.pattern?patternById(b.pattern):null;if(!p)return"";return p.rows.map(function(r,j){if(r.row!=="block")return"";
  var w=nestWords(b,j),q="D.poi.card."+D.poi.card.indexOf(b)+".nest."+j+".",kw=function(lab,o,k,h){return row(lab,kWords(o||T("",""),function(lg){return'data-path="'+q+k+'.'+lg+'"'}),h,true)};
  return fo("cbn:"+b.id+":"+j,'Its '+esc(blockKindName(r.kind))+' <span class="sub">· embedded at the end: its words, here</span>',null,function(){
    if(r.kind!=="knowledge_check")return note("This block draws from its kind's own content.");
    return kw("Question",w.q,"q","The question, in every language.")+(w.choices||[]).map(function(c,i){return kw("Answer "+(i+1),c,"choices."+i,i===(w.ok||0)?"The right answer.":"")}).join("")+
      row("The right one",sel("@"+q+"ok",(w.choices||[]).map(function(c,i){return[String(i),"Answer "+(i+1)]}),String(w.ok||0)),"Which answer is right: the quiz marks it ✓ after a tap.")+
      kw("Why",w.why,"why","The line under the answer: Correct! … / Actually… …")},4)}).join("")}
/* the words an embedded block shows: the host's own (b.nest[row]), else its kind's (KWORDS) */
function nestWords(b,j){return(b.nest&&b.nest[j])||kindWords(null,(patternById(b.pattern).rows[j]||{}).kind)}
/* a block given a layout that embeds a block holds that block's own words from then on (a copy of its kind's, b.nest[row]): the place's
   own content, edited in place (nestWordsHtml); a layout without one leaves none */
function nestEnsure(b){var p=b.pattern?patternById(b.pattern):null,n={};if(p)p.rows.forEach(function(r,j){if(r.row==="block")n[j]=(b.nest&&b.nest[j])||JSON.parse(JSON.stringify(kindWords(null,r.kind)))});
  if(Object.keys(n).length)b.nest=n;else delete b.nest}
/* ----- Places: this point's card (3.3.7) ----- */
/* one placed block (call 75 d, edit in place): its line is the table's (its preview, its kind, its layout, its section, whether it has a
   page); opened, its placement (section, entrance, tap, Open Row, layout), its content right there (the Story's page rows; a media
   block's media, P6.5: the Gallery's pictures and their focus points, Before and After's two pictures, the 3D model, the 360 picture,
   the Audio Guide's cover and chapters; an embedded block's words) and Move earlier / later / Delete. 3.3.4 Media lists them, each a
   link here */
function cardBlockFo(b,i){var d=D.card.blockDefs[b.kind]||{},sec=secById(grpOf(b)),asB=function(v,map){return "As the block ("+(map[v]||v)+")"},hostOf=D.blocks.patterns.filter(function(p){return p.host===b.kind});
  var title=cardThumb(b)+' '+(i+1)+'. <b>'+esc(blockKindName(b.kind))+'</b>'+(b.pattern?' <span class="uses">· '+esc((patternById(b.pattern)||{}).name||"(missing)")+'</span>':'')+' <span class="sub">· '+esc(sec?L(sec.name):"(missing)")+(b.grp!=="inherit"?" *":"")+(b.kind==="story"?" · its page, "+D.poi.story.length+" rows":"")+'</span>';
  /* its tags (EDITOR_INDEX §1.4 "Shown"): the Shown row first, then its Topics (audiences/lenses.js kTopicsRow), the passive chip on
     its line, dimmed with the reason when the scope bar leaves it out */
  var it=tagItem("b:"+b.id);if(it)title+=kImp(it,"b:"+b.id,{secs:vtRefSecsLabel("b:"+b.id)})+" "+kTagMarks(it);
  var h=fo("cb:"+b.id,title,null,function(){
    var x=(it?kTagsRow(it,"b:"+b.id)+row("Tell me more",kImp(it,"b:"+b.id,{more:true}),"The importance of its Tell me more (a deeper part told after it in a tour): 7 after a picture, 8 after words by default."):"")+kTopicsRow("b:"+b.id)+kFactsRow("b:"+b.id)+twlWhenRow(b,"b:"+b.id)+row("Section",sel("cb.grp",[["inherit","As the block ("+L(secById(secOfKind(b.kind)).name)+")"]].concat(D.card.sections.map(function(s){return[s.id,L(s.name)]})),b.grp),"Place this block in another section for this point only.")+
      row("Entrance",sel("cb.enter",[["inherit",asB(d.enter,{family:"Family's"})]].concat(motionOpts("entrance",true)),b.enter),"How its preview comes into view.")+
      row("Tap",seg("cb.tap",["inherit","page","expand","nothing"],[asB(d.tap,{page:"page",expand:"expand",nothing:"nothing"}),"Open its page","Expand here","Nothing"],b.tap),"What a tap on its preview does.")+
      (eff(b,"tap")==="page"?row("Open Row",seg("cb.orow",["inherit","plain","nudge","shine"],[asB(d.orow,{}),"Plain","Nudge","Shine"],b.orow),"The words inviting the tap, and their motion."):"")+
      (b.kind==="inline"?row("Block layout",sel("cb.pattern",D.blocks.patterns.filter(function(p){return!p.host}).map(function(p){return[p.id,p.name]}),b.pattern),"What it places on the card."):"")+
      (b.kind==="compare_points"?row("Compares",sel("cb.c.with",D.wall.pois.filter(function(p){return p!==pointPlace()&&!p.soon}).map(function(p){return[p.id,L(p.name)]}),kindWords(b,"compare_points").with),"The place this block compares this place with: any place of the wall (Places › The wall's POIs), its condition drawn beside this place's (Detail Card › 4.3 › Compare Points › Look). The Domed church by default."):"")+
      (hostOf.length?row("Ends with",sel("cb.pattern",[["","Nothing"]].concat(hostOf.map(function(p){return[p.id,p.name]})),b.pattern||""),"A block inside this one, at its end (call 68): its words are filled in below."):"");
    var content=b.kind==="story"?pipe("cb.story","",b,i)+fo("pg:story",'Its page <span class="sub">· '+D.poi.story.length+' rows, in order</span>',["ext","EXTENDED"],storyRowsHtml,3):
      BLOCK_MEDIA[b.kind]?BLOCK_MEDIA[b.kind].draw(b,i):"";
    return'<div class="fields">'+x+'</div>'+content+nestWordsHtml(b)+'<div class="btnrow">'+mv2("cmove",i)+'</div>'},2,ui.sel.cblock===b.id);
  return it&&kTagWhy(it)?kTagDimFo(h):h}
/* 3.3.4 Media: the place's media, each a link to the block that shows it (its media is edited in that block's foldout, 3.3.7) */
edPart("pl:mediarefs",function(){var r=D.poi.card.map(function(b,i){return BLOCK_MEDIA[b.kind]?edRefRow((i+1)+". "+blockKindName(b.kind)+" · its media",null,"3.3.7","cb:"+b.id).replace("data-gonode=",'data-goopen="'+BLOCK_MEDIA[b.kind].fo+'" data-gonode='):""}).join("");
  return fo("pl:mediarefs",'This place\'s media <span class="sub">· each edited in the block that shows it (3.3.7 Card)</span>',null,note("Each medium made for this place is edited where it shows: in its block's foldout on 3.3.7 Card (its pictures, its model, its 360, its cover). Each file's record (its caption, credit, licence, evidence) is Library › 5.1 All media.")+(r||note("No media block on this card.")),2)});
/* a link from 3.3.4 opens the block's foldout and its media in it (before the Editor's go-to-node draws them) */
ed.addEventListener("click",function(e){var g=e.target.closest&&e.target.closest("[data-goopen]");if(g)ui.op[g.dataset.goopen]=true},true);
/* the Audio Guide's media (P6.5, in its block's foldout): its cover (the place's picture by default) and its chapters, read from the
   kind's words (4.3 Audio Guide's Aa) */
blockMediaDef("audio_guide","pl:audio",function(b,i){if(!b)return"";var c=b.c||{},cur=c.cover||D.poi.hero.pic||"media:paco_hero",ch=kindWords(b,"audio_guide").chapters||[];
  return fo("pl:audio",'Its recording <span class="sub">· its cover and chapters</span>',["ext","EXTENDED"],
    row("Cover",'<div class="assets">'+mediaPicRefs().map(function(a){return'<button type="button" data-cbpic="'+i+'|cover|'+a+'" aria-pressed="'+(cur===a)+'" style="background-image:url('+mediaSrc(a)+')" aria-label="'+esc((mediaRec(a)||{}).name||a)+'"></button>'}).join("")+'</div>',"The picture beside the player's title, the Play over it (Detail Card › 4.3 Audio Guide › Cover: The place's picture). The place's hero picture by default.")+
    ch.map(function(x,j){return rowRo("Chapter "+(j+1),x[0]+" · "+L(x[1]),"Where a tap starts the recording. Its words are the Audio Guide's own (Detail Card › 4.3 › Audio Guide › Aa).")}).join(""),3)});
function edMarker(){var h="";
  var sb='<div class="note">This card follows Detail Card. Hide a section only this point does not need.</div><div class="filters">'+D.card.sections.filter(function(s){return scopeShownSome(s)}).map(function(s){var off=D.poi.poiSec[s.id]==="hide";return'<button class="chip" type="button" data-poisec="'+s.id+'" aria-pressed="'+!off+'">'+esc(wordIn(s.name,"en"))+(off?" · hidden here":"")+'</button>'}).join("")+'</div>';
  h+=fo("m0","Sections hidden on this card",["new","NEW"],sb,1);
  var cb='<div class="note">Blocks in order, each in its section: its line shows its preview, its kind and its section; open it to place it and fill its content here (its page, its embedded block). Everything says "As the block" until you override it for this point.</div>'+
    D.poi.card.map(cardBlockFo).join("")+'<div class="note">+ Add block</div><div class="btnrow">'+BLOCK_KINDS.filter(function(r){return r.key!=="header"}).map(function(r){return'<button class="ubtn sm" type="button" data-cadd="'+esc(r.key)+'">'+esc(r.name)+'</button>'}).join("")+'</div>';
  h+=fo("mcard",'The blocks <span class="sub">· in order: each one\'s place and content</span>',["new","NEW"],cb,1);
  h+=jsonBox("config.json · this point's detail card",{hidden_sections:Object.keys(D.poi.poiSec).filter(function(k){return D.poi.poiSec[k]==="hide"}),blocks:D.poi.card.map(function(b){var o={kind:b.kind};["grp","enter","tap","orow"].forEach(function(k){if(b[k]&&b[k]!=="inherit")o[k==="grp"?"section":k]=b[k]});if(b.pattern)o.pattern=b.pattern;if(b.nest)o.nested=b.nest;return o}),story_page:markerJson().story_page});
  return pipe("edMarker.html",h);}
ui.starter="rich";ui.pendingStarter=null;
var STARTERS={simple:["Simple point",["header","quick_facts","story","gallery","practical_info"]],rich:["Rich point",null],ar:["AR point",["header","quick_facts","story","model_3d","place_in_ar","practical_info"]],scratch:["Start from scratch",[]]};
/* the card as shipped, in its cells: taken at the first Editor draw (core/boot.js has put every word in its cells by then: a copy taken
   as the module loads would hold the words by language and read as edited) */
var CARD0=null;on("renderEditor.before",function(){if(CARD0===null)CARD0=JSON.stringify(D.poi.card)});
function storyMarks(){var out=[],seen=[];function walk(o,d){if(o==null||d>8)return;if(typeof o==="string"){var i=0,j;while((i=o.indexOf("[[",i))>=0){j=o.indexOf("]]",i+2);if(j<0)break;var m=o.slice(i+2,j),k=m.indexOf("|");out.push(k>=0?m.slice(k+1):m);i=j+2}return}if(typeof o!=="object"||seen.indexOf(o)>=0)return;seen.push(o);Object.keys(o).forEach(function(x){walk(o[x],d+1)})}walk(D.poi.story,0);return out}
function cardWarnings(){var w=[],terms=termsOf("").map(function(t){return t.words.toLowerCase()}).join(",");
  D.poi.card.forEach(function(b){var bd=D.card.blockDefs[b.kind]||{},sec=secById(grpOf(b));if(bd.offered===false)w.push(b.kind+" is not shown: its kind is Off for this wall (Detail Card › Blocks).");else if(sec&&!scopeShownSome(sec))w.push(b.kind+" is not shown: its section "+L(sec.name)+"'s Shown is Never.");else if(D.poi.poiSec[grpOf(b)]==="hide")w.push(b.kind+" is not shown: its section is hidden on this card.")});
  storyMarks().forEach(function(word){if(terms.indexOf(word.toLowerCase())<0)w.push("The story marks [["+word+"]], which Languages & Terms › Terms does not have.")});
  if(!D.poi.hero.pic)w.push("The Header needs its picture for the Image parallax look.");
  return w}
on("edMarker.html",function(h){var d=document.createElement("div");d.innerHTML=h;var mc=innerOf(d,"mcard");
  if(mc){var edited=JSON.stringify(D.poi.card)!==CARD0,cur=edited?"custom":ui.starter,opts=Object.keys(STARTERS).map(function(k){return[k,STARTERS[k][0]]});if(edited)opts.unshift(["custom","Custom"]);
    var top=row("Card starter",sel("m.starter",opts,cur),"Fills this card with a set of blocks to start from. It reads Custom once you edit the blocks.");
    if(ui.pendingStarter){var n=D.poi.card.length,ps=STARTERS[ui.pendingStarter];top+='<div class="decide"><b>Replace the '+n+' block'+(n===1?"":"s")+' on the Ribeira Palace with '+esc(ps[0])+'?</b><span>'+(ps[1]?ps[1].length+" blocks: "+esc(ps[1].join(", ")):"the Rich point's blocks")+'. Your content in the blocks you keep stays; Ctrl+Z undoes it.</span><div class="btnrow"><button class="ubtn sm" type="button" data-starter-go="1">Replace the blocks</button><button class="del" type="button" data-starter-no="1">Keep my blocks</button></div></div>'}
    mc.insertAdjacentHTML("afterbegin",top);
    var ws=cardWarnings();if(ws.length)mc.insertAdjacentHTML("beforeend",'<div class="note warn"><b>On this card:</b><br>'+ws.map(esc).join("<br>")+'</div>');
    /* the Header (the card's hero, never a block of the body): its content in its own foldout, first (call 75 d: in place, no Page of) */
    var hb=row("Title",kWords(D.poi.hero.title,function(c){return'data-path="D.poi.hero.title.'+c+'"'}),"The display title. The Editor warns when it takes 3+ lines on a phone in a language.")+
      row("Picture",'<div class="assets">'+mediaPicRefs().map(function(a){return'<button type="button" data-heropic="pic|'+a+'" aria-pressed="'+(D.poi.hero.pic===a)+'" style="background-image:url('+mediaSrc(a)+')" aria-label="'+a+'"></button>'}).join("")+'</div>',"The hero's picture (Image parallax, Spotlight crop).")+
      row("Second picture",'<div class="assets">'+mediaPicRefs().map(function(a){return'<button type="button" data-heropic="pic2|'+a+'" aria-pressed="'+(D.poi.hero.pic2===a)+'" style="background-image:url('+mediaSrc(a)+')" aria-label="'+a+'"></button>'}).join("")+'</div>',"Split then and now: the Now side.")+
      row("Then picture",'<div class="assets">'+mediaPicRefs().map(function(a){return'<button type="button" data-heropic="then|'+a+'" aria-pressed="'+(D.poi.hero.then===a)+'" style="background-image:url('+mediaSrc(a)+')" aria-label="'+a+'"></button>'}).join("")+'</div>',"Split then and now: the Then side (none: the hero's Picture).")+
      row("Focus across",pslider("D.poi.hero.fx",0,100,1),"The point of the picture that stays in view when the frame crops it (and the Spotlight's centre).")+row("Focus down",pslider("D.poi.hero.fy",0,100,1),"")+
      row("Loop clip",kField('value="(none)" readonly'),"Video loop: a short silent clip from the media folder.")+row("Model",kField('value="(none)" readonly'),"Model turntable: a model from the media folder.")+
      rowRo("Line under the title","its category and condition","Read from Marker Config › 2.1 (the category's symbol and words) and 2.4 › Condition (the place's step).");
    var top0=mc.querySelector(':scope > [data-fo^="cb:"]');var hf=fo("cb:header",'<b>Header</b> <span class="sub">· the hero: '+esc(L(D.poi.hero.title))+'</span>',["ext","EXTENDED"],hb,2);
    if(top0)top0.insertAdjacentHTML("beforebegin",hf);else mc.insertAdjacentHTML("beforeend",hf);
    D.poi.card.forEach(function(b,i){var f0=innerOf(d,"cb:"+b.id),fl=f0&&f0.querySelector(":scope > .fields");
    if(fl){var bd=D.card.blockDefs[b.kind]||{},k=KOPT[b.kind]||[],lk=k.filter(function(o){return o[0]==="look"})[0],x="",p="D.poi.card."+i+".";
      var tr=Array.prototype.filter.call(fl.querySelectorAll(":scope > .row"),function(r){return(r.querySelector("label")||{}).textContent==="Tap"})[0];
      if(tr)tr.outerHTML=row("Tap",bd.page?pseg(p+"tap",["inherit","page","orow","expand","nothing"],["As the block ("+bd.tap+")","Open its page","Only the Open Row","Expand here","Nothing"]):pseg(p+"tap",["inherit","expand","nothing"],["As the block ("+bd.tap+")","Expand here","Nothing"]),"");
      /* a look picked per block only where the kind has more than one (an element with one named style offers no choice) */
      if(lk){var ch=typeof lk[2]==="string"?(D.blocks.styles[lk[2].slice(3)]||[]).map(function(st){return[st.id,st.name]}):lk[2].map(function(v,j){return[v,lk[3][j]]}),dv=kopt(b.kind,"look"),dn=(ch.filter(function(c){return c[0]===dv})[0]||[0,dv])[1];
        if(ch.length>1)x+=row("Look",psel(p+"k_look",[["inherit","As the block ("+dn+")"]].concat(ch)),"This block's look on this card only.")}
      if(b.kind==="story")x+=row("Preview",pseg(p+"preview",["inherit","auto","custom"],["As the block ("+kopt("story","preview")+")","Automatic","Custom"]),"Custom: pick the rows in 2 · Pages › Story › Preview rows.");
      x+=row("Frame",pseg(p+"frame",["inherit","normal","featured","quiet"],["As the block ("+bd.frame+")","Normal","Featured","Quiet"]),"Cards style only.")+
        row("Reading time",pseg(p+"minsMode",["auto","hand"],["Automatic","Set by hand"]),"Automatic: 200 words a minute, a picture 10 s (6 s in a carousel), a video 30 s.")+(b.minsMode==="hand"?row("Minutes",pslider(p+"mins",1,120,1),"",true):"");
      if(bd.page)x+=row("Open Row words",kWords(b.orw,function(c){return'data-path="'+p+'orw.'+c+'" placeholder="'+esc(wordFor(UI.read,c))+' (the block\'s)"'},{kind:"inherit"}),"Empty: the block's own words.");
      fl.insertAdjacentHTML("beforeend",x)}});
    D.poi.card.forEach(function(b2){if(b2.kind!=="story")return;var n2=D.poi.story.filter(function(x){return!x.checked}).length,sm=n2&&d.querySelector('[data-fo="cb:'+b2.id+'"] > summary .sub');if(sm)sm.insertAdjacentHTML("afterend",' <span class="tocheck">'+n2+' to check</span>')})}
  var pg=innerOf(d,"pg:story");if(pg){var custom=(D.poi.card.filter(function(b){return b.kind==="story"})[0]||{}).preview==="custom"||(kopt("story","preview")==="custom"&&(D.poi.card.filter(function(b){return b.kind==="story"})[0]||{}).preview==="inherit");
    var tl='<div class="tmplline">Started from <b>'+esc(STARTS_NAME[kopt("story","starts")]||"Story -- magazine")+'</b> (its rows were copied) <button class="del" type="button" data-tmpl="reapply">Re-apply</button> <button class="del" type="button" data-tmpl="save">Save as template…</button> <button class="del" type="button" data-tmpl="pattern">Save these rows as a block layout…</button></div>';
    var pv=custom?'<div class="sub2">Preview rows · what the card shows</div><table class="tbl"><tbody>'+D.poi.previewRows.map(function(pr,j){var src=byId(D.poi.story,pr.link);return'<tr><td class="uses">'+(j+1)+'</td><td>'+(pr.link?(src?'Linked to row '+(D.poi.story.indexOf(src)+1)+' · its own look':'<span class="warnrow">Broken link: the page row was removed. It shows nothing.</span>'):'Own row · '+esc(pr.kind))+'</td><td>'+(pr.link&&src?'<button class="del" type="button" data-prv="unlink|'+j+'">Unlink (make a copy)</button> ':'')+'<button class="del" type="button" data-prv="del|'+j+'">Remove</button></td></tr>'}).join("")+'</tbody></table><div class="btnrow"><button class="ubtn sm" type="button" data-prv="link">+ Link a page row</button><button class="ubtn sm" type="button" data-prv="own">+ Add own row</button></div>':
      '<div class="shows">Shows on the card (Automatic): Picture #1, Eyebrow #1, Title #1, Lede #1 <span class="uses">· marked P below</span></div>';
    var nt=pg.querySelector(":scope > .note");if(nt)nt.insertAdjacentHTML("afterend",tl+pv);
    pg.querySelectorAll(':scope > [data-fo^="sr:"]').forEach(function(r,j){var row0=byId(D.poi.story,r.dataset.fo.slice(3));if(!row0)return;var first=r.querySelector(":scope > summary"),inn=r.querySelector(":scope > .inner"),last=inn&&inn.querySelector(":scope > .btnrow:last-child")||inn;
      if(!custom&&j===0&&first)first.insertAdjacentHTML("beforeend",'<span class="pmark" title="Used by the preview">P</span>');
      if(custom&&D.poi.previewRows.some(function(pr){return pr.link===row0.id})&&first)first.insertAdjacentHTML("beforeend",'<span class="pmark" title="Linked in the preview">P</span>');
      if(last)last.insertAdjacentHTML("afterbegin",'<span class="grip" title="Drag to reorder">&#8942;&#8942;</span>');
      if(last)last.insertAdjacentHTML("beforeend",' <button class="del" type="button" data-sdup="'+row0.id+'" title="Duplicate">&#10697;</button> <span class="chk" title="Checked by the developer">'+onOffKey("data-scheck",row0.id,row0.checked,["Checked","To check"])+'</span>')});
  }
  return d.innerHTML});
var STARTS_NAME={magazine:"Story -- magazine",short:"Story -- short",empty:"Empty"};
D.poi.previewRows=[{link:"r1"},{link:"r7"},{kind:"paragraph"},{link:"r99"}];
document.addEventListener("change",function(e){var t=e.target;if(!ed.contains(t))return;
  if(t.dataset.sel==="m.starter"){e.stopPropagation();if(t.value!=="custom"){ui.pendingStarter=t.value;renderEditor()}return}
  if(t.dataset.scheck){e.stopPropagation();var r=byId(D.poi.story,t.dataset.scheck);if(r){r.checked=t.checked;renderEditor()}}},true);
ed.addEventListener("click",function(e){var t=e.target;
  if(t.closest("[data-starter-no]")){e.stopPropagation();ui.pendingStarter=null;renderEditor();return}
  if(t.closest("[data-starter-go]")){e.stopPropagation();var ks=STARTERS[ui.pendingStarter][1];ui.starter=ui.pendingStarter;ui.pendingStarter=null;
    if(ks===null)D.poi.card=JSON.parse(CARD0);else D.poi.card=ks.filter(function(k){return k!=="header"}).map(function(k,j){var old=D.poi.card.filter(function(b){return b.kind===k})[0];return old||{id:"b_s"+j,kind:k,grp:"inherit",enter:"inherit",tap:"inherit",orow:"inherit",k_look:"inherit",frame:"inherit",minsMode:"auto",mins:5,orw:{en:"",pt:""}}});
    CARD0=JSON.stringify(D.poi.card);renderAll(false);show("main");return}
  var dp=t.closest("[data-sdup]");if(dp){e.stopPropagation();var i=D.poi.story.findIndex(function(r){return r.id===dp.dataset.sdup}),cp=JSON.parse(JSON.stringify(D.poi.story[i]));cp.id=nid("r");cp.checked=false;D.poi.story.splice(i+1,0,cp);renderAll(true);show("story");return}
  var tp=t.closest("[data-tmpl]");if(tp){e.stopPropagation();tp.textContent=tp.dataset.tmpl==="reapply"?"Nothing missing":"Named · saved";return}
  var pv=t.closest("[data-prv]");if(pv){e.stopPropagation();var q=pv.dataset.prv.split("|");if(q[0]==="del")D.poi.previewRows.splice(+q[1],1);else if(q[0]==="unlink")D.poi.previewRows[+q[1]]={kind:"pull_quote"};else if(q[0]==="link")D.poi.previewRows.push({link:"r9"});else D.poi.previewRows.push({kind:"paragraph"});renderAll(true);show("main");return}
  var cp=t.closest("[data-cbpic]");if(cp){e.stopPropagation();var q3=cp.dataset.cbpic.split("|"),cb=D.poi.card[+q3[0]];if(cb){cb.c=cb.c||{};cb.c[q3[1]]=q3[2];renderAll(true);goScreen("main",{stop:"full"});renderPhone(false);var be=scr.querySelector('[data-ref="b:'+cb.id+'"]');if(be)be.scrollIntoView({block:"center"})}return}
  var hp=t.closest("[data-heropic]");if(hp){e.stopPropagation();var q2=hp.dataset.heropic.split("|");D.poi.hero[q2[0]]=q2[1];renderAll(true);goScreen("main",{stop:"full"});renderPhone(false);return}},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(m\.starter|"));
/* ----- Places (EDITOR_INDEX §4.3, §0.1): three lists. The wall (one item, the wall this Lab edits); Zones (no data yet: its TODO
   lines, editor/tree.js); the POIs, the wall's points with a card in the wall's order (core/content.js's poiList: the data's order, so
   the phone's numbering follows it). Opening a POI makes it the phone's current point (core/content.js's pointOpen; its card at Half on
   the wall's view) and closes the POI that was open: 3.3's nodes edit the open point's D.poi. Move earlier / Move later on a POI's line
   swap it with its neighbour in D.wall.wallPois (one Undo step, the Editor's write point). Unity: the Specific Marker list's order (↑ ↓)
   and its selected marker ----- */
edList("places:wall",function(){return[{fo:"wall:lisbon",title:"Lisbon 1755 panorama",sub:"the wall this Lab edits: the Grande Panorama",cur:true}]});
edList("places:pois",function(){var cur=ui.m&&ui.m.poi||"painting",ps=poiList();
  return ps.map(function(p,i){var h=pointOf(p.id).hero||{},n=(pointOf(p.id).card||[]).length;
    /* a place's tags (merge P3.5b6): its chip, and dimmed with the reason when the scope bar's options leave it out (editor/kit.js) */
    return{fo:"poi:"+p.id,title:(i+1)+". "+L(p.name),sub:L(h.eyebrow||""),marks:(p.level?' <span class="tagchip" title="Its importance: the rank of its hierarchy level (Marker Config › 2.2)">'+levelRank(p)+' · '+esc(L((placeLevel(p)||{}).name||""))+'</span>':"")+kTagMarks(p),dim:!!kTagWhy(p),count:n+(n===1?" block":" blocks"),cur:p.id===cur&&!(ui.m&&ui.m.place),
      actions:'<span class="lmove">'+'<button class="ubtn sm" type="button" data-poimove="'+esc(p.id)+'|-1" title="Move earlier" aria-label="Move earlier"'+(i?"":" disabled")+'>&#8593;</button>'+
        '<button class="ubtn sm" type="button" data-poimove="'+esc(p.id)+'|1" title="Move later" aria-label="Move later"'+(i<ps.length-1?"":" disabled")+'>&#8595;</button></span>'}}).concat(wrPlaceItems())});
/* a POI's line opened by the developer: it becomes the current point; the other POIs' lines close (one point's sections at a time) */
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id||id.indexOf("poi:")!==0||!d.open||edQuiet(d))return;var pid=id.slice(4);
  Object.keys(ui.op).forEach(function(k){if(k.indexOf("poi:")===0&&k!==id)ui.op[k]=false});ui.op[id]=true;
  if(!POINTS[pid]||pid===(ui.m&&ui.m.poi||"painting"))return;if(G.on)stopTour();pointOpen(pid);goScreen("main",{stop:"half"});renderAll(false)},true);
/* Move earlier / Move later: this POI and its neighbour in the list swap their places in the wall's order (the points with no card keep theirs) */
function poiMove(id,dir){var W=D.wall.wallPois,ps=poiList(),i=ps.map(function(p){return p.id}).indexOf(id),j=i+dir;if(i<0||j<0||j>=ps.length)return false;
  var a=W.indexOf(ps[i]),b=W.indexOf(ps[j]);W[a]=ps[j];W[b]=ps[i];return true}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-poimove]");if(!b)return;e.preventDefault();e.stopPropagation();if(b.disabled)return;
  var q=b.dataset.poimove.split("|");if(poiMove(q[0],+q[1]))renderAll(true)});
edPart("s1m",function(){return comp("s1m","where the wall's media files live",
  row("Media folder",kField('value="LivingRoom/CardMedia" readonly'),"Where this wall's card pictures, sounds and models live.")+
  row("Own stock media",kField('value="(none: the framework\'s)" readonly'),"Optional: this wall's own library of stock media. Every picture, sound or model field's Pick default… offers it first, then the framework's (azulejo pictures, a plain panel, a map plan, a chime, an ambient sound, a tiled 360 room)."))});
edPart("tpl:starters",function(){return fo("tpl:starters",'Card starters <span class="sub">· copied onto a place\'s card, then its own</span>',null,
  Object.keys(STARTERS).map(function(k){var st=STARTERS[k];return rowRo(st[0],st[1]?st[1].join(" · "):k==="rich"?"the reference card's blocks":"no blocks","Picked in: Places › 3.3.7 Card › The blocks › Card starter. Applying copies its blocks onto that place's card; the starter itself stays as it is.")}).join(""),2)});
/* ----- the demos of the Places's rows: its card; a placed block's rows (its options on this card) that block in view, ringed
   (Entrance plays it once); Page of: that page; the Header page's focus point: the hero ----- */
function mBlockSel(){var b=byId(D.poi.card,ui.sel.cblock);return b?'[data-ref="b:'+b.id+'"]':".gsec"}
rowDemos({"m.starter":{stop:"full",wait:0,scroll:".gsec",ring:".gsec"},
  "D.poi.hero.fx":{stop:"full",wait:0,ring:".hero"},"D.poi.hero.fy":{stop:"full",wait:0,ring:".hero"}});
rowDemos(function(key){if(!/^cb\./.test(key))return;if(key==="cb.orow")return{view:"main",wait:0,scroll:function(){return mBlockSel()+" .ts-openrow|"+mBlockSel()},ring:function(){return mBlockSel()+" .ts-openrow|"+mBlockSel()}};
  return{view:"main",wait:0,scroll:mBlockSel,act:key==="cb.enter"?function(){var e=scr.querySelector(mBlockSel());if(e)replayIn(e)}:null,ringAfter:60,ring:mBlockSel}});
rowDemos(function(key){var m=/^D\.poi\.card\.(\d+)\.(\w+)$/.exec(key),b=m&&D.poi.card[+m[1]];if(!b)return;var s='[data-ref="b:'+b.id+'"]';
  var r=m[2]==="tap"?s+" .ts-openrow|"+s:s+"|.gsec";return{view:"main",wait:0,scroll:r,ring:r}});
