/* Content: correct and add, and Learn more (round The developer's notes, calls 225-226; the Feedback domain: feedback/feedback.js).
   - Every card's foot: Learn more (the place's links: Google Arts & Culture, the museum, a book, a documentary; one row family,
     place.learnMore, the author's in Places › a POI › 3.3.7 Card) and two quiet buttons, Suggest a correction · Add something.
   - Suggest a correction: the card's blocks light up as targets ("Tap the part to correct"); the tapped block opens the short form on
     it (Every block gets it without a button of its own on every block: nothing more to read on the card). Add something opens the form
     on the place. The form: where (place › block › field: the field picked from the block's own words), the text now, the text
     proposed (or what to add), a source (optional), the language and the app's version. Send puts the readable message in the outbox
     (Unity: Web3Forms to the museum's email); the developer applies it by hand in the POI Editor.
   Unity PROPOSED: CardFeedbackFootView, BlockPickMode, ContentFeedbackForm (UI Toolkit), LearnMoreLink (data on POIData). */
["fb_foot_more","fb_correct","fb_add","fb_pick_line","fb_pick_cancel","fb_pick_card","fb_form_now","fb_form_new","fb_form_add","fb_form_src","fb_form_meta",
 "fb_send","fb_cancel","fb_thanks","fb_field","fb_card_whole"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var FB_LINK_ICON={arts:"image",museum:"landmark",book:"bookOpen",film:"play"};
function fbContentOn(){return fbIs("content")}
function fbPlaceNow(){return pointPlace(svPoi())}

/* ----- the card's foot ----- */
function fbFootHtml(){var p=fbPlaceNow(),links=p&&p.learnMore||[],h="";
  if(links.length&&!fbLinksPlaced())h+='<b class="fb-foot__eye '+compCls("type",["eyebrow"])+'">'+TXH("fb_foot_more")+'</b>'+fbLinksHtml(p,"rows");
  if(fbContentOn())h+='<div class="fb-foot__acts">'+compHtml("button",{label:TXT("fb_correct"),icon:"chat",kind:"tonal",size:"s",attrs:' data-fbfoot="correct"'})+compHtml("button",{label:TXT("fb_add"),icon:"add",kind:"tonal",size:"s",attrs:' data-fbfoot="add"'})+'</div>';
  return h?'<section class="fb-foot">'+h+'</section>':""}
/* the place's links, one drawing for the card's foot and the Learn more block (card/blocks.js KPREV.learn_more, call 229 (3)): Rows (the
   List: the kind's icon, the words, the site) or Chips (one chip a link, on a row that wraps); each opens with fbOpenLink */
function fbLinksHtml(p,look){var links=p&&p.learnMore||[];if(!links.length)return"";
  if(look==="chips")return compHtml("chipRow",{layout:"wrap",chips:links.map(function(l,i){return compHtml("chip",{icon:FB_LINK_ICON[l.kind]||"info",label:L(l.title),attrs:' data-fblink="'+i+'"'})})});
  return compHtml("list",{rows:links.map(function(l,i){return{lead:{icon:FB_LINK_ICON[l.kind]||"info"},title:L(l.title),line:fbHost(l.url),trail:{chev:1},attrs:' data-fblink="'+i+'" tabindex="0"'}})})}
/* a fixed rule (no link said twice): the card holds a Learn more block (its kind offered), so the foot leaves its links out */
function fbLinksPlaced(){return(D.card.blockDefs.learn_more||{}).offered!==false&&(D.poi.card||[]).some(function(b){return b.kind==="learn_more"})}
/* a place with no link leaves its Learn more block out of the card (as a kind not offered does) */
on("cardRuns.runs",function(runs){return runs.map(function(r){return{sec:r.sec,blocks:r.blocks.filter(function(b){var p=b.kind==="learn_more"&&pointPlace(b.point);return b.kind!=="learn_more"||!!(p&&(p.learnMore||[]).length)})}})});
function fbHost(u){var m=/^https?:\/\/([^\/?#]+)/.exec(u||"");return m?m[1].replace(/^www\./,""):""}
on("cardScreen.html",function(h){if(typeof inDemoCard!=="undefined"&&inDemoCard)return h;var f=fbFootHtml();if(!f)return h;var i=h.lastIndexOf('<div style="height:60px"></div>');return i<0?h+f:h.slice(0,i)+f+h.slice(i)});
/* a link opened: the browser (Unity: Application.OpenURL); the Lab's scenes record it instead (dry) */
function fbOpenLink(i){var p=fbPlaceNow(),l=p&&(p.learnMore||[])[+i];if(!l)return"";if(netNow()==="offline"){ui.fbx.waitLink=l.url;netSay(TXT("net_link_wait"));return""}ui.fbx.opened.push(l.url);fbLog("open","learn_more",l.kind);if(!ui.fbx.dry){try{window.open(l.url,"_blank","noopener")}catch(e){}}return l.url}

/* ----- Suggest a correction: pick the part, then the form ----- */
function fbPickStart(){ui.fbx.pick=true;ph.classList.add("fb-picking");fbPickDraw();feedback("tap")}
function fbPickEnd(){ui.fbx.pick=false;ph.classList.remove("fb-picking");fbPickDraw()}
function fbPickDraw(){var el=ph.querySelector(".fb-pick");if(!ui.fbx.pick){if(el)el.remove();return}if(el)return;var w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",text:TXT("fb_pick_line"),role:"status",hook:"fb-pick",actions:[{label:TXT("fb_pick_card"),kind:"tonal",size:"s",attrs:' data-fbpick="card"'},{label:TXT("fb_pick_cancel"),kind:"soft",size:"s",attrs:' data-fbpick="cancel"'}]});ph.appendChild(w.firstChild)}
/* a block's own words, each a field the form can name: its words (a text or a list of rows), read in the visitor's language */
function fbFields(b){var w=b?kindWords(b):{},out=[];Object.keys(w).forEach(function(k){var v=w[k];if(v&&typeof v==="object"&&!Array.isArray(v)&&("en" in v))out.push({key:k,now:L(v)});
    else if(Array.isArray(v)&&v.length&&Array.isArray(v[0]))out.push({key:k,now:v.map(function(r){return r.map(function(c){return c&&typeof c==="object"?L(c):String(c)}).join(": ")}).join(" · ")})});
  return out.filter(function(f){return f.now})}
function fbFieldName(k){return k.charAt(0).toUpperCase()+k.slice(1).replace(/_/g," ")}
/* the form on a block (b: a block or null: the card as a whole) for a correction or an addition */
function fbFormOpen(kind,b){fbPickEnd();var F=fbFields(b);ui.fbx.form={kind:kind,block:b?b.id:"",blockName:b?kindName(b.kind):"",fields:F,field:F.length?F[0].key:"",text:"",src:""};ui.fbx.sent=null;fbFormDraw();
  var t=ph.querySelector('.fb-form [data-fbtext="text"]');if(t)t.focus()}
function fbFormClose(){ui.fbx.form=null;var el=ph.querySelector(".fb-form");if(el)el.remove()}
function fbWhere(){var f=ui.fbx.form,p=fbPlaceNow();return{place:p?L(p.name):"",block:f.blockName||(f.kind==="addition"?"":TXT("fb_card_whole")),field:f.field?fbFieldName(f.field):""}}
function fbFormDraw(){var f=ui.fbx.form,el=ph.querySelector(".fb-form");if(!f){if(el)el.remove();return}var add=f.kind==="addition",W=fbWhere(),cur=f.fields.filter(function(x){return x.key===f.field})[0],
    chips=f.fields.length>1?'<div class="fb-fields" role="group" aria-label="'+TXH("fb_field")+'">'+f.fields.map(function(x){return compHtml("chip",{label:fbFieldName(x.key),attrs:' data-fbfield="'+esc(x.key)+'" aria-pressed="'+(x.key===f.field)+'"'})}).join("")+'</div>':"";
  var body=chips+(!add&&cur?'<p class="fb-now"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("fb_form_now")+'</small><q>'+esc(cur.now)+'</q></p>':"")+
    '<label class="fb-lab"><small class="'+compCls("type",["eyebrow"])+'">'+TXH(add?"fb_form_add":"fb_form_new")+'</small><div class="fb-text fb-text--area" contenteditable="true" role="textbox" aria-multiline="true" data-visitor data-fbtext="text">'+esc(f.text)+'</div></label>'+
    '<label class="fb-lab"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("fb_form_src")+'</small><input class="fb-text" data-visitor data-fbtext="src" value="'+esc(f.src)+'"></label>'+
    '<small class="fb-meta '+compCls("type",["caption"])+'">'+esc(fmt(TXT("fb_form_meta"),langName(),studyVersion()))+'</small>'+
    '<div class="fb-acts">'+compHtml("button",{label:TXT("fb_send"),icon:"send",kind:"main",size:"s",attrs:' data-fbform="send"'})+compHtml("button",{label:TXT("fb_cancel"),kind:"soft",size:"s",attrs:' data-fbform="cancel"'})+'</div>'+
    (ui.fbx.sent?'<p class="fb-status '+compCls("type",["caption"])+'" role="status">'+TXH("fb_thanks")+'</p>':"");
  if(el)el.remove();var w=document.createElement("div");w.innerHTML=compHtml("panel",{kind:"solid",hook:"fb-form",attrs:' role="dialog" aria-label="'+TXH(add?"fb_add":"fb_correct")+'"',eyebrow:TXT(add?"fb_add":"fb_correct"),
    title:[W.place,W.block].filter(Boolean).join(" › "),html:body});ph.appendChild(w.firstChild)}
/* Send: the readable message in the outbox (Unity: Web3Forms), the thanks, the form closes */
function fbFormSend(){var f=ui.fbx.form;if(!f||!String(f.text).trim())return null;var W=fbWhere(),cur=f.fields.filter(function(x){return x.key===f.field})[0],
    m={kind:f.kind,place:W.place,block:W.block,field:W.field,now:cur?cur.now:"",proposed:String(f.text).trim(),source:String(f.src||"").trim(),lang:langNow().lang,app:studyVersion(),at:new Date().toISOString()},
    msg=fbMessageText(m),r=fbSend("message",fbCfg().endpoint,{subject:msg.subject,body:msg.body,fields:m});ui.fbx.sent=r;fbFormDraw();feedback("done");emit("fb.message",r);
  setTimeout(function(){if(ui.fbx.sent===r)fbFormClose()},themeMs("--ts-duration-slower")*3||2400);return r}
ph.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.fbtext||!ui.fbx.form)return;ui.fbx.form[t.dataset.fbtext]=t.isContentEditable?t.textContent:t.value},true);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-fbfoot],[data-fbpick],[data-fbform],[data-fbfield],[data-fblink],[data-fbconsent]");
  // the pick mode: a tap on a block of the card opens the form on it
  if(!t&&ui.fbx.pick){var it=e.target.closest&&e.target.closest('.item[data-ref^="b:"]');if(it){e.preventDefault();e.stopPropagation();fbFormOpen("correction",byId(D.poi.card,it.dataset.ref.slice(2)))}return}
  if(!t)return;e.preventDefault();e.stopPropagation();var d=t.dataset;
  if(d.fbconsent){fbConsent(d.fbconsent);return}
  if(d.fbfoot==="correct"){fbPickStart();return}if(d.fbfoot==="add"){fbFormOpen("addition",null);return}
  if(d.fbpick==="cancel"){fbPickEnd();return}if(d.fbpick==="card"){fbFormOpen("correction",null);return}
  if(d.fbfield){ui.fbx.form.field=d.fbfield;fbFormDraw();return}if(d.fblink!=null){fbOpenLink(d.fblink);return}
  if(d.fbform==="send"){fbFormSend();return}if(d.fbform==="cancel")fbFormClose()},true);
