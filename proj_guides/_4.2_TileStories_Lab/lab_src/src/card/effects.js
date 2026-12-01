/* Effects: the section edges and the line dividers (edgeSvg, lineSvg, effectArt). Each draws a card effect look (Detail Card › 4.4) as
   the resolver gives it (core/effects.js effectResolve): its knobs, and its form (a moving effect stays still under Calm and Reduced). */
function mtile(c){return TILE}

/* ---------- effects: edges and line dividers ---------- */
function edgeSvg(f){var ans=firstAnswer("edgeSvg.answer",f);if(ans!==undefined)return ans;var o=f.o,h=o.h||30,col=colourVar(o.colour),W=390,p="";
  if(f.id==="e_wave")p='<path d="M0 '+h+'V'+h*.55+'C48 '+h*.2+' 98 '+h*.15+' 150 '+h*.45+'S262 '+h*.9+' 318 '+h*.6+'S372 '+h*.25+' 390 '+h*.35+'V'+h+'Z" fill="currentColor" opacity=".18"/>';
  if(f.id==="e_multiwave"){[[.18,.3],[.12,.5],[.25,.7]].forEach(function(a,i){var y=h*a[1];p+='<path d="M0 '+h+'V'+y+'C80 '+(y-h*.25)+' 140 '+(y+h*.2)+' 210 '+y+'S330 '+(y-h*.3)+' 390 '+(y+h*.05)+'V'+h+'Z" fill="currentColor" opacity="'+a[0]+'"/>'})}
  if(f.id==="e_torn"){var d="M0 "+h,x=0,seed=7;while(x<=W){seed=(seed*9301+49297)%233280;var y=h*.25+(seed/233280)*h*.5;d+=" L"+x+" "+y.toFixed(1);x+=6+(seed%7)}d+=" L390 "+h+"Z";p='<path d="'+d+'" fill="currentColor" opacity=".22"/>'}
  if(f.id==="e_arches"){var w=39;for(var i=0;i<10;i++){var x0=i*w;p+='<path d="M'+x0+' '+h+'V'+(h*.45)+'A'+(w/2)+' '+(w/2)+' 0 0 1 '+(x0+w)+' '+(h*.45)+'V'+h+'Z" fill="currentColor" opacity=".2"/><path d="M'+(x0+4)+' '+h+'V'+(h*.5)+'A'+(w/2-4)+' '+(w/2-4)+' 0 0 1 '+(x0+w-4)+' '+(h*.5)+'V'+h+'" fill="none" stroke="currentColor" stroke-opacity=".5"/>'}}
  if(f.id==="e_skyline"){var b=[[0,.55],[22,.4],[40,.62],[64,.35],[78,.5],[100,.3],[112,.45],[140,.58],[160,.42],[176,.2],[188,.42],[212,.5],[236,.36],[252,.6],[276,.46],[300,.28],[316,.5],[340,.4],[364,.56],[390,.5]],d2="M0 "+h;
    b.forEach(function(q,i){var nx=i<b.length-1?b[i+1][0]:390;d2+=" L"+q[0]+" "+(h*q[1]).toFixed(1)+" L"+nx+" "+(h*q[1]).toFixed(1)});d2+=" L390 "+h+"Z";
    p='<path d="'+d2+'" fill="currentColor" opacity=".25"/><path d="M168 '+(h*.42)+'A14 14 0 0 1 196 '+(h*.42)+'Z" fill="currentColor" opacity=".35"/><rect x="180" y="'+(h*.05)+'" width="4" height="'+(h*.15)+'" fill="currentColor" opacity=".4"/><rect x="100" y="'+(h*.1)+'" width="8" height="'+(h*.2)+'" fill="currentColor" opacity=".3"/><rect x="296" y="'+(h*.12)+'" width="8" height="'+(h*.16)+'" fill="currentColor" opacity=".3"/>'}
  if(f.id==="e_diamonds"){for(var j=0;j<20;j++){var cx=j*20+10;p+='<path d="M'+cx+' '+(h*.2)+'L'+(cx+10)+' '+(h*.55)+'L'+cx+' '+(h*.9)+'L'+(cx-10)+' '+(h*.55)+'Z" fill="'+(j%3===1?"currentColor":"none")+'" fill-opacity=".35" stroke="currentColor" stroke-opacity=".6"/>'}p+='<rect y="'+(h*.55)+'" width="390" height="'+(h*.45)+'" fill="currentColor" opacity=".12"/>'}
  if(f.id==="e_calcada"){for(var r=0;r<3;r++)for(var k=0;k<56;k++){var xx=k*7+3,yy=h*.5+Math.sin(k/4+r*.9)*h*.22+(r-1)*h*.18;p+='<circle cx="'+xx+'" cy="'+yy.toFixed(1)+'" r="2.4" fill="currentColor" opacity="'+(r===1?.75:.3)+'"/>'}}
  /* not an icon (the card edge strip of tiles): drawn here, Unity Painter2D */
  if(f.id==="e_tiles"){var n=Math.ceil(W/(h+1));for(var t=0;t<n;t++)p+='<g transform="translate('+(t*(h+1))+' 0) scale('+(h/24)+')">'+TILE.replace(/<svg[^>]*>|<\/svg>/g,"")+'</g>'}
  if(f.id==="e_mosaic"){var rows=4;for(var c=0;c<56;c++){var mid=1.5+1.45*Math.sin(2*Math.PI*c/14);for(var rr=0;rr<rows;rr++){var dd=Math.abs(rr-mid),a=dd<.8?.92:dd<1.7?.42:.14;p+='<rect x="'+c*7+'" y="'+(rr*7)+'" width="6" height="6" rx="1.5" fill="currentColor" opacity="'+a+'"/>'}}h=28}
  /* not an icon (the card edge band, width-driven): drawn here, Unity Painter2D */
  return '<svg class="edge" viewBox="0 0 390 '+h+'" preserveAspectRatio="none" style="height:'+h+'px;color:'+col+'">'+p+'</svg>';}
