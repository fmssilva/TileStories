/* The Editor's shell: renderEditor (editor/plan.js's edDraw over the tree) and renderAll, the tab buttons (editor/tree.js's ED_TABS), the steps bar, setOpt and the Editor's own events (Undo's write point); the row helpers (rowEl, setRow, addRows, dropRow). Every widget is built by editor/kit.js. */
/* ---------- Editor ---------- */
var ed=document.getElementById("ed");
function contentAt(path){var ans=firstAnswer("contentAt.answer",path);if(ans!==undefined)return ans;var p=path.split("."),r=byId(D.poi.story,p[0]);if(!r)return null;if(p[1]==="c")return r.c=r.c||{};var j=+p[1].slice(1);return r.slots[j]=r.slots[j]||{}}
var lastRender=0;
/* noDraw: the self-test works the Editor's controls without drawing the Editor or the phone (show only sets the view) */
var noDraw=false;
function renderEditor(){if(noDraw)return;emitLatestFirst("renderEditor.before");lastRender=performance.now();document.querySelectorAll(".utab").forEach(function(t){t.setAttribute("aria-selected",String(t.dataset.tab===ui.tab))});
  ed.innerHTML=edDraw(ui.tab);
  /* the foldouts this draw opens fire their own toggle event later (after the rest of the task, the phone's draw too): each is marked, so
     it is always quiet (edQuiet), however long the task ran */
  lastRender=performance.now();ed.querySelectorAll("details[open]").forEach(function(d){d._rt=1});emit("renderEditor.after");
  kVariesPlace(ed)}   /* "varies" placed last, once the listeners drew what the labels hold (the ▶: editor/kit.js) */
/* a toggle that is the draw's own (a foldout drawn open), not the developer's */
function edQuiet(d){return!!d._rt||performance.now()-lastRender<150}
function renderAll(keep){if(noDraw)return;renderEditor();renderPhone(keep)}
// A redraw asked for later: by something that arrives late (a script's onload, an event, a promise's answer) or after a click's task.
// One renderEditor runs once, after the last ask: while the page loads, after its load event (the voice sets', the music's, the
// browser's voices and the Claude connection: one whole-Editor draw for all of them, not one each); once loaded, after the current task,
// every ask in between folded into it
var edLaterT=0,edLaterHeld=false;
function renderEditorLater(){if(document.readyState!=="complete"){if(!edLaterHeld){edLaterHeld=true;window.addEventListener("load",function(){edLaterHeld=false;renderEditorLater()},{once:true})}return}
  clearTimeout(edLaterT);edLaterT=setTimeout(function(){edLaterT=0;renderEditor()},0)}
/* ---------- a page opened from disk (file://) ---------- */
/* it runs, but cannot load the 3D mascot's models nor read a picture back (Photo of the view, the mascot's measured figure): the
   moment one is asked for, one line above every tab says so (no silent fallback). Over http (tools/serve.py, the published Lab) never */
function fileOnlyNotice(){if(location.protocol!=="file:"||LAB.fileNote)return;LAB.fileNote=true;renderEditor()}
on("renderEditor.after",function(){if(LAB.fileNote&&!ed.querySelector("[data-filenote]"))ed.insertAdjacentHTML("afterbegin",'<div class="note warn" data-filenote="1">Open with tools/serve.py for Photo of the view and the measured mascot</div>')});
/* ---------- Undo / Redo (core/undo.js): one step per Editor change ---------- */
/* the Editor's one write point: every change of a row, a field, a table or a button passes through the Editor's own events. D as it
   was before the change is kept (a click or a select: that change; typing and sliders: the field's whole edit, closed by its change
   or by leaving it) and, if the change left D different, it is one step, named by what it wrote (edUndoLabel). The self-test's walk
   (noDraw) takes none; the phone (P, ui) is not the Editor. The top bar's Undo / Redo and Ctrl+Z / Ctrl+Y (Ctrl+Shift+Z), outside a
   text field, step through them. Every option is editable (merge P3.5b2b, call 36 d): an edit lands in the cell of the scope bar's
   options, whatever they are */
