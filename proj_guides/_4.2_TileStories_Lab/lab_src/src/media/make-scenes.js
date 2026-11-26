/* Lab only: Make media's and the wall hosts' scenes in Ask Azu's console (round P9.3, calls 114-115; memory "tests run in the prototype,
   by hand"): each puts the prototype where the developer would be, presses what they would press, and checks what shows.
   mm_make (a use -> a quote -> a job card), mm_review (the takes on the wall -> side by side -> approve -> the label), mm_video (the Living
   panel with its fixture, down the ladder), mm_layers (the depth layers' parallax, flat under Reduce Motion), mm_glb (a GLB with its clip
   on the scene's fall track), mm_sound (a sound on a region through its HRTF panner). Each puts back what it changed. */
var MMSC={};
function mmPlace(){return placeById("ribeira_palace")}
function mmUse(id){return(mmPlace().world.onWall||[]).filter(function(u){return u.id===id})[0]}
function mmSetup(){WH.side=null;MMSC.keep={D:JSON.stringify(D),mk:ui.mk,job:ui.mkJob,rv:ui.mkReview,mute:P.guide.mute,snd:P.vis.sounds,life:P.prefs.life,tier:LAB.deviceTier,flowAt:WH.flowAt};
  if(G.on)stopTour();if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("a media scene")}P.prefs.life=true;if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});camTurn(0,0,0);renderPhone(false)}
/* everything back as it was: the author's data (one copy), the review, the visitor's switches */
function mmPut(r){var k=MMSC.keep||{};if(k.D)undoPut(D,JSON.parse(k.D));ui.mk=k.mk||null;ui.mkJob=k.job||"";ui.mkReview=k.rv||null;if(k.mute!=null)P.guide.mute=k.mute;P.vis.sounds=k.snd;P.prefs.life=k.life;LAB.deviceTier=k.tier==null?2:k.tier;WH.flowAt=k.flowAt;
  if(typeof twMotion==="function")twMotion("");camTurn(0,0,0);MMSC.keep=null;renderAll(false);return r}
function mmUntil(cond,ms){return twUntil(cond,ms||20000)}
/* the phone framed on a wall box (its middle at the screen's middle) */
function mmFrame(b,z){ui.camZoom=z;var g=camGeom(),pl=D.wall.plane;ui.camX=Math.max(0,Math.min(1,(g.W/2-(b[0]+b[2])/2/pl.w*g.dw)/(g.W-g.dw)));ui.camY=Math.max(0,Math.min(1,(g.H/2-(b[1]+b[3])/2/pl.h*g.dh)/(g.H-g.dh)));camPaint();renderPhone(false);worldKick()}
/* the Editor at a use's foldout (Places › the palace › 3.3.5) */
function mmUseRows(id){ui.tab="places";ui.level=9;ui.op={};ui.op["pl:onwall"]=true;ui.op["pw:"+id]=true;renderEditor();return ed.querySelector('[data-fo="pw:'+id+'"]')}
function mmPress(sel){var e=ed.querySelector(sel);if(!e)return false;e.scrollIntoView({block:"center"});gsTouch(e);return true}
/* the region's pixels on the wall canvas (a sum of the box's colours: two draws differ when it changes) */
function mmPix(b){var c=document.getElementById("world");if(!c)return 0;var e=WORLD.env||worldEnv(),a=worldToScreen(b[0],b[1]),z=worldToScreen(b[2],b[3]),q=c.width/ph.offsetWidth,x0=Math.max(0,Math.round(a.x*q)),y0=Math.max(0,Math.round(a.y*q)),w=Math.max(1,Math.min(c.width-x0,Math.round((z.x-a.x)*q))),h=Math.max(1,Math.min(c.height-y0,Math.round((z.y-a.y)*q)));
  var d=c.getContext("2d").getImageData(x0,y0,w,h).data,s=0;for(var i=0;i<d.length;i+=16)s+=d[i]+d[i+1]*3+d[i+2]*7+d[i+3];return s}
/* the fixture result the Architect's runner would return for a job (two takes, their auto-checks) */
function mmResult(job){return{job:job,takes:[{file:"assets/fixtures/quay_living_2s.mp4",qa:{palette_de:3.1,grid:true,seam:1.3,flicker:0.4,length_s:2,size_mb:0.11}},{file:"assets/fixtures/quay_living_2s.mp4",qa:{palette_de:7.2,grid:false,seam:4,flicker:1.6,length_s:2,size_mb:0.11}}]}}

