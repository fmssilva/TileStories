/* Media (merge P3.3b1, the Global Styles approvals: merge plan §5 call 24 G1; COMPONENT_MAP §2.2 "Media frame"). The Media frame draws
   every block picture: one corner (the medium radius, or the arch), the letterbox ground under the picture (--ts-video-letterbox), and one
   overlay child that dims the picture in dark (--ts-picture-dim: none in light, black at 8 % in dark, call 17 F27), so a photo never glares
   next to the dimmed UI. The hero keeps its own shade (F27). A use sets its own shape and bleed when its element has them (an element's
   Frame and Width, Detail Card › 4.3); every other picture takes the app's (this component's options). Unity: MediaFrame (new), a rounded
   overflow-hidden element with the picture inside and one tinted overlay child; the arch a mask sprite; Playful's frame its outline sprite.
   Merge P6.5 (one media frame for every media kind): the frame also holds what a medium shows ON it, the same way for each kind:
   - its tag (top left: what it is before the tap, "Vídeo · 0:55", "360°", "3D"), the Badge;
   - ONE control (the Icon button over the picture): Play in its middle (main, L: a video, an audio's cover) or Full screen at its corner
     (S in a 48 pt target: a gallery picture, Before and After, 3D, 360); mediaPlayButton is the play button every host draws;
   - the picture's slow zoom at rest (drift: the Slow Zoom look through effectResolve, still under Calm and Reduce Motion; Unity: a scale
     tween on the picture inside the frame);
   - its caption and credit: given, or read from the picture's record (rec: media:<id>, its caption and credit, Library › 5.1).
   Unity: MediaFrame's tag slot, control slot (IconButtonView) and caption label; MediaDriftRule (the Slow Zoom look). */
var KIT_MEDIA={video:T("Video · 0:55","Vídeo · 0:55"),cap:T("The Ribeira Palace from the river, about 1662.","O Paço da Ribeira visto do rio, cerca de 1662."),credit:T("Dirk Stoop","Dirk Stoop"),
  tag:T("Then","Antes"),arch:T("The royal chapel","A capela real"),bleed:T("To the card's edges","Até às margens do cartão")};