/* the form and the pick go with the card */
on("screenChanged",function(){if(ui.view!=="main"||ui.stop==="closed"){if(ui.fbx.pick)fbPickEnd();if(ui.fbx.form)fbFormClose()}});

/* ----- the Editor: Places › a POI › 3.3.7 Card › Learn more (one row family: each link a row, in place) ----- */
edPart("pl:learnmore",function(){var p=placeEdited();if(!p)return"";var Ls=p.learnMore||[],i0=D.wall.pois.indexOf(p),B="D.wall.pois."+i0+".learnMore";
  return fo("pl:learnmore",'Learn more <span class="sub">· '+Ls.length+(Ls.length===1?" link":" links")+' at the card\'s foot</span>',null,function(){
    return note("Where to go deeper: Google Arts & Culture, the museum, a book, a documentary. Shown at the card's foot, under Learn more; the phone opens it in the browser (Unity: Application.OpenURL).")+
      Ls.map(function(l,i){return fo("lm:"+p.id+":"+i,esc(L(l.title))+' <span class="sub">· '+esc(l.kind)+" · "+esc(fbHost(l.url))+'</span>',null,function(){
        return row("Kind",pseg(B+"."+i+".kind",["arts","museum","book","film"],["Arts & Culture","The museum","A book","A documentary"]),"Its icon at the card's foot.")+
          row("Its words",kWords(l.title,function(lg){return'data-fblm="'+esc(p.id)+'|'+i+'|'+lg+'" aria-label="'+esc("A link's words ("+langNameEn(lg)+")")+'"'}),"What the row says, in each language.")+
          row("Its address",kField('data-path="'+B+"."+i+'.url" value="'+esc(l.url)+'" aria-label="Its address"'),"The page it opens.")+
          row("",'<button class="ubtn sm" type="button" data-fblmdel="'+esc(p.id)+'|'+i+'">Remove this link</button>')},4)}).join("")+
      row("",'<button class="ubtn sm" type="button" data-fblmadd="'+esc(p.id)+'">+ Add a link</button>')},3)});
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.fblm)return;e.stopImmediatePropagation();var q=t.dataset.fblm.split("|"),p=placeById(q[0]),l=p&&(p.learnMore||[])[+q[1]];if(!l)return;kWordSet(l.title,q[2],t.value);renderPhone(true)},true);
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-fblmadd],[data-fblmdel]");if(!t)return;e.preventDefault();e.stopPropagation();
  var a=t.dataset.fblmadd,q=(t.dataset.fblmdel||"").split("|"),p=placeById(a||q[0]);if(!p)return;p.learnMore=p.learnMore||[];
  if(a)p.learnMore.push({kind:"museum",title:T("",""),url:"https://"});else p.learnMore.splice(+q[1],1);renderAll(true)},true);
rowDemos(function(key){if(key==="D.app.feedback.content"||/^D\.wall\.pois\.\d+\.learnMore/.test(key)||/^tx:fb_(foot|correct|add|card)/.test(key))return{wall:true,wait:400,act:function(){fbDemoCard()},ring:".fb-foot"};
  if(/^tx:fb_(pick|form|send|cancel|thanks|field)/.test(key))return{wall:true,wait:400,act:function(){fbDemoCard();fbFormOpen("correction",(D.poi.card||[])[1]||null)},ring:".fb-form"}});
/* the demo: the Ribeira Palace's card at Full, its foot in view */
function fbDemoCard(){fbDemoPhone();if(typeof pointOpen==="function"){pointOpen("painting");goScreen("main",{stop:"full"});renderPhone(false)}var f=ph.querySelector(".fb-foot");if(f)f.scrollIntoView({block:"nearest"})}
/* without a network (services/offline.js, round L2c): a Learn more link waits */
offlineFormDef("links",{name:"Learn more links",owner:"feedback/feedback-content.js",screens:["card"],forms:{offline:"Open when the network is back",slow:"Open, slowly"}});