function lineSvg(f){var col=colourVar(f.o.colour),m="";
  if(f.id==="l_hair")return '<div class="el-div" style="background:'+col+';opacity:.35"></div>';
  /* not an icon (a tile ornament, a picture of shapes): drawn here, Unity a sprite */
  if(f.id==="l_tile")m='<svg width="22" height="22" viewBox="0 0 24 24">'+TILE.replace(/<svg[^>]*>|<\/svg>/g,"")+'</svg>';
  /* not an icon (a fleur ornament): drawn here, Unity a sprite */
  if(f.id==="l_fleur")m='<svg width="30" height="26" viewBox="0 0 30 26"><path d="M15 1C18 6 18 10 15 14C12 10 12 6 15 1ZM15 14C20 9 27 10 27 15C27 19 22 19 20 16C22 21 17 23 15 18C13 23 8 21 10 16C8 19 3 19 3 15C3 10 10 9 15 14ZM9 21H21" fill="currentColor" stroke="currentColor" stroke-width=".6"/></svg>';
  /* not an icon (a diamond rule ornament): drawn here, Unity a sprite */
  if(f.id==="l_diamond")m='<svg width="56" height="16" viewBox="0 0 56 16"><path d="M28 1L35 8L28 15L21 8Z" fill="currentColor"/><path d="M15 4L19 8L15 12L11 8Z M41 4L45 8L41 12L37 8Z" fill="none" stroke="currentColor"/></svg>';
  /* not an icon (a scroll rule ornament): drawn here, Unity a sprite */
  if(f.id==="l_scroll")m='<svg width="70" height="18" viewBox="0 0 70 18"><path d="M35 3L39 9L35 15L31 9Z" fill="currentColor"/><path d="M27 9C23 3 15 3 15 9C15 13 21 13 21 9 M43 9C47 3 55 3 55 9C55 13 49 13 49 9" fill="none" stroke="currentColor" stroke-width="1.4"/></svg>';
  /* not an icon (a dots rule ornament): drawn here, Unity a sprite */
  if(f.id==="l_dots")m='<svg width="70" height="16" viewBox="0 0 70 16"><circle cx="20" cy="8" r="2" fill="currentColor"/><circle cx="27" cy="8" r="2.6" fill="currentColor"/><path d="M35 1L37 6L42 6L38 9L40 14L35 11L30 14L32 9L28 6L33 6Z" fill="currentColor"/><circle cx="43" cy="8" r="2.6" fill="currentColor"/><circle cx="50" cy="8" r="2" fill="currentColor"/></svg>';
  return '<div class="lined" style="color:'+col+'">'+m+'</div>';}
