/* The Marker Config tab's document: the wall's markers and how a visitor finds them (edGlobal, GSECS: Unity's sections, placed on the
   nodes 2.2-2.5 and App › 1.3.7 Find by the tree, editor/tree.js; the tab's first line and its help are the tree's). */
function edGlobal(){var h="";
  var gc=function(id,sub){return fo(id,esc(COMP[id][1])+' <span class="sub">· '+sub+'</span>',null,(FIND_ROWS[id]?FIND_ROWS[id]():"")+ownbar(id)+' '+ownPanels(id),2)};
  GSECS.forEach(function(g,i){var srch=i===GSECS.length-1,body=srch?row("Synonym Groups",'<button class="ubtn sm" type="button" data-goloc="term:t3">Languages &amp; Terms › Terms &#8250;</button>',"One list with the card\'s glossary. Keyword Fields stay here: only the search reads them.")+gc("g:10s","where the visitor types a search")+gc("g:10f","opens the filters, with how many are on")+gc("g:10m","the whole wall as a thumbnail, the camera's window on it"):i===9?dispRows():' ';
   h+=fo("g:"+i,'<span class="acct">'+esc(g[0])+'</span> <span class="sub">· '+esc(g[1])+'</span>',srch||i===9?["ext","EXTENDED"]:["","EXISTING"],body,1)});
  return h}
/* ----- Marker Config: Unity's sections, the top level only ----- */
var GSECS=[["Labels, Text & Fonts","the marker labels' words, sizes and fonts"],["Marker","shape, icon and the category table"],["Orientation","how markers, labels and badges face the camera"],
 ["Badge","the second sign on a marker, and its table"],["Outline","the ring around a marker, and its levels"],["Marker effects","glow, pulse and the other marker effects, with their Test grid"],
 ["Hierarchy Levels","what shows at each level of the wall"],["LOD","how much detail shows with the distance"],["Zoom","how far the visitor zooms, and its steps"],
 ["Displacement","how labels make room for each other"],["Select, Filter & Search","selection, search, filters, results, minimap, voice, keyword fields"]];
/* the finding parts' own switches (call 75 d: one home per finding part, its switch inside it): the Search box (shown and where, its
   microphone, "Near …"; its suggestions, filters and map: world/find.js's rows), the Filters button (shown), the Wall mini-map (when and
   where, its dots).
   They write the main screen's data (D.app.main, W's main settings); each row's demo is the main screen with its part ringed
   (editor/app-main.js). Unity: the Main screen's SearchBarView, FilterButtonView and MiniMapView options */
var FIND_ROWS={"g:10s":function(){var M="D.app.main";
    return row("Search",pseg(M+".search.at",["top","off"],["At the top","Off"]),"One field on Main AR and in Explore: it suggests places as the visitor types (its On tap opens), then hands any other question to Ask about the view.")+
      row("Voice",pseg(M+".search.voice",["field","ask","off"],["Fills the field","Opens Ask","Off"]),"A microphone in the field (on Main AR and in Explore). Fills the field: what the visitor says is written in the field as if typed, and the rows appear as they would for typing; a place's name picks nothing by itself. Opens Ask: it opens Ask about the view to talk. Without a microphone the visitor types.",true)+
      row("“Near …”",pseg(M+".near",["search","off"],["In the search field","Off"]),"The place nearest the screen's centre names the search field: “Near Twin-tower church”.")+pipe("find.editRows","")},
  "g:10f":function(){var M="D.app.main";
    return row("Filter button",pseg(M+".search.filter",["true","false"],["On","Off"]),"A button in the search field that opens the search on its filter chips (Search box › Filters); pressed while a filter is on. Hidden when the Filters are Off.")},
  "g:10m":function(){var M="D.app.main";
    return row("Wall mini-map",psel(M+".minimap.at",[["lost","Only when the wall is out of view"],["bottom","Always, bottom corner"],["top","Always, top corner"],["off","Off"]]),"The whole wall as a thumbnail: a bright window shows what the camera sees; a tap turns there.")+
      row("Places on the map",pseg(M+".minimap.dots",["true","false"],["On","Off"]),"A dot for each place on the mini-map.",true)+
      row("Today's city",pseg(M+".minimap.city",["second","off"],["A second view","Off"]),"Round 80 % · The map (M13): the search's map gains a switch, On the wall · Today's city. Today's city is a real map of today (static, drawn from the open map data, credited) with the painting's stretch of river as a band, its sections numbered as on the strip, each place's spot today, You (the museum) and the route's stops. A tap shows the place's summary; Show me on the wall flies the wall there. Off: the wall's map only.",true)}};