/* ----- Media frame ----- */
componentDef("media",{name:"Media frame",family:"media",cls:"ts-media",unity:"MediaFrame (new): overflow hidden, the picture inside, one overlay child tinted --ts-picture-dim; the arch a mask sprite; Playful's frame an outline sprite",
  options:[{key:"dim",label:"Dim in dark",values:["off","standard"],labels:["Off","Standard"],def:"standard",
      help:"Standard: in dark mode every block picture takes the picture dim (black at 8 %, call 17 F27), so a photo does not glare next to the dimmed card; in light mode nothing changes. Off: pictures at full strength in dark too. The hero keeps its own shade either way."},
    {key:"shape",label:"Shape",values:["rounded","arch"],labels:["Rounded","Arch"],def:"rounded",
      help:"The corner of every block picture. Rounded: the medium radius (it follows Roundness). Arch: a rounded top over square-ish feet (Unity: a mask sprite). A picture element's own Frame (Detail Card › Blocks › its element look) wins over this."},
    {key:"bleed",label:"Bleed",values:["off","on"],labels:["Off","On"],def:"off",
      help:"On: a wide picture (a block's main picture, a video, a pair) runs to the card's edges, past the gutter, with no corner. Off: inside the gutter. A picture element's own Width wins over this; small pictures (thumbnails, answers) never bleed."}],
  props:[["picture","an <img>, or its file as the frame's background"],["shape","rounded / arch: the use's own (an element's Frame)"],["bleed","inset / bleed: the use's own (an element's Width); only a wide picture bleeds"],
    ["fill","fills its host with no corner (the viewer, the player)"],["over","what sits on the picture: a pin, a hint, a canvas"],["tag","what it is, at its top left (the Badge)"],
    ["control","play (its middle) / expand (its corner): the one control on a medium (the Icon button)"],["drift","the picture's slow zoom at rest (the Slow Zoom look)"],
    ["caption","its words and credit under it, given or the record's (rec)"]],
  // p: {pic (html), bg (a picture's url), cls (the host's layout class), attrs, style, over (html), shape, bleed, wide, fill, tag (words),
  //    control ("play" | "expand"), ctl ({attrs, aria, playing}: the control's hooks), drift, rec (media:<id>: its caption and credit), caption, credit}
  html:function(p){var mods=[p.shape,p.bleed,p.wide?"wide":"",p.fill?"fill":"",p.drift&&mediaDriftOn()?"drift":""],style=(p.bg?"background-image:url("+p.bg+");":"")+(p.style||"");
    var r=p.rec?mediaRec(p.rec):null,cap=p.caption!=null?p.caption:r&&r.caption?L(r.caption):"",cred=p.credit!=null?p.credit:r&&cap?mediaCredit(r):"";
    /* the record's alt text (Library › 5.1): what a screen reader says for the frame */
    var alt=r&&r.alt?L(r.alt):"";
    var fr='<div class="'+compCls("media",mods)+(p.cls?" "+p.cls:"")+'"'+(style?' style="'+style+'"':"")+(alt?' role="img" aria-label="'+esc(alt)+'"':"")+(p.attrs||"")+'>'+(p.pic||"")+'<i class="ts-media__dim" aria-hidden="true"></i>'+(p.over||"")+
      (p.tag?'<span class="ts-media__tag">'+compHtml("badge",{text:p.tag,tag:true})+'</span>':"")+(p.control?mediaControlHtml(p.control,p.ctl||{}):"")+'</div>';
    return cap?'<figure class="ts-media__fig">'+fr+'<figcaption class="ts-media__caption">'+esc(cap)+(cred?' <small>'+esc(cred)+'</small>':"")+'</figcaption></figure>':fr},
  kit:function(){var img=function(k){return'<img alt="" src="'+mediaSrc(k)+'">'},M=function(p){return compHtml("media",p)};
    return kitRow("The app's frame · dim in dark, a caption",M({pic:img("media:paco_gallery_3"),cls:"ts-kit__media",caption:L(KIT_MEDIA.cap),credit:L(KIT_MEDIA.credit),wide:true,over:'<span class="ts-kit__mtag">'+compHtml("badge",{text:L(KIT_MEDIA.tag),tag:true})+'</span>'}),"col")+
      kitRow("Arch · a use's own shape",M({pic:img("media:paco_gallery_1"),cls:"ts-kit__media ts-kit__media--tall",shape:"arch",caption:L(KIT_MEDIA.arch)}),"col")+
      kitRow("Bleed · a wide picture to the edges",'<div class="ts-kit__gutter">'+M({bg:mediaSrc("media:paco_hero"),cls:"ts-kit__media",bleed:"bleed",wide:true,caption:L(KIT_MEDIA.bleed)})+'</div>',"col")+
      kitRow("On a medium · its tag, its one control, the record's caption",M({pic:img("media:paco_hero"),cls:"ts-kit__media",wide:true,tag:L(KIT_MEDIA.video),control:"play",drift:true,rec:"media:paco_hero"})+
        M({pic:img("media:paco_gallery_2"),cls:"ts-kit__media",wide:true,tag:"360°",control:"expand",ctl:{aria:TXT("pano_full")},rec:"media:paco_gallery_2"}),"col")}});
/* the one play button a medium shows (a video's, an audio's): the Icon button, main, L; over its picture, or on its panel (an audio with
   no cover); playing: Pause */
function mediaPlayButton(playing,attrs,aria,onPanel){return compHtml("iconButton",{icon:playing?"pause":"play",kind:"main",size:"l",fill:true,over:!onPanel,aria:aria||TXT(playing?"audio_pause":"audio_play"),attrs:attrs||""})}
/* the one control on a medium: Play in its middle, or Full screen at its corner (the Icon button, S, glass over the picture) */
function mediaControlHtml(kind,c){return'<span class="ts-media__ctl ts-media__ctl--'+kind+'">'+(kind==="play"?mediaPlayButton(c.playing,c.attrs,c.aria):
  compHtml("iconButton",{icon:"expand",size:"s",over:true,aria:c.aria,attrs:c.attrs||""}))+'</span>'}
/* the picture's slow zoom at rest: the Slow Zoom look (still under Calm and Reduce Motion, effectResolve) */
function mediaDriftOn(){var r=effectResolve({look:"self_zoom"});return!!r&&r.fx.form!=="still"}
