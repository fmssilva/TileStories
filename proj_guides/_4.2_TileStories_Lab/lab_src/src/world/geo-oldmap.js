/* An old plan draped over the painting (round 80 → 100 % · The map, part 3, calls 178, 222; study _4.10 M8; the rules: world/geo-plan.js
   geoOldFit, geoOldPx): the look ml_oldmap (Library › 5.2 › Map layer looks, form Drape) used on 3.1 › On the wall (cue Button: Today's
   city's bar gains 1650 plan, Expert's alone: Fun never sees it). Its picture (the record tinoco_1650: Tinoco's plan of 1650, the ink alone)
   is laid on the painting in the painter's perspective: each wall spot goes to today's city through the wall's georeference (wallToGeo),
   then to the plan through the plan's own fit (its record's points); a grid of 40 x 28 cells, each pair of triangles drawn with its own
   affine map, baked once a fit into a canvas the plane's size, its ink recoloured in the time accent (--ts-time-highlight: the past's
   colour), then drawn each frame over a dark halo (--ts-text-halo), faint (the look's opacity), over a light dim. A cell
   above the hills' horizon (the eye's ray meets no ground) or off the plan is left empty. Its tag by its ink ("Tinoco's plan · 1650"),
   its credit while it shows, the guide's line once. Calm and Reduce Motion: a fade (the look's forms).
   Unity: MapLayerView's Drape kind (the plan's texture on the wall quad through a UV warp texture baked in the Editor from the same two
   maps; MapLayerAsset holds it). */
