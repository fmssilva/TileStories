/* Ask the guide's console scenes for the wall in the world and today's city (round B2, calls 178, 184; study _4.10): each through the
   developer's own controls (the Editor's Georeference and a handle dragged on the wall, the ✦ menu's Today's city, the bar's switches, the
   time control's offer at Today and its ⌂), checking what the phone shows:
   - geo_points: Places › The wall › Tracking › Georeference open, a point dragged on the wall: the fit line and the worst point change, one
     Undo step brings them back;
   - geo_streets: ✦ › Today's city: the time sweeps to Today (by the map), the streets reveal along the river, the credit shows;
   - geo_shore: the shore alone: today's shoreline runs through the painted river (the ships' water, the River part's box);
   - geo_spots: the places alone: each place's spot today with its distance from the wall's site, a lost place's ring dotted;
   - geo_time: the time control dragged to Today: its offer (the chip and the guide's line); the chip shows the city; ⌂ fades it. */
/* the scene's state restored: the group off, the control closed, the wall home, every layer on */
function gsgEnd(r){mlClose();if(ui.tc)tcHide();timeHome("home");ui.city.layers={streets:true,shore:true,spots:true};ui.op["wall:geo"]=false;return wmsPut(r)}
/* the city opened as the visitor opens it: the ✦ menu's row */
function gsgOpen(){gbMenu(true);return gsWait(300).then(function(){if(!ph.querySelector('[data-gbgo="city"]'))return false;gsTap('[data-gbgo="city"]');return twUntil(function(){return ui.city.shown&&ML.drawn.streets>=0.99&&ML.env&&ML.env.sweep>=1},9000).then(function(ok){return gsWait(150).then(function(){return ok})})})}
/* only one layer on, by the bar's switches (a real press each) */
/* (P10.13: each press recorded, gsgOnly.taps, so a red says whether the switch was there and the press changed it) */
function gsgOnly(k){gsgOnly.taps=[];["streets","shore","spots"].forEach(function(x){var on=!!ui.city.layers[x];if(on!==(x===k)){var hit=gsTap('.ml-bar [data-ml="'+x+'"]');gsgOnly.taps.push(x+":"+(hit?"pressed":"no switch")+":"+(!!ui.city.layers[x]!==on?"changed":"unchanged"))}});var want='{"'+k+'":1}';return twUntil(function(){return JSON.stringify(ML.drawn)===want},4000).then(function(){return gsWait(150)})}

AGSCENES.push({id:"geo_points",where:"wall",label:"The wall in the world · Georeference: a control point dragged on the wall; the fit line and the worst point change; Undo",
  q:T("nothing: opens Places › The wall › Georeference, drags a control point on the wall, then Undo","nada: abre Locais › A parede › Georreferência, arrasta um ponto de controlo na parede e depois Desfazer"),
  expect:T("The fit line changes (its median, its worst point) as the point moves; Undo puts the point and the line back.","A linha do ajuste muda (a mediana, o pior ponto) quando o ponto se move; Desfazer devolve o ponto e a linha."),
  setup:function(){ctsSetup();goScreen("main",{stop:"closed"});ui.tab="places";ui.level=9;ui.op["wall:geo"]=true;renderAll(false)},
  act:function(){var d={},bad=function(why){return gsgEnd([false,why,d])},line=function(){var f=ed.querySelector('[data-fo="wall:geo"]');var m=f&&/Median[^·]*·[^·]*·\s*worst:[^\n]*?m\b/.exec(f.textContent);return m?m[0]:""};
    d.l0=line();d.u0=undoCan().undo;d.w0=geoNow().worst;if(!d.l0||!geoHandlesOn())return bad("Georeference is not open with its fit line and handles ("+JSON.stringify(d)+")");
    // the point nearest the screen's middle, dragged by a finger 40 px right and 30 px down
    var W=ph.offsetWidth,H=ph.offsetHeight,p=D.wall.geo.points.slice().sort(function(a,b){var sa=worldToScreen(a.wall.x,a.wall.y),sb=worldToScreen(b.wall.x,b.wall.y);return Math.hypot(sa.x-W/2,sa.y-H/2)-Math.hypot(sb.x-W/2,sb.y-H/2)})[0],
      s=worldToScreen(p.wall.x,p.wall.y),r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,o=function(dx,dy){return{bubbles:true,cancelable:true,composed:true,pointerId:54,pointerType:"touch",isPrimary:true,clientX:r.left+(s.x+dx)*q,clientY:r.top+(s.y+dy)*q}},
      tgt=document.elementFromPoint(r.left+s.x*q,r.top+s.y*q)||ph;d.id=p.id;d.x0=p.wall.x;
    tgt.dispatchEvent(new PointerEvent("pointerdown",o(0,0)));for(var i=1;i<=6;i++)document.dispatchEvent(new PointerEvent("pointermove",o(40*i/6,30*i/6)));document.dispatchEvent(new PointerEvent("pointerup",o(40,30)));
    return gsWait(500).then(function(){d.x1=p.wall.x;d.l1=line();d.u1=undoCan().undo;d.w1=geoNow().worst;
      if(!(d.x1>d.x0+5)||d.l1===d.l0||d.u1!==d.u0+1||d.w1.m<=d.w0.m)return bad("the drag did not move the point and change the fit line as one Undo step ("+JSON.stringify(d)+")");
      undo();renderAll(false);return gsWait(300)}).then(function(r2){if(Array.isArray(r2))return r2;d.l2=line();d.x2=D.wall.geo.points.filter(function(x){return x.id===d.id})[0].wall.x;
      if(d.l2!==d.l0||d.x2!==d.x0)return bad("Undo did not put the point and the line back ("+JSON.stringify(d)+")");
      return gsgEnd([true,"“"+d.l0+"” → drag "+d.id+" → “"+d.l1+"”; Undo → “"+d.l2+"”",d])})}});

