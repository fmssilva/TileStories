/* The wall comes alive, tested in the prototype (round P10.8; study _4.5 E2, E4 b, E5; Lab only): the console's scenes press what the
   developer presses. wl_show plays A tour of the wall to its end at Normal and takes the show offered as its finale (Show me, the parts
   in order, Skip, the end line), then Quick's from the ✦ menu; wl_calm plays it from the ✦ menu at Calm (the four stills) and under
   Reduce Motion; wl_glow plays Dusk (one by one, then Calm all at once); wl_walk walks the phone along the wall (the sections' sounds
   crossfading, the caption, Sounds Off in Settings silent). */
var WMSC={};
/* round P10.9: the visit's way to watch the show kept as the film (its offer: Show me / Not now; the ✦ menu plays at once) */
function wmsSetup(){twSetup();WMSC.k={len:P.profile.length,aud:P.profile.audience,cap:P.guide.captions,snd:P.vis.sounds,pace:JSON.stringify(sgMem().pace||{}),way:sgMem().showWay};sgMem().pace={};sgMem().showWay="film";P.profile.audience="expert";P.profile.length="classic";emit("profileChanged","audience");setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false)}
function wmsPut(r){var k=WMSC.k||{};if(G.scene)sceneEnd("aborted");if(ui.route)rtEndRoute("the scene");gbMenu(false);setOverlay("settings",false);twMotion("");P.profile.length=k.len||"classic";P.guide.captions=k.cap;P.vis.sounds=k.snd!==false;
  if(k.pace)sgMem().pace=JSON.parse(k.pace);sgMem().showWay=k.way||"";if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}WMSC.k=null;return twPut(r)}
