/* The Editor's engine (EDITOR_MIGRATION_MAP.md §2.2; the Guide tab's placement plan, generalised to the eight tabs): edDraw(tab) builds the
   documents the tab's nodes name (editor/tree.js, ED_SOURCES), places every part of ED_PLAN on its node, writes each node's number and
   title (no module writes one), marks each node's foldout data-node="<id>" (a row's node is its closest [data-node]) and sends a part no
   plan places to "Not placed yet", with a console warning the structure test fails on. A part placed on another tab's node is left out
   here (one part, one node). edPart(id, draw) registers a small part drawn alone, so a tab never builds another tab's whole document.
   The outline (EDITOR_INDEX §0.1): each tab opens on its first line (§0.2) and its level-1 nodes, open, each level-2 part one collapsed
   line with a count; a planned node is one dimmed line whose parts are TODO lines, a partly built node shows its parts then a TODO line
   for each part not built yet (both from the node's todo, editor/tree.js); a list node (Places' The wall, Zones, POIs) shows its items
   (edList, the module's), the one being edited holding the node's parts and its child nodes.
   Unity: the POI Editor's tab draw over the same registry (its Foldouts named by the node, in this order). */
var ED_PARTS={};
// A part drawn alone: its id and the function that returns its HTML (a foldout, usually), registered by the module that owns it
function edPart(id,draw){ED_PARTS[id]=draw}
/* a media block's media, drawn in its block's foldout on Places › 3.3.7 (P6.5, edit in place): each media module joins with its kind's
   drawing (Gallery, Before and After, 3D Model, 360 Panorama, Audio Guide); 3.3.4 lists them as links */
var BLOCK_MEDIA={};
function blockMediaDef(kind,fo,draw){BLOCK_MEDIA[kind]={fo:fo,draw:draw}}
var ED_LISTS={};
/* A list's items (a list node's, editor/tree.js items): a function that returns [{fo (the item's foldout id), title, sub, count, cur (the item
   being edited: it holds the node's parts), actions (HTML on its line)}], registered by the module that owns the list */
function edList(id,items){ED_LISTS[id]=items}
function edTab(id){for(var i=0;i<ED_TABS.length;i++)if(ED_TABS[i].id===id)return ED_TABS[i];return null}
function edNode(id){for(var i=0;i<ED_NODES.length;i++)if(ED_NODES[i].id===id)return ED_NODES[i];return null}
function edNodeFo(n){return n.fo||"n:"+n.id}
// A node's number as the index gives it (a Lab id the index renumbered keeps its id: 3.3.7 is the index's 3.3.6)
function edNodeNum(n){return n.num||n.id}
// A node's title, written here only: its number, its name, its sub-line and its scope's chip (App · Wall · Editor: the index's scope,
// round L2d; Unity's outline draws the same chip, F0b) (a list node's heading shows its list's name: The wall, Zones, POIs)
var ED_SCOPE_CHIP={app:"App",wall:"Wall",editor:"Editor"};
function edNodeTitle(n){return'<span class="acct">'+edNodeNum(n)+' · '+esc(n.list||n.title)+'</span> <span class="sub">· '+esc(n.sub||"")+'</span>'+
  (ED_SCOPE_CHIP[n.scope]?' <span class="edscope edscope--'+n.scope+'" title="Scope: '+ED_SCOPE_CHIP[n.scope]+'">'+ED_SCOPE_CHIP[n.scope]+'</span>':"")}
