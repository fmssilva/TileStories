/* Bubbles and choices (merge P3.2; COMPONENT_MAP §2.1 rows 17-18, §2.2 "Chat message"; W's coach tip .mtip and option card .ds-opt). One
   bubble for every tip, remark, walkthrough step and invitation: solid on the card, glass over the camera, a tail on any side or none (one
   tail size, call 15 D8), signed ✦, with an actions slot; the chat message is its thread form (the guide, the visitor, a note, typing).
   The choice is W's option card with the quiz's needs (F25: result marks ✓ / ✗ and the line, picture answers, the poll's fill and
   percent; F26: a list, a grid or true / false). Unity: Components/BubbleView (new; the Dialogue block's bubble lifted) and
   Components/ChoiceView (new; card-quiz__choice, card-dialogue__choice, card-poll__option folded in). */
var KIT_TALK={azu:T("Azu","Azu"),tip:T("Tap a tile to hear its story.","Toque num azulejo para ouvir a sua história."),remark:T("The palace stood here for 250 years.","O paço esteve aqui 250 anos."),
  look:T("Look up: the tower was there.","Olhe para cima: a torre era ali."),showMe:T("Show me","Mostre-me"),fewer:T("Fewer like this?","Menos destas?"),
  q:T("Who moved the court to the river?","Quem mudou a corte para o rio?"),me:T("Was it a king?","Foi um rei?"),note:T("Azu is reading the card","O Azu está a ler a ficha"),
  m1:T("King Manuel I","D. Manuel I"),m2:T("King João V","D. João V"),m3:T("King Sebastião","D. Sebastião"),why:T("Not quite: it was Manuel I, around 1500.","Quase: foi D. Manuel I, por volta de 1500."),
  yes:T("Right: Manuel I, around 1500.","Certo: D. Manuel I, por volta de 1500."),rebuild:T("Rebuild it","Reconstruir"),leave:T("Leave the ruin","Deixar a ruína"),
  secret:T("The king kept his own key to the library.","O rei guardava a sua própria chave da biblioteca."),tru:T("True","Verdadeiro"),fal:T("False","Falso"),again:T("Tap an answer, then tap again to reset","Toque numa resposta e toque de novo para recomeçar")};

