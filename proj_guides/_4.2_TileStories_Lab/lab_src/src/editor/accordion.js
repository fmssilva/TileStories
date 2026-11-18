/* The Editor's accordion and its sticky headers (guidance round 20), on every tab of the tree, and the outline's opening (merge P3.5a2,
   EDITOR_INDEX §0.1). A tab opens as its outline: its sections open (each on one line: its number, name, a short sub-line and a quiet
   count), each of their parts one collapsed line; Collapse all and One section open at a time at its top. A section opened or closed by
   the developer keeps it (the others stay as they are); the open state is ui.op as everywhere. While scrolling, the open section's header stays
   pinned at the top of the Editor and its open foldout's header just under it (two levels; a third does not pin); a tap on a pinned header
   scrolls back to its start (it does not collapse it). A link into the tab lands under the pinned headers (their scroll-margin).
   The developer (2026-11-13): "let's use some sort of accordion style. We start with the sections collapsed so the developer sees clearly
   all we have, and then he can open it, and we keep a sort of sticky headers of the sections and sub sections so they are still visible
   at the top when we scroll down". Unity: the POI Editor's tab as UI Toolkit Foldouts (value persisted per id, EditorPrefs), its toolbar
   a Button and a Toggle; the pinned headers: two header elements (position: absolute) at the top of the tab's ScrollView, filled with
   the section's and the foldout's names and moved from ScrollView.verticalScroller.valueChanged (the foldout whose header has scrolled
   above the view's top is the one pinned); a click on one sets scrollOffset to its foldout's top */
/* every tab of the tree is an accordion (EDITOR_MIGRATION_MAP §1.1: on for all eight tabs): its nodes, collapsed on one line each */
function accOn(){return true}
/* the outline (EDITOR_INDEX §0.1): level 1 (the default) opens every tab's level-1 nodes, their level-2 parts each one collapsed line
   (editor/plan.js keeps a node with no level-2 part shut: edOutlineShut); level 2 opens those parts, the self-test's walk (level 9)
   every one; a foldout the developer opened or closed keeps it (ui.op, before this answer: per foldout, so per tab) */
on("isOpen.answer",function(id,depth){if(depth===1&&accOn())return ui.level>=1});
/* the tab's top, 0 · Editor tools (EDITOR_INDEX §4.0, Editor navigation): Open to level, Find (every row and foldout of the tab by its
   words), the Detail Card's category chips, Collapse all and One section open at a time (an Editor preference, Off by default) */
function accBar(){return'<div class="accbar" role="toolbar" aria-label="Editor tools"><span class="acclab">Open to level</span>'+seg("ui.level",["0","1","2","3"],["Closed","1","2","3"],String(ui.level))+
  help("How deep the foldouts open: 1 the nodes, 2 their foldouts, 3 one level more. A foldout you opened or closed keeps it.")+
  kField('data-q="1" placeholder="Find a setting or part..." aria-label="Find a setting or part" value="'+esc(ui.q||"")+'"')+
  (ui.tab==="card"?'<span class="filters">'+["All"].concat(CATS).map(function(c){return'<button class="chip" type="button" data-cat="'+c+'" aria-pressed="'+(ui.cat===c)+'">'+c+'</button>'}).join("")+'</span>':"")+
  '<button class="ubtn sm" type="button" data-acc="collapse">Collapse all</button><span class="sp"></span>'+
  '<span class="acclab">One section open at a time</span>'+seg("ui.accOne",["false","true"],["Off","On"],String(!!ui.accOne))+
  help("An Editor preference, not saved to the wall. Off: each section opens and closes on its own. On: opening a section closes the one that was open. Collapse all takes this tab back to its outline: its sections open, each of their parts one closed line. While you scroll, the open section's name stays at the top, its open foldout's just under it; a tap on either scrolls back to its start. Find keeps the rows and foldouts whose words hold what you type and opens them.")+'</div>'}
/* the outline's quiet count on each line of level 1 and 2 and on every node (EDITOR_INDEX §0.1): its foldouts ("6 parts") or its rows
   when it has none, and its TODO lines ("3 to do"); a line that already says its count (a list's, an item's) keeps it */
function accCount(t){var ds=[].slice.call(t.querySelectorAll(":scope > details[data-fo], :scope > details[data-fo] > .inner > details[data-fo], details[data-node]"));
  ds.filter(function(d,i){return ds.indexOf(d)===i}).forEach(function(d){var sm=d.querySelector(":scope > summary"),sp=sm&&sm.querySelector(":scope > .sp");if(!sp||sm.querySelector(":scope > .accn"))return;
  var n=d.querySelectorAll(":scope > .inner > details[data-fo]").length,r=d.querySelectorAll(":scope > .inner > .row").length,td=d.querySelectorAll(":scope > .inner > .todo").length;
  var w=[n?n+(n===1?" part":" parts"):r?r+(r===1?" row":" rows"):"",td?td+" to do":""].filter(Boolean).join(" · ");if(!w)return;
  sp.insertAdjacentHTML("afterend",'<span class="accn">'+w+'</span>')})}
/* a foldout's level in the tab: 1 a section, 2 a foldout of it (pinned too), 3 and deeper (not pinned) */
function accLevel(d){var n=1,p=d.parentElement&&d.parentElement.closest("details[data-fo]");while(p&&ed.contains(p)){n++;p=p.parentElement&&p.parentElement.closest("details[data-fo]")}return n}
/* a header is pinned when its foldout's top has scrolled above it */
function accPinned(d){var s=d.querySelector(":scope > summary");return!!s&&d.open&&s.getBoundingClientRect().top-d.getBoundingClientRect().top>1}
/* back to a foldout's start: its top just under the headers pinned above it (its scroll-margin) */
function accBack(d){d.scrollIntoView({block:"start",behavior:"smooth"})}
on("renderEditor.after",function(){ed.classList.toggle("acc",accOn())});
on("setOpt.answer",function(key,v){if(key==="ui.accOne"){ui.accOne=v==="true";renderEditor();return true}});
/* One section open at a time: a section opened by the developer closes the one that was open (never a draw's own toggle) */
ed.addEventListener("toggle",function(e){var d=e.target;if(!accOn()||!ui.accOne||!d.open||!d.dataset||!d.dataset.fo||d.parentElement!==ed||edQuiet(d))return;
  [].forEach.call(ed.querySelectorAll(":scope > details[data-fo][open]"),function(s){if(s!==d){s.open=false;ui.op[s.dataset.fo]=false}})},true);
ed.addEventListener("click",function(e){if(!accOn())return;var t=e.target;
  /* Collapse all: this tab back to its outline (level 1, what was opened or closed here forgotten; the other tabs keep theirs) */
  if(t.closest("[data-acc]")){e.stopPropagation();ed.querySelectorAll("details[data-fo]").forEach(function(d){delete ui.op[d.dataset.fo]});ui.level=1;renderEditor();var top=ed.closest(".ed");if(top&&top.getBoundingClientRect().top<0)top.scrollIntoView({block:"start"});return}
  /* a tap on a pinned header (sections and their foldouts): back to its start, still open; a control inside the header keeps its own tap */
  var sm=t.closest("summary"),d=sm&&sm.parentElement;if(!d||!d.matches("details[data-fo]")||t.closest("button,input,select,textarea,a,label,[data-set]"))return;
  if(accLevel(d)<=2&&accPinned(d)){e.preventDefault();e.stopPropagation();accBack(d)}},true);
