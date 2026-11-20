/* The Editor kit (merge P1b.2, THEME_MAP.md §4): every widget the Editor draws is built here, as an HTML string with data attributes;
   one delegated listener per kind of change (editor/shell.js: setOpt, the selects, the numbers) or the module's own, and Undo comes from
   the Editor's one write point (core/undo.js). B's pattern, with W's good widgets ported onto it: the read-only row, the scope slot and the
   look-over-Premium mark (bold, a blue bar, ↺: only where a look keeps its own value over Premium, as a Prefab Variant does), the swatch
   row (a closed list), the developer-only colour row with its contrast badge, the foldout's lazy body and header actions, one badge set,
   the planned fold, and the profile bar. W's checkbox is dropped: a boolean is a two-button segment (On / Off); W's per-POI override
   marking is dropped (a POI picks a named style).
   check_structure.js counts a widget built outside this file (0 allowed).
   Unity: one UI Toolkit control each in the POI Editor: row = DrawEditorRow, seg = a two-to-four-button segment (a Toggle as On / Off),
   kSelect = DropdownField, slider = Slider + FloatField, kInput / kArea = TextField, fo = Foldout, badge = a Label with a USS class. */

/* ---------- rows ---------- */
// The (?) help: its text opens under the row (shell.js's click)
function help(t){return '<button class="help" type="button" data-help="'+esc(t)+'" aria-label="Help">?</button>'}
// A row: label, control, help; ind = indented (a conditional row); mark = the scope slot after the label (lookMark)
function row(label,ctrl,h,ind,mark){return '<div class="row'+(ind?" ind":"")+(mark?" scoped"+(mark.indexOf("sct own")>=0?" own":""):"")+'"><label>'+esc(label)+(mark||"")+'</label><div>'+ctrl+'</div>'+(h?help(h):"<span></span>")+'</div>'}
// A read-only row (W's ro): a value shown, never edited
// A reference row (EDITOR_INDEX §1.1): a value whose home is another node, read only, and the way there ("Edit in … ›"); never a second control
function refRow(label,value,goAttrs,goLabel,h){return '<div class="row ref"><label>'+esc(label)+'</label><div>'+(value!=null?'<span class="uses">'+esc(value)+'</span> ':"")+'<button class="ubtn sm" type="button" '+goAttrs+'>'+esc(goLabel)+' &#8250;</button></div>'+(h?help(h):"<span></span>")+'</div>'}
function rowRo(label,value,h){return row(label,'<span class="ro">'+esc(value)+'</span>',h)}
// A row of a proposal from the audit: its label tagged PROPOSED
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
function rowCls(cls,label,ctrl,h){return row(label,ctrl,h).replace('<div class="row','<div class="row '+cls)}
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
function slider(key,min,max,step,val,adv){return '<div class="sl2"><input type="range" data-num="'+key+'" min="'+min+'" max="'+max+'" step="'+step+'" value="'+val+'" aria-label="'+key+'"><input class="u" type="number" data-num="'+key+'" min="'+min+'" max="'+max+'" step="'+step+'" value="'+val+'" aria-label="'+key+'"></div>'+(adv?note(adv,"warn"):"")}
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
function propTag(tip){return '<span class="prop" title="'+esc(tip||"A proposal: not in Unity yet")+'">PROPOSED</span>'}
/* Lab only (PROTOTYPE_STRUCTURE.md, "Lab-only"): an Editor part that looks like an app feature but is never ported to Unity (the
   DevFeatureBuildGuard idea) carries this badge; fo(id,title,LAB_ONLY,...) or labOnlyTag() beside a heading */
var LAB_ONLY=["lab","LAB ONLY"];
function labOnlyTag(){return badge(LAB_ONLY[0],LAB_ONLY[1],'title="The Lab\'s own tool: never in the app or the Unity Editor"')}
// A note: info, or warn
function note(html,kind){return '<div class="note'+(kind?" "+kind:"")+'">'+html+'</div>'}
// The look-over-Premium mark (the one override mark, like a Prefab Variant's): where a row saves, and, when the look keeps its own
// value over Premium, bold + a blue bar + ↺ (its reset attribute deletes that value)
function lookMark(where,own,resetAttrs){return own?'<span class="sct own" '+resetAttrs+' role="button" tabindex="0" title="'+esc(where)+' has its own value over Premium: ↺ resets it">'+esc(where)+' ↺</span>':'<span class="sct" title="Saved in '+esc(where)+' (the profile bar)">'+esc(where)+'</span>'}

/* ---------- the path controls (a row's control on a path of D: "@D.x.y"): each reads with pv, the cell of the profile bar's options when
   the path is declared (core/scope.js); the Editor writes it with scopeSet (editor/card-tab.js) ---------- */
