/* The Editor kit (merge P1b.2, THEME_MAP.md §4): every widget the Editor draws is built here, as an HTML string with data attributes;
   one delegated listener per kind of change (editor/shell.js: setOpt, the selects, the numbers) or the module's own, and Undo comes from
   the Editor's one write point (core/undo.js). B's pattern, with W's good widgets ported onto it: the read-only row, the scope slot and the
   look-over-Premium mark (bold, a blue bar, ↺: only where a look keeps its own value over Premium, as a Prefab Variant does), the passive
   marks of a declared row ("varies", the ⚠), the swatch
   row (a closed list), the developer-only colour row with its contrast badge, the foldout's lazy body and header actions, one badge set,
   the planned fold, and the scope bar. W's checkbox is dropped: a boolean is a two-button segment (On / Off); W's per-POI override
   marking is dropped (a POI picks a named style).
   check_structure.js counts a widget built outside this file (0 allowed).
   Unity: one UI Toolkit control each in the POI Editor: row = DrawEditorRow, seg = a two-to-four-button segment (a Toggle as On / Off),
   kSelect = DropdownField, slider = Slider + FloatField, kInput / kArea = TextField, fo = Foldout, badge = a Label with a USS class. */

/* ---------- rows ---------- */
// The (?) help: its text opens under the row (shell.js's click)
function help(t){return '<button class="help" type="button" data-help="'+esc(t)+'" aria-label="Help">?</button>'}
// A row: label, control, help; ind = indented (a conditional row); mark = the scope slot after the label (lookMark, or a row's own
// "varies" over several fields: kVaries; "sct inh": an empty field that inherits, its value greyed, "sct own": set here); a declared field whose cells differ adds "varies" (rowVaries), its empty cell the ⚠ (rowWarn)
function row(label,ctrl,h,ind,mark){return '<div class="row'+(ind?" ind":"")+(mark?" scoped"+(mark.indexOf("sct own")>=0?" own":mark.indexOf("sct inh")>=0?" inh":""):"")+'"><label>'+esc(label)+(mark||"")+rowVaries(ctrl,mark)+rowWarn(ctrl)+'</label><div>'+ctrl+'</div>'+(h?help(h):"<span></span>")+'</div>'}
// A read-only row (W's ro): a value shown, never edited
// A reference row (EDITOR_INDEX §1.1): a value whose home is another node, read only, and the way there ("Edit in … ›"); never a second control
function refRow(label,value,goAttrs,goLabel,h){return '<div class="row ref"><label>'+esc(label)+'</label><div>'+(value!=null?'<span class="uses">'+esc(value)+'</span> ':"")+'<button class="ubtn sm" type="button" '+goAttrs+'>'+esc(goLabel)+' &#8250;</button></div>'+(h?help(h):"<span></span>")+'</div>'}
function rowRo(label,value,h){return row(label,'<span class="ro">'+esc(value)+'</span>',h)}
// A row of a proposal from the audit: its label tagged P (a proposal)
function prow(label,ctrl,h,ind){return row(label,ctrl,h,ind).replace("</label>",' '+propTag("Neither Unity nor the Lab had it: a proposal from the audit")+'</label>')}

/* ---------- choices ---------- */
// A segment: 2-4 choices, and every On / Off (data-set: setOpt)
function seg(key,vals,labels,cur){return segOf(vals.map(function(v,i){return{attrs:'data-set="'+key+'" data-v="'+v+'"',label:esc(labels[i]),on:String(cur)===String(v)}}))}
// A segment of any buttons: [{attrs, label (HTML), on, off (disabled)}], for a module's own data attribute
function segOf(btns,cls){return '<div class="seg'+(cls?" "+cls:"")+'">'+btns.map(function(b){return'<button type="button" '+b.attrs+' aria-pressed="'+!!b.on+'"'+(b.off?" disabled":"")+'>'+b.label+'</button>'}).join("")+'</div>'}
// A boolean as On / Off (the one boolean widget): attr names the data attribute, its value "true" / "false"
function onOff(attr,on,labels){labels=labels||["On","Off"];return segOf([{attrs:attr+'="true"',label:esc(labels[0]),on:!!on},{attrs:attr+'="false"',label:esc(labels[1]),on:!on}])}
// A field or a text area without the Editor's skin (the words' cells keep their own; a file picker, a radio of a table)
function kFieldBare(attrs){return '<input '+attrs+'>'}
function kAreaBare(attrs,text,rows){return '<textarea rows="'+(rows||2)+'" '+attrs+'>'+esc(text==null?"":text)+'</textarea>'}
// A row with a class of its own beside "row" (a wide row: the guidance's tables)
function rowCls(cls,label,ctrl,h,mark){return row(label,ctrl,h,false,mark).replace('<div class="row','<div class="row '+cls)}
// A list that folds (not a section foldout): its class, its summary and its body (HTML)
function kFold(cls,summary,body){return '<details class="'+cls+'"><summary>'+summary+'</summary>'+body+'</details>'}
// A keyed boolean (a module's own: data-ovrev="<id>"): On / Off as a segment; a pick reports a change event whose target's .checked is
// the pick, so the module's change listener reads it as it read a checkbox (W's checkbox and B's raw ones are gone)
function onOffKey(attr,key,on,labels,off){labels=labels||["On","Off"];var k=esc(key);
  return segOf([{attrs:'data-onoff="1" '+attr+'="'+k+'" data-v="true"',label:esc(labels[0]),on:!!on,off:off},{attrs:'data-onoff="1" '+attr+'="'+k+'" data-v="false"',label:esc(labels[1]),on:!on,off:off}],"sm")}
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-onoff]");if(!b||b.disabled)return;b.checked=b.dataset.v==="true";
  b.dispatchEvent(new Event("change",{bubbles:true}))});
// A select (5 or more choices): data-sel (shell.js's change)
function sel(key,opts,cur){return kSelect('data-sel="'+key+'"',opts,cur)}
// A select with a module's own attributes; opts [[value, label(, disabled)]]
function kSelect(attrs,opts,cur){return '<select class="u" '+attrs+'>'+opts.map(function(o){return'<option value="'+esc(o[0])+'"'+(String(o[0])===String(cur)?" selected":"")+(o[2]?" disabled":"")+'>'+esc(o[1])+'</option>'}).join("")+'</select>'}
// A swatch row (a closed list: the accent, the looks): each option a button with its swatches (HTML) and name
function swatchRow(key,opts,cur){return segOf(opts.map(function(o){return{attrs:'data-set="'+key+'" data-v="'+o.v+'" title="'+esc(o.tip||"")+'"',label:o.swatches+esc(o.label)+(o.proposed?" "+propTag():""),on:cur===o.v}}),"swatches")}

/* ---------- numbers, text, colour, files ---------- */
// A slider and its typed number: one Undo step per drag (the write point's step closes at the drag's change)
// pct (V7d): the number field reads as a percentage (0.88 shows 88 %; data-scale 100, the value written divided back)
function slider(key,min,max,step,val,adv,pct){var k=pct?100:1,r=function(x){return Math.round(x*k*1000)/1000};
  return '<div class="sl2"><input type="range" data-num="'+key+'" min="'+min+'" max="'+max+'" step="'+step+'" value="'+val+'" aria-label="'+key+'"><input class="u" type="number" data-num="'+key+'"'+(pct?' data-scale="100"':"")+' min="'+r(min)+'" max="'+r(max)+'" step="'+r(step)+'" value="'+r(val)+'" aria-label="'+key+'">'+(pct?'<span class="sub">%</span>':"")+'</div>'+(adv?note(adv,"warn"):"")}
// A typed number with its step, no slider (WP-65): what is typed snaps to the step inside min..max (editor/card-tab.js); empty, it
// shows ph (an inherited value) greyed
function numBox(key,min,max,step,val,ph){var e=val==null||val==="";
  return '<div class="sl2 sl2--num"><input class="u" type="number" data-num="'+key+'" data-snap="1" min="'+min+'" max="'+max+'" step="'+step+'" value="'+(e?"":val)+'"'+(ph!=null&&ph!==""?' placeholder="'+esc(String(ph))+'"':"")+' aria-label="'+key+'"></div>'}
