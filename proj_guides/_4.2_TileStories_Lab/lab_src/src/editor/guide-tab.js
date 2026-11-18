/* The Guide tab's own pieces: its json box and a word owner's path inside it. Its nodes (7.0 Media to 7.6 Test) and where each of the
   guide's foldouts and rows sits are the tree's (editor/tree.js, ED_PLAN 7.x; the engine editor/plan.js): the guide's modules still
   make and fill their foldouts in the Detail Card's document, and the tab asks for that document's guide part only (edCardDoc("guide"),
   so its draw is fast). Unity: the POI Editor's Guide tab, its foldouts Foldout elements with the same ids, a link a button that opens
   another tab at a foldout. */
function guideJson(){var a=JSON.parse(JSON.stringify(D.agent||{}));Object.keys(a).forEach(function(k){if(/key/i.test(k))delete a[k]});return{guide:D.guide,view:D.wall.camCfg,agent:a,guidance:D.guidance}}
edPart("guide:json",function(){return jsonBox("config.json · guide",guideJson())});
on("refreshJsonV4.answer",function(){if(ui.tab==="guide"){var pre=ed.querySelector(".json pre");if(pre)pre.textContent=JSON.stringify(guideJson(),null,2);return true}});
/* a word's owner in this tab: its path of foldouts (Languages & Terms' links, goOwner): where the tree places it, else the guidance's own
   (guidePath.answer) */
function guideOwns(o){return /^s7/.test(o)||/^gd:/.test(o)||/^gt/.test(o)}
function guidePath(o){var p=edPathOf(o);if(p)return p.path;var a=firstAnswer("guidePath.answer",o);return a||[o]}
