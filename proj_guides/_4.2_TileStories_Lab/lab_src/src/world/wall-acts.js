/* E3 · the city through time on the wall (round P10.9, calls 118 Q8, 173, 174; study _4.5 E3; the rules: world/time-plan.js). The
   earthquake scene's acts play in its frame (world/wall-scene.js: offered, Show me, lowered, Skip; its Calm and Reduce Motion stills):
   - act 1, c. 1700: the wall as it is, its date at the top and its line;
   - act 2, the earthquake (world/wall-scene.js draws it);
   - act 3, the rebuilding: on the palace's front (its region patch), the Praça do Comércio's arcades rise tile by tile along the grid,
     a tinted repaint (the code twin) or a picture record in its place; the rebuilding line as it begins;
   - act 4, today: today's river front crossfades in over the same region (a photo with its credit; its code twin the square's colours).
   The top bar shows the act's date and its label (Reconstruction, with the AI mark for an AI repaint; the photo's credit for today).
   Then the time slider (a continuous control, the kind's: c. 1700 → 1755 → 1758 → today), the region following it; Done, or a quiet
   while, and the tour goes on. Skip leaves the slider out. Unity: the WallScene Timeline's act tracks (region quads with a grid-reveal
   Shader Graph, a crossfade track), the slider a UI Toolkit Slider driving the same material blend (WallSceneActs, ActsRule,
   TimeSliderRule PROPOSED). */