// A node's TODO lines: each later row of its index node, with the milestone that builds it (ED_NODES' todo, from the index)
function edTodo(n){return(n.todo||[]).map(function(t){return todoLine(t[0],t[1])}).join("")}
/* ----- where every part is placed (built once): a foldout id, a row key or a key pattern -> its node ----- */
var ED_PLACED=null;
function edPlaced(){if(ED_PLACED)return ED_PLACED;var P={fo:{},row:{},re:[]};
  var walk=function(parts,node){(parts||[]).forEach(function(p){if(!p||typeof p!=="object")return;
    if(p.fo){P.fo[p.fo]=node;walk(p.parts,node);walk(p.add,node)}if(p.all)P.fo[p.all]=node;if(p.part)P.fo[p.part]=node;if(p.inline)P.fo[p.inline]=node;walk(p.addIn,node);
    if(p.row){if(p.row instanceof RegExp)P.re.push([p.row,node]);else P.row[p.row]=node}})};
  ED_NODES.forEach(function(n){P.fo[edNodeFo(n)]=n.id;walk(ED_PLAN[n.id],n.id)});return ED_PLACED=P}
// The node a foldout or a row is placed on by the plan (null: where its module draws it)
function edPlacedFo(id){return edPlaced().fo[id]||null}
function edPlacedRow(key){if(!key)return null;var P=edPlaced();if(P.row[key])return P.row[key];for(var i=0;i<P.re.length;i++)if(P.re[i][0].test(key))return P.re[i][1];return null}
/* ----- the parts ----- */
// A row of a source by its label (the first not yet taken)
function edRowByLabel(box,label){if(!box)return null;var rs=box.querySelectorAll(":scope > .row");for(var i=0;i<rs.length;i++){var lb=rs[i].querySelector("label");if(lb&&lb.firstChild?lb.firstChild.textContent===label:label===""&&lb&&!lb.textContent)return rs[i]}return null}
// An owner's words: its Aa bar and the panels after it
function edOwnWords(cx,o){var box=cx.box[o];if(!box)return"";var b=box.querySelector(":scope > .ownbar");if(!b)return"";var h=b.outerHTML,n=b.nextElementSibling;b.remove();
  while(n&&n.classList.contains("ownpanel")){var x=n.nextElementSibling;h+=n.outerHTML;n.remove();n=x}return h}
// A reference row: the value where it lives, read only, and the way there ("Edit in … ›"); never a second control (EDITOR_INDEX §1.1)
function edRefRow(label,path,to,foId){var n=edNode(to),t=edTab(n.tab),v=path&&/^@?D\./.test(path)?pv(path.replace(/^@/,"")):undefined;
  /* a value shown as the Editor shows it: a boolean as On / Off (the kit's one boolean widget) */
  return refRow(label,typeof v==="boolean"?(v?"On":"Off"):v!==undefined&&typeof v!=="object"?String(v):null,'data-gonode="'+esc(to)+(foId?'|'+esc(foId):"")+'"',"Edit in "+t.label+" › "+n.title,"Its one home is "+t.label+" › "+edNodeNum(n)+" "+n.title+": it is edited there, and shown here read only.")}
