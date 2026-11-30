/* The developer's notes, tested in the prototype (round The developer's notes; Lab only): the console's scenes press what the developer
   presses. fb_correct: the card's Suggest a correction, a block tapped, the form sent: the readable message in the outbox. fb_study:
   study mode on, the consent's Yes (an anonymous id, the experiment's variant), the stars sheet, the SUS and the UEQ-S by taps: the
   scores sent. sp_roles: the Guide with a follower and the big screen: the follower follows, Explores, comes back. adds_river: Fun
   points the phone down past the river line. end_story: the postcard decorated (a sticker, a brush stroke, Undo). end_challenge: five
   details found, the desk's screen and its code. Each puts back what it changed. */
var FBSC={};
function fbsSetup(){FBSC.k={aud:P.profile.audience,fb:JSON.parse(JSON.stringify(P.fb)),cfg:JSON.parse(JSON.stringify(D.app.feedback)),out:LAB.outbox.length,found:P.found.slice(),sh:JSON.parse(JSON.stringify(D.app.shared))};
  if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false)}
function fbsPut(r){var k=FBSC.k||{};P.fb=k.fb||P.fb;D.app.feedback=k.cfg||D.app.feedback;P.found=k.found||P.found;if(k.sh)D.app.shared=k.sh;if(k.aud&&P.profile.audience!==k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}
  fbFormClose();fbPickEnd();fbOpClose();ui.fbx.consent=false;fbConsentDraw();psClose();clipClose();chDesk(false);capClose();camTurn(0,0,0);worldKick();return r}
/* type into a visitor's field as a keyboard does (the field's own input event) */
function fbsType(sel,text){var t=ph.querySelector(sel);if(!t)return false;if(t.isContentEditable)t.textContent=text;else t.value=text;t.dispatchEvent(new Event("input",{bubbles:true}));return true}

AGSCENES.push({id:"fb_correct",where:"wall",label:"Feedback · Suggest a correction on the palace's card: a block tapped, the form sent, the readable message",
  q:T("nothing: opens the palace's card, presses Suggest a correction, taps Quick facts, writes a correction and presses Send","nada: abre o cartão do paço, carrega em Sugerir uma correção, toca nos Factos rápidos, escreve uma correção e carrega em Enviar"),
  expect:T("The card's blocks light up as targets; Quick facts opens the short form (the place › the block › the field, the text now); Send thanks the visitor and the outbox holds one readable message: where, now, proposed, the language and the app's version.",
    "Os blocos do cartão acendem-se como alvos; os Factos rápidos abrem o formulário (o lugar › o bloco › o campo, o texto atual); Enviar agradece e a caixa de saída tem uma mensagem legível: onde, agora, proposto, a língua e a versão da app."),
  setup:function(){fbsSetup()},
  act:function(){var d={};fbDemoCard();gsTap('[data-fbfoot="correct"]');d.pick=ui.fbx.pick&&ph.classList.contains("fb-picking");var qf=(D.poi.card.filter(function(b){return b.kind==="quick_facts"})[0]||{}).id;
    gsTap('.item[data-ref="b:'+qf+'"]');d.form=ui.fbx.form&&{block:ui.fbx.form.blockName,field:ui.fbx.form.field};fbsType('.fb-form [data-fbtext="text"]',"Royal home for about 245 years.");gsTap('[data-fbform="send"]');
    var m=LAB.outbox[LAB.outbox.length-1],b=m&&m.body&&m.body.body||"";d.msg=b.split("\n").slice(0,6);
    var ok=d.pick&&d.form&&d.form.block&&m&&m.kind==="message"&&/Where: .+ › .+ › /.test(b)&&/Now: /.test(b)&&/Proposed: “.*245 years/.test(b)&&/Language: /.test(b)&&/App: /.test(b)&&!!ph.querySelector(".fb-status");
    return fbsPut([ok,ok?"the pick ("+d.form.block+" › "+d.form.field+"), the form, the readable message: "+d.msg[2]:"the correction did not reach the outbox readable ("+JSON.stringify(d)+")",d])}});