["ws_act_1700","ws_act_today","ws_slider_line","ws_stop_1700","ws_stop_1755","ws_stop_1758","ws_stop_today","ws_slider_aria","ws_slider_done"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the acts' code colours (a tinted repaint): the new stone of 1758, today's ochre and its white trim, the arches' shade */
var ACT_ART={stone:[232,218,190],ochre:[238,196,98],trim:[250,246,236],shade:[96,76,56],sky:[196,216,234]};
var ACT_LOOKS={stone:"sepia(0.55) saturate(1.25) brightness(1.08)",today:"saturate(0.35) sepia(0.35) brightness(1.14) contrast(1.04)"};
/* the acts' region on the wall: the told place's front (its part palace_front), with a margin of 3 cm; else the scene's region */
function waBox(s){var p=placeById(s.sc.place),q=p&&(p.world.parts||[]).filter(function(x){return x.key==="palace_front"})[0],m=3*D.wall.plane.pxcm;
  if(q&&q.box)return{x0:q.box.x0-m,y0:q.box.y0-m,x1:q.box.x1+m,y1:q.box.y1+m};return wsScope({sc:s.sc,plan:{scope:"region"}})}
/* an act's file (a picture record) and the rung it plays now: the file, else its code twin */
function waRung(sc,key){var a=actOf(sc,key),rec=a&&a.media?mediaRec(a.media):null,g=mediaRung(rec,{tier:LAB.deviceTier});if(!rec)g.why="its code patch (no file picked)";return{act:a,rec:rec,rung:g.rung,why:g.why}}

/* ----- the run: each act's start ----- */
on("scene.acts",function(s,t){var p=s.plan,k=actAt(p,t);if(k<0)return;var a=p.acts[k];
  if(k!==s.actI){s.actI=k;s.actsSeen=(s.actsSeen||[]).concat([a.key]);wsLog(s,"act",a.key);wsTop(true);
    if(a.key==="rebuild")wsRebuildStart(s);else if(a.line)s.actLine=a.line}
  // an act's line, once the guide is free
  if(s.actLine&&!s.saying&&s.phase==="play"){var w=s.actLine;s.actLine="";wsSay(s,[TXT(w)])}});
/* the top bar: the act's date (the slider's stop) and its label */
on("ws.topLabel",function(s){if(!s||!s.plan||!s.plan.acts)return;var key=s.phase==="slider"?ACT_RULES.stops[timeStop(s.v)]:(s.plan.acts[Math.max(0,actAt(s.plan,s.t))]||{}).key;if(!key)return;return waLabel(s,key)});
function waLabel(s,key){var a=actOf(s.sc,key);if(!a)return"";var yr='<span class="wa-year">'+esc(TXT(a.stop))+'</span>',g=a.region?waRung(s.sc,key):null,rec=g&&g.rung==="file"?g.rec:a.record?mediaRec("media:"+a.record):null;if(!rec)return yr;
  var lb=mediaLabel(rec);if(lb==="none")return yr+'<span class="wa-credit">'+esc(L(rec.credit))+'</span>';return yr+compHtml("recon",{id:rec.id,ai:/-ai$/.test(lb)})}
/* the label the act shows (the tests and the Editor): its words */
function waLabelWords(sc,key){var a=actOf(sc,key);if(!a)return"";var g=a.region?waRung(sc,key):null,rec=g&&g.rung==="file"?g.rec:a.record?mediaRec("media:"+a.record):null;if(!rec)return TXT(a.stop);
  var lb=mediaLabel(rec);return lb==="none"?L(rec.credit):TXT("recon_label")+(/-ai$/.test(lb)?" · "+TXT("recon_ai"):"")}

/* ----- the drawing: the acts' patches over the region, on the wall's canvas under the places (after the earthquake's own layers) ----- */
/* the grid's cells over the box, from the ground up (each row left to right): the order the arcades rise in, half a tile a cell */
function waCells(B){var Gr=wsGrid(),g=Gr.g/2,out=[];for(var y=wsFloor(B.y1-0.01,Gr.oy,g);y+g>B.y0;y-=g)for(var x=wsFloor(B.x0,Gr.ox,g);x<B.x1;x+=g)out.push({x0:Math.max(B.x0,x),y0:Math.max(B.y0,y),x1:Math.min(B.x1,x+g),y1:Math.min(B.y1,y+g)});return out}
/* the region's patch of an act at k (0..1 its reveal), its look: "stone" (1758) or "today" */
function waPatch(x,s,B,k,look){var cells=waCells(B),n=Math.ceil(k*cells.length);if(n<=0)return;x.save();x.beginPath();cells.slice(0,n).forEach(function(c){x.rect(c.x0,c.y0,c.x1-c.x0,c.y1-c.y0)});x.clip();
  var key=look==="today"?"today":"rebuild",g=waRung(s.sc,key);s.actRung=s.actRung||{};s.actRung[key]={rung:g.rung,why:g.why,rec:g.rec?g.rec.id:""};
  if(g.rung==="file"&&g.rec){var I=whImg(g.rec.file),b=g.rec.fits&&g.rec.fits.box;if(I.ok&&b){x.drawImage(I.im,b[0],b[1],b[2]-b[0],b[3]-b[1]);x.restore();return}}
  wsPic(x,B,0,0,ACT_LOOKS[look]);waArcades(x,B,look);x.restore()}
/* the code's arcades: the square's front where the palace stood, its ground-floor arches and the windows above, multiplied into the
   tiles (the glaze shows through); today's in ochre with its white trim under a clear sky */
function waArcades(x,B,look){var W=B.x1-B.x0,H=B.y1-B.y0,f={x0:B.x0+W*0.03,x1:B.x1-W*0.03,y1:B.y1-H*0.1,y0:B.y1-H*0.1-H*0.5},fw=f.x1-f.x0,fh=f.y1-f.y0,today=look==="today",
    face=today?ACT_ART.ochre:ACT_ART.stone,n=Math.max(6,Math.round(fw/(wsGrid().g*0.42))),aw=fw/n;
  x.save();x.globalCompositeOperation="multiply";if(today){x.fillStyle=c32(ACT_ART.sky,0.7);x.fillRect(B.x0,B.y0,W,f.y0-B.y0)}
  x.fillStyle=c32(face,0.92);x.fillRect(f.x0,f.y0,fw,fh);
  // the arcade: each bay a round-headed opening in shade; above, a window a bay on two floors
  x.fillStyle=c32(ACT_ART.shade,0.85);for(var i=0;i<n;i++){var cx=f.x0+aw*(i+0.5),ow=aw*0.56,top=f.y1-fh*0.42;x.beginPath();x.moveTo(cx-ow/2,f.y1);x.lineTo(cx-ow/2,top+ow/2);x.arc(cx,top+ow/2,ow/2,Math.PI,0);x.lineTo(cx+ow/2,f.y1);x.closePath();x.fill();
    [0.3,0.12].forEach(function(r){x.fillRect(cx-aw*0.16,f.y0+fh*r,aw*0.32,fh*0.11)})}
  x.restore();
  // the cornice and the floors' lines (today: the white trim)
  x.save();x.strokeStyle=c32(today?ACT_ART.trim:ACT_ART.shade,today?0.9:0.5);x.lineWidth=0.5*D.wall.plane.pxcm;[f.y0,f.y0+fh*0.5,f.y1-fh*0.45].forEach(function(y){x.beginPath();x.moveTo(f.x0,y);x.lineTo(f.x1,y);x.stroke()});x.restore()}
/* one stop of the slider (or a still) over the region at alpha a: c. 1700 nothing, 1755 the ash still, 1758 the arcades, today today's */
function waStop(e,s,B,key,a){if(a<=0.01||key==="c1700")return;if(key==="quake"){wsStillDraw(e,s,B,"ash",a);return}wsLayer(e,"wa_"+key,function(x){waPatch(x,s,B,1,key==="today"?"today":"stone")},B,a)}
on("world.drawUnder",function(e){var s=G.scene;if(!s||s.sc.kind||!s.plan||!s.plan.acts||s.phase==="offer")return;var p=s.plan,B=waBox(s),t=s.t;WORLD.busy=true;s.pxu=e.sc;s.actK={};
  if(s.phase==="slider"){var tv=timeAt(s.v);waStop(e,s,B,tv.a,1-tv.k);waStop(e,s,B,tv.b,tv.k);s.actK={a:tv.a,b:tv.b,k:tv.k};return}
  // Calm and Reduce Motion: the acts' stills (the arcades, today) cross-faded; the earthquake's own are wall-scene's
  if(p.form!=="full"){var St=sceneStillAt(p,Math.min(t,p.len_s-0.001));if(!St)return;var nx=p.stills[St.i+1],m={arcades:"stone",today:"today"};
    if(m[St.key])wsLayer(e,"wa_st"+St.i,function(x){waPatch(x,s,B,1,m[St.key])},B,1-St.next);if(St.next>0&&nx&&m[nx.key])wsLayer(e,"wa_st"+(St.i+1),function(x){waPatch(x,s,B,1,m[nx.key])},B,St.next);s.actK.still=St.key;return}
  var k3=actK(p,"rebuild",t),k4=actK(p,"today",t);s.actK.rebuild=k3;s.actK.today=k4;s.actKSeen=s.actKSeen||{};s.actKSeen.rebuild=Math.max(s.actKSeen.rebuild||0,k3);s.actKSeen.today=Math.max(s.actKSeen.today||0,k4);
  if(k3>0&&k4<1)wsLayer(e,"wa_rebuild",function(x){waPatch(x,s,B,k3,"stone")},B,1);if(k4>0)wsLayer(e,"wa_today",function(x){waPatch(x,s,B,1,"today")},B,k4)});

/* ----- the time slider after the scene (the kind's control: code) ----- */
on("scene.after",function(s){if(!s.plan||!s.plan.acts||s.skipped||s.sc.slider===false)return;s.phase="slider";s.v=ACT_RULES.stops.length-1;s.slid={from:s.v,stops:[timeStop(s.v)],moves:0};s.lastTouch=performance.now();wsLog(s,"slider");
  wsTop(true);waSlider(s);wsSay(s,[TXT("ws_slider_line")]);worldKick();
  var iv=setInterval(function(){if(G.scene!==s||s.phase!=="slider"){clearInterval(iv);return}if(performance.now()-s.lastTouch>ACT_RULES.slider_idle_s*1000&&!s.saying){clearInterval(iv);wsLog(s,"slider idle");sceneEnd("its end")}},500);return true});
/* the slider: the shared Slider component (its four stops as ticks), Done beside it; dragged on its track, or its arrow keys */
function waSlider(s){var el=ph.querySelector(".wa-slider");if(!el){el=document.createElement("div");el.className="wa-slider";ph.appendChild(el)}var n=ACT_RULES.stops.length-1,i=timeStop(s.v),word=function(k){return TXT(actOf(s.sc,k).stop)};
  el.innerHTML=compHtml("slider",{v:s.v/n,label:TXT("ws_slider_aria"),valueText:word(ACT_RULES.stops[i]),ticks:ACT_RULES.stops.map(function(k,j){return{at:j/n,label:word(k)}}),aria:{min:0,max:n,now:Math.round(s.v*100)/100,text:word(ACT_RULES.stops[i])},attrs:' data-wa="v"'})+
    compHtml("chip",{label:TXT("ws_slider_done"),attrs:' data-wa="done"'});el.style.top=(wtTopBand()+48)+"px"}
function waSet(s,v,why){s.v=Math.max(0,Math.min(ACT_RULES.stops.length-1,Math.round((+v||0)*100)/100));s.lastTouch=performance.now();s.slid.moves++;var i=timeStop(s.v);if(s.slid.stops[s.slid.stops.length-1]!==i)s.slid.stops.push(i);s.slid.min=Math.min(s.slid.min==null?9:s.slid.min,s.v);
  waSlider(s);wsTop(true);worldKick()}
/* the track follows the pointer from its press (Unity: the Slider's PointerMove) */
ph.addEventListener("pointerdown",function(e){var t=e.target.closest&&e.target.closest('[data-wa="v"]'),s=G.scene;if(!t||!s||s.phase!=="slider")return;e.preventDefault();e.stopPropagation();
  var n=ACT_RULES.stops.length-1,put=function(x){var r=ph.querySelector('.wa-slider [data-wa="v"]').getBoundingClientRect();waSet(s,Math.max(0,Math.min(1,(x-r.left)/r.width))*n,"drag")};put(e.clientX);
  var mv=function(ev){put(ev.clientX)},up=function(){document.removeEventListener("pointermove",mv);document.removeEventListener("pointerup",up)};document.addEventListener("pointermove",mv);document.addEventListener("pointerup",up)},true);
ph.addEventListener("keydown",function(e){var t=e.target.closest&&e.target.closest('[data-wa="v"]'),s=G.scene;if(!t||!s||s.phase!=="slider")return;var d={ArrowLeft:-0.1,ArrowDown:-0.1,ArrowRight:0.1,ArrowUp:0.1,Home:-9,End:9}[e.key];if(d==null)return;e.preventDefault();e.stopPropagation();
  waSet(s,s.v+d,"key");var k=ph.querySelector('.wa-slider [data-wa="v"]');if(k)k.focus()},true);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-wa="done"]');if(!t||!G.scene||G.scene.phase!=="slider")return;e.stopPropagation();e.preventDefault();feedback("tap");wsLog(G.scene,"slider done");sceneEnd("its end")},true);