function edBody(cx,parts){var h="";(parts||[]).forEach(function(p){
  if(typeof p==="string"){var r=edRowByLabel(cx.from,p);if(r){r.remove();h+=r.outerHTML}return}
  if(p.row){if(!cx.from)return;[].slice.call(cx.from.querySelectorAll(":scope > .row")).forEach(function(r){var k=rowKey(r);if(k&&(p.row instanceof RegExp?p.row.test(k):k===p.row)){r.remove();h+=r.outerHTML}});return}
  if(p.all){var el=cx.el[p.all],box=cx.box[p.all];if(!el)return;cx.badge[p.all]=[].map.call(el.querySelectorAll(":scope > summary > .badge"),function(b){return b.outerHTML}).join("");el.remove();
    if(box&&box.children.length)[].slice.call(box.children).forEach(function(x){x.remove();h+=x.outerHTML});else h+=ED_LAZY;return}
  if(p.inline){h+=edInline(cx,p.inline);return}
  if(p.part){var dr=ED_PARTS[p.part];if(!dr){console.warn("Editor tree: the part "+p.part+" is not registered (edPart)");return}var ph=dr();
    /* addIn (E1): what is inner to the part drawn inside it (Stories' words in Stories), only when it is open (a closed lazy body stays empty, so
       its opening still fills it) */
    if(p.addIn&&ph){var pd=document.createElement("div");pd.innerHTML=ph;var pin=pd.querySelector('[data-fo="'+cssq(p.part)+'"][open] > .inner'),ad=pin?edBody(cx,p.addIn):"";if(ad){pin.insertAdjacentHTML("beforeend",ad);ph=pd.innerHTML}}
    h+=ph;return}
  if(p.ref){h+=edRefRow(p.label,p.ref,p.to,p.at);return}
  if(p.from){cx.from=cx.box[p.from]||null;if(p.borrow)return;if(cx.el[p.from])cx.el[p.from].remove();if(cx.from&&cx.srcs.indexOf(p.from)<0)cx.srcs.push(p.from);return}
  if(p.h){h+='<div class="sub2 gth">'+p.h+(p.s?' <span class="sub">· '+p.s+'</span>':"")+(p.lab?' '+labOnlyTag():"")+'</div>';return}
  if(p.cls){var n=cx.from&&cx.from.querySelector(":scope > ."+p.cls);if(n){n.remove();h+=n.outerHTML}return}
  if(p.drop){if(cx.from)cx.from.querySelectorAll(":scope > ."+p.drop).forEach(function(x){x.remove()});return}
  if(p.words){h+=edOwnWords(cx,p.words);return}
  if(p.rules){h+=cx.rules;return}
  if(p.fo){var e=cx.el[p.fo];if(e)e.remove();
    if(!p.parts){if(!e)return;if(p.add){var a=edBody(cx,p.add),inn=e.querySelector(":scope > .inner");if(inn&&a)inn.insertAdjacentHTML("beforeend",a)}h+=e.outerHTML;return}
    var keep=cx.from,inner=edBody(cx,p.parts);cx.from=keep;if(!inner.replace(/<div class="sub2 gth">[\s\S]*?<\/div>/g,"").trim())return;
    h+=fo(p.fo,esc(p.t)+' <span class="sub">· '+esc(p.s)+'</span>',p.badge||null,inner,p.deep?3:2)}});return h}
/* an inline part (E1, the index's part `inline`): the part IS its node's body, never a foldout of its own inside it (no title repeated
   inside itself, no invented level). Its foldout id is the node's (ED_NODES fo), so its open state, its word owner and its tests hold:
   a source document's foldout (as {all}) or a part drawn alone (edPart), its body spread into the node, its header badges kept */
function edInline(cx,id){var el=cx.el[id],box=cx.box[id];
  if(!el&&ED_PARTS[id]){var d=document.createElement("div");d.innerHTML=ED_PARTS[id]();el=d.querySelector('[data-fo="'+cssq(id)+'"]');box=el&&el.querySelector(":scope > .inner");
    if(!el)return d.innerHTML}   /* a part that draws rows only (no foldout): its rows */
  if(!el){console.warn("Editor tree: the inline part "+id+" is not drawn");return""}
  cx.badge[id]=[].map.call(el.querySelectorAll(":scope > summary > .badge"),function(b){return b.outerHTML}).join("");el.remove();
  var h="";if(box&&box.children.length)[].slice.call(box.children).forEach(function(x){x.remove();h+=x.outerHTML});else h=ED_LAZY;return h}
/* the mark of a node's own body not drawn yet (a lazy body, drawn closed): the node's opening draws it (editor/shell.js's toggle) */
var ED_LAZY='<div class="edlazy" hidden></div>';
/* a node's foldout draws its lazy body by the node's place in the tree (an inline part's body is the node's): Open to level 1 fills
   the level-1 nodes, 2 their children; nothing opens by itself at the default, Closed (E1) */
var ED_NODE_FO=null;
/* round V7h1: a tab's pane holding a single node (1.2's Materials, Effects, Templates) opens it by itself: the pane is that node */
var ED_LONE=null;
on("isOpen.answer",function(id,depth){if(!ED_NODE_FO){ED_NODE_FO={};ED_LONE={};ED_NODES.forEach(function(n){var par=n.parent&&edNode(n.parent);ED_NODE_FO[edNodeFo(n)]=n.parent?(par&&par.list?3:2):1;
    if(par&&par.tabs&&n.pane&&ED_NODES.filter(function(k){return k.parent===n.parent&&k.pane===n.pane}).length===1)ED_LONE[edNodeFo(n)]=true})}
  var lv=ED_NODE_FO[id];if(lv)return ED_LONE[id]||ui.level>=lv});
