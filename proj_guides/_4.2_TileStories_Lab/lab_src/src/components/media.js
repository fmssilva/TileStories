/* Media (merge P3.3b1, the Global Styles approvals: merge plan §5 call 24 G1; COMPONENT_MAP §2.2 "Media frame"). The Media frame draws
   every block picture: one corner (the medium radius, or the arch), the letterbox ground under the picture (--ts-video-letterbox), and one
   overlay child that dims the picture in dark (--ts-picture-dim: none in light, black at 8 % in dark, call 17 F27), so a photo never glares
   next to the dimmed UI. The hero keeps its own shade (F27). A use sets its own shape and bleed when its element has them (an element's
   Frame and Width, Detail Card › 4.3); every other picture takes the app's (this component's options). Unity: MediaFrame (new), a rounded
   overflow-hidden element with the picture inside and one tinted overlay child; the arch a mask sprite; Playful's frame its outline sprite. */
var KIT_MEDIA={cap:T("The Ribeira Palace from the river, about 1662.","O Paço da Ribeira visto do rio, cerca de 1662."),credit:T("Dirk Stoop","Dirk Stoop"),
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
    ["fill","fills its host with no corner (the viewer, the player)"],["over","what sits on the picture: a tag, a pin, a play disc"],["caption","its words and credit under it"]],
  // p: {pic (html), bg (a picture's url), cls (the host's layout class), attrs, style, over (html), shape, bleed, wide, fill, caption, credit}
  html:function(p){var mods=[p.shape,p.bleed,p.wide?"wide":"",p.fill?"fill":""],style=(p.bg?"background-image:url("+p.bg+");":"")+(p.style||"");
    var fr='<div class="'+compCls("media",mods)+(p.cls?" "+p.cls:"")+'"'+(style?' style="'+style+'"':"")+(p.attrs||"")+'>'+(p.pic||"")+'<i class="ts-media__dim" aria-hidden="true"></i>'+(p.over||"")+'</div>';
    return p.caption?'<figure class="ts-media__fig">'+fr+'<figcaption class="ts-media__caption">'+esc(p.caption)+(p.credit?' <small>'+esc(p.credit)+'</small>':"")+'</figcaption></figure>':fr},
  kit:function(){var img=function(k){return'<img alt="" src="'+mediaSrc(k)+'">'},M=function(p){return compHtml("media",p)};
    return kitRow("The app's frame · dim in dark, a caption",M({pic:img("media:paco_gallery_3"),cls:"ts-kit__media",caption:L(KIT_MEDIA.cap),credit:L(KIT_MEDIA.credit),wide:true,over:'<span class="ts-kit__mtag">'+compHtml("badge",{text:L(KIT_MEDIA.tag),tag:true})+'</span>'}),"col")+
      kitRow("Arch · a use's own shape",M({pic:img("media:paco_gallery_1"),cls:"ts-kit__media ts-kit__media--tall",shape:"arch",caption:L(KIT_MEDIA.arch)}),"col")+
      kitRow("Bleed · a wide picture to the edges",'<div class="ts-kit__gutter">'+M({bg:mediaSrc("media:paco_hero"),cls:"ts-kit__media",bleed:"bleed",wide:true,caption:L(KIT_MEDIA.bleed)})+'</div>',"col")}});