AGSCENES.push({id:"mm_make",where:"wall",label:"Make media · a use -> a quote -> a job card: the river's Living panel, Make media for this use, Generate",
  q:T("nothing: opens the river's Living panel in Places › On the wall, presses Make media for this use, then Generate","nada: abre o Painel vivo do rio em Locais › Na parede, carrega em Criar média para este uso, depois Gerar"),
  expect:T("The flow opens in the use's own foldout, pre-filled: Living panel, for the river, Generate, Gemini Omni 1.2 Flash, the prompt from the template, the quote “4 takes · about $1.68 · Gemini API this month $0.00 of $10.00”. Generate writes job_0001: kind, crop, input and its rights, prompt, generator, quote; Copy and Download under it.","O fluxo abre no próprio uso, já preenchido: Painel vivo, para o rio, Gerar, Gemini Omni 1.2 Flash, o prompt do modelo, o orçamento “4 takes · about $1.68 …”. Gerar escreve job_0001: tipo, recorte, entrada e direitos, prompt, gerador, orçamento; Copiar e Descarregar por baixo."),
  setup:mmSetup,act:function(){var clicks=0;mmUseRows("rp3");if(mmPress('[data-mkuse="rp3"]'))clicks++;
    var f=ed.querySelector("[data-mkflow]"),q=ed.querySelector("[data-mkquote]"),w=ed.querySelector("[data-mkwith]"),d={flow:!!f,quote:q?q.textContent:"",with:w?w.textContent:"",kind:ui.mk&&ui.mk.kind,part:mkState()&&mkState().region&&mkState().region.key};
    if(mmPress("[data-mkgo]"))clicks++;var j=D.authoring.jobs[D.authoring.jobs.length-1];d.job=j?{id:j.id,kind:j.kind,crop:j.crop&&j.crop.box,gen:j.generator&&j.generator.model,usd:j.quote&&j.quote.usd,rights:j.input.rights,prompt:/azulejo/.test(j.prompt),use:j.use}:null;
    d.card=!!ed.querySelector('[data-mkjob] .json');d.clicks=clicks;var ok=d.flow&&d.kind==="living"&&d.part==="part:river"&&/^4 takes · about \$1\.68 · Gemini API this month/.test(d.quote)&&d.job&&d.job.usd===1.68&&d.job.gen==="gemini-omni-1.2-flash"&&d.job.rights==="open"&&d.job.use==="rp3"&&d.card&&clicks===2;
    return mmPut(ok?[true,"a job card in "+clicks+" clicks: "+d.job.id+", "+d.quote,d]:[false,"the flow did not give its job card",d])}});

AGSCENES.push({id:"mm_review",where:"wall",label:"Make media · the takes on the wall -> side by side -> approve -> the label",
  q:T("nothing: writes a job for the river, adds its two takes (the Architect's result), plays take 1 on the wall, shows them side by side, approves take 1","nada: escreve um trabalho para o rio, junta os dois takes, mostra o take 1 na parede, lado a lado, aprova o take 1"),
  expect:T("Two Draft takes with their chips (take 2's palette, grid, seam and flicker marked); take 1 plays on the river's region (a take under review), side by side the two takes and the code twin; Approve: the use plays take 1 for visitors, its label “Animated with AI” over the region.","Dois takes em rascunho com as suas etiquetas; o take 1 toca na região do rio, lado a lado os dois takes e o gémeo de código; Aprovar: o uso toca o take 1, o rótulo “Animado com IA” sobre a região."),
  setup:mmSetup,act:function(){mmUseRows("rp3");mmPress('[data-mkuse="rp3"]');mmPress("[data-mkgo]");var j=D.authoring.jobs[D.authoring.jobs.length-1],d={};if(!j)return mmPut([false,"no job"]);
    d.added=mkAddFiles(mmResult(j.id));renderEditor();d.chips=[].map.call(ed.querySelectorAll("[data-mkjob] .mm-chips"),function(c){return c.querySelectorAll(".chip.warn").length});
    mmPress('[data-mkview="'+j.id+'_t1"]');return mmUntil(function(){var v=lifeHostNow().video.filter(function(x){return x.id===j.id+"_t1"})[0];return v&&v.drawn>5},20000).then(function(){d.rung=lifeHostNow().rung.rp3;
      WH.side=null;mmPress("[data-mkside]");return mmUntil(function(){return lifeHostNow().side&&lifeHostNow().side.order[0]===j.id+"_t1"},8000)}).then(function(){d.side=lifeHostNow().side;mmPress('[data-mkok="'+j.id+'_t1"]');
      return mmUntil(function(){return ph.querySelector('[data-whlabel="rp3"] .ts-recon')&&/approved/.test(lifeHostNow().rung.rp3.why)},8000)}).then(function(){var lb=ph.querySelector('[data-whlabel="rp3"] .ts-recon');d.label=lb?lb.textContent:"";d.media=mmUse("rp3").media;d.after=lifeHostNow().rung.rp3;d.review=mediaRec("media:"+j.id+"_t1").review;
      var ok=d.added.ok&&d.added.added.length===2&&d.chips.join()==="0,4"&&d.rung.rung==="file"&&/under review/.test(d.rung.why)&&d.side&&d.side.order.join()===[j.id+"_t1",j.id+"_t2","code twin"].join()&&d.media==="media:"+j.id+"_t1"&&d.review==="approved"&&d.after.rung==="file"&&/approved/.test(d.after.why)&&d.label==="Animated with AI";
      return mmPut(ok?[true,"two takes, take 1 on the wall, side by side ("+d.side.order.join(", ")+"), approved: the label “"+d.label+"”",d]:[false,"the review did not go as it should",d])})}});