// Whatever a source the rows were taken from still holds once its node is drawn: never lost, said in the console
function edLeft(cx,where){var h="";cx.srcs.forEach(function(s){var b=cx.box[s];if(!b)return;[].slice.call(b.children).forEach(function(x){if(!x.classList.contains("row")&&!x.matches("details,.note,table,div"))return;
  if(edPlacedElsewhere(x,where.node))return;
  console.warn("Editor tree: a part of "+s+" ("+(x.dataset.fo||(x.querySelector("label")||{}).textContent||x.className)+") has no place in ED_PLAN; shown at the end of "+where.title);h+=x.outerHTML;x.remove()})});cx.srcs=[];return h}
// A part the plan places on another node (one part, one node): it is left out where its module drew it
function edPlacedElsewhere(x,node){var id=x.dataset&&x.dataset.fo,k=x.classList&&x.classList.contains("row")?rowKey(x):null,at=id?edPlacedFo(id):edPlacedRow(k);return!!at&&at!==node}
/* ----- a tab ----- */
/* a node the Lab draws no part of (the index's planned or later node): one dimmed line, its milestone, its TODO lines */
// The nodes of a tab, in the index's order (a node inside a node after its parent's own parts)
function edNodesOf(tab,parent){return ED_NODES.filter(function(n){return n.tab===tab&&(n.parent||null)===(parent||null)})}
// A node's foldout: its parts and its children nodes (a planned node: its TODO lines only), its badges kept from the foldout of today it
// replaces; a list node: its items, the one being edited holding all of that. A built node's TODO lines go in once the joiners have
// filled it (edTodos)
function edNodeHtml(cx,n,body){var ks=edNodesOf(n.tab,n.id),kids=n.tabs?edTabsHtml(n,ks,cx):ks.map(function(k){return cx.drawn[k.id]}).join("");
  if(n.planned)return plannedNode(edNodeFo(n),edNodeTitle(n),n.planned,edTodo(n),1);
  var inner=(body||"")+kids,cnt="";
  if(n.list){var its=ED_LISTS[n.items]?ED_LISTS[n.items]():[];inner=edItems(its,inner);if(n.counts){var nc=its.filter(function(it){return!it.ro}).length;cnt=edCountTag(nc+" "+n.counts[nc===1?0:1])}}
  return fo(edNodeFo(n),edNodeTitle(n),null,inner||" ",1).replace("<span class=\"sp\"></span>","<span class=\"sp\"></span>"+cnt+(cx.badge[edNodeFo(n)]||cx.badge[((ED_PLAN[n.id]||[])[0]||{}).all]||""))}
/* a node drawn as tabs (1.2 Styles, V7a): its tab strip (ED_LISTS[n.tabs]: {tabs: [[{id, label, on, off, tip}], ...] one group each,
   pane: the tab shown, head: what the pane opens with, ro: the pane's reason when read only}), then each child in its pane; the other panes
   stay in the page, hidden (Find and the walks, ui.level 9, show them all). A child with no pane shows under every tab */