/* a moment started from the ✦ menu with real taps (its row); the scene's speed for a test of its whole length */
function wmsMenu(id){gbMenu(true);return gsWait(300).then(function(){var b=ph.querySelector('[data-gbgo="mo:'+id+'"]');if(!b)return false;gsTouch(b);return twUntil(function(){return G.scene&&G.scene.sc.moment===id&&G.scene.phase==="play"},4000)})}
AGSCENES.push({id:"wl_show",where:"wall",label:"The wall comes alive · A tour of the wall at Normal reaches its end: the show offered with its length; Show me; its parts in order; Skip; the end line; Quick's is 45 s",
  q:T("nothing: starts A tour of the wall at Normal, plays its last stop to its end, presses Show me, then Skip; then at Quick opens the ✦ menu and presses The wall comes alive",
    "nada: começa Uma volta à parede em Normal, toca a última paragem até ao fim, carrega em Mostra-me e depois em Saltar; depois em Rápida abre o menu ✦ e carrega em A parede ganha vida"),
  expect:T("At the tour's end Azu offers the show with its length (\"About 75 seconds\"), Show me and Not now in the balloon (the visit's way kept: the film). Show me: the ships, the bells left to right, the square, the carriage, the birds and the palace in light fire in that order, the rest of the wall still; Skip ends it with the painters' line, then What next?. At Quick the show is 45 s.",
    "No fim da visita o Azu oferece o espetáculo com a sua duração (\"Cerca de 75 segundos\"), Mostre-me e Agora não no balão (a forma de ver guardada: o filme). Mostre-me: os barcos, os sinos da esquerda para a direita, o largo, a carruagem, as aves e o paço à luz disparam por essa ordem, o resto da parede quieto; Saltar acaba-o com a frase dos pintores e depois O que se segue?. Em Rápida o espetáculo tem 45 s."),
  setup:function(){wmsSetup()},
  act:function(){var d={},bad=function(why){return wmsPut([false,why,d])};
    rtStart("wall_tour",{why:"the scene",from:"start",pose:true});return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},15000).then(function(ok){if(!ok)return bad("the wall tour did not start");
      // the scene's setup: the other stops already seen (the route's own skip, as Skip on each would), so the stop playing is the last
      var R=ui.route,cur=R.stops[R.i].place;R.stops.forEach(function(s){if(s.place!==cur)R.state=routeReduce(R.state,{type:"skip",id:s.place,how:"seen"},rtCtx(R,rtHere()))});d.stop=cur;
      rtsEnd();return twUntil(function(){return G.scene&&G.scene.sc.kind==="show"&&G.scene.phase==="offer"&&G.scene.at},40000)/* 40 s: since Stories 80 % the tour's end plays the weave's callback (about 10 s) before the show's offer and its line */}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("the tour's end offered no show ("+(ui.route&&ui.route.showWhy||"the route ended")+")");var s=G.scene;d.said=Object.keys(s.said);d.chips=[].map.call(ph.querySelectorAll('[data-ws="show"],[data-ws="tell"]'),function(x){return x.dataset.ws});
      if(!d.said.some(function(t){return/About 75 seconds/.test(t)}))return bad("the offer did not say its length ("+d.said.join(" | ")+")");if(d.chips.join()!=="show,tell")return bad("the balloon has no Show me and Not now ("+d.chips+")");
      gsTap('[data-ws="show"]');return twUntil(function(){return G.scene&&G.scene.phase==="play"},3000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Show me did not play the show");
      G.scene.speed=6;return twUntil(function(){return G.scene&&G.scene.fired&&G.scene.fired.length>=6},20000)}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;if(!r||!s)return bad("the show's parts did not fire");
      d.fired=s.fired.map(function(f){return f.use});d.plan=s.plan.parts.map(function(p){return p.use});d.on=lifeNow().filter(function(x){return x.on&&x.env>0}).map(function(x){return x.id});d.paused=lifeNow().filter(function(x){return!x.on&&/the moment/.test(x.paused)}).length;
      if(d.fired.join()!==d.plan.slice(0,d.fired.length).join())return bad("the parts did not fire in the plan's order ("+d.fired.join()+" vs "+d.plan.join()+")");
      if(!d.on.some(function(id){return d.fired.indexOf(id)>=0})||d.on.some(function(id){return d.plan.indexOf(id)<0}))return bad("the fired uses do not play alone ("+d.on.join()+")");if(!d.paused)return bad("the rest of the wall's life did not wait");
      d.top=!!ph.querySelector('.ws-top [data-ws="skip"]');if(!d.top)return bad("no Skip at the top");gsTap('.ws-top [data-ws="skip"]');return twUntil(function(){return!G.scene&&G.sceneLast&&G.sceneLast.kind==="show"},20000)}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("Skip did not end the show");d.last={skipped:G.sceneLast.skipped,said:G.sceneLast.said};if(!d.last.skipped||!d.last.said.some(function(t){return/workshop around 1700/.test(t)}))return bad("the show's end did not say the painters' line ("+d.last.said.join(" | ")+")");
      return twUntil(function(){return!ui.route&&ui.wt&&ui.wt.end},15000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("What next? did not follow the show");d.pace=JSON.parse(JSON.stringify(sgMem().pace));
      if(d.pace.shows!==1||d.pace.lastBigKind!=="show")return bad("the pace did not record the show ("+JSON.stringify(d.pace)+")");
      if(G.on)stopTour();wtEnd();P.profile.length="quick";emit("profileChanged","length");goScreen("main",{stop:"closed"});renderPhone(false);return wmsMenu("alive")}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("the ✦ menu did not play the show");d.quick=G.scene.plan.len_s;d.qlast=G.scene.plan.parts[G.scene.plan.parts.length-1].t0;if(d.quick!==45||!(d.qlast<45))return bad("Quick's show is not 45 s ("+d.quick+", the last part at "+d.qlast+")");
      return wmsPut([true,"the tour's end ("+d.stop+") offered “"+d.said[d.said.length-1]+"”; Show me fired "+d.fired.join(", ")+" (the plan's order), the rest waiting ("+d.paused+" uses); Skip: “"+d.last.said[d.last.said.length-1].slice(0,60)+"…”, then What next?; Quick's from the ✦ menu "+d.quick+" s",d])})}});