AGSCENES.push({id:"mm_video",where:"wall",label:"Wall hosts · the Living panel: a stacked-alpha video on the river's region, then down the ladder (Calm, a tier 0 phone, Reduce Motion, a broken file)",
  q:T("nothing: previews the quay's 2 s fixture on the river's Living panel, then Calm, a tier 0 phone, Reduce Motion and a file that does not load","nada: pré-visualiza o vídeo de 2 s do cais no Painel vivo do rio, depois Calma, um telefone de nível 0, Reduzir movimento e um ficheiro que não carrega"),
  expect:T("The water of the quay ripples on the wall, grown out of the tiles (its grout kept still); Calm and a tier 0 phone play its code twin (the river's flow); Reduce Motion its still (nothing moves); a file that does not load its code twin, each saying why.","A água do cais ondula na parede, a crescer dos azulejos; Calma e um telefone de nível 0 tocam o gémeo de código; Reduzir movimento a imagem parada; um ficheiro que não carrega o gémeo de código, cada um a dizer porquê."),
  setup:mmSetup,act:function(){var b=[190,380,400,441.5],d={};mmFrame(b,2.4);ui.mkReview={use:"rp3",take:"fx_quay_living"};worldKick();
    return mmUntil(function(){var v=lifeHostNow().video.filter(function(x){return x.id==="fx_quay_living"})[0];return v&&v.drawn>10&&v.t>0.6&&v.t<1.4},20000).then(function(ok1){d.played=ok1;d.v=lifeHostNow().video.filter(function(x){return x.id==="fx_quay_living"})[0];d.fileRung=lifeHostNow().rung.rp3;d.pixFile=mmPix(b);
      ui.mkReview={use:"rp3",take:""};WH.flowAt=1;worldKick();return mmUntil(function(){return lifeHostNow().rung.rp3.rung==="twin"&&WH.flowT===1},8000)}).then(function(){d.pixTwin=mmPix(b);
      ui.mkReview={use:"rp3",take:"fx_quay_living"};twMotion("calm");worldKick();return mmUntil(function(){return/Calm/.test(lifeHostNow().rung.rp3.why)},8000)}).then(function(){d.calm=lifeHostNow().rung.rp3;
      twMotion("");LAB.deviceTier=0;worldKick();return mmUntil(function(){return/tier 0/.test(lifeHostNow().rung.rp3.why)},8000)}).then(function(){d.tier0=lifeHostNow().rung.rp3;
      LAB.deviceTier=2;twMotion("reduced");worldKick();return mmUntil(function(){return/Reduce Motion/.test(lifeHostNow().rung.rp3.why)},8000)}).then(function(){d.reduce=lifeHostNow().rung.rp3;twMotion("");
      var r=mediaRec("media:fx_quay_living");MMSC.file=r.file;r.file="assets/fixtures/missing.mp4";delete WH.v[r.id];worldKick();return mmUntil(function(){return lifeHostNow().rung.rp3.rung==="twin"&&/did not load/.test(lifeHostNow().rung.rp3.why)},12000)}).then(function(){d.failed=lifeHostNow().rung.rp3;
      var r=mediaRec("media:fx_quay_living");r.file=MMSC.file;delete WH.v[r.id];
      var ok=d.played&&d.fileRung.rung==="file"&&d.pixFile!==d.pixTwin&&d.calm.rung==="twin"&&/Calm/.test(d.calm.why)&&d.tier0.rung==="twin"&&/tier 0/.test(d.tier0.why)&&/Reduce Motion/.test(d.reduce.why)&&d.failed.rung==="twin";
      return mmPut(ok?[true,"the video played ("+d.v.drawn+" frames drawn), then: Calm "+d.calm.rung+", tier 0 "+d.tier0.rung+", Reduce Motion "+d.reduce.rung+", a broken file "+d.failed.rung,d]:[false,"the Living panel did not play or fall as it should",d])})}});