AGSCENES.push({id:"fb_study",where:"wall",label:"Feedback · study mode: the consent's Yes, the variant, the stars, SUS and UEQ-S by taps, the scores sent",
  q:T("nothing: turns study mode on with the Markers vs Outlines experiment, says Yes to the consent, rates the visit and answers both questionnaires","nada: liga o modo de estudo com a experiência Marcadores vs Contornos, diz Sim ao consentimento, avalia a visita e responde aos dois questionários"),
  expect:T("The consent says it is a study; Yes gives an anonymous id and one of Markers or Outlines; the stars' sheet, then ten statements, then eight pairs; the outbox holds the opinion, the events with the variant, the SUS score and the UEQ-S scales, and the study's row.",
    "O consentimento diz que é um estudo; Sim dá um número anónimo e Marcadores ou Contornos; a folha das estrelas, depois dez frases, depois oito pares; a caixa de saída tem a opinião, os eventos com a variante, a nota SUS e as escalas UEQ-S, e a linha do estudo."),
  setup:function(){fbsSetup();D.app.feedback.study=true;D.app.feedback.experiments[0].on=true;P.fb={consent:null,id:"",session:"",variant:{},asked:{},open:{}}},
  act:function(){var d={},n0=LAB.outbox.length;fbConsentShow();d.study=/study/.test((ph.querySelector(".fb-consent")||{}).textContent||"");gsTap('[data-fbconsent="yes"]');d.id=P.fb.id;d.variant=P.fb.variant.x_presence;
    fbOpOpen(0);gsTap('[data-fbopstar="4"]');gsTap('[data-fbop="send"]');d.step1=ui.fbx.op&&ui.fbx.op.step;
    for(var i=0;i<10;i++)gsTap('[data-fbscale="sus:'+i+'|'+(i%2?2:4)+'"]');gsTap('[data-fbop="next"]');d.step2=ui.fbx.op&&ui.fbx.op.step;for(var j=0;j<8;j++)gsTap('[data-fbscale="ueq:'+j+'|6"]');gsTap('[data-fbop="done"]');
    var L0=LAB.outbox.slice(n0),ev=function(f){var e=L0.filter(function(r){return r.kind==="event"&&r.body.feature===f})[0];return e?e.body:null};d.kinds=L0.map(function(r){return r.kind+(r.body.feature?":"+r.body.feature:"")});
    var sus=ev("sus"),ok=d.study&&/^v-/.test(d.id)&&/^(point|region)$/.test(d.variant)&&d.step1==="sus"&&d.step2==="ueqs"&&sus&&sus.what==="75"&&sus.variant&&sus.variant.x_presence===d.variant&&ev("ueq_p")&&ev("ueq_p").what==="2"&&L0.some(function(r){return r.kind==="study"})&&L0.some(function(r){return r.kind==="opinion"});
    return fbsPut([ok,ok?"consent Yes ("+d.id+", "+d.variant+"), the stars, SUS 75, UEQ-S 2 / 2, sent: "+d.kinds.join(", "):"the study's answers did not all reach the outbox ("+JSON.stringify(d)+")",d])}});

AGSCENES.push({id:"adds_river",where:"wall",label:"Fun's under the river: the phone pointed down past the river line opens the water; Expert never; Reduce Motion still",
  q:T("nothing: Fun, the wall's foot, the phone tilted down","nada: Fun, o pé da parede, o telemóvel inclinado para baixo"),
  expect:T("Fun: the water opens under the river (fish, a keel, a diver), fading in; Expert: nothing; Reduce Motion: the same picture, still.","Fun: a água abre-se debaixo do rio (peixes, uma quilha, um mergulhador); Expert: nada; Reduzir movimento: a mesma imagem, parada."),
  setup:function(){fbsSetup()},
  act:function(){var d={};urDemo();return twUntil(function(){return ui.ur.k>=1},4000).then(function(ok){d.fun=ui.ur.k;P.profile.audience="expert";emit("profileChanged","audience");worldKick();
      return twUntil(function(){return ui.ur.k===0},2000)}).then(function(){d.expert=ui.ur.k;return fbsPut([d.fun>=1&&d.expert===0,"Fun opened the water ("+d.fun+"), Expert none ("+d.expert+")",d])})}});

