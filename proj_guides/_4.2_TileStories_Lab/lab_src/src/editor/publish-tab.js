/* Tab 9 Publish, read only, and the + New wall popup (round L2e; Unity M2c: the Publish tab's view over the rows' `check`, PublishCheckRule,
   and NewWallPopup, a non-modal EditorPopup).
   - Each node 9.1-9.7 lists the index's rows whose `check.group` is that node (build.py embeds them: ED_INDEX.checks), each with its home
     node (a link, "Open"), its severity (warn, or blocks the build) and its state now: a Lab check its owner registers
     (publishCheckDef(row name, fn) -> {ok, line}), else "checked in Unity". Nothing is stored under tab 9: it only reads.
   - + New wall (Editor tools > 0.1, the toolbar's button): one popup, its name, its languages, where it starts from (Empty, A copy of
     this wall, A kit: later); Create wall (Enter, once the name is valid) and Cancel (Esc, X). The Lab keeps the new wall as a stand-in
     in the picker (LAB.newWalls); Unity creates Apps/<Wall>/Data with one JSON per document (the empty documents, or the copy's). */
var PUB_CHECKS={};
LAB.newWalls=[];
// Register a Lab check for one row the Publish tab lists (its owner calls it): fn() -> {ok, line}
function publishCheckDef(name,fn){PUB_CHECKS[name]=fn}
// The lines of one Publish node: its rows from the index, each with its state now
function publishLines(node){return(ED_INDEX.checks||[]).filter(function(c){return c.group===node}).map(function(c){var f=PUB_CHECKS[c.name],r=null;try{r=f?f():null}catch(e){r={ok:false,line:"the check failed: "+e.message}}
  return{name:c.name,node:c.node,severity:c.severity,ok:r?!!r.ok:null,line:r?r.line:"checked in Unity (M2c)"}})}
var PUB_NODES=["9.1","9.2","9.3","9.4","9.5","9.6","9.7"];
PUB_NODES.forEach(function(nd){edPart("pub:"+nd,function(){var L0=publishLines(nd),bad=L0.filter(function(l){return l.ok===false}).length;
  return fo("pub:"+nd,'Its lines <span class="sub">· '+L0.length+" lines"+(bad?" · "+bad+" to look at":"")+'</span>',null,function(){
    return note("Read only: each line is a row of its own node carrying a check; open it to fix it there. Severity warn never stops anything; blocks the build stops a build only.")+
      (L0.length?L0.map(function(l){return row(l.name,'<span class="ro pub-st '+(l.ok===null?"pub-unity":l.ok?"pub-ok":"pub-warn")+'">'+esc(l.ok===null?l.line:(l.ok?"[ok] ":"[!] ")+l.line)+'</span> '+
        badge(l.severity==="blocks-build"?"bld":"",l.severity==="blocks-build"?"BLOCKS THE BUILD":"WARN")+' <button class="ubtn sm" type="button" data-gonode="'+esc(l.node)+'">Open '+esc(l.node)+'</button>',"Its home: node "+l.node+". The line's state comes from the check its owner registers.")}).join(""):note("No row carries a check for this node yet."))},2)})});

/* the Lab's own checks for a few rows (their owners' data; the rest are Unity's) */
publishCheckDef("The languages",function(){var n=(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l.code}).length;return{ok:n>0,line:n+" language"+(n===1?"":"s")}});
publishCheckDef("⚠ n empty",function(){var n=typeof scopeEmptyAll==="function"?scopeEmptyAll().length:0;return{ok:n===0,line:n?n+" empty fields":"no empty field"}});
publishCheckDef("The packs",function(){var o=typeof packOver==="function"?packOver():[];return{ok:!o.length,line:o.length?o.length+" tier over its budget":"within the budgets"}});

/* ----- + New wall ----- */
// Open the popup (the toolbar's button)
function newWallOpen(){var langs=(typeof LANGPICK!=="undefined"?LANGPICK:[]).slice(0,6);ui.nw={name:"",langs:["en","pt"],from:"empty",err:""};
  kPopup({id:"newwall",title:"A new wall",message:"It starts as its own folder of documents; the open wall is not changed.",fields:newWallFields,
    buttons:[{label:"Create wall",act:"create",kind:"main",def:true,ok:newWallValid},{label:"Cancel",act:"cancel"}],on:newWallAct})}
// The popup's fields: its name, its languages, where it starts from
function newWallFields(){var N=ui.nw;return row("Name",kField('data-nw="name" value="'+esc(N.name)+'" aria-label="The new wall\'s name" placeholder="Chafariz"'),"The wall's name, as the picker shows it. Unity: its folder Apps/<Name>/.")+
  row("Languages",["en","pt","es","fr"].map(function(c){var on=N.langs.indexOf(c)>=0;return'<button type="button" class="ubtn sm'+(on?" on":"")+'" data-nwlang="'+c+'" aria-pressed="'+on+'">'+esc(langNameEn(c))+'</button>'}).join(" "),"The languages its words are written in; the first is its fallback.")+
  row("Starts from",kSelect('data-nw="from" aria-label="Where the new wall starts from"',[["empty","Empty: the documents with nothing in them"],["copy","A copy of "+TXT("pbar_wall_"+LAB.wall)],["kit","A kit (later)",true]],N.from),"Empty: every document, no place. A copy: every document of the open wall. A kit: later.")+
  (N.err?note(esc(N.err),"warn"):"")}
// Is the name usable: given, and no wall has it
function newWallValid(){var n=String(ui.nw.name||"").trim();if(!n)return false;var low=n.toLowerCase();return!WALL_CYCLE.some(function(w){return w===low||TXT("pbar_wall_"+w).toLowerCase()===low})&&!LAB.newWalls.some(function(w){return w.name.toLowerCase()===low})&&ui.nw.langs.length>0}
// A button pressed: Create wall adds the wall (the Lab's stand-in), Cancel closes; both close the popup
function newWallAct(act){if(act==="create"){if(!newWallValid()){ui.nw.err="Give it a name no wall has, and one language at least.";return false}
    LAB.newWalls.push({name:String(ui.nw.name).trim(),langs:ui.nw.langs.slice(),from:ui.nw.from,copyOf:ui.nw.from==="copy"?LAB.wall:""});edWallBar()}
  ui.nw=null;return true}
ed.addEventListener("input",function(e){var t=e.target;if(!ui.nw||!t.dataset||t.dataset.nw!=="name")return;ui.nw.name=t.value;ui.nw.err="";kPopupSync()},true);
ed.addEventListener("change",function(e){var t=e.target;if(!ui.nw||!t.dataset||t.dataset.nw!=="from")return;ui.nw.from=t.value},true);
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-nwlang]");if(!b||!ui.nw)return;e.stopPropagation();var c=b.dataset.nwlang,a=ui.nw.langs,i=a.indexOf(c);if(i>=0)a.splice(i,1);else a.push(c);kPopupDraw()},true);
document.getElementById("newwall").addEventListener("click",function(e){e.stopPropagation();newWallOpen()});