function edTabsHtml(n,ks,cx){var T=ED_LISTS[n.tabs]?ED_LISTS[n.tabs]():null,all=ui.level>=9||!!String(ui.q||"").trim();
  if(!T)return ks.map(function(k){return cx.drawn[k.id]}).join("");
  var strip='<div class="edtabs" role="tablist" aria-label="'+esc(n.title||"")+'">'+T.tabs.map(function(g){return segOf(g.map(function(t){return{attrs:'data-edtab="'+t.id+'" role="tab"'+(t.tip?' title="'+esc(t.tip)+'"':""),label:esc(t.label),on:t.on,off:t.off}}),"pseg")}).join('<span class="edtabs__sep" aria-hidden="true">┊</span>')+'</div>';
  var panes={};ks.forEach(function(k){var p=k.pane||"";(panes[p]=panes[p]||[]).push(cx.drawn[k.id]||"")});
  return strip+Object.keys(panes).map(function(p){var h=panes[p].join("");if(!p)return h;var shown=p===T.pane;
    return'<div class="edpane'+(shown&&T.ro?" edpane--ro":"")+'" data-pane="'+p+'"'+(shown||all?"":" hidden")+'>'+(shown?T.head||"":"")+(shown&&T.ro?(T.roHtml!=null&&T.roHtml!==""?T.roHtml:'<div inert>'+h+'</div>'):h)+'</div>'}).join("")}
// A list node's items, each a level-2 line (its title, sub, count and the actions on its line); only the item being edited holds the
// node's parts (they edit that item: the open point's D.poi, the one wall)
/* a list node's items, each a level-2 line: the item being edited holds the node's parts; a read-only item (round P10.7d: 6.1's Your own
   route) carries its own rows (it.html) and is not counted */
function edItems(its,inner){return its.map(function(it){var h=fo(it.fo,esc(it.title)+(it.sub?' <span class="sub">· '+esc(it.sub)+'</span>':"")+(it.marks||""),null,it.cur?inner||" ":it.html||" ",2,null,it.actions)
    .replace("<span class=\"sp\"></span>","<span class=\"sp\"></span>"+(it.count?edCountTag(it.count):""));if(it.dim)h=kTagDimFo(h);return it.cur?h.replace('data-fo="'+it.fo+'"','data-fo="'+it.fo+'" data-cur="1"'):h}).join("")}
/* a built node's TODO lines, after its parts (and after what a joiner put in it: the guide's sections are filled once placed); a list
   node's in the item being edited */
function edTodos(t,tab){ED_NODES.forEach(function(n){if(n.tab!==tab||n.planned||!n.todo)return;var x=t.querySelector('[data-node="'+cssq(n.id)+'"]'),inn=x&&(n.list?x.querySelector(":scope > .inner > details[data-cur] > .inner"):x.querySelector(":scope > .inner"));
  if(inn)inn.insertAdjacentHTML("beforeend",edTodo(n))})}
function edCountTag(w){return'<span class="accn">'+esc(w)+'</span>'}
function edDraw(tab){if(tab==="plano")return planoHtml();   /* the Plano tab (LAB ONLY, editor/plan-tab.js): no node of the index */
  var lv=ui.level;if(String(ui.q||"").trim())ui.level=9;try{return edDrawAt(tab)}finally{ui.level=lv}}