AGSCENES.push({id:"end_story",where:"wall",label:"The end · the postcard as a story: a sticker, a brush stroke, Undo, Done",
  q:T("nothing: makes the postcard, opens Make it your story, places the ship, draws a stroke, undoes it, presses Done","nada: faz o postal, abre Faz dele a tua história, põe o navio, desenha um traço, desfaz, carrega em Feito"),
  expect:T("The story editor over the postcard: the ship placed where tapped, a stroke drawn with the finger, Undo takes the stroke back, Done puts the decorated postcard in the sheet, ready to share.","O editor sobre o postal: o navio onde se tocou, um traço com o dedo, Desfazer tira o traço, Feito põe o postal decorado na folha, pronto a partilhar."),
  setup:function(){fbsSetup()},
  act:function(){var d={};capOpen("postcard","the scene");return twUntil(function(){return ui.cap.pics.postcard&&!ui.cap.busy&&ph.querySelector('[data-ps="open"]')},20000).then(function(ok){if(!ok)return fbsPut([false,"the postcard's sheet has no Make it your story",d]);
      gsTap('[data-ps="open"]');var cv=ph.querySelector("[data-pscv]"),r=cv.getBoundingClientRect(),pt=function(fx,fy){return{clientX:r.left+r.width*fx,clientY:r.top+r.height*fy,bubbles:true,pointerId:1}};
      cv.dispatchEvent(new PointerEvent("pointerdown",pt(0.3,0.3)));d.one=ui.ps.items.length;gsTap('[data-pstool="brush"]');cv=ph.querySelector("[data-pscv]");r=cv.getBoundingClientRect();
      cv.dispatchEvent(new PointerEvent("pointerdown",pt(0.2,0.6)));for(var i=1;i<8;i++)cv.dispatchEvent(new PointerEvent("pointermove",pt(0.2+i*0.07,0.6)));cv.dispatchEvent(new PointerEvent("pointerup",pt(0.7,0.6)));
      d.two=ui.ps.items.map(function(x){return x.kind});gsTap('[data-ps="undo"]');d.undo=ui.ps.items.length;gsTap('[data-ps="done"]');d.done=ui.cap.pics.postcard.story;
      var ok2=d.one===1&&d.two.join()==="sticker,stroke"&&d.undo===1&&d.done===1&&ui.cap.open==="postcard";return fbsPut([ok2,ok2?"a sticker, a stroke, Undo, Done: the postcard carries 1 item":"the story's steps went wrong ("+JSON.stringify(d)+")",d])})}});

AGSCENES.push({id:"end_challenge",where:"wall",label:"The end · the month's challenge: its line in the album, five details found, the desk's screen and today's code",
  q:T("nothing: opens the album with two details found, then finds three more","nada: abre o álbum com dois detalhes encontrados, depois encontra mais três"),
  expect:T("The album's top shows the challenge (2 of 5); the fifth find opens Challenge complete with today's code and the prize line.","O topo do álbum mostra o desafio (2 de 5); o quinto achado abre Desafio cumprido com o código de hoje e a linha do prémio."),
  setup:function(){fbsSetup();P.found=["zone:zf_cross","zone:zf_dome"];ui.ch.offered=false},
  act:function(){var d={};goScreen("album",{stop:"closed"});renderPhone(false);d.line=((ph.querySelector(".ch-line--album")||{}).textContent||"").slice(0,80);goScreen("main",{stop:"closed"});renderPhone(false);
    ["zf_fence","zf_walkers","zf_carriage"].forEach(function(z){albumLook(z)});d.desk=ui.ch.desk;d.code=(ph.querySelector(".ch-code")||{}).textContent;d.want=challengeCode(D.wall.challenge,chToday());
    var ok=/2 of 5/.test(d.line)&&d.desk&&d.code===d.want;return fbsPut([ok,ok?"the album's line ("+d.line+"), the desk's screen with today's code "+d.code:"the challenge's flow went wrong ("+JSON.stringify(d)+")",d])}});