// A card effect look drawn alone (the Editor's and the demo screen's sample): resolved first, so it shows the form it plays in now
function effectArt(look){var f=effectResolve({look:look.id});if(!f)return "";var ans=firstAnswer("effectArt.answer",f);if(ans!==undefined)return ans;if(f.grp==="edge")return '<div class="edgebox">'+edgeSvg(f)+'</div>';if(f.grp==="line")return '<div style="padding:4px 20px">'+lineSvg(f)+'</div>';
  if(f.id==="x_fade")return '<div class="fadeband" style="background-image:url('+mediaSrc("media:paco_gallery_1")+');--fh:'+f.o.h+'px"></div>';
  if(f.id==="x_tone")return '<div class="toneband" style="background-image:url('+mediaSrc("media:paco_hero")+')"><div class="tn" style="--tn-w:'+(130*f.o.spread)+'%;--tn-h:'+(75*f.o.spread)+'%"></div><div class="w">The Ribeira Palace</div></div>';
  /* not an icon (a reveal tile, a picture of shapes): drawn here, Unity a sprite */
  if(f.id==="x_reveal"){var n=15,t="";for(var i=0;i<n;i++)t+='<span class="t" style="transition-delay:'+(i*45)+'ms;width:24px;height:24px;display:block">'+TILE.replace("<svg",'<svg width="24" height="24"')+'</span>';
    return '<div class="tilerow" style="gap:1px;padding:4px 0">'+t+'</div><div class="ctrl" style="padding:0 14px 12px"><button type="button" data-reveal-play>&#9654; Play the reveal</button><span style="font-size:var(--ts-size-eyebrow);color:var(--ts-ink-2);align-self:center">Replay: '+(D.blocks.replay==="every"?"Every Pass":"Once")+' (Motion)</span></div>';}
  if(f.id==="x_drift"){var g=effectResolve({look:"e_mosaic"});return '<div style="overflow:hidden"><div class="'+(f.fx.form==="still"?"":"drift")+'" style="width:780px;display:flex;animation-duration:'+Math.max(4,390/Math.max(1,f.o.speed))+'s">'+edgeSvg(g).replace('class="edge"','class="edge" style="width:390px;flex:none;height:28px;color:var(--fam)"')+edgeSvg(g).replace('class="edge"','class="edge" style="width:390px;flex:none;height:28px;color:var(--fam)"')+'</div></div>';}
  return "";}
/* ----- effects: light and the own strip (their looks in core/state.js) ----- */
/* not an icon (the edge blocks, width-driven): drawn here, Unity Painter2D */
on("edgeSvg.answer",function(f){if(f.id!=="e_own")return;var h=f.o.h||24,p="";for(var x=0;x<390;x+=h)p+='<rect x="'+x+'" y="0" width="'+(h-2)+'" height="'+h+'" rx="3" fill="currentColor" opacity="'+((x/h)%2?.3:.75)+'"/>';return '<svg class="edge" viewBox="0 0 390 '+h+'" preserveAspectRatio="none" style="height:'+h+'px;color:'+colourVar(f.o.colour)+'">'+p+'</svg>'});
on("effectArt.answer",function(f){if(f.id==="x_glass")return '<div class="gsec ts-frame ts-frame--section ts-frame--glass ts-frame--c-media" style="--fam:var(--ts-family-media);height:90px;border-radius:14px;margin:8px 14px"></div>';if(f.id==="x_rim")return '<div style="padding:10px 14px"><div class="bprev rimlit" style="--fam:var(--ts-family-stories);height:70px;margin:0"></div></div>'});