on("scene.end",function(s){var el=ph.querySelector(".wa-slider");if(el)el.remove();if(!s.plan||!s.plan.acts||!G.sceneLast)return;
  G.sceneLast.acts={seen:s.actsSeen||[],plan:s.plan.acts.map(function(a){return a.key+" "+a.t0+"-"+a.t1}),dropped:s.plan.actsDropped,k:s.actKSeen||{},rung:s.actRung||{},slider:s.slid||null,v:s.v}});

/* ----- the voice registry: each act's line, the slider's, each audience ----- */
on("voice.lines",function(V){(D.wall.scenes||[]).forEach(function(sc){if(!sc.acts)return;var nm=sc.name;V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
  sc.acts.forEach(function(x){if(x.line&&x.key!=="rebuild")V.add("world/wall-acts","Scene · "+nm+" · "+L(x.name)+who,V.tx(x.line))});V.add("world/wall-acts","Scene · "+nm+" · the time slider"+who,V.tx("ws_slider_line"))})})});

/* ----- Editor: Places › The wall › On the wall › the scene's Acts, in place (its rows inside the scene's foldout) ----- */
var WA_LEN={quick:"Quick",classic:"Normal",deep:"Deep"};
on("wsc.rows",function(h,sc,b){if(!sc.acts)return h;var pl=wsPlan(sc);
  return h+rowRo("Acts · for this visit",(pl.acts||[]).map(function(a){return L(actOf(sc,a.key).name)+" "+Math.round(a.t0)+"-"+Math.round(a.t1)+" s"}).join(" · ")+((pl.actsDropped||[]).length?". Left out: "+pl.actsDropped.map(function(d){return d.key+" ("+d.why+")"}).join("; "):""),
      "E3, the city through time: the earthquake's acts in one scene, on the palace's region first. Quick plays acts 1-3 in "+ACT_RULES.quick_s+" s (act 3 takes what is left); Calm and Reduce Motion one still an act.")+
    sc.acts.map(function(a,j){var ab=b+".acts."+j,lens=a.quake?"":SCENE_LENGTHS.map(function(k){return row("Act "+(j+1)+" · "+WA_LEN[k],pslider(ab+".at."+k,0,40,1),"Its seconds on a "+k+" visit (0: left out; the scene's acts keep their order; Quick's act 3 takes what is left of "+ACT_RULES.quick_s+" s).")}).join(""),
        rec=a.region?row("Act "+(j+1)+" plays",psel(ab+".media",[["",a.key==="today"?"The code's patch (today's colours)":"The code's patch (the arcades rising, a tinted repaint)"]].concat(D.media.filter(function(r){return r.kind==="picture"&&(a.key==="today"?r.role==="keyframe"||r.role==="photo":r.role==="repaint")}).map(function(r){return["media:"+r.id,r.name+" · "+mediaWord(MEDIA_REVIEW,r.review)]}))),
          "Its file: a picture record over the region (an engraving recoloured, an AI repaint, a photo of today), revealed along the tile grid; none plays the code's patch. Make media's sources start library first (Code look · Stock · Upload · Blender · Capture · Generate).")+
          rowRo("Act "+(j+1)+" · its label",waLabelWords(sc,a.key)+" · "+waRung(sc,a.key).why,"The label shown at the top while it plays, computed from its record (Reconstruction, with the AI mark when AI made it; a photo's credit); a tap opens How we know."):"";
      return rowRo("Act "+(j+1)+" · "+L(a.name),"Full: "+a.full+". Fun: "+a.fun+". Calm: "+a.calm+". Reduce Motion: "+a.reduced+". Still: "+a.still+".","Its forms, declared (the build checks each act has them: tools/effects_check.js).")+lens+
        (a.line&&a.key!=="rebuild"?row("Act "+(j+1)+" · its line",mpTx(a.line,true),"Said as the act begins (Fun's and Expert's versions with the scope bar)."):"")+rec}).join("")+
    rowRo("The time slider","After the scene: "+ACT_RULES.stops.map(function(k){return TXT(actOf(sc,k).stop)}).join(" → ")+", continuous; Done, or "+ACT_RULES.slider_idle_s+" s untouched, and the tour goes on; Skip leaves it out",
      "The kind's control (code, 6.3's rule: a continuous control is code): the visitor slides through the years and the region follows. Unity: a UI Toolkit Slider driving the acts' material blend.")});
rowDemos(function(key){if(/^D\.wall\.scenes\.\d+\.acts\./.test(key)||/^tx:ws_(act|slider|stop)_/.test(key))return{wall:true,wait:0,act:wsDemo,ring:".wt-ball|.wtour"}});