/* Find draws the tab whole (every lazy body built) and keeps what matches */
function edDrawAt(tab){var T=edTab(tab)||ED_TABS[0];edWasMap();
  var cx={from:null,srcs:[],box:{},el:{},badge:{},rules:"",drawn:{},docs:{}},nodes=ED_NODES.filter(function(n){return n.tab===T.id}),names=[];
  if(T.src)names.push(T.src);nodes.forEach(function(n){(function walk(ps){(ps||[]).forEach(function(p){if(p&&p.src&&names.indexOf(p.src)<0)names.push(p.src);if(p&&p.parts)walk(p.parts)})})(ED_PLAN[n.id])});
  names.forEach(function(s){var d=document.createElement("div");d.innerHTML=ED_SOURCES[s]();cx.docs[s]=d;
    d.querySelectorAll("details[data-fo]").forEach(function(x){var id=x.dataset.fo;if(cx.el[id])return;cx.el[id]=x;cx.box[id]=x.querySelector(":scope > .inner")})});
  /* the guide's document: everything inside its one section (s7); its fixed rules are a row of their own */
  if(cx.docs.guide){var g=cx.docs.guide.querySelector('[data-fo="'+ED_ROOTS.guide+'"] > .inner'),ru=g&&g.querySelector(":scope > .row");if(ru&&/Fixed rules/.test(ru.textContent)){ru.remove();cx.rules=ru.outerHTML}}
  /* drawn in T.first's order first (a node that borrows rows from another's parts), then the rest, deepest children first */
  var order=nodes.slice().sort(function(a,b){var fa=(T.first||[]).indexOf(a.id)>=0?0:1,fb=(T.first||[]).indexOf(b.id)>=0?0:1;if(fa!==fb)return fa-fb;return(b.parent?1:0)-(a.parent?1:0)}),body={};
  order.forEach(function(n){cx.from=null;body[n.id]=edBody(cx,ED_PLAN[n.id]);body[n.id]+=edLeft(cx,{node:n.id,title:edNodeNum(n)+" · "+n.title});if(n.parent)cx.drawn[n.id]=edNodeHtml(cx,n,body[n.id])});
  var own=T.src?cx.docs[T.src]:null,root=own&&(ED_ROOTS[T.src]?own.querySelector('[data-fo="'+ED_ROOTS[T.src]+'"] > .inner'):own),json="",rest="";
  if(root){var j=root.querySelector(":scope > .json");if(j){j.remove();json=j.outerHTML}}
  /* a part no plan places: the end of the tab, said in the console (the structure test fails on it) */
  if(root)[].slice.call(root.children).forEach(function(x){if(x.matches("details")){var i=x.querySelector(":scope > .inner");if(!i||!i.children.length||!i.textContent.trim()&&!i.querySelector(".row")){x.remove();return}}
    if(edPlacedElsewhere(x,null)||Object.keys(ED_ROOTS).some(function(k){return ED_ROOTS[k]===x.dataset.fo})){x.remove();return}
    if(!x.matches(".row,details,.note,table,div"))return;console.warn("Editor tree: "+(x.dataset.fo||(x.querySelector("label")||{}).textContent||x.className)+" has no place in ED_PLAN (tab "+T.label+")");rest+=x.outerHTML;x.remove()});
  var h=kFirstLine(T.id,T.line,T.help)+accBar();edNodesOf(T.id).forEach(function(n){h+=edNodeHtml(cx,n,body[n.id])});
  if(rest)h+='<div class="edleft" data-node="?"><div class="sub2 gth">Not placed yet <span class="sub">· a part with no place in the Editor\'s tree (editor/tree.js, ED_PLAN)</span></div>'+rest+'</div>';
  /* the tab's json box (0.6, DEV): one folded line at the tab's end (E1: everything folds; it opens at the walk's depth only) */
  if(json)h+=fo("edjson:"+T.id,'Json box <span class="sub">· what this tab stores, read only</span>',["dev","DEV"],json,9);(T.tail||[]).forEach(function(p){if(p.part&&ED_PARTS[p.part])h+=ED_PARTS[p.part]()});if(T.after)h=pipe(T.after,h);
  var t=document.createElement("div");t.innerHTML=h;edMark(t,T.id);edTodos(t,T.id);edDepths(t);edFind(t);accCount(t);return t.innerHTML}
/* each node's foldout carries its id; a part placed on another node of this tab's draw (a joiner's late row) is taken out */
function edMark(t,tab){ED_NODES.forEach(function(n){if(n.tab!==tab)return;var x=t.querySelector('[data-fo="'+cssq(edNodeFo(n))+'"]');if(x)x.dataset.node=n.id});
  t.querySelectorAll("details[data-fo]").forEach(function(x){if(x.dataset.node)return;var at=edPlacedFo(x.dataset.fo),here=x.parentElement&&x.parentElement.closest("[data-node]");if(at&&here&&here.dataset.node!==at&&edNode(at).tab!==tab)x.remove()});
  t.querySelectorAll(".row").forEach(function(r){var at=edPlacedRow(rowKey(r));if(at&&edNode(at).tab!==tab)r.remove()})}