// A field: type (text, number, date, file) and the module's attributes (its data-*, value, placeholder...)
function kInput(type,attrs){return '<input class="u" type="'+type+'" '+attrs+'>'}
// A field, a text area's or a select's opening tag with the module's own attributes (its data-*, value, placeholder, type; the options
// and the closing tag are the module's): the kit owns the control and its Editor skin (class "u"); ...Cls adds classes after "u"
function kField(attrs){return '<input class="u" '+attrs+'>'}
function kFieldCls(rest){return '<input class="u '+rest+'>'}
function kAreaTag(attrs){return '<textarea class="u" '+attrs+'>'}
function kSelectTag(attrs){return '<select class="u" '+attrs+'>'}
function kSelectCls(rest){return '<select class="u '+rest+'>'}
// A text area: the module's attributes and its text (escaped here)
function kArea(attrs,text,rows){return '<textarea class="u" rows="'+(rows||2)+'" '+attrs+'>'+esc(text==null?"":text)+'</textarea>'}
// The developer-only colour row's control: the picker and its hex (the badge beside it is the caller's: its pair)
function kColour(attrs,hex,label){return '<input type="color" '+attrs+' value="'+hex+'" aria-label="'+esc(label)+'">'+kInput("text",attrs+' value="'+hex+'" aria-label="'+esc(label)+' hex"')}
// A contrast badge: its ratio and the bar it must pass
function contrastBadge(attrs,r,bar){var ok=r>=bar;return badge(ok?"new":"warn",r.toFixed(1)+':1 '+(ok?"ok":"under "+bar+":1"),attrs)}

/* ---------- foldouts ---------- */
// The open state of a foldout by id; depth for "open to level" (isOpen.answer: an accordion tab answers for its sections)
function isOpen(id,depth){if(ui.op.hasOwnProperty(id))return ui.op[id];var a=firstAnswer("isOpen.answer",id,depth);return a!==undefined?a:depth<=ui.level}
// A foldout: its body drawn only when open when it is a function (W's lazy body); actions = the header's own buttons (HTML)
function fo(id,title,badgeOf,body,depth,cur,actions){var open=isOpen(id,depth),b=typeof body==="function"?(open?body():" "):body;
  return '<details class="fo'+(cur?" cur":"")+'" data-fo="'+id+'" data-depth="'+depth+'"'+(open?" open":"")+'><summary>'+title+'<span class="sp"></span>'+(actions?'<span class="foact">'+actions+'</span>':"")+(badgeOf?badge(badgeOf[0],badgeOf[1]):"")+'</summary>'+(b?'<div class="inner">'+b+'</div>':"")+'</details>'}
/* the Editor's one non-modal popup (round L2e; Unity: EditorPopup, the only modal is EditorDecision): o {id, title (the situation), message
   (what is at stake), fields() (its rows, drawn again by kPopupDraw), buttons [{label (the verb), act, kind ("main"), def (Enter), ok()
   (enabled now)}], on(act) -> false keeps it open}; Esc and its X are Cancel, Enter its default when enabled. One at a time. */
var KPOP=null;
function kPopup(o){KPOP=o;kPopupDraw()}
// Draw it again (its fields too)
function kPopupDraw(){var el=document.getElementById("kpop");if(!KPOP){if(el)el.remove();return}if(!el){el=document.createElement("div");el.id="kpop";el.className="kpop";el.setAttribute("role","dialog");ed.appendChild(el)}
  el.setAttribute("aria-label",KPOP.title);el.dataset.pop=KPOP.id;
  el.innerHTML='<div class="kpop__head"><b>'+esc(KPOP.title)+'</b><button type="button" class="kpop__x" data-kpop="cancel" aria-label="Close (Cancel)">\u00d7</button></div><p class="kpop__msg">'+esc(KPOP.message||"")+'</p>'+
    '<div class="kpop__body">'+(KPOP.fields?KPOP.fields():"")+'</div><div class="kpop__acts">'+KPOP.buttons.map(function(b){return'<button type="button" class="ubtn'+(b.kind==="main"?" save":"")+'" data-kpop="'+b.act+'"'+(b.ok&&!b.ok()?" disabled":"")+'>'+esc(b.label)+'</button>'}).join("")+'</div>';kPopupSync()}
// Its buttons' enabled states again (a field typed in keeps its focus)
function kPopupSync(){var el=document.getElementById("kpop");if(!el||!KPOP)return;KPOP.buttons.forEach(function(b){var x=el.querySelector('[data-kpop="'+b.act+'"]');if(x)x.disabled=!!(b.ok&&!b.ok())})}
// Press one of its buttons (Cancel closes; another closes unless its on() says no)
function kPopupPress(act){if(!KPOP)return;var b=KPOP.buttons.filter(function(x){return x.act===act})[0];if(act!=="cancel"&&b&&b.ok&&!b.ok())return;var keep=KPOP.on&&KPOP.on(act)===false;if(keep){kPopupDraw();return}KPOP=null;kPopupDraw()}
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-kpop]");if(!b)return;e.preventDefault();e.stopPropagation();kPopupPress(b.dataset.kpop)},true);
document.addEventListener("keydown",function(e){if(!KPOP||!e.target.closest||!e.target.closest("#kpop"))return;if(e.key==="Escape"){e.preventDefault();kPopupPress("cancel")}
  else if(e.key==="Enter"&&e.target.tagName!=="SELECT"&&e.target.tagName!=="BUTTON"){var d=KPOP.buttons.filter(function(b){return b.def})[0];if(d){e.preventDefault();kPopupPress(d.act)}}},true);
// A planned part (W's planned, B's locked): its title, what it will do, and its badge (EXISTING when it is Unity's already)
function planned(title,purpose,badgeOf){return '<details class="fo locked"><summary>'+esc(title)+'<span class="sp"></span>'+badge((badgeOf||["","EXISTING"])[0],(badgeOf||["","EXISTING"])[1])+'</summary>'+(purpose?'<div class="inner">'+note(esc(purpose))+'</div>':"")+'</details>'}
function locked(t){return planned(t)}
/* A planned node of the tree (EDITOR_INDEX §0.1; editor/plan.js): nothing of it is built. Dimmed, its title (HTML: the engine's number
   and name), "PLANNED · <round>" and, opened, its parts as TODO lines (body) */
function plannedNode(id,titleHtml,round,body,depth){return '<details class="fo locked" data-fo="'+esc(id)+'" data-depth="'+(depth||1)+'"><summary>'+titleHtml+'<span class="sp"></span>'+badge("ext","PLANNED · "+esc(round))+'</summary><div class="inner">'+(body||" ")+'</div></details>'}
/* A TODO line (EDITOR_INDEX §0.1): one part of a node not built yet and the round that builds it; quiet, one line, never a control.
   Its text and round are the node's data (editor/tree.js, ED_NODES' todo); the round that builds the part drops the line */
function todoLine(text,round){return '<div class="todo"><span class="todo__k">TODO</span><span class="todo__t">'+esc(text)+'</span><span class="todo__r">'+esc(round)+'</span></div>'}
/* A tab's first line (EDITOR_INDEX §0.2): what the tab owns and where its border is, one line under the tab's name; help: its (i) */
function kFirstLine(tab,text,h){return '<div class="edfirst" data-first="'+esc(tab)+'"><span class="edfirst__t">'+esc(text)+'</span>'+(h?help(h):"")+'</div>'}

/* ---------- badges, notes, marks ---------- */
// One badge set (the union of B's and W's): new, ext, test, lab (LAB ONLY), nat, bld, bro, warn, and the guidance's own kinds
function badge(kind,text,attrs){return '<span class="badge'+(kind?" "+kind:"")+'"'+(attrs?" "+attrs:"")+'>'+text+'</span>'}
/* P: a proposal's tag (call 49 a: one letter, its tooltip says what it is); on a tight row it is what hides (kPropFit), never the
   control, the ▶ or "varies" */
function propTag(tip){return '<span class="prop" title="'+esc(tip||"A proposal: not in Unity yet")+'">P</span>'}
/* Lab only (PROTOTYPE_STRUCTURE.md, "Lab-only"): an Editor part that looks like an app feature but is never ported to Unity (the
   DevFeatureBuildGuard idea) carries this badge; fo(id,title,LAB_ONLY,...) or labOnlyTag() beside a heading */
var LAB_ONLY=["lab","LAB ONLY"];
function labOnlyTag(){return badge(LAB_ONLY[0],LAB_ONLY[1],'title="The Lab\'s own tool: never in the app or the Unity Editor"')}
// A note: info, or warn
function note(html,kind){return '<div class="note'+(kind?" "+kind:"")+'">'+html+'</div>'}
// The look-over-Premium mark (like a Prefab Variant's; App › 1.2's free colours, a theme table, never a declared field): where a row
// saves, and, when the look keeps its own value over Premium, bold + a blue bar + ↺ (its reset attribute deletes that value). A
// declared field's cells that differ are "varies" (rowVaries), never this mark
function lookMark(where,own,resetAttrs){return own?'<span class="sct own" '+resetAttrs+' role="button" tabindex="0" title="'+esc(where)+' has its own value over Premium: ↺ resets it">'+esc(where)+' ↺</span>':'<span class="sct" title="Saved in '+esc(where)+' (the profile bar)">'+esc(where)+'</span>'}

/* ---------- the path controls (a row's control on a path of D: "@D.x.y"): each reads the cell of the scope bar's options when the
   path is declared (core/scope.js; pvBar), and the Editor writes it with scopeSet at the bar's options (editor/card-tab.js). A declared
   field's empty cell shows nothing pressed, a select "Empty"; row() marks it ⚠ ---------- */
