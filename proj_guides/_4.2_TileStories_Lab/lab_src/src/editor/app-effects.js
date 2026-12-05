/* App › 1.2 Styles › Effects (1.2.5) and a style's Effect defaults (1.2.9) (round V7e): the library's three tables (motion, sound,
   haptic), each preset a line with its ▸, its Reduce Motion form and the styles that take it by default, + New motion / sound / haptic
   (a copy); then each style's 14 roles, a pick each from the library with its ▸. Data and rules: services/fx-library.js.
   Unity: the Effects library's inspector (EffectLibrary records) and ThemeAsset.styles[i].effects (EffectRoleRule). */
var FX_CH_NAME={motion:"Motion",sound:"Sound",haptic:"Haptic"};
// One table cell's ▸ (data-fxplay "<channel>|<id>"); a motion line carries its own swatch, played in place
function fxPlayBtn(ch,id,name){return'<button type="button" class="ubtn sm" data-fxplay="'+ch+"|"+esc(id)+'" title="Play '+esc(name)+'" aria-label="Play '+esc(name)+'">▸</button>'}
// The motion table: every preset, its family, how it moves, its tokens, its Reduce Motion form, Default in
function fxMotionTable(){return'<table class="tbl fxtbl" data-fxtable="motion"><thead><tr><th></th><th>Motion</th><th>Family</th><th>Duration · ease</th><th>Reduce Motion</th><th>Default in</th></tr></thead><tbody>'+
  D.app.effects.motion.map(function(m,i){var fam=m.family?FX_FAMILY_NAME[m.family]:"Card only ("+(m.type||"")+")",tok=m.durationToken?m.durationToken.replace("--ts-duration-","").replace("--ts-duration","base")+" · "+((m.easeToken||"").replace("--ts-ease-","").replace("--ts-ease","standard")||"standard"):m.factor?"factor "+m.factor:m.dur?m.dur+" ms":"";
    return'<tr data-fxrow="motion|'+esc(m.id)+'"><td>'+fxPlayBtn("motion",m.id,m.name)+'<span class="fxsw" data-fxsw="'+esc(m.id)+'">Aa</span></td><td>'+kField('data-fxname="motion|'+i+'" value="'+esc(m.name)+'" aria-label="Its name"')+
      '</td><td>'+esc(fam)+(m.provisional?" "+badge("new","NEW"):"")+'</td><td><code>'+esc(tok)+'</code></td><td>'+esc(fxReducedOf(m))+'</td><td>'+esc(fxDefaultIn(m.id,"motion")||"·")+'</td></tr>'}).join("")+'</tbody></table>'}
// The sound table: each named sound, its file, its volume (its own, under the app's), Default in
function fxSoundTable(){return'<table class="tbl fxtbl" data-fxtable="sound"><thead><tr><th></th><th>Sound</th><th>File</th><th>Volume</th><th>Sounds Off</th><th>Default in</th></tr></thead><tbody>'+
  D.app.effects.sound.map(function(s,i){return'<tr data-fxrow="sound|'+esc(s.id)+'"><td>'+fxPlayBtn("sound",s.id,s.name)+'</td><td>'+kField('data-fxname="sound|'+i+'" value="'+esc(s.name)+'" aria-label="Its name"')+
    '</td><td><code>'+esc(s.file?"sfx/"+s.file:"Web Audio")+'</code>'+(s.provisional?" "+badge("new","NEW"):"")+'</td><td>'+pslider("D.app.effects.sound."+i+".vol",0,1,0.05)+'</td><td>Silent</td><td>'+esc(fxDefaultIn(s.id,"sound")||"·")+'</td></tr>'}).join("")+'</tbody></table>'}