["ml_oldmap","ml_oldmap_tag","ml_oldmap_credit","ml_oldmap_line"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the fixed rules: the bake's grid; a node is kept when the eye's ray meets the ground within d_max metres inland and comes back within
   back_u units; the bake's resolution (canvas px a plane unit) */
var OLD_RULES={nx:40,ny:28,d_max:2500,back_u:3,res:2};
var OLD={sig:"",cv:null,box:null,said:false,t0:0,fit:null};
/* the old plan's use (cue Button) and its record; on for Expert only (M8's profiles: Fun hidden) */
function oldUse(){return mlUses().filter(function(m){return m.layer==="oldmap"})[0]||null}
function oldRec(){var u=oldUse();return u&&u.u.media?mediaRec(u.u.media):null}
function oldOn(){return!!oldUse()&&!mlFun()}
/* the plan's fit (once a record) */
function oldFit(R){R=R||oldRec();if(!R||!R.geo)return null;var sig=JSON.stringify([R.id,R.geo,D.wall.geo.shore]);if(OLD.fitSig!==sig){OLD.fit=geoOldFit(R.geo);OLD.fitSig=sig}return OLD.fit}
/* the bake: the grid's nodes (wall -> today's city -> the draft's pixels), each cell's two triangles drawn with their affine maps into a
   canvas the plane's size; -> {cv, box (the drape's extent on the wall), cells} */
function oldBake(I,R){var F=geoNow(),OF=oldFit(R),pl=D.wall.plane,ink=themeVar("--ts-time-highlight"),sig=GEO.sig+"|"+R.id+"|"+JSON.stringify(R.geo)+"|"+ink;if(!F||!F.cams||!OF||!I.ok)return null;if(OLD.sig===sig&&OLD.cv)return OLD;
  var nx=OLD_RULES.nx,ny=OLD_RULES.ny,N=[],G0=R.geo,k=+G0.k||1,c0=G0.crop||[0,0],W=I.im.naturalWidth,H=I.im.naturalHeight;
  for(var j=0;j<=ny;j++)for(var i=0;i<=nx;i++){var x=pl.w*i/nx,y=pl.h*j/ny,g=wallToGeo(x,y,F),ok=false,u=0,v=0;
    if(g&&g.d<OLD_RULES.d_max){var b=geoToWall(g.lat,g.lon,g.z,F);if(b&&Math.hypot(b.x-x,b.y-y)<=OLD_RULES.back_u){var p=geoOldPx(OF,g.lat,g.lon);u=(p[0]-c0[0])*k;v=(p[1]-c0[1])*k;ok=u>-W&&u<2*W&&v>-H&&v<2*H}}
    N.push({x:x,y:y,u:u,v:v,ok:ok})}
  var cv=document.createElement("canvas");cv.width=Math.round(pl.w*OLD_RULES.res);cv.height=Math.round(pl.h*OLD_RULES.res);var c=cv.getContext("2d"),s=OLD_RULES.res,box=null,cells=0;c.scale(s,s);
  var tri=function(a,b,d){// the source triangle (the draft's px) onto the wall's (the plane's units): solve the affine map, clip, draw
    var den=(a.u*(b.v-d.v)+b.u*(d.v-a.v)+d.u*(a.v-b.v));if(Math.abs(den)<1e-9)return;
    var m11=(a.x*(b.v-d.v)+b.x*(d.v-a.v)+d.x*(a.v-b.v))/den,m12=(a.x*(d.u-b.u)+b.x*(a.u-d.u)+d.x*(b.u-a.u))/den,m13=(a.x*(b.u*d.v-d.u*b.v)+b.x*(d.u*a.v-a.u*d.v)+d.x*(a.u*b.v-b.u*a.v))/den,
      m21=(a.y*(b.v-d.v)+b.y*(d.v-a.v)+d.y*(a.v-b.v))/den,m22=(a.y*(d.u-b.u)+b.y*(a.u-d.u)+d.y*(b.u-a.u))/den,m23=(a.y*(b.u*d.v-d.u*b.v)+b.y*(d.u*a.v-a.u*d.v)+d.y*(a.u*b.v-b.u*a.v))/den;
    // the clip grown by a hair so neighbouring triangles leave no seam
    var cx=(a.x+b.x+d.x)/3,cy=(a.y+b.y+d.y)/3,gr=function(q){return[q.x+(q.x-cx)*0.04,q.y+(q.y-cy)*0.04]},A0=gr(a),B0=gr(b),D0=gr(d);
    c.save();c.beginPath();c.moveTo(A0[0],A0[1]);c.lineTo(B0[0],B0[1]);c.lineTo(D0[0],D0[1]);c.closePath();c.clip();c.transform(m11,m21,m12,m22,m13,m23);c.drawImage(I.im,0,0);c.restore()};
  for(var j2=0;j2<ny;j2++)for(var i2=0;i2<nx;i2++){var a=N[j2*(nx+1)+i2],b=N[j2*(nx+1)+i2+1],d=N[(j2+1)*(nx+1)+i2],e=N[(j2+1)*(nx+1)+i2+1];if(!(a.ok&&b.ok&&d.ok&&e.ok))continue;
    // a cell off the plan's picture draws nothing: skip it, so the extent is the plan's
    if(Math.max(a.u,b.u,d.u,e.u)<0||Math.min(a.u,b.u,d.u,e.u)>W||Math.max(a.v,b.v,d.v,e.v)<0||Math.min(a.v,b.v,d.v,e.v)>H)continue;
    tri(a,b,e);tri(a,e,d);cells++;box=box?{x0:Math.min(box.x0,a.x),y0:Math.min(box.y0,a.y),x1:Math.max(box.x1,e.x),y1:Math.max(box.y1,e.y)}:{x0:a.x,y0:a.y,x1:e.x,y1:e.y}}
  // the ink in the past's colour (its alpha kept): it reads on the blue and the white of the tiles over its halo
  c.globalCompositeOperation="source-in";c.fillStyle=ink;c.fillRect(0,0,pl.w,pl.h);c.globalCompositeOperation="source-over";
  OLD.sig=sig;OLD.cv=cv;OLD.box=box;OLD.cells=cells;return OLD}
/* the layer drawn by map-layers' loop: the bake, faint (the look's opacity, faded in), its tag asked for by its ink's top */
function mlOldmap(e,r,env){if(!oldOn())return;var R=oldRec(),I=R?whImg(R.file):null;if(!I)return;var B=oldBake(I,R);if(!B||!B.cv||!B.box)return;var o=r.o,now=performance.now()/1000,
    d=Math.max(0.01,(+o.reveal_s||1.2)/(r.fx.form==="reduced"?1000:1)),k=Math.min(1,(now-Math.max(OLD.t0,ui.city.t0||0))/d),pl=D.wall.plane,x=e.ctx;if(k<1)WORLD.busy=true;
  x.save();x.globalAlpha=env.a*k*(+o.opacity||0.5);x.shadowColor=themeVar("--ts-text-halo");x.shadowBlur=3*e.dpr;x.drawImage(B.cv,0,0,pl.w,pl.h);x.restore();OLD.k=k;OLD.a=env.a*k*(+o.opacity||0.5);
  var pt=wallLabelPt({label_pt:13}),u=1/e.sc,bx=B.box;ML.pend.push({kind:"old",id:"oldmap",lines:[TXT("ml_oldmap_tag")],font:[mlFont(700)],pt:pt,col:themeVar("--ts-map-ink"),
    // by its ink: its top first, then a grid over it (the screen shows only a part of it)
    at:[{x:(bx.x0+bx.x1)/2,y:bx.y0+pt*u*1.4}].concat([0.2,0.4,0.6,0.8].reduce(function(o,fy){return o.concat([0.25,0.5,0.75].map(function(fx){return{x:bx.x0+(bx.x1-bx.x0)*fx,y:bx.y0+(bx.y1-bx.y0)*fy}}))},[]))});
  if(!OLD.said&&k>0.3){OLD.said=true;say(TXT("ml_oldmap_line"),function(){},function(){})}}
on("ml.layer",function(k,on){if(k==="oldmap"&&on){OLD.t0=performance.now()/1000;OLD.said=false}});
/* the Editor: 3.1 › Tracking › Georeference › The old plans (passive): each old plan's points and fit, and the part of the painting it reaches */
function oldRowsHtml(){var R=oldRec();if(!R||!R.geo)return"";var OF=oldFit(R),I=whImg(R.file),B=I&&I.ok?oldBake(I,R):null;
  return rowRo("The old plans",R.name+": "+(OF?OF.n+" points on the plan, median "+OF.median_m+" m (affine, then a spline)":"fewer than three points")+(B&&B.box?" · it reaches the painting from x "+Math.round(B.box.x0)+" to "+Math.round(B.box.x1)+" ("+B.cells+" cells)":""),
    "Passive (_4.10 M8): an old plan's own control points are its record's (Library › All media › "+R.id+": a feature drawn on the plan and its spot today), never the wall's. Its picture is laid on the painting through the wall's georeference and the plan's fit, baked once a fit. Shown by Today's city's 1650 plan switch, Expert's (Library › 5.2 › Map layer looks › "+effectResolve(oldUse().u).id+").")}
/* the voice registry: the line (Expert's: Fun never sees the plan) */
on("voice.lines",function(V){V.add("world/geo-oldmap","Today's city · the 1650 plan ("+(AUDN.expert||"expert")+")",V.tx("ml_oldmap_line"))});