var edUndoBase=null,edUndoTyping=false,edUndoId=0,edUndoAt=null;
function edUndoOpen(typing,t){if(edUndoBase!==null&&typing&&!edUndoTyping)edUndoClose();if(edUndoBase===null){edUndoBase=JSON.stringify(D);edUndoTyping=!!typing;edUndoAt=t||null;edUndoId++}return edUndoId}
/* closes the step open now; with an id, only that step (a click's close, run after its task, never closes the typing begun since) */
function edUndoClose(id){if(edUndoBase===null||(id!=null&&id!==edUndoId))return;var b=edUndoBase,t=edUndoAt;edUndoBase=null;edUndoTyping=false;edUndoAt=null;
  if(b===JSON.stringify(D))return;undoSnap(b,edUndoLabel(JSON.parse(b),t))}
/* The step's name (call 36 e), when it wrote a declared field: "Accent → Garden (Premium · Dark)", the row's label, the value's words
   (a cleared cell: "Empty") and the options of the cell written (the bar's, else the first cell that changed). An undeclared change has
   no name (the button reads "Undo" as before). was: D before the step; t: the control the change came from */
function edUndoLabel(was,t){var hit=null,at=scopeBarAt();
  SCOPE_FIELDS.forEach(function(f){if(hit&&hit.bar)return;scopeExpandPaths(f[0]).forEach(function(p){if(hit&&hit.bar)return;var now=getPath(p),old=p.split(".").slice(1).reduce(function(o,k){return o==null?undefined:o[k]},was);
    /* a field the step added (no value before: a new guidance item's word, a new section) is not a cell edited: its module names the
       step, and no row is looked for (edFindRow draws every tab, seconds for a word the table has just gained) */
    if(!now||typeof now!=="object"||old===undefined)return;scopeCells(p).forEach(function(c){var o=old&&typeof old==="object"?old[c.key]:undefined;if(String(o==null?"":o)===String(c.value==null?"":c.value))return;
      var bar=c.key===scopeKey(p,at);if(!hit||bar&&!hit.bar)hit={path:p,cell:c,bar:bar}})})});
  if(!hit)return "";var v=hit.cell.value,words=scopeEmpty(v)?"Empty":String(v),r=t&&t.closest&&t.closest(".row"),lb=r&&r.querySelector("label"),name=lb&&lb.firstChild?lb.firstChild.textContent.trim():"";
  var c=t&&t.closest&&t.closest("button[data-v],select");
  if(!scopeEmpty(v)&&c){if(c.tagName==="SELECT"&&c.selectedOptions&&c.selectedOptions[0])words=c.selectedOptions[0].textContent.trim();else if(c.dataset.v===String(v))words=c.textContent.trim()}
  /* no row around the control: the field's own control elsewhere (a table's cell, a word box) is looked up by its row (edFindRow draws
     every tab once per path); a control that is not the field's (a template, a scene, a list's button) names the field by its key */
  var own=t&&t.closest&&t.closest('[data-path^="'+hit.path+'"],[data-set="@'+hit.path+'"],[data-sel="@'+hit.path+'"],[data-num="@'+hit.path+'"]');
  if(!name){var f=own?edFindRow(hit.path):null;name=f?f.label:hit.path.split(".").pop()}
  return name+" → "+words+" ("+scopeOptsName(hit.path,hit.cell.ctx)+")"}
["click","change"].forEach(function(t){document.addEventListener(t,function(e){if(noDraw||!ed.contains(e.target))return;var id=edUndoOpen(false,e.target);setTimeout(function(){edUndoClose(t==="click"?id:null)},0)},true)});
/* typing is its own step: a click's step not closed yet (its close waits for the task's end) is closed before the first key changes D */
document.addEventListener("input",function(e){if(!noDraw&&ed.contains(e.target))edUndoOpen(true,e.target)},true);
document.addEventListener("focusout",function(e){if(ed.contains(e.target))setTimeout(edUndoClose,0)},true);
/* Clearing a declared field (call 36 e: a cell is emptied on purpose by clearing the field): Delete or Backspace on its focused control (a
   segment's button, a select) empties the cell of the bar's options, one step; a text field is cleared by emptying its text. A clear is
   never copied (core/scope.js). Unity: the field's own clear (Delete on a selected field) */