// The haptic table: each named pattern in ms, Default in
function fxHapticTable(){return'<table class="tbl fxtbl" data-fxtable="haptic"><thead><tr><th></th><th>Haptic</th><th>Pattern</th><th>Vibration Off</th><th>Default in</th></tr></thead><tbody>'+
  D.app.effects.haptic.filter(function(h){return h.id!=="none"}).map(function(h){var i=D.app.effects.haptic.indexOf(h);return'<tr data-fxrow="haptic|'+esc(h.id)+'"><td>'+fxPlayBtn("haptic",h.id,h.name)+'</td><td>'+kField('data-fxname="haptic|'+i+'" value="'+esc(h.name)+'" aria-label="Its name"')+
    '</td><td><code>'+esc(hapPattern(h.id))+'</code></td><td>Still</td><td>'+esc(fxDefaultIn(h.id,"haptic")||"·")+'</td></tr>'}).join("")+'</tbody></table>'}
// 1.2.5 Effects: the library, then what Reduce Motion keeps and the frame guard (placed on 1.5 by the tree)
function fxLibraryRows(){var m=motionNow();
  return note("One library for every style: each style picks its default per role (its Effect defaults); a part picks From the style, a preset or + New…. A motion's numbers are its tokens' (1.2.1): change a token, never a preset's own number. Reduce Motion: the preset's motion kind decides (services/motion.js).")+
    fo("fx:motion",'Motion <span class="sub">· '+D.app.effects.motion.length+' presets: enter, exit, press, attention, page, carousel, parallax and the card\'s looks</span>',null,function(){return fxMotionTable()+'<button type="button" class="ubtn sm" data-fxnew="motion">+ New motion</button>'},2)+
    fo("fx:sound",'Sound <span class="sub">· '+D.app.effects.sound.length+' named sounds, each a look asset</span>',null,function(){return fxSoundTable()+'<button type="button" class="ubtn sm" data-fxnew="sound">+ New sound</button>'},2)+
    fo("fx:haptic",'Haptic <span class="sub">· '+(D.app.effects.haptic.length-1)+' vibrations</span>',null,function(){return fxHapticTable()+'<button type="button" class="ubtn sm" data-fxnew="haptic">+ New haptic</button>'},2)+
    row("Under Reduce Motion, a transition",pseg("D.app.motion.reduced",["fade","cut"],["Fades","Cuts"]),"What a page opening, a carousel's turn, the dock's morph and an entrance do when Reduce Motion is on (the visitor's, the phone's, or Motion level Reduced). Fades: a 0.2 s dissolve, nothing travels (the default). Cuts: at once, no dissolve. A loop stops and a scroll jumps either way.")+
    note("Now on the phone: "+esc(APP_OPT_LABEL[motionLevelOf(m)])+(m.why?" ("+esc(m.why)+")":"")+".")+
    row("Frame budget (ms)",pslider("D.app.effectPolicy.guard.budget_ms",16,50,1),"The longest a frame may take (33 ms: 30 frames a second). Over it for the time below, the loops in view drop one form, the least important first: Wall Life, then the markers' effects, then an opened panel's idle; Full becomes Calm, Calm becomes still. The Thursday device sessions set the real values; the Lab feeds it the console's fake frame time only (Ask the guide › ds_frameguard).")+
    row("Over the budget for (s)",pslider("D.app.effectPolicy.guard.over_s",1,5,0.5),"How long the frames must stay over the budget before a loop steps down (2 s); each further stretch steps down the next.",true)+
    row("Back after (s)",pslider("D.app.effectPolicy.guard.back_s",5,20,1),"How long the frames must stay under the budget before every loop comes back to its own form (10 s).",true)}