/* ----- Bubble and chat message ----- */
componentDef("bubble",{name:"Bubble and chat message",family:"talk",cls:"ts-bubble",unity:"BubbleView (new): the coach tip, the guide's bubbles; the chat message lifted from card-dialogue__bubble(--visitor)",
  options:[{key:"signed",label:"Signed ✦",values:["on","off"],labels:["On","Off"],def:"on",help:"The guide's ✦ and name at a bubble's start: who is speaking, also when the mascot is off screen."},
    /* call 28 G31: a bubble that floats over the page on its own (the beat card) keeps a floating card's room and depth; a use picks it in code */
    {key:"form",label:"Form",values:["speech","floating"],labels:["Speech bubble","Floating"],def:"speech",pick:function(p,v){return p.form||v},
      help:"Speech bubble: a bubble in a thread (padding 12 / 16, a 4 pt gap, a hairline). Floating: a card that floats over the page on its own (padding 16, a 12 pt gap between its parts, the overlay shadow; call 28 G31). A use may pick its own form in code: the guide's beat card is always Floating, its ✦ signature kept."}],
  props:[["surface","solid (on the card) / glass (over the camera)"],["tail","up / down / left / right / none"],["anchor","a part, or the mascot's head (it flips)"],["actions","a chip, a close, Fewer like this?"],
    ["speaker","the chat message's: the guide / a person (who: a named speaker, P6.3's Dialogue) / the visitor / a note; typing"],["form","speech / floating: a use's own pick of the Form (the beat card: floating)"],
    ["secret","the Secret line's psst bubble (P8.2): smaller, its words a step down, a thin accent outline, signed “Psst…” in place of the name"]],
  // p: {text, surface, tail, actions (html), chat: "guide" | "visitor" | "note" | "typing"}
  html:function(p){var signed=compOpt("bubble","signed")==="on";
    if(p.chat)return'<div class="'+compCls("bubble",["msg","msg-"+p.chat])+'">'+(p.chat==="typing"?'<span class="ts-bubble__dots"><i></i><i></i><i></i></span>':(p.chat==="guide"&&signed?'<small class="ts-bubble__sign">'+uiIcon("spark")+esc(L(KIT_TALK.azu))+'</small>':(p.chat==="person"||p.chat==="visitor")&&p.who?'<small class="ts-bubble__sign ts-bubble__who">'+esc(p.who)+'</small>':"")+'<span>'+esc(p.text)+'</span>')+'</div>';
    return'<div class="'+compCls("bubble",[p.surface==="glass"?"glass":"solid","tail-"+(p.tail||"none"),p.secret?"secret":""],p)+'"'+(p.attrs||"")+'>'+(signed?'<small class="ts-bubble__sign'+(p.signHook?" "+p.signHook:"")+'">'+uiIcon("spark")+esc(p.who||L(KIT_TALK.azu))+'</small>':"")+
      (p.html!=null?p.html:'<p class="ts-bubble__text">'+esc(p.text)+'</p>')+(p.actions?'<div class="ts-bubble__acts">'+p.actions+'</div>':"")+'</div>'},
  kit:function(){var B=function(p){return compHtml("bubble",p)};
    return kitRow("Tails: down, up, left (one size, D8)",B({text:L(KIT_TALK.tip),tail:"down"})+B({text:L(KIT_TALK.remark),tail:"up"})+B({text:L(KIT_TALK.look),tail:"left"}),"col")+
      kitRow("Glass, over the camera; with actions",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_3")+')">'+B({text:L(KIT_TALK.look),surface:"glass",tail:"down",
        actions:compHtml("chip",{label:L(KIT_TALK.showMe),kind:"suggestion"})+compHtml("button",{label:L(KIT_TALK.fewer),kind:"soft",size:"s"})})+'</div>',"col")+
      kitRow("The Secret line's psst bubble beside a normal one (P8.2)",B({text:L(KIT_TALK.remark),tail:"right"})+B({text:L(KIT_TALK.secret),tail:"right",secret:true,who:TXT("guide_psst")}),"col")+
      kitRow("Floating, on its own over the page (G31: the beat card)",B({text:L(KIT_TALK.remark),form:"floating",actions:compHtml("button",{label:L(KIT_TALK.showMe),size:"s"})}),"col")+
      kitRow("Chat messages",'<div class="ts-bubble__thread">'+B({chat:"guide",text:L(KIT_TALK.q)})+B({chat:"visitor",text:L(KIT_TALK.me)})+B({chat:"note",text:L(KIT_TALK.note)})+B({chat:"typing"})+'</div>',"col")}});