AGSCENES.push({id:"wl_calm",where:"wall",label:"The wall comes alive · Calm: its four stills cross-fading (each its uses still under a warm light); Reduce Motion: the stills, cut",
  q:T("nothing: sets the motion level to Calm, opens the ✦ menu and presses The wall comes alive; then Reduce Motion, the same",
    "nada: põe o nível de movimento em Calma, abre o menu ✦ e carrega em A parede ganha vida; depois Reduzir movimento, o mesmo"),
  expect:T("Calm: four stills (the river, the bells, the square, the palace in light), each one's uses standing still under a warm light, one cross-fading into the next. Reduce Motion: the same stills with cuts or short fades, nothing moving.",
    "Calma: quatro imagens paradas (o rio, os sinos, o largo, o paço à luz), cada uma com os seus usos parados sob uma luz quente, uma a dissolver-se na seguinte. Reduzir movimento: as mesmas imagens, com cortes ou fades curtos, nada a mexer."),
  setup:function(){wmsSetup()},
  act:function(){var d={keys:[],cross:0},bad=function(why){return wmsPut([false,why,d])};twMotion("calm");
    return wmsMenu("alive").then(function(r){if(!r)return bad("the ✦ menu did not play the show");var s=G.scene;d.form=s.plan.form;d.stills=s.plan.stills.map(function(x){return x.key});d.fade=s.plan.fade_s;
      if(d.form!=="calm"||d.stills.join()!=="river,bells,square,light"||d.fade!==1.5)return bad("Calm's plan is not the four stills cross-faded ("+d.form+", "+d.stills+", "+d.fade+")");s.speed=8;
      var watch=setInterval(function(){var q=G.scene&&G.scene.stillK;if(!q)return;if(d.keys.indexOf(q.key)<0)d.keys.push(q.key);if(q.next>0&&q.next<1)d.cross++;var f=LIFE.show&&LIFE.show.fire;if(f)Object.keys(f).forEach(function(id){if(f[id].still)d.stillUses=(d.stillUses||{}),d.stillUses[id]=1})},50);
      return twUntil(function(){return d.keys.length>=3},20000).then(function(ok){clearInterval(watch);return ok})}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("the stills did not follow one another ("+d.keys.join()+")");if(!d.cross)return bad("no cross-fade was drawn between two stills");if(!d.stillUses||!d.stillUses.rp2||!d.stillUses.tw3)return bad("the stills' uses were not their still frames ("+Object.keys(d.stillUses||{})+")");
      sceneEnd("aborted");twMotion("reduced");return wmsMenu("alive")}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("the show did not play under Reduce Motion");var p=G.scene.plan;d.rm={form:p.form,n:p.stills.length,fade:p.fade_s};
      if(p.form!=="reduced"||p.stills.length!==4||p.fade_s>0.2)return bad("Reduce Motion's plan is not the stills with cuts or 0.2 s fades ("+JSON.stringify(d.rm)+")");
      return gsWait(500).then(function(){d.rmKey=G.scene&&G.scene.stillK&&G.scene.stillK.key;return wmsPut(d.rmKey==="river"?[true,"Calm: "+d.keys.join(" → ")+" ("+d.cross+" cross-fade frames, the uses' still frames: "+Object.keys(d.stillUses).join(", ")+"); Reduce Motion: "+d.rm.n+" stills, a "+d.rm.fade+" s fade, the river first",d]:[false,"Reduce Motion did not show its first still",d])})})}});
AGSCENES.push({id:"wl_glow",where:"wall",label:"Dusk · the windows glow one by one from the left under a warm grade; Calm: all at once",
  q:T("nothing: opens the ✦ menu and presses Dusk; then sets the motion level to Calm and presses Dusk again",
    "nada: abre o menu ✦ e carrega em Ao cair da tarde; depois põe o nível de movimento em Calma e carrega outra vez"),
  expect:T("The wall turns warm and every window and door lights in turn from the left, never faster than about two a second, nothing darkened. At Calm they all light together, slowly, with no flicker.",
    "A parede aquece e cada janela e porta acende-se à vez a partir da esquerda, nunca mais depressa do que cerca de duas por segundo, nada escurecido. Em Calma acendem-se todas juntas, devagar, sem cintilar."),
  setup:function(){wmsSetup()},
  act:function(){var d={},bad=function(why){return wmsPut([false,why,d])};
    return wmsMenu("dusk").then(function(r){if(!r)return bad("the ✦ menu did not start Dusk");return twUntil(function(){return G.scene&&G.scene.fired&&G.scene.fired.length>=4},8000)}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;if(!r||!s)return bad("the windows did not light");
      var W={};wmWindows().forEach(function(w){W[w.id]=w.x});d.order=s.fired.map(function(f){return f.use});d.ts=s.fired.map(function(f){return f.t});d.grade=s.gradeK;
      var xs=d.order.map(function(id){return W[id]});if(xs.some(function(x,i){return i&&x<xs[i-1]}))return bad("the windows did not light from the left ("+d.order.join()+")");
      if(d.ts.some(function(t,i){return i&&t-d.ts[i-1]<1/3-0.05}))return bad("two windows lit closer than a third of a second ("+d.ts.join()+")");if(!(d.grade>0))return bad("no warm grade over the wall");
      sceneEnd("aborted");twMotion("calm");return wmsMenu("dusk")}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Dusk did not start at Calm");return gsWait(2200)}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;
      d.calm={n:Object.keys(s.lit||{}).length,vals:Object.keys(s.lit||{}).map(function(k){return s.lit[k]}),all:wmWindows().length};
      if(d.calm.n!==d.calm.all||d.calm.vals.some(function(v){return v!==d.calm.vals[0]}))return bad("at Calm the windows did not light together ("+JSON.stringify(d.calm)+")");
      return wmsPut([true,"Dusk: "+d.order.length+"+ windows from the left ("+d.order.slice(0,4).join(", ")+"…) at "+d.ts.slice(0,4).join(", ")+" s, the grade "+d.grade+"; Calm: all "+d.calm.n+" together",d])})}});