function pval(v){return v==="true"?true:v==="false"?false:v}
// A path's value as the bar shows it: a declared field's raw cell for the bar's options ("" when empty: nothing pressed, even where
// the phone shows the style's own value), else the value as it is
function pvBar(path){return scopeDims(path)?scopeCell(path,scopeBarAt()):pv(path)}
function pseg(path,vals,labels){return seg("@"+path,vals,labels,String(pvBar(path)))}
function psel(path,opts){var v=pvBar(path);return sel("@"+path,v===""&&scopeDims(path)?[["","Empty"]].concat(opts):opts,String(v))}
function pslider(path,min,max,step,pct){return slider("@"+path,min,max,step,pvBar(path),null,pct)}

/* ---------- the ⚠ on an empty cell (merge P3.5b2b, call 33 c): a passive mark after a declared row's label when its cell for the bar's
   options is empty; no button, its tooltip names the options and what the phone shows (a design cell the style's own value, a word or
   a picture nothing: scopeEmptyTip). The bar's "⚠ n empty" lists them all.
   Only a row whose control is on a declared path is checked (scopeDims is memoised), so the tab's draw stays within its budget.
   A control of several declared fields (a table: Guide › 7.4 › Talkativeness › The ratio) draws each empty cell's own ⚠ in its cell,
   so its row takes none (call 47 c: one ⚠ per empty cell, never again beside the row's name).
   Unity: a warning icon (EditorGUIUtility.IconContent "console.warnicon.sml") beside the label, its tooltip the options ---------- */
