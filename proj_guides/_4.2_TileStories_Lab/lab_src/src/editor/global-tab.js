/* The Marker Config tab's document: the wall's markers and how a visitor finds them (edGlobal, GSECS: Unity's sections, placed on the
   nodes 2.2-2.6 by the tree, editor/tree.js; the tab's first line and its help are the tree's). */
function edGlobal(){var h="";
  var gc=function(id,sub){return fo(id,esc(COMP[id][1])+' <span class="sub">· '+sub+'</span>',null,ownbar(id)+' '+ownPanels(id),2)};
  GSECS.forEach(function(g,i){var srch=i===GSECS.length-1,body=srch?row("Synonym Groups",'<button class="ubtn sm" type="button" data-goloc="term:t3">Languages &amp; Terms › Terms &#8250;</button>',"One list with the card\'s glossary. Keyword Fields stay here: only the search reads them.")+gc("g:10s","where the visitor types a search")+gc("g:10f","opens the filters, with how many are on"):i===9?dispRows():' ';
   h+=fo("g:"+i,'<span class="acct">'+esc(g[0])+'</span> <span class="sub">· '+esc(g[1])+'</span>',srch||i===9?["ext","EXTENDED"]:["","EXISTING"],body,1)});
  return h}
/* ----- Marker Config: Unity's sections, the top level only ----- */
var GSECS=[["Labels, Text & Fonts","the marker labels' words, sizes and fonts"],["Marker","shape, icon and the category table"],["Orientation","how markers, labels and badges face the camera"],
 ["Badge","the second sign on a marker, and its table"],["Outline","the ring around a marker, and its levels"],["Marker effects","glow, pulse and the other marker effects, with their Test grid"],
 ["Hierarchy Levels","what shows at each level of the wall"],["LOD","how much detail shows with the distance"],["Zoom","how far the visitor zooms, and its steps"],
 ["Displacement","how labels make room for each other"],["Select, Filter & Search","selection, search, filters, results, minimap, voice, keyword fields"]];