document.addEventListener("keydown",function(e){if(e.key!=="Delete"&&e.key!=="Backspace")return;var t=e.target;if(noDraw||!ed.contains(t)||!/^(BUTTON|SELECT)$/.test(t.tagName))return;
  var k=t.dataset.set||t.dataset.sel||"";if(k[0]!=="@"||!scopeDims(k.slice(1)))return;e.preventDefault();var id=edUndoOpen(false,t);setOpt(k,"");edUndoClose(id)},true);
// The Undo and Redo buttons: their state, and the step's name when it has one ("Undo: Accent → Garden (Premium · Dark)")
function undoBar(){var c=undoCan(),u=document.getElementById("undo"),r=document.getElementById("redo");
  if(u){u.disabled=!c.undo;u.textContent="\u21B6 Undo"+(c.undo&&c.undoLabel?": "+c.undoLabel:"");u.title=c.undo?(c.undoLabel?"Undo: "+c.undoLabel+" (Ctrl+Z)":"Undo the last Editor change (Ctrl+Z)")+" · "+c.undo+" to undo":"Nothing to undo"}
  if(r){r.disabled=!c.redo;r.textContent="\u21B7 Redo"+(c.redo&&c.redoLabel?": "+c.redoLabel:"");r.title=c.redo?(c.redoLabel?"Redo: "+c.redoLabel+" (Ctrl+Y)":"Redo the change undone (Ctrl+Y)")+" · "+c.redo+" to redo":"Nothing to redo"}}
on("undo.changed",undoBar);on("undo.applied",function(){renderAll(true)});
document.getElementById("undo").addEventListener("click",function(){undo()});
document.getElementById("redo").addEventListener("click",function(){redo()});
/* the wall picker (Editor tools › 0.1 Editing › The wall picker, round L2): which wall the Editor and the phone open, the open one named.
   The Lab's walls switch the phone (setWall, world/markers.js). Unity: the toolbar's picker over the Apps/<Wall>/Data folders
   (FrameworkPaths), unsaved edits first asked about (EditorDecision: Save and switch · Switch without saving · Cancel) */
function edWallBar(){var s=document.getElementById("edwall");if(!s||typeof WALL_CYCLE==="undefined")return;
  var h=WALL_CYCLE.map(function(w){return'<option value="'+w+'"'+(LAB.wall===w?" selected":"")+'>'+TXH("pbar_wall_"+w)+'</option>'}).join("")+
    (LAB.newWalls||[]).map(function(w){return'<option value="" disabled data-newwall="'+esc(w.name)+'">'+esc(w.name)+' (new: Unity creates its folder)</option>'}).join("");if(s.innerHTML!==h)s.innerHTML=h}
on("renderPhone.after",edWallBar);
document.getElementById("edwall").addEventListener("change",function(e){e.stopPropagation();if(e.target.value!==LAB.wall)setWall(e.target.value)});
document.addEventListener("keydown",function(e){if(!(e.ctrlKey||e.metaKey)||e.altKey)return;var t=e.target,k=String(e.key||"").toLowerCase();
  if(t&&(t.isContentEditable||/^(INPUT|TEXTAREA|SELECT)$/.test(t.tagName)))return;
  if(k==="z"&&!e.shiftKey){e.preventDefault();undo()}else if(k==="y"||(k==="z"&&e.shiftKey)){e.preventDefault();redo()}});