var ROW_PATH=/data-(?:set|sel|num)="@(D\.[^"]+)"|data-path="(D\.[^"]+)"/,ROW_PATHS=new RegExp(ROW_PATH.source,"g");
function rowWarn(ctrl){if(typeof ctrl!=="string")return "";var w=KW_EMPTY.exec(ctrl);if(w)return kWordsWarnOf(w[1]);var m=ROW_PATH.exec(ctrl);if(!m)return "";var p=m[1]||m[2];
  if(!scopeDims(p)||scopeTable(p)===undefined)return "";var at=scopeBarAt();if(scopeCell(p,at)!==""||kCtrlHasOtherPath(ctrl,p))return "";
  return ' <span class="rwarn" data-warn="'+esc(p)+'" title="'+esc(scopeEmptyTip(p,at))+'">&#9888;</span>'}
// The control holds a field other than p (a table of several fields); asked only for a row whose first field's cell is empty
function kCtrlHasOtherPath(ctrl,p){var m;ROW_PATHS.lastIndex=0;while((m=ROW_PATHS.exec(ctrl)))if((m[1]||m[2])!==p)return true;return false}
/* ---------- "varies" (merge P3.5b8, call 46 c): a passive mark after a declared row's label when its field holds different values
   across the options it varies by (an empty cell counts as a value: "empty"), whatever the bar's options are; its tooltip lists each
   cell, the options by name (scopeOptsName) and the value in the control's own words (a segment's or a select's label), or "empty".
   No button and no click: the scope bar picks the cell an edit lands in, and 0 · Editor tools › "Filling an empty field" (For
   everyone) fills only empty cells. One place, like the ⚠: row() adds it from the control's path (ROW_PATH, the ⚠'s), so every tab
   has it without a line of its own; a row that shows several fields as one (Guide › 7.4 › Talkativeness › The ratio, a 3 × 2 table)
   passes kVaries(its paths) as its mark, and row() then adds no second one. A word's box carries it too (kWords: by Audience only).
   The marks a row can carry, one per meaning: "varies" (the cells differ), the ⚠ (the bar's cell is empty), lookMark's own value over
   Premium with ↺ (a look's token over Premium's, App › 1.2's free colours: a theme table, never a declared field) and a wall's
   "Overridden · Reset" (Places › 3.1 › Theme: the wall's own pick over the app's).
   Unity: a small label (EditorStyles.miniLabel, "varies") after the field's label in DrawEditorRow, its tooltip the cells from
   ProfileValues (one line each); a word's beside its TextField's label ---------- */
// The cells of a declared field when they hold different values (null when they are all the same, or the path declares nothing)
function kVariesCells(p){if(!scopeDims(p)||scopeTable(p)===undefined)return null;var cs=scopeCells(p),seen={};
  cs.forEach(function(c){seen[scopeEmpty(c.value)?"":String(c.value)]=1});return Object.keys(seen).length>1?cs:null}
// A value in the row's own words: its segment button's or its select option's label in the control (ctrl), else the value itself
function kVariesName(p,v,ctrl){var s=String(v),at=-1,end="</button>";
  if(typeof ctrl==="string"){at=ctrl.indexOf('data-set="@'+p+'" data-v="'+esc(s)+'"');
    if(at<0){var q=ctrl.indexOf('data-sel="@'+p+'"');if(q>=0){at=ctrl.indexOf('<option value="'+esc(s)+'"',q);end="</option>"}}}
  if(at<0&&typeof ctrl==="string"&&ctrl.indexOf('"@'+p+'"')<0)at=ctrl.indexOf('data-v="'+esc(s)+'"');   /* a module's own segment (Places › 3.1 › Theme) */
  if(at<0)return s;var a=ctrl.indexOf(">",at)+1,b=ctrl.indexOf(end,a),t=ctrl.slice(a,b).replace(/<span class="prop"[^>]*>[^<]*<\/span>/g,"").replace(/<[^>]*>/g,"")
    .replace(/&quot;/g,'"').replace(/&lt;/g,"<").replace(/&gt;/g,">").replace(/&amp;/g,"&").trim();return t||s}
// The mark of one field or several shown as one row (paths), "" when none of them varies; ctrl: the row's control (the values' words);
// names: each of several paths' name in words ({path: "App, at the start"}), else its last two keys
function kVaries(paths,ctrl,names){paths=[].concat(paths);var on=[],tip=[];
  paths.forEach(function(p){var cs=kVariesCells(p);if(!cs)return;on.push(p);var cell=function(c){return scopeOptsName(p,c.ctx)+(paths.length>1?" ":": ")+(scopeEmpty(c.value)?"empty":kVariesName(p,c.value,ctrl))};
    tip.push(paths.length>1?(names&&names[p]||p.split(".").slice(-2).join(" "))+": "+cs.map(cell).join(", "):cs.map(cell).join("\n"))});
  if(!on.length)return "";var by=scopeDims(on[0]).map(function(d){return SCOPE_TAB_NAME[d]}).join(" · ");
  return '<span class="rvaries" data-varies="'+esc(paths.join(","))+'" title="'+esc("Varies by "+by+":\n"+tip.join("\n"))+'">varies</span>'}
// The row's "varies": its word boxes' (each one that varies), else its control's path's; none when the row passes its own (mark)
var KW_VARIES=/data-kwvaries="(\d+)"/g;
function rowVaries(ctrl,mark){if(typeof ctrl!=="string"||mark&&mark.indexOf("data-varies")>=0)return "";
  if(ctrl.indexOf("data-kwvaries")>=0){var ids=[],m;KW_VARIES.lastIndex=0;while((m=KW_VARIES.exec(ctrl)))ids.push(+m[1]);return kWordsVariesOf(ids)}
  var r=ROW_PATH.exec(ctrl);return r?kVaries(r[1]||r[2],ctrl):""}
/* ---------- where "varies" sits (merge P3.5b8b, call 47 b): it never makes a row taller, and covers neither the label's words, its
   chips, its ▶ nor the control. kVariesPlace(root) runs after each Editor draw (editor/shell.js renderEditor, once the draw's listeners
   have run: the ▶ is editor/demo.js's) and when the developer opens a foldout. It takes each row's mark out of its label's flow (the
   label then lays out exactly as without it), reads the label's lines once, and puts the mark in the first spot that fits:
   1. "after": after the label's words, in the flow, as drawn, when the mark's line has room for it in the label column;
   2. "edge": its right edge VARIES_EDGE px before the control (over the gap), on the label's line (centred like the ▶), at least
      VARIES_CLEAR px clear of the words, the chips and the ▶;
   3. "dot": the same mark drawn as a small ring (.rv--dot), centred in the free space before the control (at least the row's gap),
      its tooltip unchanged: a label column that its words, a chip and the ▶ fill. Before the dot, a row's P hides (kPropFit) and the
      spot is measured again: P is what a tight row gives up first.
   Its spot is the mark's data-at. A mark the pass cannot see (a closed foldout's row) stays in the flow until its foldout opens.
   Unity: no pass: DrawEditorRow knows the label's words' width (EditorStyles.label.CalcSize) and the label rect
   (EditorGUIUtility.labelWidth), and picks the same spot: after the words, else right-aligned in the label rect's free end, else the
   dot ---------- */
var VARIES_EDGE=4,VARIES_CLEAR=3,VARIES_DOT=6;   /* VARIES_DOT: the dot's size, kit.css .rv--dot */
/* P on a tight row (call 49 a): shown again, then hidden wherever the label's words take another line only because of it */
function kPropFit(root){var ps=root.querySelectorAll(".row > label > .prop");[].forEach.call(ps,function(p){p.classList.remove("prop--hid")});
  [].forEach.call(ps,function(p){var lb=p.parentNode;if(!lb.offsetWidth)return;var h=lb.offsetHeight;p.classList.add("prop--hid");if(lb.offsetHeight>=h)p.classList.remove("prop--hid")})}
function kVariesPlace(root){kPropFit(root);var ms=root.querySelectorAll(".row > label > .rvaries");if(!ms.length)return;
  [].forEach.call(ms,function(m){m.classList.remove("rv--edge","rv--dot");m.style.left=m.style.top="";m.removeAttribute("data-at");m.classList.add("rv--out");m.parentNode.classList.add("rvl")});
  var spots=[].map.call(ms,kVariesSpot);   /* every read first, then every write: one layout */
  /* a mark that would be the dot: its row's P hides first, and its spot is measured again */
  [].forEach.call(ms,function(m,i){var p=spots[i]&&spots[i].at==="dot"&&m.parentNode.querySelector(":scope > .prop:not(.prop--hid)");if(p){p.classList.add("prop--hid");spots[i]=kVariesSpot(m)}});
  [].forEach.call(ms,function(m,i){var s=spots[i];if(!s||s.at==="after")m.classList.remove("rv--out");if(!s)return;m.setAttribute("data-at",s.at);if(s.at==="after")return;
    m.classList.add("rv--"+s.at);m.style.left=s.x.toFixed(1)+"px";m.style.top=s.y.toFixed(1)+"px"})}
// The client rects of a label's words and chips, the mark (m) left out
function kLabelRects(lb,m){var out=[],rg=document.createRange();
  [].forEach.call(lb.childNodes,function(n){var rs;if(n===m)return;if(n.nodeType===3){if(!n.textContent.trim())return;rg.selectNodeContents(n);rs=rg.getClientRects()}else if(n.nodeType===1)rs=n.getClientRects();else return;
    [].forEach.call(rs,function(r){if(r.width>0)out.push(r)})});return out}
// The spot of one mark (out of the flow: its box at its static place): {at:"after"}, or {at:"edge"|"dot", x, y} in the label's px;
// null when its row is not laid out (a closed foldout)
function kVariesSpot(m){var lb=m.parentNode,row=lb.parentNode,ctl=lb.nextElementSibling,L=lb.getBoundingClientRect();if(!L.width||!ctl)return null;
  var C=ctl.getBoundingClientRect(),M=m.getBoundingClientRect(),ls=getComputedStyle(lb),ml=parseFloat(getComputedStyle(m).marginLeft)||0,
    beside=C.left>L.left&&C.top<L.bottom-1,   /* the control on the label's line (a wide row draws it under its label) */
    room=(beside?C.left-(parseFloat(getComputedStyle(row).columnGap)||0):row.getBoundingClientRect().right)-L.left-parseFloat(ls.paddingLeft)-parseFloat(ls.paddingRight),
    rs=kLabelRects(lb,m),end=M.left-ml;
  rs.forEach(function(r){if(r.bottom>M.top+1&&r.top<M.bottom-1)end=Math.max(end,r.right)});   /* the mark's line: its words and chips */
  if(!beside||end-L.left-parseFloat(ls.paddingLeft)+ml+M.width<=room-0.5)return{at:"after"};
  var pa=getComputedStyle(lb,"::after"),cy=L.top+L.height/2;   /* the ▶: the label's ::after (editor/demo.css), centred on its height */
  if(pa.content&&pa.content!=="none"&&pa.position==="absolute"){var pw=parseFloat(pa.width)||0,ph=parseFloat(pa.height)||0,pr=L.right-(parseFloat(pa.right)||0);
    rs.push({left:pr-pw,right:pr,top:cy-ph/2,bottom:cy+ph/2})}
  var band=function(y0,y1){return rs.filter(function(r){return r.bottom>y0&&r.top<y1})},x1=C.left-VARIES_EDGE,x0=x1-M.width,y0=cy-M.height/2,y1=cy+M.height/2;
  if(x0>=L.left&&band(y0,y1).every(function(r){return r.right+VARIES_CLEAR<=x0||r.left-VARIES_CLEAR>=x1}))return{at:"edge",x:x0-L.left,y:y0-L.top};
  var free=L.left;band(cy-1,cy+1).forEach(function(r){free=Math.max(free,r.right)});
  return{at:"dot",x:(free+C.left)/2-VARIES_DOT/2-L.left,y:cy-VARIES_DOT/2-L.top}}
document.addEventListener("toggle",function(e){var d=e.target;if(d.open&&d.closest&&d.closest("#ed")&&!edQuiet(d))kVariesPlace(d)},true);   /* a foldout the developer opens: its rows' marks */
// The ⚠'s words for an empty cell, by the field's kind (core/scope.js decides what the phone shows): a design cell uses the style's own
// value, a word or a picture shows nothing
function scopeEmptyTip(p,at){return "Empty for "+scopeOptsName(p,at)+": "+(scopeIsDesign(p)?"uses the "+scopeOptName("theme",at.theme)+" Theme's style's value ("+((themeStyle(themeStyleOf(at.theme))||{}).name||"none")+").":"the visitor sees nothing here. Pick a value to fill it.")}

/* ---------- a word (merge P3.5b4, calls 33, 35, 37 b; LANG_MOTION_MAP.md §3.1 "The word box"): ONE box in the scope bar's language.
   Language is a dimension like the others: a word ({en, pt}, its data unchanged) shows and edits the text of the bar's language, and the
   module's own attributes for that language (its data-* with the language in it) make its own listener write that language only (call
   35). Under the box, read only and muted, the same word in the other language (the fallback, or the first other language when the bar is
   on the fallback), so the author translates against it; 0 · Editor tools › "The other language under a word" (Shown, the default /
   Hidden; ui.wordOther) hides it. An empty box shows the visitor nothing (services/language.js's wordFor: no per-word fallback): the row
   carries the passive ⚠ (row()'s rowWarn reads the box's data-kwempty; a table's label cell reads it with kWordMarks; a numbered
   table's cell draws its own, and its box carries no data-kwempty, so a row that holds the table takes no second ⚠: call 47 c) and the
   bar's "⚠ n empty" counts it (editor/words-tab.js's wordsEmptyAll). Cleared by emptying its text: that language only.
   w: the word ({lang: text}, a list per language for lines); attrs(lang): the module's attributes of the box in that language (its
   data-*, a placeholder, an aria-label); o: rows (a text area of so many rows; none: a one-line field), lines (a list, one item a line),
   cell (in a numbered table's cell: its marks drawn in the cell, before the box), kind ("required", the default: ⚠ when empty;
   "optional": an empty word is off, so ⚠ only while another language has it; "inherit": an empty box shows the part's own words, never
   ⚠), ctrl(lang) (a module's control in
   place of the text box: a select of the language's own picks) with other(lang) (that control's value in words, for the line under it).
   data-kw="<lang>" is written only here (tests/test11q [widget]); a module never draws a word per language itself.
   Unity: one TextField bound to the language's entry of the LocalizedString (the bar's language), a muted Label under it ---------- */
var KW_EMPTY=/data-kwempty="([^"]+)"/;
ui.wordOther="shown";
// The language a word box edits: the scope bar's
function kWordsLang(){return scopeBarAt().lang}
// The language shown under a box: the fallback, else (the bar on the fallback) the first other language; "" with one language
function kWordsOther(lang){var fb=D.wall.langs.fallback,cs=langCodes();if(fb&&fb!==lang&&cs.indexOf(fb)>=0)return fb;return cs.filter(function(c){return c!==lang})[0]||""}
// The options a word box edits and shows: a language and the scope bar's audience (a content word's cell; an interface word reads its
// language alone: core/scope.js scopeWord)
function kWordAt(l){return{lang:l,audience:scopeBarAt().audience}}
// A word's text in one language (for the bar's audience) is empty (blank text, an empty list)
function kWordsEmptyIn(w,l){var v=w&&scopeWordCell(w,kWordAt(l));return v==null||(Array.isArray(v)?v.length===0:String(v).trim()==="")}
/* a module's listener writes the word it drew: kWordSet(w, lang, text) writes the cell of that language and the bar's audience (merge
   P3.5b5; core/scope.js scopeWordSet), never another; "Filling an empty field" (For everyone) is applied once the edit ends (the box's
   change, below), so the other audiences' empty cells of that language take the finished text, never a first keystroke */