/* how deep each foldout opens (ui.level): its place in the tree, not where its module drew it (a module's deeper depth kept) */
function edDepths(t){t.querySelectorAll("details[data-fo]").forEach(function(x){var id=x.dataset.fo,n=1,p=x.parentElement&&x.parentElement.closest("details[data-fo]");
  while(p){n++;p=p.parentElement&&p.parentElement.closest("details[data-fo]")}
  var dp=Math.max(n,+x.dataset.depth||0);ED_DEPTH_RULES.forEach(function(r){if(r[0].test(id))dp=r[1](n)});if(ED_DEEP[id])dp=n+1;x.dataset.depth=dp;
  if(isOpen(id,dp))x.setAttribute("open","");else x.removeAttribute("open")});
  /* a foldout opened (a link, a step, Go to, a saved state) opens the nodes and foldouts that hold it: its place in the tree is in view */
  t.querySelectorAll("details[data-fo]").forEach(function(x){if(ui.op[x.dataset.fo]!==true)return;var p=x.parentElement&&x.parentElement.closest("details[data-fo]");while(p){p.setAttribute("open","");p=p.parentElement&&p.parentElement.closest("details[data-fo]")}})}
/* Find (0 · Editor tools): every tab's rows and foldouts by their words; a match opens its foldouts, the rest step aside */
function edFind(t){var q=String(ui.q||"").trim().toLowerCase();if(!q)return;var hit=function(el){return el&&el.textContent.toLowerCase().indexOf(q)>=0};
  t.querySelectorAll(".row").forEach(function(r){if(!hit(r.querySelector("label"))&&!hit(r.querySelector(".uses")))r.classList.add("edhide")});
  [].slice.call(t.querySelectorAll("details[data-fo]")).reverse().forEach(function(d){var own=hit(d.querySelector(":scope > summary")),kid=d.querySelector(".row:not(.edhide), details[data-fo]:not(.edhide)");
    if(own){d.querySelectorAll(".edhide").forEach(function(x){x.classList.remove("edhide")});d.setAttribute("open","")}else if(kid)d.setAttribute("open","");else d.classList.add("edhide")})}
/* a saved open state of a foldout taken apart opens its new place (once) */
function edWasMap(){Object.keys(ED_WAS).forEach(function(o){if(!ui.op.hasOwnProperty(o))return;var n=ED_WAS[o];if(!ui.op.hasOwnProperty(n))ui.op[n]=ui.op[o];delete ui.op[o]})}
/* the top-level foldouts of a tab (its nodes: the self-test's NO DEMO check walks them) */
function edTabSecIds(tab){return ED_NODES.filter(function(n){return n.tab===tab&&!n.parent&&!n.planned}).map(edNodeFo)}
/* a foldout's path in the tree: its tab and the foldouts that hold it (Go to, Languages & Terms' links: goOwner) */
var ED_PATHS=null;
function edPaths(){if(ED_PATHS)return ED_PATHS;var Pl={},walk=function(parts,path){(parts||[]).forEach(function(p){if(!p||typeof p!=="object")return;
    if(p.fo){var q=path.concat([p.fo]);Pl[p.fo]=q;walk(p.parts,q);walk(p.add,q)}else if(p.part)Pl[p.part]=path.concat([p.part]);else if(p.words&&!Pl[p.words])Pl[p.words]=path.slice()})};
  ED_NODES.forEach(function(n){var path=n.parent?[edNodeFo(edNode(n.parent)),edNodeFo(n)]:[edNodeFo(n)];Pl[edNodeFo(n)]=path;walk(ED_PLAN[n.id],path)});
  Object.keys(ED_WAS).forEach(function(o){if(!Pl[o]&&Pl[ED_WAS[o]])Pl[o]=Pl[ED_WAS[o]]});return ED_PATHS=Pl}