AGSCENES.push({id:"geo_streets",where:"wall",label:"Today's city · the ✦ menu's Today's city: the time sweeps to today, today's streets reveal along the river, with their credit",
  q:T("nothing: opens the ✦ menu and presses Today's city","nada: abre o menu ✦ e carrega em A cidade de hoje"),
  expect:T("The wall's time goes to today (by the map); the painting dims a little and today's streets glow on, sweeping along the river; at most five names; the credit to OpenStreetMap shows.","O tempo da parede vai até hoje (pelo mapa); a pintura escurece um pouco e as ruas de hoje acendem-se, a varrer ao longo do rio; no máximo cinco nomes; o crédito ao OpenStreetMap aparece."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return gsgEnd([false,why,d])},sw=[],iv=setInterval(function(){if(ML.env)sw.push(Math.round(ML.env.sweep*100)/100)},60);
    return gsgOpen().then(function(ok){clearInterval(iv);d.sweeps=sw.filter(function(v,i){return v>0&&v<1&&sw.indexOf(v)===i}).length;d.y=timeYear("years",timeState().years);d.by=timeState().by;d.drawn=ML.drawn;d.dim=ML.dim;d.names=ML.labels.slice();
      d.bar=(ph.querySelector(".ml-bar")||{}).textContent||"";d.n=geoRebake().streets.length;
      if(!ok||d.y<2000||d.by!=="map"||d.sweeps<3||!(d.dim>0.2&&d.dim<=0.3)||!/OpenStreetMap/.test(d.bar)||d.n<20||!d.names.length||d.names.length>5)return bad("today's streets did not reveal at today with the credit ("+JSON.stringify(d)+")");
      return gsgEnd([true,"today ("+d.y+", by the "+d.by+"); "+d.n+" street stretches revealed over "+d.sweeps+" frames; the painting dimmed to "+Math.round((1-d.dim)*100)+" %; the bar: “"+d.bar.slice(0,90)+"”",d])})}});

AGSCENES.push({id:"geo_shore",where:"wall",label:"Today's city · the shore alone: today's shoreline through the painted ships",
  q:T("nothing: opens Today's city and leaves only Shore on","nada: abre A cidade de hoje e deixa só a Margem"),
  expect:T("Only the shore shows: a river-blue line out in the painted river, where the ships are.","Só a margem aparece: uma linha azul de rio lá fora no rio pintado, onde estão os barcos."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return gsgEnd([false,why,d])};
    return gsgOpen().then(function(ok){if(!ok)return bad("Today's city did not open");ML.shorePts=0;return gsgOnly("shore")}).then(function(r){if(Array.isArray(r))return r;d.drawn=JSON.stringify(ML.drawn);d.painted=ML.shorePts;d.taps=gsgOnly.taps;d.layers=JSON.stringify(ui.city.layers);var rv=(placeById("ribeira_palace").world.parts||[]).filter(function(q){return q.role==="river"})[0].box,
        pts=[].concat.apply([],geoRebake().shore.map(function(s){return s.pts})).filter(function(q){return q[0]>=0&&q[0]<=D.wall.plane.w});d.n=pts.length;d.inRiver=pts.filter(function(q){return q[1]>=rv.y0&&q[1]<=rv.y1}).length;d.river=rv;
      if(d.drawn!=='{"shore":1}'||d.n<5||!(d.painted>=5)||d.inRiver<d.n*0.8)return bad("the shore alone is not drawn in the painted river ("+JSON.stringify(d)+")");
      return gsgEnd([true,"the shore alone; "+d.inRiver+" of its "+d.n+" points in the painted river (y "+rv.y0+"-"+rv.y1+")",d])})}});

