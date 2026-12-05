/* Page templates (round V7e; App › 1.2 Styles › Templates, 1.2.8, a tab shared by every style): six generic skeletons a domain's page
   picks. Each names its zones (a pick of 1.2.4 / 1.2.7's components and panels, On or Off) and its effects by role (From the style, or a
   preset of 1.2.5); the content is always the domain's. The structure is the same in every style; the style dresses it and gives the
   effects' defaults. tplHtml draws a page's top zones (its Top bar, then the body .pg) for the pages that share that skeleton.
   Unity: one UXML per template with named zones (VisualElement) + PageTemplate (ScriptableObject: zone -> component, effects). */
var TPL_ZONE=function(id,name,pick){return{id:id,name:name,pick:pick,on:true}};
var TPL_FX={entry:"style",open:"style",parallax:"style",list:"style"};
D.app.templates=[
  {id:"sheet",name:"Sheet page",zones:[TPL_ZONE("head","Head","topBar"),TPL_ZONE("hero","Hero","media"),TPL_ZONE("body","Body","content"),TPL_ZONE("foot","Foot","button")],stops:"Peek, Half, Full",effects:Object.assign({},TPL_FX)},
  {id:"full",name:"Full page with hero",zones:[TPL_ZONE("top","Top bar","topBar"),TPL_ZONE("hero","Hero","media"),TPL_ZONE("body","Body","content"),TPL_ZONE("next","Next","button")],effects:Object.assign({},TPL_FX)},
  {id:"list",name:"List page",zones:[TPL_ZONE("top","Top bar","topBar"),TPL_ZONE("search","Search","field"),TPL_ZONE("sections","Sections of rows","listRow"),TPL_ZONE("empty","Empty","message")],effects:Object.assign({},TPL_FX)},
  {id:"carousel",name:"Carousel page",zones:[TPL_ZONE("top","Top bar","topBar"),TPL_ZONE("strip","Strip","media"),TPL_ZONE("caption","Caption","content"),TPL_ZONE("dots","Dots","content"),TPL_ZONE("actions","Actions","button")],effects:Object.assign({},TPL_FX)},
  {id:"form",name:"Form page",zones:[TPL_ZONE("head","Head","topBar"),TPL_ZONE("groups","Groups (segmented, switches, chips)","content"),TPL_ZONE("button","Button","button")],effects:Object.assign({},TPL_FX)},
  {id:"ar",name:"AR screen",zones:[TPL_ZONE("topline","Top line","topBar"),TPL_ZONE("wall","Wall","content"),TPL_ZONE("status","Status","message"),TPL_ZONE("sheet","Sheet","sheet"),TPL_ZONE("guide","Guide","content"),TPL_ZONE("bar","Bar","navBar")],effects:Object.assign({},TPL_FX)}];
/* which template each page picks (a code declaration today; each page's own row comes with its Unity block). The names say the page as
   the visitor meets it */
var TPL_PAGES=[["card","sheet","The Detail Card"],["story","full","A story's page"],["kpage","full","A block's page"],["term","full","A term's page"],["gallery","carousel","The gallery"],
  ["explore","list","Explore"],["you","list","You"],["settings","form","Settings"],["main","ar","The AR screen"]];
var TPL_EFFECT_ROLE={entry:["enter_content","Entry"],open:["page","Page open and close"],parallax:["parallax","Hero parallax"],list:["enter_list","List entry"]};
// One template by id
function tplOf(id){return byId(D.app.templates,id)}
// The template a page picks
function tplOfPage(page){var x=TPL_PAGES.filter(function(p){return p[0]===page})[0];return x?tplOf(x[1]):null}
// Is a zone of a page's template On (an unknown zone: On)
function tplZoneOn(page,zone){var t=tplOfPage(page),z=t&&byId(t.zones,zone);return!z||z.on!==false}
// A template's effect for one slot, resolved (From the style -> the style's default for the slot's role)
function tplEffect(t,slot){return fxResolve(TPL_EFFECT_ROLE[slot][0],t.effects[slot])}
/* the top of a page drawn from its template: the Top bar zone (when On) with the page's crumb, what the page puts between, then the body (.pg) */
function tplHtml(page,crumb,between){var t=tplOfPage(page),top=t&&t.zones[0];return(top&&top.on===false?"":topbar(crumb))+(between||"")+'<div class="pg">'}