function kWordSet(w,l,v){scopeWordSet(w,kWordAt(l),v,false)}
/* the words the boxes of this draw edit (data-kwid: the box's index here), for the edit's end and the AI draft's mark */
var KW_BOXES=[];
// The ⚠ a word box carries: its language when it is empty and its kind wants it
function kWordsWarnLang(w,l,kind){if(kind==="inherit"||!kWordsEmptyIn(w,l))return "";
  if(kind==="optional"&&langCodes().every(function(c){return kWordsEmptyIn(w,c)}))return "";return l}
// The passive ⚠ of an empty word in one language: its tooltip says what the visitor sees
function kWordsWarnOf(l){return ' <span class="rwarn" data-warn="word|'+esc(l)+'" title="'+esc("Empty for "+String(l).toUpperCase()+": the visitor sees nothing here. Type its words to fill it.")+'">&#9888;</span>'}
/* a word's "varies" (merge P3.5b8, call 46 c): its Audience cells in the box's language hold different texts (an empty one counts:
   "empty"). Each language always has its own words, so Language never marks a word: only the audiences of the bar's language are
   compared. An interface word (Language only) and a word not in its cells never vary. The mark sits beside the box's label like a
   row's (row() reads the box's data-kwvaries; a row of several boxes, one mark listing each word that varies). In a table the marks
   ("varies", then the ⚠) sit beside the box's label, on its line, never above the box (call 47 b): a table whose rows are named (the
   Aa words: "Says") puts them after the name in the label cell (kWordMarks, the box drawn as a row's); a numbered table, whose "#"
   cell has no room, at the start of the box's cell, on the box's first line (o.cell; .kwcell). Its tooltip: each audience and its
   words */
// The audiences' texts of a word in one language when they differ ([{audience, text}]), else null
function kWordVariesCells(w,l){if(!w||typeof w!=="object")return null;var out=[],seen={};
  scopeOptions("audience").forEach(function(a){var k=l+"|"+a;if(!w.hasOwnProperty(k))return;var v=w[k],t=Array.isArray(v)?v.join(" · "):String(v==null?"":v).trim();out.push({audience:a,text:t});seen[t]=1});
  return out.length>1&&Object.keys(seen).length>1?out:null}
// The mark of the boxes of one row (or one cell): ids, the boxes' indexes (KW_BOXES); one line per word that varies
function kWordsVariesOf(ids){var l=kWordsLang(),tip=[];
  ids.forEach(function(id){var cs=kWordVariesCells(KW_BOXES[id],l);if(!cs)return;
    tip.push(cs.map(function(c){var t=c.text.length>60?c.text.slice(0,58)+"…":c.text;return scopeOptName("audience",c.audience)+": "+(t?"“"+t+"”":"empty")}).join("\n"))});
  return tip.length?'<span class="rvaries" data-varies="word|'+esc(l)+'" title="'+esc("Varies by Audience ("+l.toUpperCase()+"):\n"+tip.join("\n\n"))+'">varies</span>':""}
// A word's box (the block above): the bar's language's control, its ⚠ mark and its "varies", the other language's line
function kWords(w,attrs,o){o=o||{};w=w||{};var l=kWordsLang(),ol=kWordsOther(l),at=kWordAt(l),v=scopeWordCell(w,at),kind=o.kind||"required",warn=kWordsWarnLang(w,l,kind),
    id=KW_BOXES.push(w)-1,vary=!!kWordVariesCells(w,l),a='data-kw="'+esc(l)+'" data-kwid="'+id+'" lang="'+esc(langLocale(l))+'" '+attrs(l),box;
  if(o.ctrl)box=o.ctrl(l,a);
  else{var text=o.lines?(Array.isArray(v)?v.join("\n"):String(v||"")):String(v==null?"":v);
    box=o.rows?kArea(a,text,o.rows):kField(a+' value="'+esc(text)+'"')}
  var other="";if(ol&&ui.wordOther!=="hidden"){var ov=o.ctrl?(o.other?o.other(ol):""):scopeWordCell(w,kWordAt(ol)),ot=Array.isArray(ov)?ov.join(" · "):String(ov==null?"":ov).trim();
    other='<div class="kwords__other" data-kwother="'+esc(ol)+'" lang="'+esc(langLocale(ol))+'"'+(ot?' title="'+esc(ot)+'"':"")+'><span class="kwords__lang">'+esc(ol.toUpperCase())+'</span>'+
      (ot?'<span class="kwords__t">'+esc(ot)+'</span>':'<span class="kwords__t kwords__t--empty">'+esc(langNameEn(ol)+" is empty")+'</span>')+'</div>'}
  var kw='<div class="kwords"'+(warn&&!o.cell?' data-kwempty="'+esc(warn)+'"':"")+(vary&&!o.cell?' data-kwvaries="'+id+'"':"")+'>'+box+kWordsDraft(w,at,id)+other+'</div>',
    marks=o.cell?(vary?kWordsVariesOf([id]):"")+(warn?kWordsWarnOf(warn):""):"";
  return marks?'<div class="kwcell"><span class="kwcell__m">'+marks+'</span>'+kw+'</div>':kw}
/* the marks of the word boxes in a table cell's HTML (cellHtml), for the row's label cell: its "varies" and its ⚠, read as row() reads
   a row's control (rowVaries, rowWarn); the label cell never wraps (.tbl td), so they add no line */
function kWordMarks(cellHtml){return rowVaries(cellHtml)+rowWarn(cellHtml)}
/* the AI draft's mark (merge P3.5b5): a cell written by Draft with AI (Languages & Terms › 8.3 Texts check) and not yet reviewed shows
   "AI draft · to review" on its box, with the words the draft has that the other audience's have not; "Still right" clears it. A
   passive mark: the phone shows the cell like any other. Stored with the word, w.ai = {"<cell key>": {flags}} (Unity: the table
   entry's metadata) */
function kWordsDraft(w,at,id){var k=at.lang+"|"+at.audience,d=w.ai&&w.ai[k];if(!d)return "";var fl=d.flags||[];
  return'<div class="kwords__draft" role="note" data-kwdraft="'+esc(k)+'"><span class="kwords__drafttag">AI draft · to review</span>'+(fl.length?'<span class="kwords__draftflags">Not in the other audience&#8217;s words: '+fl.map(esc).join(", ")+'</span>':"")+
    '<button type="button" class="ubtn sm" data-kwok="'+id+'|'+esc(k)+'">Still right</button></div>'}
// A table's one column of word boxes: its head names the bar's language
function kWordsHead(label){return'<th>'+esc((label||"Words")+" · "+langNameEn(kWordsLang()))+'</th>'}
/* a box's change (the edit's end): For everyone fills the other audiences' empty cells of its language with the finished text (after the
   module's own listener wrote it, inside the same Undo step), then one redraw: its ⚠ and the bar's count follow the text */
document.addEventListener("change",function(e){var t=e.target;if(!t||!t.dataset||!t.dataset.kw||!ed.contains(t))return;var w=KW_BOXES[+t.dataset.kwid],at=kWordAt(t.dataset.kw);
  if(w&&ui.scopeFill!=="one")setTimeout(function(){scopeWordFill(w,at)},0);renderEditorLater()},true);
/* Still right: the AI draft's mark cleared (the cell keeps its words) */
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-kwok]");if(!b||!ed.contains(b))return;e.stopPropagation();var q=b.dataset.kwok.split("|"),w=KW_BOXES[+q[0]],k=q.slice(1).join("|");
  setTimeout(function(){if(w&&w.ai){delete w.ai[k];if(!Object.keys(w.ai).length)delete w.ai}renderEditor()},0)},true);
/* every draw starts its list of boxes; a word added since the last draw (a section, a question, a topic) is put in its cells first */
on("renderEditor.before",function(){scopeExpandAll();KW_BOXES=[]});

/* ---------- what shows (merge P3.5b6, call 34; round P10.7t, call 143 b, study _4.6.1 V9; EDITOR_INDEX §1.4 "Shown"): an item's tags,
   ONE widget for every kind (a block, a story row, a guide step, a place, a card section, a guidance item). No per-field click: the author
   writes the full version once and restricts it; no Rank mode.
   - kImp(item, ref): the importance dropdown, on the item's COLLAPSED row: its chip "2 · Quick" coloured by its default group (Quick
     1-3, Normal 4-6, Deep 7-10, DEPTH_LEVELS). Click 1 opens a small table of 1-10 (the three groups' names above their cells, a heart on 1:
     the shortest telling keeps only the hearts), click 2 picks; Never is a chip after the table. Keyboard in the open table: the arrows and
     Enter, a digit (0 for 10), Escape. One table open at a time (ui.impOpen). A step that reads a block or a story row shows "3 · from its
     block" (its block's number), no dropdown.
   - kTags(item, ref): in the item's foldout: Audiences (Expert · Fun: each a toggle; the last one pressed cannot be let go) and Never.
   Their buttons carry data-tag="<ref>|imp|<n>", "<ref>|len|none" or "<ref>|aud|<a>"; the owner's one listener writes them with scopeTagSet
   (audiences/audiences.js). Two passive signals, no click: kTagChip(item), a chip on a restricted item's row ("Never", "Fun only"), and
   kTagWhy(item), why the item is not on the phone at the scope bar's Depth · Audience ("Not on Quick: importance 5"), which dims its row ----- */