AGSCENES.push({id:"geo_spots",where:"wall",label:"Today's city · where each place stands today: its spot, its leader and its distance from here",
  q:T("nothing: opens Today's city and leaves only Places on","nada: abre A cidade de hoje e deixa só os Lugares"),
  expect:T("Each place with a spot today shows it, a dashed leader from its marker and how far it is from the museum; the lost ones a dotted ring.","Cada lugar com um sítio hoje mostra-o, uma linha tracejada desde o marcador e a que distância fica do museu; os perdidos um anel tracejado."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return gsgEnd([false,why,d])};
    return gsgOpen().then(function(ok){if(!ok)return bad("Today's city did not open");return gsgOnly("spots")}).then(function(r){if(Array.isArray(r))return r;d.drawn=JSON.stringify(ML.drawn);d.spots=(ML.spots||[]).map(function(s){return s.id+":"+s.state+":"+s.words.join(" / ")});
      var rp=(ML.spots||[]).filter(function(s){return s.id==="ribeira_palace"})[0];
      if(d.drawn!=='{"spots":1}'||d.spots.length<4||!rp||rp.state!=="gone"||!/km from here|km east/.test(rp.words[1])||(ML.spots||[]).some(function(s){return s.id==="hilltop_convent"}))return bad("the places' spots today are not drawn with their distance ("+JSON.stringify(d)+")");
      return gsgEnd([true,d.spots.length+" spots: "+d.spots.join("; "),d])})}});

AGSCENES.push({id:"geo_time",where:"wall",label:"Today's city · the time control reaches today: its offer; the chip shows today's city; ⌂ As painted fades it",
  q:T("nothing: opens Through time, taps today, presses See today's city, then As painted","nada: abre Através do tempo, toca em hoje, carrega em Ver a cidade de hoje e depois em Como foi pintada"),
  expect:T("At today the control offers today's city (its chip and the guide's line); the chip shows it; ⌂ sweeps home and the layers fade.","Em hoje o controlo oferece a cidade de hoje (o seu botão e a frase do guia); o botão mostra-a; ⌂ volta a casa e as camadas desvanecem."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return gsgEnd([false,why,d])};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");d.chip0=!!ph.querySelector('[data-ml="see"]');return tmsTick(tcTicks().length-1)}).then(function(r){if(Array.isArray(r))return r;
      d.chip=!!ph.querySelector('[data-ml="see"]');d.offered=ui.city.offered;if(d.chip0||!d.chip||!d.offered)return bad("at today the control did not offer today's city ("+JSON.stringify(d)+")");
      gsTap('[data-ml="see"]');return twUntil(function(){return ui.city.shown&&ML.drawn.streets>=0.99},6000)}).then(function(r){if(Array.isArray(r))return r;d.shown=r;d.by=ui.city.by;if(!r)return bad("the chip did not show today's city");
      // one control on screen (80 → 100 %): the city bar took the time control's place, so ⌂ is the bar's own
      d.both=!!ui.tc&&ui.city.on;if(d.both)return bad("the time control and today's city bar are open together ("+JSON.stringify(d)+")");gsTap('.ml-bar [data-ml="home"]');return twUntil(function(){return!G.timeGlide&&timeState().years===axisHome("years")},6000).then(function(){return gsWait(900)})}).then(function(r){if(Array.isArray(r))return r;d.on=ui.city.on;d.drawn=JSON.stringify(ML.drawn);d.bar=!!ph.querySelector(".ml-bar");
      if(d.on||d.drawn!=="{}"||d.bar)return bad("⌂ did not take today's city away ("+JSON.stringify(d)+")");
      return gsgEnd([true,"today: the offer (chip and line); the chip: today's city by the "+d.by+"; ⌂: home, the layers faded",d])})}});