/* ---------- Editor events ---------- */
/* ui.op keeps what the developer opened or closed (the outline remembers it, per foldout), never what a draw opened by itself */
ed.addEventListener("toggle",function(e){var d=e.target;if(!d.dataset||!d.dataset.fo)return;var id=d.dataset.fo,quiet=edQuiet(d);if(d._rt)setTimeout(function(){d._rt=0},0);if(!quiet)ui.op[id]=d.open;
  if(!d.open||quiet)return;
  /* a foldout whose body is drawn only when open (kit.js fo(), a function body) was drawn closed: once every toggle listener has run, if
     none drew the Editor again (the foldout is still on the page, still empty), draw it so the body fills */
  var inn=d.querySelector(":scope > .inner"),lazy=function(){return!inn.innerHTML.trim()||!!inn.querySelector(":scope > .edlazy")};if(inn&&lazy())setTimeout(function(){if(d.isConnected&&inn.isConnected&&lazy())renderEditor()},0);
  if(ui.single){var par=d.parentElement;Array.prototype.forEach.call(par.children,function(s){if(s!==d&&s.tagName==="DETAILS"&&s.open){s.open=false;ui.op[s.dataset.fo]=false}})}
  var k=id.split(":");
  if(k[0]==="el"){ui.sel.kind=k[1];if(kindOfStyle(ui.sel.style)!==k[1])ui.sel.style=defStyle(k[1]).id;ui.sel.layer="style";markCur();show("demo","s:"+ui.sel.style)}
  else if(k[0]==="pt"){ui.sel.pattern=k[1];ui.sel.layer="pattern";markCur();show("demo","p:"+k[1])}
  else if(k[0]==="mo"){ui.sel.motion=k[1];ui.sel.layer="motion";markCur();show("demo","m:"+k[1])}
  else if(k[0]==="fx"){ui.sel.effect=k[1];ui.sel.layer="effect";markCur();show("demo","f:"+k[1])}
  else if(k[0]==="in"){ui.sel.inter=k[1];ui.sel.layer="inter";markCur();show("demo","i:"+k[1])}
  else if(id==="mcard"){show("main")}else if(k[0]==="cb"&&d.open){ui.sel.cblock=k[1];show("main","b:"+k[1])}else if(id==="pg:story"||k[0]==="sr"){if(k[0]==="sr")ui.sel.row=k[1];show("story",k[0]==="sr"?"r:"+k[1]:null)}},true);