function kImpGroupName(n){return scopeOptName("length",depthLevelOf(n))}
function kImpCls(n){return"kimp--"+depthLevelOf(n)}
// The dropdown: the chip, and the table when it is the open one. o: {from: the item it reads (a step reading its block: no dropdown),
// secs (its seconds, passive), more (the item's Tell me more: "more" writes tags.more), label}
function kImp(item,ref,o){o=o||{};var r=esc(ref),dim=o.more?"more":"imp",src=o.from||item,n=dim==="more"?scopeMoreImp(item):scopeImp(src),t=item&&item.tags||{},never=t.len==="none",open=!o.from&&ui.impOpen===ref+"|"+dim,
    secs=o.secs!=null?' <span class="kimp__s">'+esc(o.secs)+'</span>':"",lab=esc((o.label?o.label+" ":"")+n+" · "+kImpGroupName(n)+(o.from?" · from its "+(o.fromWord||"block"):""));
  if(o.from)return'<span class="kimp"><span class="kimp__chip kimp__chip--ro '+kImpCls(n)+'" title="Its importance is the '+esc(o.fromWord||"block")+'\'s: rank it there">'+lab+'</span>'+secs+'</span>';
  var h='<span class="kimp" data-kimp="'+r+'|'+dim+'"><button type="button" class="kimp__chip '+(never&&dim==="imp"?"kimp--never":kImpCls(n))+'" data-impopen="'+r+'|'+dim+'" aria-haspopup="listbox" aria-expanded="'+open+'" title="Importance: 1 matters most. Click to change">'+
    (never&&dim==="imp"?"Never":lab)+'</button>'+secs;
  if(open){var ls=Object.keys(DEPTH_LEVELS),lo=1;h+='<span class="kimp__tbl" role="listbox" aria-label="Importance">';
    ls.forEach(function(k){var hi=DEPTH_LEVELS[k];h+='<span class="kimp__g kimp--'+k+'"><span class="kimp__gn">'+esc(scopeOptName("length",k))+'</span><span class="kimp__cs">';
      for(var i=lo;i<=hi;i++)h+='<button type="button" role="option" class="kimp__c" aria-selected="'+(i===n&&!(never&&dim==="imp"))+'" data-tag="'+r+'|'+dim+'|'+i+'"'+(i===1?' title="The heart: the shortest telling keeps only the 1s"':"")+'>'+i+(i===1?'<i class="kimp__heart" aria-hidden="true">♥</i>':"")+'</button>';
      h+='</span></span>';lo=hi+1});
    if(dim==="imp")h+='<button type="button" class="kimp__never" aria-pressed="'+never+'" data-tag="'+r+'|len|'+(never?"":"none")+'" title="Never: on no visit (it stays here, to bring back)">Never</button>';h+='</span>'}
  return h+'</span>'}
function kTags(item,ref){var t=item&&item.tags||{},as=scopeOptions("audience"),aud=t.aud||as,r=esc(ref),never=t.len==="none";
  return'<div class="ktags" data-tags="'+r+'"><div class="ktags__g"><span class="ktags__k">Never</span>'+segOf([{attrs:'data-tag="'+r+'|len|"',label:"Shown",on:!never},{attrs:'data-tag="'+r+'|len|none"',label:"Never",on:never}])+'</div>'+
    '<div class="ktags__g"><span class="ktags__k">Audiences</span>'+segOf(as.map(function(a){var on=aud.indexOf(a)>=0,last=on&&aud.length<2;
      return{attrs:'data-tag="'+r+'|aud|'+a+'"'+(last?' title="Its only audience: to leave it out of every visit, pick Never"':""),label:esc(scopeOptName("audience",a)),on:on,off:last}}))+'</div></div>'}
// The row of the tags in an item's foldout (help: what each pick does)
function kTagsRow(item,ref){return row("Shown",kTags(item,ref),"Who it is for, and Never. Its importance (how soon it is told when time is short) is the dropdown on its row: Quick tells 1-3, Normal 1-6, Deep everything. Never: on no visit (it stays here, to bring back). Audiences: who it is for, both by default. The phone follows the scope bar.")}
function kTagChip(item){var t=item&&item.tags;if(!t)return"";var p=[];if(t.len==="none")p.push("Never");
  if(t.aud&&t.len!=="none")p.push(t.aud.map(function(a){return scopeOptName("audience",a)}).join(", ")+" only");
  return p.length?' <span class="tagchip" title="Shown: '+esc(p.join(" · "))+'">'+esc(p.join(" · "))+'</span>':""}
// via: the part a step shows (a block or a story row), left out with it ("Its block: Not on Fun")
function kTagWhy(item,via){var at=scopeBarAt(),off=scopeTagsOff(item,at);
  if(!off.length)return via&&kTagWhy(via)?"Its "+(via.kind&&byId(D.poi.card,via.id)===via?"block":"row")+": "+kTagWhy(via):"";if(item.tags&&item.tags.len==="none")return"Never shown";
  return"Not on "+off.map(function(d){return scopeOptName(d,at[d])+(d==="length"&&item.level===undefined?": importance "+scopeImp(item):"")}).join(" · ")}