AGSCENES.push({id:"mm_layers",where:"wall",label:"Wall hosts · depth layers: the palace's two layers registered from the front, apart as the phone turns, flat under Reduce Motion",
  q:T("nothing: previews the palace's two-layer fixture, then turns the phone 30°, then Reduce Motion","nada: pré-visualiza as duas camadas do paço, depois roda o telefone 30°, depois Reduzir movimento"),
  expect:T("From the front the layers sit on the wall as painted; turned, the near layer (4 cm) slides further than the far one (1 cm): true parallax; under Reduce Motion they lie flat (no slide).","De frente as camadas ficam no sítio; rodado, a camada próxima (4 cm) desliza mais do que a afastada (1 cm); com Reduzir movimento ficam planas."),
  setup:mmSetup,act:function(){var d={};mmFrame([280,280,500,390],1.8);ui.mkReview={use:"rp4",take:"fx_palace_layers"};worldKick();
    return mmUntil(function(){var L=lifeHostNow().layers.rp4;return L&&L.drawn.length===2},15000).then(function(){d.front=JSON.parse(JSON.stringify(lifeHostNow().layers.rp4));camTurn(30,0,0);worldKick();
      return mmUntil(function(){var L=lifeHostNow().layers.rp4;return L&&L.drawn.length===2&&L.drawn[1].x!==d.front.drawn[1].x},8000)}).then(function(){d.turned=JSON.parse(JSON.stringify(lifeHostNow().layers.rp4));twMotion("reduced");worldKick();
      return mmUntil(function(){var L=lifeHostNow().layers.rp4;return L&&L.flat},8000)}).then(function(){d.flat=JSON.parse(JSON.stringify(lifeHostNow().layers.rp4));
      var f=d.front.drawn,t=d.turned.drawn,sFar=Math.abs(t[0].x-f[0].x),sNear=Math.abs(t[1].x-f[1].x);d.shift=[Math.round(sFar*100)/100,Math.round(sNear*100)/100];
      var ok=Math.abs(f[0].x-280)<0.5&&Math.abs(f[1].x-280)<0.5&&sNear>sFar*2&&sNear>1&&d.flat.flat&&d.flat.drawn.every(function(l){return l.cm===0});
      return mmPut(ok?[true,"registered from the front; turned, the far layer slides "+d.shift[0]+", the near "+d.shift[1]+" wall units; flat under Reduce Motion",d]:[false,"the layers did not part as they should",d])})}});