function markCur(){ed.querySelectorAll(".fo.cur").forEach(function(x){x.classList.remove("cur")});var s=ui.sel,id={motion:"mo:"+s.motion,effect:"fx:"+s.effect,pattern:"pt:"+s.pattern,inter:"in:"+s.inter,style:"el:"+s.kind}[s.layer];var el=ed.querySelector('[data-fo="'+id+'"]');if(el)el.classList.add("cur")}
ed.addEventListener("click",function(e){var t=e.target;
  var hb=t.closest("[data-help]");if(hb){var nx=hb.parentNode.nextElementSibling;if(nx&&nx.dataset&&nx.dataset.h){nx.remove();return}var tip=document.createElement("div");tip.className="tip";tip.dataset.h="1";tip.textContent=hb.dataset.help;hb.parentNode.after(tip);return}
  var b=t.closest("[data-set]");if(b){setOpt(b.dataset.set,b.dataset.v);return}
  var ct=t.closest("[data-cat]");if(ct){ui.cat=ct.dataset.cat;renderEditor();return}
  var bl=t.closest("[data-block]");if(bl){ui.sel.block=bl.dataset.block;renderEditor();return}
  var ps=t.closest("[data-pickstyle]");if(ps){ui.sel.style=ps.dataset.pickstyle;ui.sel.kind=kindOfStyle(ui.sel.style);ui.sel.layer="style";renderEditor();show("demo","s:"+ui.sel.style);return}
  var op=t.closest("[data-openpicker]");if(op){ui.sel.picker=ui.sel.picker===op.dataset.openpicker?null:op.dataset.openpicker;ui.sel.row=op.dataset.openpicker;renderEditor();show("story","r:"+ui.sel.row);return}
  var ss=t.closest("[data-setstyle]");if(ss){var pr=ss.dataset.setstyle.split("|"),rr=byId(D.poi.story,pr[0]);rr.style=pr[1]||null;ui.sel.picker=null;renderAll(true);show("story","r:"+rr.id);return}
  var as=t.closest("[data-asset]");if(as){var q=as.dataset.asset.split("|"),c=contentAt(q[0]);c[q[1]]=q[2];renderAll(true);show("story","r:"+q[0].split(".")[0]);return}
  var as2=t.closest("[data-assets]");if(as2){var q2=as2.dataset.assets.split("|"),c2=contentAt(q2[0]),arr=c2[q2[1]]=c2[q2[1]]||[],ix=arr.indexOf(q2[2]);if(ix>=0)arr.splice(ix,1);else arr.push(q2[2]);renderAll(true);show("story","r:"+q2[0].split(".")[0]);return}
  var star=t.closest("[data-def]");if(star&&!star.disabled){var k=kindOfStyle(star.dataset.def);D.blocks.styles[k].forEach(function(s){s.def=s.id===star.dataset.def});renderAll(true);show("demo","s:"+star.dataset.def);return}
  var d=t.closest("[data-del]");if(d&&!d.disabled){var id=d.dataset.id;
    if(d.dataset.del==="motion"){D.app.effects.motion=D.app.effects.motion.filter(function(m){return m.id!==id});ui.sel.motion="rise"}
    if(d.dataset.del==="style"){var kk=kindOfStyle(id);D.blocks.styles[kk]=D.blocks.styles[kk].filter(function(s){return s.id!==id});ui.sel.style=defStyle(kk).id}
    if(d.dataset.del==="pattern"){D.blocks.patterns=D.blocks.patterns.filter(function(p){return p.id!==id});ui.sel.pattern=D.blocks.patterns[0]&&D.blocks.patterns[0].id}
    renderAll(true);return}
  var a=t.closest("[data-add]");if(a){
    if(a.dataset.add==="motion"){var ty=a.dataset.type,base=D.app.effects.motion.filter(function(m){return m.type===ty})[0],m=JSON.parse(JSON.stringify(base));m.id=nid("mo");m.name="New "+TYPES[ty];PATH[m.id]=PATH[base.id];D.app.effects.motion.push(m);ui.sel.motion=m.id;ui.sel.layer="motion";ui.op["mo:"+m.id]=true;renderAll(true);show("demo","m:"+m.id);return}
    if(a.dataset.add==="style"){var bs=styleById(ui.sel.style)||defStyle(ui.sel.kind),ns=JSON.parse(JSON.stringify(bs));ns.id=nid("st");ns.name=bs.name+" Copy";ns.def=false;D.blocks.styles[ui.sel.kind].push(ns);ui.sel.style=ns.id;renderAll(true);show("demo","s:"+ns.id);return}
    if(a.dataset.add==="pattern"){var np={id:nid("pt"),name:"New block layout",cat:"Text",rows:[{kind:"heading",style:defStyle("heading").id},{kind:"paragraph",style:defStyle("paragraph").id}]};D.blocks.patterns.push(np);ui.sel.pattern=np.id;ui.sel.layer="pattern";ui.op["pt:"+np.id]=true;renderAll(true);show("demo","p:"+np.id);return}}
  var pa=t.closest("[data-padd]");if(pa){var q3=pa.dataset.padd.split("."),p=patternById(q3[0]),rk=q3[1].split(":");p.rows.push(rk.length>1?(rk[0]==="block"?{row:"block",kind:rk[1]}:{row:"component",kind:rk[1],props:{kind:"tonal"}}):{kind:q3[1],style:defStyle(q3[1]).id});D.poi.story.forEach(function(r){if(r.pattern===p.id)r.slots.push({})});renderAll(true);show("demo","p:"+p.id);return}
  var pm=t.closest("[data-pmove]");if(pm){var q4=pm.dataset.pmove.split("."),p2=patternById(q4[0]),i=+q4[1],j=i+(+pm.dataset.dir);if(j<0||j>=p2.rows.length)return;swap(p2.rows,i,j);D.poi.story.forEach(function(r){if(r.pattern===p2.id)swap(r.slots,i,j)});renderAll(true);show("demo","p:"+p2.id);return}
  var pd=t.closest("[data-pdel]");if(pd){var q5=pd.dataset.pdel.split("."),p3=patternById(q5[0]),k3=+q5[1];p3.rows.splice(k3,1);D.poi.story.forEach(function(r){if(r.pattern===p3.id)r.slots.splice(k3,1)});renderAll(true);show("demo","p:"+p3.id);return}
  var sa=t.closest("[data-sadd]");if(sa){var kd=sa.dataset.sadd,nr={id:nid("r"),kind:kd,style:null,c:{}};D.poi.story.push(nr);ui.sel.row=nr.id;renderAll(true);show("story","r:"+nr.id);return}
  var sp=t.closest("[data-spadd]");if(sp){var pp=patternById(sp.dataset.spadd),r2={id:nid("r"),pattern:pp.id,slots:pp.rows.map(function(){return{}})};D.poi.story.push(r2);ui.sel.row=r2.id;renderAll(true);show("story","r:"+r2.id);return}
  var sm=t.closest("[data-smove]");if(sm){var i2=+sm.dataset.smove,dir=+sm.dataset.dir;if(dir===0)D.poi.story.splice(i2,1);else{var j2=i2+dir;if(j2<0||j2>=D.poi.story.length)return;swap(D.poi.story,i2,j2)}renderAll(true);return}
  var cm=t.closest("[data-cmove]");if(cm){var i3=+cm.dataset.cmove,dir2=+cm.dataset.dir;if(dir2===0)D.poi.card.splice(i3,1);else{var j3=i3+dir2;if(j3<0||j3>=D.poi.card.length)return;swap(D.poi.card,i3,j3)}renderAll(true);show("main");return}
  var ca=t.closest("[data-cadd]");if(ca){var nb={id:nid("b"),kind:ca.dataset.cadd,grp:"about",enter:"family",tap:"nothing",orow:"plain"};if(nb.kind==="inline")nb.pattern="pt3";D.poi.card.push(nb);ui.sel.cblock=nb.id;renderAll(true);show("main","b:"+nb.id);return}
  var pk=t.closest("[data-pick]");if(pk&&!t.closest("select,input,textarea,button")){if(pk.dataset.pick==="row"){ui.sel.row=pk.dataset.id;ui.sel.picker=null;renderEditor();show("story","r:"+ui.sel.row)}else{ui.sel.cblock=pk.dataset.id;renderEditor();show("main","b:"+ui.sel.cblock)}}});