AGSCENES.push({id:"wl_walk",where:"wall",label:"The sound walk · the phone walks along the wall: a section's sound alone in its middle, crossfading at its edge, its caption shown; Sounds Off in Settings is silent",
  q:T("nothing: turns the captions on and the sound up, turns the phone to the middle of a section with a sound, then to its edge; then turns Sounds off in Settings › Sound and motion",
    "nada: liga as legendas e o som, vira o telemóvel para o meio de uma secção com som, depois para a sua beira; depois desliga Sons em Definições › Som e movimento"),
  expect:T("In the section's middle its sound plays alone and the caption names it (\"[church bells]\"); at its edge its share is half and its sound a little quieter, the next section's coming in; with Sounds off nothing plays and no caption shows.",
    "No meio da secção o seu som toca sozinho e a legenda nomeia-o (\"[sinos de igreja]\"); na beira a sua parte é metade e o som um pouco mais baixo, entrando o da secção seguinte; com Sons desligado nada toca e não aparece legenda."),
  setup:function(){wmsSetup();P.guide.mute=false;P.guide.captions=true;P.vis.sounds=true},
  act:function(){var d={},bad=function(why){return wmsPut([false,why,d])},secs=wallSections(),k=-1;
    for(var i=1;i<secs.length;i++)if((secs[i].z.sound||{}).clip){k=i;break}if(k<0)return Promise.resolve(bad("no section with a sound after the first"));var S2=secs[k],pl=D.wall.plane;d.sec=S2.id;
    var look=function(x){mainLookAt(x/pl.w,0.5);renderPhone(false);return gsWait(700).then(function(){return soundWalkNow()})};
    return look((S2.x0+S2.x1)/2).then(function(n){d.mid=n;if(!n||n.why)return bad("the walk is silent in the middle ("+(n&&n.why)+")");
      if(!(n.w[S2.id]>0.95)||!(n.g[S2.id]>0)||n.playing.indexOf(S2.id)<0)return bad("the section's sound does not play alone in its middle ("+JSON.stringify(n.w)+")");
      d.cap=(ph.querySelector(".sw-cap")||{}).textContent||"";if(d.cap!==L(S2.z.sound.cap))return bad("the caption does not name the sound ("+d.cap+")");
      return look(S2.x0)}).then(function(r){if(Array.isArray(r))return r;var n=r;d.edge=n;var sh=n.w[S2.id],prev=n.w[secs[k-1].id];
      if(Math.abs(sh-0.5)>0.08||Math.abs(prev-0.5)>0.08)return bad("at the edge the two sections do not share the sound ("+JSON.stringify(n.w)+")");
      if(!(n.g[S2.id]<d.mid.g[S2.id])||Math.abs(n.g[S2.id]/d.mid.g[S2.id]-Math.sqrt(sh))>0.05)return bad("at the edge its sound is not the equal-power share ("+n.g[S2.id]+" of "+d.mid.g[S2.id]+")");
      return look((S2.x0+S2.x1)/2)}).then(function(r){if(Array.isArray(r))return r;setOverlay("settings",true);renderPhone(false);return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;
      var sw=ph.querySelector('.vsounds [data-vis]');if(!sw)return bad("no Sounds switch in Settings");gsTouch(sw);return gsWait(300).then(function(){setOverlay("settings",false);renderPhone(false);return gsWait(600)})}).then(function(r){if(Array.isArray(r))return r;
      var n=soundWalkNow();d.off={vis:P.vis.sounds,why:n.why,playing:n.playing,cap:!!ph.querySelector(".sw-cap")};
      if(P.vis.sounds!==false||n.playing.length||d.off.cap||!/Sounds is Off/.test(n.why))return bad("Sounds Off did not silence the walk ("+JSON.stringify(d.off)+")");
      return wmsPut([true,S2.id+": its middle "+JSON.stringify(d.mid.w[S2.id])+" share, gain "+d.mid.g[S2.id]+", the caption “"+d.cap+"”; its edge "+d.edge.w[S2.id]+" / "+d.edge.w[secs[k-1].id]+", gain "+d.edge.g[S2.id]+"; Sounds Off (a real tap in Settings): silent, no caption",d])})}});