// 1.2.9 Effect defaults: the style's Motion level, then its default per role (the style the Styles node shows)
function fxDefaultRows(){var s=themeStyle(appStyleShown())||D.theme.styles[0],i=D.theme.styles.indexOf(s),grp=function(t,x){return'<div class="sub2 gth">'+t+(x?' <span class="sub">· '+x+'</span>':"")+'</div>'};
  return appKnobRow("motion","Motion level")+
    note("What every component, panel and page template of "+esc(s.name)+" plays unless it picks its own (a part's pick shows set here ↺). ▸ plays it on the phone's kit.")+
    ["motion","sound","haptic"].map(function(ch){return grp(FX_CH_NAME[ch])+FX_ROLES.filter(function(r){return r[2]===ch}).map(function(r){
      return row(r[1],psel("D.theme.styles."+i+".effects."+r[0],fxChoices(r[0]).map(function(p){return[p.id,p.name]})),
        "The "+esc(s.name)+" style's "+r[1].toLowerCase()+": a preset of 1.2.5's "+FX_CH_NAME[ch].toLowerCase()+" table"+(r[3]?" ("+FX_FAMILY_NAME[r[3]]+")":"")+". Unity: ThemeAsset.styles["+i+"].effects."+r[0]+".")}).join("")}).join("")}
// + New: a copy of a preset (a pick's + New…: the one it shows; the table's: the channel's first playable), named "New <channel> N", marked new (one Undo step)
function fxNew(ch,from){var L=D.app.effects[ch],base=from&&fxPreset(ch,from)||(ch==="motion"?fxPreset("motion","rise"):ch==="haptic"?fxPreset("haptic","light"):L[0]),n=1;
  while(L.some(function(x){return x.id===ch.charAt(0)+"_new"+n}))n++;var c=JSON.parse(JSON.stringify(base));c.id=ch.charAt(0)+"_new"+n;c.name="New "+ch+" "+n;c.provisional=true;
  if(ch==="motion"){delete c.type;delete c.reduced}L.push(c);return c.id}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-fxplay],[data-fxnew]");if(!b)return;e.preventDefault();e.stopPropagation();
  if(b.dataset.fxnew){var u=edUndoOpen(false,b);fxNew(b.dataset.fxnew);edUndoClose(u);ui.op["fx:"+b.dataset.fxnew]=true;renderAll(true);return}
  var q=b.dataset.fxplay.split("|"),sw=b.parentElement.querySelector("[data-fxsw]");ui.fxLast={ch:q[0],id:q[1],played:fxTry(q[0],q[1],sw)}},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.fxname)return;var q=t.dataset.fxname.split("|"),x=D.app.effects[q[0]][+q[1]];if(!x)return;
  edUndoOpen(true,t);x.name=t.value},true);
/* the self-test: the library's volumes, a style's roles and the templates' picks are behaviour (each row's ▸ shows it; a press role also
   reclasses the phone's buttons); a template zone's On/Off is data for Unity's PageTemplate except the Top bar of the pages tplHtml draws
   (the story, a block's page, a term, the gallery: their row changes the phone), and its row says so */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.effects\\.|D\\.theme\\.styles\\.\\d+\\.effects\\.|D\\.app\\.templates\\.\\d+\\.(zones\\.\\d+\\.pick|effects\\.)|D\\.app\\.templates\\.([02-5]\\.zones\\.\\d+|[13]\\.zones\\.[1-9]\\d*)\\.on$|"));
/* a role row's ▸: the style's pick played on the phone's kit (a motion on a button, a sound, a haptic) */
rowDemos(function(key){var m=/^D\.theme\.styles\.(\d+)\.effects\.(\w+)$/.exec(key);if(!m)return;var r=fxRole(m[2]);if(!r)return;var sel='.ts-kit__comp[data-comp="button"] .ts-btn';
  return{view:compSpecView("button"),wait:0,scroll:sel,ring:sel,act:function(){var s=D.theme.styles[+m[1]],id=s&&s.effects?s.effects[m[2]]:"";fxTry(r[2],id,scr.querySelector(sel))}}});
rowDemos(function(key){var m=/^D\.app\.effects\.sound\.(\d+)\./.exec(key);if(m)return{wait:0,act:function(){var s=D.app.effects.sound[+m[1]];if(s)playSound(s.id,true)},ring:"#ph"}});