// The tab a foldout's node belongs to, and the foldouts to open on the way (null: the plan does not name it)
function edPathOf(o){var p=edPaths()[o];if(!p)return null;var n=null;ED_NODES.forEach(function(x){if(edNodeFo(x)===p[0])n=x});return n?{tab:n.tab,path:p.slice()}:null}
/* a row by the path of D its control writes (the scope bar's list of empty cells, the Undo step's name): the tab that draws it, its
   label, the title of the foldout that holds it and the foldouts to open on the way. A tab is drawn whole (every foldout open, as Find
   draws it), the current tab first, and every declared row it holds is remembered at once (a row's place is the tree's), so the list's
   rows cost one draw per tab at most; a reference row is never the row */
var ED_ROW_AT={};
function edRowAt(c,tab){var r=c.closest(".row"),lb=r.querySelector("label"),fos=[],x=r.parentElement&&r.parentElement.closest("details[data-fo]"),sm=x&&x.querySelector(":scope > summary");
  while(x){fos.unshift(x.dataset.fo);x=x.parentElement&&x.parentElement.closest("details[data-fo]")}
  /* the foldout's title: its summary's first words (past an icon) */
  var tw=sm&&document.createTreeWalker(sm,NodeFilter.SHOW_TEXT,{acceptNode:function(n){return n.textContent.trim()?1:3}}),tn=tw&&tw.nextNode();
  return{tab:tab,label:lb&&lb.firstChild?lb.firstChild.textContent.trim():"",title:tn?tn.textContent.trim():"",fos:fos}}
function edFindRow(path){if(ED_ROW_AT.hasOwnProperty(path))return ED_ROW_AT[path];
  var tabs=[ui.tab].concat(ED_TABS.map(function(t){return t.id}).filter(function(id){return id!==ui.tab})),lv=ui.level,op=ui.op,fq=ui.q;
  ui.level=9;ui.op={};ui.q="";
  try{tabs.some(function(tab){var d=document.createElement("div");d.innerHTML=edDrawAt(tab);
    d.querySelectorAll('[data-set^="@D."],[data-sel^="@D."],[data-num^="@D."],[data-path^="D."]').forEach(function(c){var k=c.dataset.path||(c.dataset.set||c.dataset.sel||c.dataset.num).slice(1);
      if(ED_ROW_AT[k]||!scopeDims(k)||c.closest(".row.ref")||!c.closest(".row"))return;ED_ROW_AT[k]=edRowAt(c,tab);ED_ROW_AT[k].path=k});
    return!!ED_ROW_AT[path]})}
  finally{ui.level=lv;ui.op=op;ui.q=fq}
  return ED_ROW_AT[path]||(ED_ROW_AT[path]=null)}
// Open a row found by edFindRow: its tab, the foldouts that hold it open, the row in view and marked for a moment (row--found)
function edOpenRow(r){ui.tab=r.tab;ui.q="";r.fos.forEach(function(id){ui.op[id]=true});renderAll(true);
  var c=ed.querySelector('[data-set="@'+r.path+'"],[data-sel="@'+r.path+'"],[data-num="@'+r.path+'"],[data-path="'+r.path+'"]'),row=c&&c.closest(".row");
  if(row){row.scrollIntoView({block:"center"});row.classList.add("row--found")}return!!row}
/* a reference row's way there: its node's tab, the node open, the foldout it names open */
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-gonode]");if(!b)return;e.stopPropagation();edGoNode(b.dataset.gonode)});
// Open an index node ("3.3.8", or "3.3.8|<foldout>"): its tab, the node and its parent open, the node scrolled to and marked
function edGoNode(spec){var q=spec.split("|"),n=edNode(q[0]);if(!n)return;
  ui.tab=n.tab;ui.q="";var pth=q[1]&&edPathOf(q[1]);(pth?pth.path:[edNodeFo(n)]).concat(n.parent?[edNodeFo(edNode(n.parent))]:[]).forEach(function(id){ui.op[id]=true});if(q[1])ui.op[q[1]]=true;renderEditor();
  var f=ed.querySelector('[data-fo="'+cssq(q[1]||edNodeFo(n))+'"]');if(f){f.scrollIntoView({block:"start"});f.classList.add("cur")}}