/* ----- the Editor: 1.2.8 Page templates, each an item (edit in place): its zones, its effects, Used by; + New template ----- */
function tplZoneOpts(){return[["content","The page's own content"]].concat(COMP_ORDER.map(function(id){return[id,COMPONENTS[id].name]}))}
function tplRows(){return note("Generic skeletons only: zones that pick the components and panels of 1.2.4 / 1.2.7 (On or Off), and the template's effects; a page picks a template and keeps its own content. The same in every style: the style dresses it and gives its effects' defaults.")+
  D.app.templates.map(function(t,i){var q="D.app.templates."+i+".",used=TPL_PAGES.filter(function(p){return p[1]===t.id}).map(function(p){return p[2]});
    return fo("tpl:"+t.id,esc(t.name)+' <span class="sub">· '+t.zones.map(function(z){return esc(z.name)}).join(" · ")+'</span>',null,function(){
      return row("Name",kField('data-tplname="'+i+'" value="'+esc(t.name)+'" aria-label="The template\'s name"'),"Its name in every page's pick.")+
        '<div class="sub2 gth">Zones <span class="sub">· top to bottom'+(t.stops?"; stops "+esc(t.stops):"")+'</span></div>'+
        t.zones.map(function(z,j){return row(z.name,pseg(q+"zones."+j+".on",["true","false"],["On","Off"])+" "+psel(q+"zones."+j+".pick",tplZoneOpts()),"Off: the page draws without it (a term with no hero). Its part: a component or panel of 1.2.4 / 1.2.7, or the page's own content."+(j===0&&(t.id==="full"||t.id==="carousel")?"":" Lab: recorded for Unity's PageTemplate (the Lab draws only the Top bar of the story, a block's page, a term and the gallery from their template)."))}).join("")+
        '<div class="sub2 gth">Its effects <span class="sub">· From the style, or a preset of 1.2.5</span></div>'+
        Object.keys(TPL_EFFECT_ROLE).map(function(k){var r=TPL_EFFECT_ROLE[k],own=t.effects[k]&&t.effects[k]!=="style",dflt=fxPreset(fxRole(r[0])[2],fxStyleRole(fxStyleNow(),r[0]));
          return row(r[1],psel(q+"effects."+k,[["style","From the style ("+(dflt?dflt.name:"none")+")"]].concat(fxChoices(r[0]).map(function(p){return[p.id,p.name]})))+(own?' <button type="button" class="ubtn sm" data-set="@'+q+'effects.'+k+'" data-v="style" title="Back to the style\'s">set here ↺</button>':""),
            "The template's "+r[1].toLowerCase()+" ("+r[0]+"). From the style: the style's Effect defaults (1.2.9).")}).join("")+
        rowRo("Used by",used.join(", ")||"No page yet","The pages that pick it (each page's own pick: its Unity block).")},2)}).join("")+
  '<button type="button" class="ubtn sm" data-tplnew="1">+ New template</button>'}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-tplnew]");if(!b)return;e.preventDefault();e.stopPropagation();var u=edUndoOpen(false,b),n=1;
  while(D.app.templates.some(function(t){return t.id==="tpl"+n}))n++;var c=JSON.parse(JSON.stringify(D.app.templates[0]));c.id="tpl"+n;c.name="New template "+n;D.app.templates.push(c);
  edUndoClose(u);ui.op["tpl:"+c.id]=true;renderAll(true)},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||t.dataset.tplname==null)return;var x=D.app.templates[+t.dataset.tplname];if(!x)return;edUndoOpen(true,t);x.name=t.value},true);
/* a template row's demo: the first page that picks it */
var TPL_VIEW={sheet:"main",full:"story",list:"explore",carousel:"gallery",form:"settings",ar:"main"};
rowDemos(function(key){var m=/^D\.app\.templates\.(\d+)\./.exec(key);if(!m)return;var t=D.app.templates[+m[1]];return{view:TPL_VIEW[t&&t.id]||"story",wait:0,ring:".scr > .ts-topbar|#ph"}});