function pval(v){return v==="true"?true:v==="false"?false:v}
function pseg(path,vals,labels){return seg("@"+path,vals,labels,String(pv(path)))}
function psel(path,opts){return sel("@"+path,opts,String(pv(path)))}
function pslider(path,min,max,step){return slider("@"+path,min,max,step,pv(path))}

/* ---------- the profile bar (THEME_MAP.md §3-4; W's renderProfileBar): one line above the tabs ----------
   Style (its label still Look) · Mode · Audience · Visit length (its label still Time) · Text · Motion · Language (Auto: no pick). Each choice is the visitor's (P.profile, the same field Settings and Who's
   exploring write: setProfile), previews on the phone at once, and scopes the design rows: App › Free colours save into its look and
   mode. The device and camera switches stay on the preview bar over the phone. Lab-only: the Editor's tool, never in Unity. */
var PBAR_LABEL={style:{auto:"Auto",premium:"Premium",playful:"Playful"},mode:{phone:"Phone",light:"Light",dark:"Dark"},audience:{family:"Family 7-11",explorer:"Explorer",expert:"Expert"},
  length:{quick:"Quick",classic:"Classic",deep:"Deep"},text:{phone:"Phone",s:"S",m:"M",l:"L",xl:"XL"},motion:{phone:"Phone",reduced:"Reduced"},lang:{"":"Auto"}};
/* the motion the phone shows now (services/motion.js's level), beside the visitor's pick */
var PBAR_MOTION={follow:"Moving",calm:"Calm",reduced:"Still"};
function profileBar(){var r=profileNow(),p=P.profile,looks=["auto"].concat(themeOptions("look").map(function(o){return o.option})),langs=(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l.code});
  var grp=function(k,label,tip,vals,cur,lock,extra){return '<div class="pgrp" data-pgrp="'+k+'" title="'+esc(tip)+'"><span class="pl">'+label+'</span>'+
      segOf(vals.map(function(v){return{attrs:'data-pf="'+k+'|'+v+'"',label:esc(PBAR_LABEL[k]&&PBAR_LABEL[k][v]||v.toUpperCase()),on:cur===v,off:lock&&cur!==v}}),"pseg")+(extra||"")+'</div>'};
  return grp("style","Look","The visitor's look; the design rows save into it. Auto: the audience's ("+r.style+" now)",looks,p.style,false,p.style==="auto"?'<span class="pauto">'+esc(PBAR_LABEL.style[r.style]||r.style)+'</span>':"")+
    grp("mode","Mode","The visitor's light or dark; colours save into the mode shown ("+r.mode+" now)",PROFILE_MODES,p.mode,false,p.mode==="phone"?'<span class="pauto">'+esc(PBAR_LABEL.mode[r.mode])+'</span>':"")+
    grp("audience","Audience","Who's exploring (age band "+r.ageBand+"): App › Profiles › Audience is its definition",PROFILE_AUDIENCES,r.audience)+
    grp("length","Time",r.lengthLocked?"Expert forces Deep: Expert content is denser and longer":"The visit's time (empty: the audience's own)",PROFILE_LENGTHS,r.length,r.lengthLocked,r.lengthLocked?'<span class="pauto plock">Expert: Deep</span>':"")+
    grp("text","Text","Text size: every text, one step (S 0.9, M 1, L 1.2, XL 1.36); Phone previews as M",PROFILE_TEXTS,p.text)+
    grp("motion","Motion","Reduce Motion: the phone's, or still. Now "+motionLevelOf(r.motion)+(r.motion.why?", by "+r.motion.why:"")+" (the wall's Motion level: App › Depth and motion; the phone's: the preview bar)",PROFILE_MOTIONS,p.motion,false,
      '<span class="pauto">'+esc(PBAR_MOTION[motionLevelOf(r.motion)])+(r.motion.why?" · "+esc(r.motion.why):"")+'</span>')+
    (langs.length>1?grp("lang","Language","The visitor's language. Auto: no pick, the wall's Opens in decides (Languages & Terms); now "+langNow().lang.toUpperCase()+", "+langNow().why,[""].concat(langs.map(function(l){return l.code})),p.lang,false,p.lang?"":'<span class="pauto">'+esc(langNow().lang.toUpperCase())+'</span>'):"")}
function renderProfileBar(){var b=document.getElementById("pbar");if(!b){var t=document.querySelector(".utabs");if(!t)return;b=document.createElement("div");b.id="pbar";b.className="pbar";b.setAttribute("aria-label","The profile bar: the visitor's profile, previewed on the phone");t.before(b)}
  b.innerHTML=profileBar()}
on("renderEditor.after",renderProfileBar);on("profileChanged",renderProfileBar);
document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("#pbar [data-pf]");if(!t||t.disabled)return;var q=t.dataset.pf.split("|");
  setProfile(q[0],q[1]);
  /* light / dark only repaints (every marked root swaps its class); the rest redraws the Editor and the phone */
  if(q[0]==="mode")modeInPlace();else renderAll(true)});