// An item's row header marks: its chip, and when the bar's options leave it out its reason (and the row's class tagdim, dimmed)
function kTagMarks(item,via){var w=kTagWhy(item,via);return kTagChip(item)+(w?' <span class="tagwhy">'+esc(w)+'</span>':"")}
function kTagRow(html,item,via){return kTagWhy(item,via)?html.replace(/^<tr class="/,'<tr class="tagdim '):html}
// A list item's foldout dimmed (a place the bar's options leave out: editor/plan.js edItems)
function kTagDimFo(html){return html.replace('<details class="fo','<details class="fo tagdim')}

/* ---------- the scope bar (merge P3.5b2, calls 32-36; EDITOR_INDEX 0 · Editor tools; THEME_MAP.md §3-4): one line above the tabs ----------
   The five dimensions, fixed and in core/scope.js's order (Style · Mode · Language · Audience · Visit length), each tab listing only its
   options (no "All", no base: every option is equal, call 33 a), the visitor's default marked (App › 1.1 Profiles › The visitor's
   defaults). It shows and writes the ONE profile, P.profile (call 32 D1): a pick here previews on the phone at once, and a pick in the
   phone's Settings moves it (with "A pick in the phone's Settings" on Only previews, the bar holds its own options: ui.scopeHold). A
   follow pick (Phone) shows the option it resolves to, tagged "· Phone". Each dimension is independent (call 36 c). Every Editor edit
   lands in the cell of the bar's options (call 35; scopeBarAt), whatever they are; "Filling an empty field" (call 33 b) says whether it
   also fills the other options' empty cells. "⚠ n empty" (call 33 c) opens the list of every empty cell, each a link to its row on its
   options. Text size and Reduce motion are preview only, set apart: not dimensions. The options' words are the phone's own (the word
   table, in English, the Editor's language); the dimensions' names are the Editor's.
   Unity: the POI Editor's scope bar (an Editor tool; its preferences in EditorPrefs). */
var SCOPE_TAB_NAME={theme:"Theme",mode:"Mode",lang:"Language",audience:"Audience",length:"Depth"};
// A word of the phone's table in English (the Editor's language)
function scopeWord(k){var w=D.words.tx[k];return w?w.en:k}
// One option's name on the bar: the phone's own word for it (a language: its code)
function scopeOptName(dim,v){if(dim==="lang")return String(v).toUpperCase();return scopeWord({theme:"style_",mode:"mode_",audience:"aud_",length:"length_",text:"text_"}[dim]+v)}
// The options of one cell of a field, by name ("Premium · Dark"): the field's dimensions only, in the fixed order
function scopeOptsName(path,ctx){return(scopeDims(path)||[]).map(function(d){return scopeOptName(d,ctx[d])}).join(" · ")}
// The profile the bar shows: P.profile, or the options it holds while the phone previews a Settings pick
function scopeBarProfile(){return ui.scopeHold||P.profile}
// The bar's options (the five dimensions resolved): every Editor edit lands in their cell, and every row shows it
function scopeBarAt(){return profileDims(scopeBarProfile())}
// A dimension's follow tag: "Phone" (mode, language), else ""
function scopeFollow(dim,p){return dim==="mode"&&p.mode==="phone"||dim==="lang"&&p.lang==="phone"?scopeWord("mode_phone"):""}
// The list of empty cells (opened from "⚠ n empty"): each cell's field by its row's name (edFindRow: the tab, the foldouts, the label)
function scopeEmptyList(cells,words){ui.scopeEmptyRows=cells.map(function(c){var r=edFindRow(c.path);return{path:c.path,ctx:c.ctx,row:r,
    name:r?(r.title?r.title+" › ":"")+r.label:c.path,opts:scopeOptsName(c.path,c.ctx)}}).concat(words.map(function(x){var c={lang:x.lang};if(x.audience)c.audience=x.audience;return{ctx:c,go:x.go,name:x.name,opts:x.lang.toUpperCase()+(x.audience?" · "+scopeOptName("audience",x.audience):"")}}));
  return '<div class="pempties" role="list" aria-label="Empty cells"><div class="pempties__h">Empty cells <span>· a design cell shows its style’s value, a word or a picture nothing; open one to fill it, or leave it empty on purpose</span></div>'+
    ui.scopeEmptyRows.map(function(e,i){return'<button type="button" role="listitem" class="pempties__row" data-pfgo="'+i+'"><span class="pempties__f">'+esc(e.name)+'</span><span class="pempties__o">'+esc(e.opts)+'</span></button>'}).join("")+'</div>'}
// The bar's HTML: the five tabs and the empty count, the preview-only options and the Editor's two preferences apart, the hold's line
// and the list of empty cells
function scopeBar(){var p=scopeBarProfile(),now=profileDims(p),def=profileDims(profileDefaults()),
    opts={theme:Object.keys(D.app.themes),mode:D.theme.modes.map(function(m){return m.key}),
      lang:(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l.code}).map(function(l){return l.code}),audience:PROFILE_AUDIENCES,length:PROFILE_LENGTHS};
  var tab=function(k){var f=scopeFollow(k,p);
    return '<div class="pgrp" data-pgrp="'+k+'"><span class="pl">'+SCOPE_TAB_NAME[k]+'</span>'+
      segOf(opts[k].map(function(v){return{attrs:'data-pf="'+k+'|'+v+'"'+(def[k]===v?' data-def="1" title="The visitor\'s default (App › 1.1 Profiles)"':""),label:esc(scopeOptName(k,v)),on:now[k]===v}}),"pseg")+
      (f?'<span class="pauto" data-follow="'+k+'">· '+esc(f)+'</span>':"")+'</div>'};
  var prev=function(k,label,vals,words){return '<div class="pgrp" data-pgrp="'+k+'"><span class="pl">'+label+'</span>'+
      segOf(vals.map(function(v,i){return{attrs:'data-pf="'+k+'|'+v+'"',label:esc(words[i]),on:p[k]===v}}),"pseg")+'</div>'};
  var empty=scopeEmptyAll(),words=wordsEmptyAll(),n=empty.length+words.length,open=!!ui.scopeEmptyOpen&&n>0,
    count=n?'<button type="button" class="pempty" data-pfempty="1" aria-expanded="'+open+'" title="Cells that hold nothing (a design cell shows the style\'s value; a word or a picture, nothing). Open the list">&#9888; '+n+' empty</button>':"",
    line=ui.scopeHold?'<div class="pline" role="status" data-hold="1"><b>The phone previews a pick in its Settings:</b> the bar keeps its options, and edits land in them <button type="button" class="pbtn" data-pfhold="back">Back to the bar</button></div>':"";
  var sum=SCOPE_DIMS.map(function(k){return scopeOptName(k,now[k])+(scopeFollow(k,p)?" (Phone)":"")}).concat(["Text "+scopeWord("text_"+p.text),"Motion "+(p.motion==="reduced"?scopeWord("reduce_on"):scopeWord("mode_phone"))]).join(" · ")+(n?" · \u26A0 "+n+" empty":""),
    head='<button type="button" class="pbar__head" data-editas="1" aria-expanded="'+!!LAB.editAsOpen+'"><b>Edit as</b> <span class="sub">· '+(LAB.editAsOpen?"the options an edit lands in, and what the phone shows":esc(sum))+'</span></button>';
  if(!LAB.editAsOpen)return head+line;
  return head+'<div class="ptabs">'+SCOPE_DIMS.map(tab).join("")+count+'</div>'+(open?scopeEmptyList(empty,words):"")+
    '<div class="papart"><span class="pl pl--apart" title="Not dimensions: no value is ever written per text size or motion; they only change what the phone shows">Preview only</span>'+
      prev("text","Text size",PROFILE_TEXTS,PROFILE_TEXTS.map(function(t){return scopeWord("text_"+t)}))+
      prev("motion","Reduce motion",PROFILE_MOTIONS,[scopeWord("mode_phone"),scopeWord("reduce_on")])+'</div>'+line}
/* 0.9 Editor preferences (E1, editor/prefs.js), the bar's own three: "A pick in the phone's Settings": Moves the bar (default) | Only
   previews; "Filling an empty field": For everyone (default) | Only this option (core/scope.js's scopeSet reads it); "The other language
   under a word": Shown (default) | Hidden (kWords reads ui.wordOther). Editor preferences, never in D */
ui.scopeSettings="move";ui.scopeHold=null;ui.scopeFill="everyone";ui.scopeEmptyOpen=false;
edPref("fill",{label:"Filling an empty field",options:[["everyone","For everyone"],["one","Only this option"]],get:function(){return ui.scopeFill},set:function(v){ui.scopeFill=v;renderScopeBar()},
  help:"For everyone (the default): a value written for one option also goes into every other option's cell that is empty; a cell that has a value is never touched. Only this option: the value goes into the bar's cell alone. A cleared field (Delete on its control, or its text emptied) empties only its cell: a clear is never copied."});
edPref("settings",{label:"A pick in the phone's Settings",options:[["move","Moves the bar"],["preview","Only previews"]],get:function(){return ui.scopeSettings},set:function(v){ui.scopeSettings=v;if(v==="move")scopeHoldBack();renderScopeBar()},
  help:"Moves the bar (the default): the bar and the phone's Settings are one profile. Only previews: the phone shows the pick, the bar keeps its options (edits land in them) until Back to the bar."});
edPref("other",{label:"The other language under a word",options:[["shown","Shown"],["hidden","Hidden"]],get:function(){return ui.wordOther||"shown"},set:function(v){ui.wordOther=v;renderEditor()},
  help:"Shown (the default): under each word's box, the same word in the other language, read only, to translate against. Hidden: the box alone."});
/* Edit as folded or open (open by default, remembered on this computer) */
var EDITAS_KEY="tilestories.lab.editas";LAB.editAsOpen=labStore(EDITAS_KEY)!=="folded";
// Draw the bar above the tabs
function renderScopeBar(){var b=document.getElementById("pbar");if(!b)return;b.classList.toggle("open",!!LAB.editAsOpen);b.innerHTML=scopeBar()}
on("renderEditor.after",renderScopeBar);on("profileChanged",renderScopeBar);
/* Only previews: the bar holds the profile as it was before the first Settings pick changes it */
on("profileChanging",function(k,v,src){if(src==="settings"&&ui.scopeSettings==="preview"&&!ui.scopeHold)ui.scopeHold=JSON.parse(JSON.stringify(P.profile))});
// Leave the hold: the profile's five dimensions back on the bar's options
function scopeHoldBack(){if(!ui.scopeHold)return;var h=ui.scopeHold;ui.scopeHold=null;SCOPE_DIMS.forEach(function(k){P.profile[k]=h[k]});emit("profileChanged","bar")}
// Open one empty cell: the bar on its options (the hold left), its row opened in its tab and marked
function scopeEmptyGo(e){ui.scopeHold=null;ui.scopeEmptyOpen=false;Object.keys(e.ctx).forEach(function(d){P.profile[d]=e.ctx[d]});emit("profileChanged","bar");
  if(e.go){goLoc(e.go);renderPhone(true)}else if(e.row)edOpenRow(e.row);else renderAll(true)}
document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("#pbar [data-pf],#pbar [data-pfhold],#pbar [data-editas],#pbar [data-pfempty],#pbar [data-pfgo]");if(!t||t.disabled)return;
  if(t.dataset.editas){LAB.editAsOpen=!LAB.editAsOpen;labStore(EDITAS_KEY,LAB.editAsOpen?"open":"folded");renderScopeBar();return}
  if(t.dataset.pfempty){ui.scopeEmptyOpen=!ui.scopeEmptyOpen;renderScopeBar();return}
  if(t.dataset.pfgo){var it=(ui.scopeEmptyRows||[])[+t.dataset.pfgo];if(it)scopeEmptyGo(it);return}
  if(t.dataset.pfhold){scopeHoldBack();renderAll(true);return}
  var q=t.dataset.pf.split("|");scopeHoldBack();setProfile(q[0],q[1],"bar");
  /* light / dark only repaints the phone at once (every marked root swaps its class); the Editor then shows the new mode's cells,
     drawn after the click's task so the phone's swap stays instant. The rest redraws the Editor and the phone */
  if(q[0]==="mode"){modeInPlace();renderEditorLater()}else renderAll(true)});