AGSCENES.push({id:"mm_glb",where:"wall",label:"Wall hosts · a GLB with its clip on the scene's fall track: the arch fixture falls on the palace's roofline",
  q:T("nothing: picks the arch fixture for the earthquake's fall track, plays the tour to 1755, Show me, and watches the fall","nada: escolhe o arco para a pista da queda do terramoto, toca a visita até 1755, Mostra-me, e vê a queda"),
  expect:T("At the fall, the GLB stands on the roofline and plays its clip “fall” (it drops, tips and sinks) over the code's cover patch, then the scene goes on.","Na queda, o GLB está sobre o telhado e toca o seu clip “fall”, por cima do remendo do código, e a cena continua."),
  setup:function(){mmSetup();if(typeof twKeep==="function")twKeep()},act:function(){var sc=D.wall.scenes[0],q=sc.parts.filter(function(x){return x.key==="fall"})[0];q.media="media:fx_arch_fall";ui.mkReview={scene:sc.id,take:"fx_arch_fall"};var d={};
    return twStart().then(function(ok){if(!ok)return[false,"On tap's Tour was not there to press"];twStep("g7");return mmUntil(function(){return G.scene&&G.scene.phase==="offer"&&ph.querySelector('[data-ws="show"]')},30000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return[false,"the scene was not offered"];
      gsTouch(ph.querySelector('[data-ws="show"]'));G.scene.speed=2;return mmUntil(function(){var s=G.scene;if(s&&s.fallClip&&s.fallClip.drawn>0){d.max=Math.max(d.max||0,s.fallClip.t||0);d.clip=s.fallClip.clip;d.rung=s.fallRung}return s&&s.fallClip&&s.fallClip.drawn>8&&d.max>0.5},40000)}).then(function(r){if(Array.isArray(r))return mmPut(typeof twPutAll==="function"?twPutAll(r):r);
      d.ok=r;if(G.scene)sceneEnd("aborted");var ok=r&&d.clip==="fall"&&d.rung&&d.rung.rung==="file";if(typeof twPutAll==="function")twPutAll([]);
      return mmPut(ok?[true,"the GLB played its clip “"+d.clip+"” on the roofline to "+d.max+" s",d]:[false,"the GLB did not play its clip at the fall",d])})}});

AGSCENES.push({id:"mm_sound",where:"wall",label:"Wall hosts · a sound on a region: the distant bell on the river, through an HRTF panner that follows the region on the screen",
  q:T("nothing: puts the distant bell on the river (a sound on a region), the sound on, then pans the wall left and right, then the visitor's Sounds Off","nada: põe o sino distante no rio, com som, depois desloca a parede para a esquerda e a direita, depois o Som do visitante desligado"),
  expect:T("The bell loops from the river: to the right when the river is right of the screen's middle, to the left when it is left (an HRTF panner); Sounds Off: silent, and the use says why.","O sino repete-se a partir do rio: à direita quando o rio está à direita do meio do ecrã, à esquerda quando está à esquerda; Som desligado: em silêncio, e o uso diz porquê."),
  setup:mmSetup,act:function(){var p=mmPlace(),d={};p.world.onWall.push({id:"mm_snd",name:"The bell (a scene)",look:"wl_sound",intensity:"normal",media:"media:sfx_bell_distant",placement:{part:"river"},cue:"view"});P.guide.mute=false;P.vis.sounds=true;
    try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();actx.resume()}catch(x){}ui.camZoom=1;ui.camY=1;ui.camX=0;camPaint();renderPhone(false);worldKick();
    return mmUntil(function(){var s=lifeHostNow().sound.mm_snd;return s&&s.playing},15000).then(function(){if(!lifeHostNow().sound.mm_snd)return mmPut([false,"the sound never started",lifeHostNow().sound]);d.right=JSON.parse(JSON.stringify(lifeHostNow().sound.mm_snd));ui.camX=1;camPaint();renderPhone(false);worldKick();
      return mmUntil(function(){var s=lifeHostNow().sound.mm_snd;return s&&s.playing&&s.pos.x<d.right.pos.x-0.5},8000)}).then(function(){d.left=JSON.parse(JSON.stringify(lifeHostNow().sound.mm_snd));P.vis.sounds=false;worldKick();
      return mmUntil(function(){var s=lifeHostNow().sound.mm_snd;return s&&!s.playing},8000)}).then(function(){d.off=JSON.parse(JSON.stringify(lifeHostNow().sound.mm_snd));
      var ok=d.right.playing&&d.right.model==="HRTF"&&d.right.pos.x>0&&d.left.pos.x<d.right.pos.x&&!d.off.playing&&/Sounds is Off/.test(d.off.why);
      return mmPut(ok?[true,"the bell through an HRTF panner at x "+d.right.pos.x+" then "+d.left.pos.x+"; Sounds Off: silent ("+d.off.why+")",d]:[false,"the sound did not follow its region",d])})}});
/* a scene that throws (a host missing, a state not reached) ends with its reason and puts everything back, never hangs the console */
AGSCENES.forEach(function(sc){if(!/^mm_/.test(sc.id))return;var act=sc.act;sc.act=function(){try{return Promise.resolve(act()).catch(function(e){return mmPut([false,"the scene stopped: "+(e&&e.message||e)])})}catch(e){return mmPut([false,"the scene stopped: "+e.message])}}});