/* ----- Choice ----- */
var COMP_ENTER_CARDS=Object.assign({},COMP_ENTER,{def:{glass:"rise",balloons:"side"},help:"How the options enter when their page appears, one after another: Playful's cards from alternating sides (R2 §3), Premium's rising. Reduce Motion: a 0.2 s fade. A redraw never replays it."});
componentDef("choice",{name:"Choice",family:"talk",cls:"ts-choice",unity:"ChoiceView (new): card-quiz__choice (--correct / --wrong, the marks, the explanation), card-poll__option (fill, percent)",
  options:[COMP_ENTER_CARDS,{key:"selected",label:"Selected",values:["ring","fill","pastel"],labels:["Ring and ✓","Accent fill and ✓","Role pastel and ✓"],def:{glass:"ring",balloons:"pastel"},varies:"design",
    help:"How a picked answer shows it before the result: the accent's ring and a ✓ (W's option card), the accent fill and a ✓, or the story role's soft colour with its lip and a ✓ (round L1b, R2 §2.3: it keeps the view's one saturated fill for its main button). A look may pick its own (Playful: Role pastel)."}],
  props:[["layout","list / grid / true-false (F26)"],["result","✓ / ✗ marks and the line (F25a)"],["picture","picture answers (F25b)"],["fill","the poll's fill and percent (F25c)"],
    ["option","an icon tile and a line under the words (W's option card: the audience, the look, the time)"]],
  // p: {layout, items:[{text, line, icon, pic, pct, attrs (the host's data hooks)}], sel, correct, explain, poll, kit}
  html:function(p){var lay=p.layout||"list",res=p.correct!=null&&p.sel>=0,mark=function(k){return'<span class="ts-choice__mark ts-choice__mark--'+k+'">'+uiIcon(k==="wrong"?"close":"check")+'</span>'};
    var en=p.enter?compOpt("choice","enter"):"";
    return'<div class="'+compCls("choice",[lay])+'" role="radiogroup">'+p.items.map(function(it,i){var st=res?(i===p.correct?"correct":i===p.sel?"wrong":""):i===p.sel?"on":"";
      return'<button type="button" role="radio" aria-checked="'+(i===p.sel)+'" class="ts-choice__opt'+(st?" ts-choice__opt--"+st:"")+(p.poll?" ts-choice__opt--poll":"")+(en&&en!=="none"?" "+uiEnterCls(en,i):"")+'"'+(p.kit?' data-kit="choice:'+p.kit+"."+i+'"':"")+(p.poll?' style="--p:'+it.pct+'%"':en&&en!=="none"?' style="--i:'+Math.min(i,6)+'"':"")+(it.attrs||"")+'>'+
        (p.poll?'<i class="ts-choice__fill"></i>':"")+(it.pic?'<span class="ts-choice__pic" style="background-image:url('+it.pic+')"></span>':"")+(it.icon?'<span class="ts-choice__icon">'+uiIcon(it.icon)+'</span>':"")+
        '<span class="ts-choice__text">'+esc(it.text)+(it.line?'<small class="ts-choice__sub">'+esc(it.line)+'</small>':"")+'</span>'+
        (p.poll?'<b class="ts-choice__pct">'+esc(fmtNum(it.pct))+'%</b>':"")+(st==="correct"?mark("correct"):st==="wrong"?mark("wrong"):st==="on"||(p.poll&&i===p.sel)?mark("on"):"")+'</button>'}).join("")+'</div>'+
      (res&&p.explain?'<p class="ts-choice__line">'+esc(p.explain[p.sel===p.correct?0:1])+'</p>':"")},
  kit:function(){var K=ui.kit,men=[{text:L(KIT_TALK.m1)},{text:L(KIT_TALK.m2)},{text:L(KIT_TALK.m3)}];
    return kitRow(L(KIT_TALK.q)+" · "+L(KIT_TALK.again),compHtml("choice",{items:men,sel:K.choice,correct:K.result?0:null,explain:[L(KIT_TALK.yes),L(KIT_TALK.why)],kit:"q"}),"col")+
      kitRow("Picture answers (F25b), a grid (F26)",compHtml("choice",{layout:"grid",enter:true,items:[{text:"1700",pic:mediaSrc("media:paco_before_1755")},{text:"1800",pic:mediaSrc("media:paco_gallery_1")}],sel:0}),"col")+
      kitRow("The poll's result (F25c)",compHtml("choice",{items:[{text:L(KIT_TALK.rebuild),pct:64},{text:L(KIT_TALK.leave),pct:36}],sel:0,poll:true}),"col")+
      kitRow("True / false (F26)",compHtml("choice",{layout:"tf",items:[{text:L(KIT_TALK.tru)},{text:L(KIT_TALK.fal)}],sel:-1}),"col")},
  /* the quiz: a first tap picks (selected), a second shows the result, a third resets */
  act:function(arg){var i=+arg.split(".")[1],K=ui.kit;if(K.result){K.choice=-1;K.result=false}else if(K.choice===i)K.result=true;else K.choice=i;return["choice"]}});