/* ----- An item list (EditorIndex.json kind itemList; Unity's ItemListField): an ordered list of a registry's keys at `path`, edited in
   place. Two registries (screen/router.js), one pattern:
   - actions (the default): [{action, icon, word, on}], each item Action (a pick from actionDef's registry: every action whose scopes hold
     `scope`, a new one a domain registers listed at once), Icon (the line set), Words, On / Off;
   - sections (o.registry "section", `scope` the host: onboarding, settings, explore): [{section, on}], each item its section's own options
     (its rows(), in place), its On (the item's, its own switch, or where another element switches it; a fixed one never off);
   then Move earlier / later and Remove; + Add takes the first key not used yet. A key no module registers, or more items on than `max`
   (the phone shows the first max): a warning, never a lock. A list that varies by Audience (a declared field: Explore's sections) edits
   the cell of the scope bar's audience. One Undo step an edit; "itemList.changed" tells the list's owner.
   o: {id (its foldout, "il:<path>" by default), title, sub, help (the Action row's (i)), item (its noun: "button"), exclude (keys), registry,
   depth (its foldout's, 2 by default), words: "inline" (round L3b, locality: each item edits its own label in place, one field per
   language, beside its action and icon; no Words pick, no Aa bar on the parent), labels ({action: [[row label, word key]]}: an item's
   other words, its Saved state), nest ({action, html()}: what is inner to an item drawn inside it, collapsible: Media's sub-buttons in the
   Media item), extra (HTML at the list's end: the list's own words, the summary card's Close)} ----- */
function itemListReg(o){return o&&o.registry==="section"?{reg:SECTION[o.scope]||{},field:"section"}:{reg:ACTION,field:"action"}}
function itemListActs(scope,o){var R=itemListReg({registry:o&&o.registry,scope:scope});return Object.keys(R.reg).filter(function(k){var sc=R.reg[k].scopes;return(R.field==="section"||!sc||sc.indexOf(scope)>=0)&&((o&&o.exclude)||[]).indexOf(k)<0})}
/* the path an item list edits: its own, or for a list that varies (a declared field) the cell of the scope bar's options */
function itemListAt(path){var d=scopeDims(path);return d?path+"."+scopeKey(path,scopeBarAt()):path}
// One word's label edited in place (the words table D.words.tx, one field per language: editor/kit.js kWords, texts.js writes it)
function itemLabelRow(label,k,h){if(!k||!D.words.tx[k])return rowRo(label,"(no words: its action names none)",h);return row(label,kWords(D.words.tx[k],function(l){return'data-tx="'+k+'|'+l+'" aria-label="'+esc(label+" ("+langNameEn(l)+")")+'"'}),h)}
function itemList(path,scope,max,o){o=o||{};var at=itemListAt(path),L=getPath(at)||[],sec=o.registry==="section",R=itemListReg({registry:o.registry,scope:scope}),F=R.field,id=o.id||"il:"+path,item=o.item||"item",dep=o.depth||2,
    acts=itemListActs(scope,o).map(function(k){return[k,R.reg[k].name||k]}),icons=Object.keys(UI_ICONS).map(function(k){return[k,k]}),words=[];
  Object.keys(ACTION).forEach(function(k){var w=ACTION[k].word;if(w&&words.indexOf(w)<0)words.push(w)});L.forEach(function(it){if(it.word&&words.indexOf(it.word)<0)words.push(it.word)});
  var wopts=words.map(function(w){return[w,TXT(w)]}),on=L.filter(function(it){return it.on!==false}).length,over=max&&on>max,free=acts.filter(function(a){return!L.some(function(it){return it[F]===a[0]})}).length;
  var cell=at!==path?note("This order is "+esc(scopeKey(path,scopeBarAt()).split("|").map(function(x){var q=x.split(":");return AUDN[q[1]]||q[1]}).join(" · "))+"'s (the scope bar): each audience keeps its own order; the switches are shared."):"";
  return fo(id,esc(o.title||path)+' <span class="sub">· '+esc(o.sub||"")+'</span>',null,function(){
    return cell+(over?note("⚠ "+on+" "+item+"s on: the phone shows the first "+max+". Turn one off, remove one, or move the one to hide last.","warn"):"")+
      L.map(function(it,i){var k=it[F],sp=R.reg[k],nm=sec?(sp?sp.name:k):(sp?TXT(it.word||sp.word||""):"")||k,q=at+"."+i,b=esc(at)+"|"+i+"|";
        var onRow=sec&&sp&&sp.fixed?rowRo("On","Always",sp.fixed):sec&&sp&&sp.at?edRefRow(sp.at[0],sp.at[1],sp.at[2],sp.at[3]):sec&&sp&&sp.on?row("On",pseg(sp.on,["true","false"],["On","Off"]),"Its own switch: Off hides it everywhere it shows."):sec&&sp&&sp.rows?"":
          row("On",seg("@"+q+".on",["true","false"],["On","Off"],String(it.on!==false)),"Off keeps it in the list, in its place, without showing it.");
        return fo(id+":"+i,(i+1)+". "+esc(nm)+' <span class="sub">· '+esc(sp?(sec?(sp.line||""):sp.name):k+" (missing: none registers it)")+(it.on===false?" · off":"")+'</span>',null,function(){
          return(sp?"":note("⚠ "+esc(k)+" is not "+(sec?"a section of this screen":"an action of the app")+" (none registers it): the phone leaves it out.","warn"))+
            (sec?(sp&&sp.rows?sp.rows():""):
              row("Action",psel(q+".action",acts),o.help||"What it does: one of the app's actions (a new one a feature registers shows here at once). Where it is not offered, it shows nothing.")+
              (sp&&sp.face?rowRo("Icon",sp.face,"This action draws its own face, never a line icon."):row("Icon",psel(q+".icon",icons),"Its icon (the app's line set: App › 1.2.3 › UI icons)."))+
              (o.words==="inline"?itemLabelRow("Label",it.word||(sp&&sp.word)||"","Its words on the phone and its name for a screen reader, in every language of the wall (the scope bar's language, the other under it).")+
                ((o.labels&&o.labels[k])||[]).map(function(x){return itemLabelRow(x[0],x[1],"Its words in that state, in every language of the wall.")}).join(""):
                row("Words",psel(q+".word",wopts),"Its label and its name for a screen reader (edited in this section's Aa).")))+onRow+
            (o.nest&&o.nest.action===k?o.nest.html():"")+
            row("Place",'<div class="btnrow"><button class="del" type="button" data-itemlist="'+b+'up"'+(i?"":" disabled")+'>Move earlier</button><button class="del" type="button" data-itemlist="'+b+'down"'+(i<L.length-1?"":" disabled")+'>Move later</button>'+
              (sp&&sp.fixed?"":'<button class="del" type="button" data-itemlist="'+b+'del">Remove</button>')+'</div>',"Its place in the list, or out of it.",true)},dep+1)}).join("")+
      (max?rowRo("At most",max+" on","Declared in code: more may be on; the phone shows the first "+max+"."):"")+
      (sec&&!free?"":'<div class="btnrow"><button class="del" type="button" data-itemlist="'+esc(at)+'||add" data-ilscope="'+esc(scope)+'" data-ilreg="'+(sec?"section":"")+'">+ Add '+(/^[aeiou]/.test(item)?"an ":"a ")+esc(item)+'</button></div>')+(o.extra||"")},dep)}
/* its buttons: add (the first key of the list's registry and scope not used yet), move, remove; the foldout of a new item opens */
document.getElementById("ed").addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-itemlist]");if(!t||t.disabled)return;e.stopPropagation();
  var q=t.dataset.itemlist.split("|"),L=getPath(q[0]),i=+q[1];if(!Array.isArray(L))return;
  if(q[2]==="add"){var o={registry:t.dataset.ilreg,scope:t.dataset.ilscope},R=itemListReg(o),used=L.map(function(x){return x[R.field]}),acts=itemListActs(o.scope,o),k=acts.filter(function(a){return used.indexOf(a)<0})[0]||(R.field==="action"?acts[0]:null),sp=R.reg[k];if(!sp)return;
    L.push(R.field==="action"?{action:k,icon:sp.icon||"spark",word:sp.word||""}:{section:k,on:true});var f=t.closest("details[data-fo]");if(f){ui.op[f.dataset.fo]=true;ui.op[f.dataset.fo+":"+(L.length-1)]=true}}
  else if(q[2]==="del")L.splice(i,1);else{var j=i+(q[2]==="up"?-1:1);if(j<0||j>=L.length)return;var x=L[i];L[i]=L[j];L[j]=x}
  emit("configChanged");emit("itemList.changed",q[0]);renderAll(true)},true);