function swap(a,i,j){var x=a[i];a[i]=a[j];a[j]=x}
/* 0.9 Editor preferences (E1): Follow my edits, its one home (it was on the Preview and Detail Card › 4.8 Test) */
edPref("focus",{label:"Follow my edits",options:[["true","On"],["false","Off"]],get:function(){return String(!!LAB.focusOn)},set:function(v){LAB.focusOn=v==="true";renderAll(true)},
  help:"On (the default): the phone jumps to the part you edit, marks it EDITING and dims the rest. Off: the phone stays where it is. Unity: the POI Editor's live push and its focus."});
function setOpt(key,v){if(firstAnswer("setOpt.answer",key,v)!==undefined)return;
  if(key==="test.on"){LAB.test.on=v==="true";renderEditor();goScreen("main");renderPhone(false);return}
  if(key==="replay"){D.blocks.replay=v;renderAll(true);return}
  /* Open to level: every foldout of this tab at that depth (what was opened or closed here is forgotten; the other tabs keep theirs) */
  if(key==="ui.level"){ui.level=+v;ed.querySelectorAll("details[data-fo]").forEach(function(d){delete ui.op[d.dataset.fo]});renderEditor();return}
  if(key.indexOf("cb.")===0){var b=byId(D.poi.card,ui.sel.cblock);cbSet(b,key.slice(3),v);renderAll(true);show("main","b:"+b.id);return}
  var m=motionById(ui.sel.motion),st=styleById(ui.sel.style),f=effectById(ui.sel.effect);
  if(key.indexOf("motion.")===0&&m){m[key.slice(7)]=v;renderAll(true);show("demo","m:"+m.id);playRef("m:"+m.id);return}
  if(key.indexOf("o.")===0&&st){st.o[key.slice(2)]=v;renderAll(true);show("demo","s:"+st.id);return}
  if(key.indexOf("fx.")===0&&f){f.o[key.slice(3)]=v;renderAll(true);show("demo","f:"+f.id);return}}
/* a placed block's row (3.3.7, cb.<field>): its placement field (b.grp, b.tap...), or with "c." its own content field (b.c.with: the place
   Compare Points compares), which then wins over its kind's words (kindWords); a new layout fills its embedded block's words */
function cbSet(b,f,v){if(f.indexOf("c.")===0){b.c=b.c||{};b.c[f.slice(2)]=v}else b[f]=v;if(f==="pattern")nestEnsure(b)}
/* a part's Play pressed (playRef), or its entrance played again (replayRef), once the redraw has settled; a second ask for the same part
   within that wait is the same play (a row's change and its demo ask both) */
var replayT={};function replayRef(ref){if(noDraw)return;clearTimeout(replayT[ref]);replayT[ref]=setTimeout(function(){var it=scr.querySelector('[data-ref="'+ref+'"]');if(it)replayIn(it)},420)}
var playRefT={};function playRef(ref){if(noDraw)return;clearTimeout(playRefT[ref]);playRefT[ref]=setTimeout(function(){var b=scr.querySelector('[data-ref="'+ref+'"] [data-play]');if(b)b.click()},380)}
ed.addEventListener("change",function(e){var t=e.target,k=t.dataset.sel;if(t.dataset.num){numChange(t,true);return}if(!k)return;
  if(k==="test.poi"){LAB.test.poi=t.value;goScreen("main");renderAll(false);return}
  if(k==="family"){D.blocks.family=t.value;renderAll(true);return}
  if(k.indexOf("cb.")===0){var b=byId(D.poi.card,ui.sel.cblock);cbSet(b,k.slice(3),t.value);renderAll(true);show("main","b:"+b.id);return}
  var st=styleById(ui.sel.style);
  if(k==="style.enter"&&st){st.enter=t.value;renderAll(true);show("demo","s:"+st.id);replayRef("s:"+st.id);return}
  if(k==="style.scroll"&&st){st.scroll=t.value;renderAll(true);show("demo","s:"+st.id);return}
  if(k==="style.turn"&&st){st.turn=t.value;renderAll(true);show("demo","s:"+st.id);return}
  if(k==="style.uses"&&st){st.o.uses=t.value;renderAll(true);show("demo","s:"+st.id);return}
  if(k.indexOf("prow.")===0){var q=k.split("."),pr=patternById(q[1]).rows[+q[2]];if(pr.row)pr.kind=t.value;else pr.style=t.value;renderAll(true);show("demo","p:"+q[1]);return}});
function numChange(t,final){var key=t.dataset.num,v=parseFloat(t.value);if(isNaN(v))return;ed.querySelectorAll('[data-num="'+key+'"]').forEach(function(o){if(o!==t)o.value=v});
  if(key.indexOf("motion.")===0){var m=motionById(ui.sel.motion);if(!m)return;m[key.slice(7)]=v;if(final){renderAll(true);show("demo","m:"+m.id);playRef("m:"+m.id)}else refreshJson();return}
  if(key.indexOf("fx.")===0){var f=effectById(ui.sel.effect);if(!f)return;f.o[key.slice(3)]=v;renderPhone(true);show("demo","f:"+f.id);refreshJson();return}
  if(key.indexOf("inter.")===0){var x=interById(ui.sel.inter);if(!x)return;x.o[key.slice(6)]=v;if(final){renderPhone(true);show("demo","i:"+x.id)}refreshJson();return}}
var FIND_WAIT=250,findT=0;
ed.addEventListener("input",function(e){var t=e.target;
  if(t.dataset.num){numChange(t,false);return}
  /* Find redraws the tab once the typing pauses (250 ms): a keystroke never draws the card's whole document by itself */
  if(t.dataset.q){ui.q=t.value;clearTimeout(findT);findT=setTimeout(function(){var f=ed.querySelector("[data-q]"),pos=f?f.selectionStart:0;renderEditor();var n=ed.querySelector("[data-q]");if(n){n.focus();n.setSelectionRange(pos,pos)}},FIND_WAIT);return}
  if(t.dataset.text){var w=t.dataset.text,obj=w==="motion"||w==="motionfile"?motionById(ui.sel.motion):w==="style"?styleById(ui.sel.style):patternById(t.dataset.pid);if(obj){if(w==="motionfile")obj.file=t.value;else obj.name=t.value;renderPhone(true);refreshJson()}return}
  if(t.dataset.field){var q=t.dataset.field.split("|"),c=contentAt(q[0]);if(!c)return;if(q[2]){c[q[1]]=c[q[1]]||{};kWordSet(c[q[1]],q[2],q[3]==="lines"?t.value.split("\n"):t.value)}else c[q[1]]=t.value;renderPhone(true);refreshJson()}});
/* the tab buttons, from the tree's one list (editor/tree.js, ED_TABS), in the index's order; what the phone shows when a tab opens */
var TAB_SHOW={places:["main"],card:["demo"],words:["story","r:r4"]};
(function(){var tabs=document.querySelector(".utabs");if(!tabs)return;tabs.innerHTML=ED_TABS.map(function(t){return'<button class="utab '+t.cls+'" role="tab" type="button" data-tab="'+t.id+'" aria-selected="'+(t.id===ui.tab)+'">'+esc(t.label)+'</button>'}).join("")})();
document.querySelectorAll(".utab").forEach(function(t){t.addEventListener("click",function(){ui.tab=t.dataset.tab;renderEditor();var s=TAB_SHOW[ui.tab];if(s)show.apply(null,s)})});
/* the steps bar (0 · Editor tools): each step opens its tab at its foldouts */
document.querySelectorAll("[data-step]").forEach(function(b){b.addEventListener("click",function(){var n=+b.dataset.step;ui.step=n;document.querySelectorAll("[data-step]").forEach(function(x){x.setAttribute("aria-pressed",String(x===b))});
  ui.op={s0:false,s1:false,s2:n===2,s3:n<=3,s4:n===1,s5:false,s3e:n===1,s3p:n===2,s3b:n===3,s4m:n===1,"mt:entrance":n===1,"n:3.3":n>=4,"n:3.3.7":n>=4,mcard:n===4||n===5,"cb:b_story":n===5,"pg:story":n===5,m0:n===4};
  if(n===1){ui.op["mo:"+ui.sel.motion]=true;ui.tab="card";ui.sel.layer="motion";renderEditor();show("demo","m:"+ui.sel.motion)}
  if(n===2){ui.tab="card";ui.sel.layer="pattern";ui.op["pt:"+ui.sel.pattern]=true;renderEditor();show("demo","p:"+ui.sel.pattern)}
  if(n===3){ui.op["bd:"+ui.sel.blockDef]=true;ui.tab="card";renderEditor();show("demo")}
  if(n===4){ui.tab="places";renderEditor();goScreen("main");renderPhone(false)}
  if(n===5){ui.tab="places";renderEditor();goScreen("story");renderPhone(false)}
  if(window.innerWidth<1000)document.querySelector(".ed").scrollIntoView({behavior:"smooth"})})});
function rowEl(d,fid,label){var f=innerOf(d,fid);if(!f)return null;var rows=f.querySelectorAll(":scope > .row");for(var i=0;i<rows.length;i++){var lb=rows[i].querySelector("label");if(lb&&lb.firstChild&&lb.firstChild.textContent===label)return rows[i]}return null}
function setRow(d,fid,label,html){var r=rowEl(d,fid,label);if(r){r.outerHTML=html;return true}return false}
function addRows(d,fid,html,before){var f=innerOf(d,fid);if(!f)return;var r=before&&rowEl(d,fid,before);if(r){r.insertAdjacentHTML("beforebegin",html);return}
  var ob=f.querySelector(":scope > .ownbar");if(ob)ob.insertAdjacentHTML("beforebegin",html);else f.insertAdjacentHTML("beforeend",html)}
function dropRow(d,fid,label){var r=rowEl(d,fid,label);if(r)r.remove()}
