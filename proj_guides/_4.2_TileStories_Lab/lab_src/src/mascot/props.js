/* The mascot's props (round P10.11, call 190 a; study _4.9 F6; Unity PROPOSED: MascotProp, a prefab attached to the model's head bone,
   with its sprite for the 2D surfaces): look assets of Guide › 7.1 (the mascot's look), reusable by any cameo.
   - A cameo beat names its prop (a story beat's teller.prop). While the cameo speaks the guide wears it (azPropWear), and takes it off
     for its own line after (azPropOff): on every surface the guide shows on (the wall, the reel's cameo card, the card's dock).
   - The 3D model wears it on its head bone (Azu3D.prop: a $0 three.js draft built here, azPropMesh, in the head's units); a host still
     showing the model's picture (the fallback, or a second host while the live canvas is elsewhere) gets the drawn sprite on its head
     (AZPROPS, mascot/play.js's art: the props' one DATA region).
   - Reduce Motion or Calm: the prop appears; otherwise it drops onto the head and settles (Azu3D's frame; the sprite's CSS).
   State: D.guide.props (the author's), G.azProp (what the guide wears now). */
D.guide.props=[{id:"wig",name:T("The powdered wig","A peruca empoada"),shape:"wig"},{id:"captain_hat",name:T("The captain's hat","O chapéu de capitão"),shape:"tricorn"}];
scopeDeclare("D.guide.props.*.name","words");
G.azProp=null;
/* the flourish (code: the prop's drop onto the head, s; its overshoot) */
var PROP_RULES={drop_s:0.45,over:0.18};
function propById(id){return(D.guide.props||[]).filter(function(p){return p.id===id})[0]||null}
/* the prop has no flourish: Reduce Motion, or Calm (_4.9 F6: no prop animation) */
function propStill(){return motionOf("mascot")!=="play"||motionCalm()}
/* the guide puts a prop on (by: who asked, for the log) */
function azPropWear(id,by){var p=propById(id);if(!p){azPropOff();return false}if(G.azProp&&G.azProp.id===id)return true;
  G.azProp={id:id,by:by||"",t0:performance.now(),still:propStill()};Azu3D.prop(id);azPropPaint();emit("prop.worn",id);return true}
/* and takes it off */
function azPropOff(){if(!G.azProp)return;var id=G.azProp.id;G.azProp=null;Azu3D.prop(null);azPropPaint();emit("prop.off",id)}
/* the 2D sprite on each guide host that shows the model's picture (the live canvas wears the 3D prop itself) */
function azPropHosts(){return[].slice.call(ph.querySelectorAll(".azwalker,.mascot,.azfab,.st-guide,.azpeek-in"))}
function azPropPaint(){var id=G.azProp&&G.azProp.id;azPropHosts().forEach(function(h){var live=!!h.querySelector("canvas.az3d"),s=h.querySelector(":scope > .az-prop");
    if(!id||live){if(s)s.remove();return}if(s&&s.dataset.prop===id)return;if(s)s.remove();
    h.insertAdjacentHTML("beforeend",'<span class="az-prop'+(G.azProp.still?" az-prop--still":"")+'" data-prop="'+esc(id)+'" aria-hidden="true">'+(AZPROPS[id]||"")+'</span>')})}
setInterval(function(){if(G.azProp||ph.querySelector(".az-prop"))azPropPaint()},200);
/* the prop's 3D draft in the head's units (1 = the head's height, the origin at the head's top, +z toward the visitor): its art's colours
   (PROP_ART), three.js primitives only. Unity: the same shapes as a mesh prefab, or the artist's model, on the head bone */
function azPropMesh(T,id){var p=propById(id),A=PROP_ART[id];if(!p||!A)return null;var g=new T.Group(),m=function(c,r){return new T.MeshStandardMaterial({color:new T.Color(c),roughness:r==null?.8:r,metalness:0})},
    add=function(geo,mat,x,y,z,rx,ry,rz){var o=new T.Mesh(geo,mat);o.position.set(x||0,y||0,z||0);o.rotation.set(rx||0,ry||0,rz||0);g.add(o);return o};
  if(p.shape==="wig"){var pw=m(A.powder),sh=m(A.shade);
    // the cap over the crown, the two rolls each side (at the ears), the queue at the back with its ribbon
    add(new T.SphereGeometry(.62,28,16,0,Math.PI*2,0,Math.PI*.56),pw,0,-.34,0);
    [-1,1].forEach(function(s){[-.56,-.8].forEach(function(y,i){add(new T.CylinderGeometry(.14-i*.02,.14-i*.02,.62,16),i?sh:pw,s*(.6+i*.02),y,-.02,Math.PI/2)})});
    add(new T.CylinderGeometry(.09,.06,.5,12),pw,0,-.86,-.56,.25);add(new T.BoxGeometry(.3,.12,.06),m(A.ribbon,.5),0,-.66,-.6)}
  else if(p.shape==="tricorn"){var nv=m(A.felt,.9),gd=m(A.gold,.4);
    // the crown, the brim, three cocked sides (a point to the front) with the gold edge, the cockade
    add(new T.CylinderGeometry(.42,.5,.34,28),nv,0,-.08,0);add(new T.CylinderGeometry(.84,.84,.05,32),nv,0,-.26,0);
    [Math.PI/3,Math.PI,-Math.PI/3].forEach(function(a){var f=add(new T.BoxGeometry(.98,.3,.05),nv,Math.sin(a)*.62,-.12,Math.cos(a)*.62,0,a,0);f.rotateX(-.35);
      var t=add(new T.BoxGeometry(.98,.035,.06),gd,Math.sin(a)*.66,.03,Math.cos(a)*.66,0,a,0);t.rotateX(-.35)});
    add(new T.SphereGeometry(.09,12,8),gd,0,-.06,.74);
    // the captain's white plume, curling back over the crown (his hat reads apart from any hat the model wears)
    var pl=add(new T.SphereGeometry(.16,14,10),m(A.plume,.95),.18,.2,-.05,0,0,-.6);pl.scale.set(.75,2.3,.75)}
  return g}

/* ----- the Editor: Guide › 7.1 › Look › Props (the look assets: each prop, its name in place, who wears it, Try) ----- */
/* who wears a prop: each story's cameo beats that name it (derived, never typed) */
function propUses(id){var out=[];(typeof storyList==="function"?storyList():[]).forEach(function(s){(s&&s.beats||[]).forEach(function(b){if(b.teller&&b.teller.prop===id)out.push(storyWord(s.name,{lang:"en"})+" · "+storyWord(b.teller.who,{lang:"en"}))})});return out}
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var list=(D.guide.props||[]).map(function(p,i){var u=propUses(p.id);return'<div class="mp-asset"><span class="mp-asset__pic" aria-hidden="true">'+(AZPROPS[p.id]||"")+'</span><div class="mp-asset__body">'+
      kWords(p.name,function(l){return'data-path="D.guide.props.'+i+'.name.'+l+'"'})+'<span class="uses">'+esc(u.length?"Worn by: "+u.join(" · "):"Worn by no cameo yet")+'</span></div>'+
      '<button class="ubtn sm" type="button" data-proptry="'+esc(p.id)+'">Try ▶</button></div>'}).join("");
  addRows(d,"s7mascot",row("Props",list+'<span class="atin"><button class="atplay" type="button" data-propdemo="1" title="Show the first prop on the guide" aria-label="Show the first prop on the guide">&#9656;</button></span>',"What the guide wears when a cameo speaks (a story beat's cameo names one, in 6.4): on at the cameo's line, off for the guide's own line after, on the wall, in the reel and in the card. One look asset each, reusable by any cameo: on the 3D model it sits on the head bone; on a still picture it is the drawn sprite. Reduce Motion and Calm: it appears, no flourish. Unity: MascotProp (a prefab attached to the head bone, its sprite for 2D surfaces).",true),"Walks to the wall");
  return d.innerHTML});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-proptry]");if(!t)return;e.preventDefault();e.stopPropagation();var id=t.dataset.proptry;
  if(G.on)stopTour();goScreen("main",{stop:"closed"});renderPhone(false);azPropWear(id,"the Editor's Try");clearTimeout(G.propTryT);G.propTryT=setTimeout(function(){if(G.azProp&&G.azProp.by==="the Editor's Try")azPropOff()},4000)},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(props|"));
rowDemos(function(key){if(/^D\.guide\.props\./.test(key))return{wall:true,wait:0,act:function(){goScreen("main",{stop:"closed"});renderPhone(false);azPropWear((D.guide.props[+key.split(".")[3]]||{}).id,"the Editor's demo")},ring:".azfab|.az-prop"}});
/* Props' ▸: the first prop on the guide, on the phone, ringed (a row demo) */
on("rowDemo.spec",function(key){if(key!=="guide:props")return;return{wall:true,wait:0,act:function(){if(G.on)stopTour();goScreen("main",{stop:"closed"});renderPhone(false);var p=(D.guide.props||[])[0];if(!p)return;azPropWear(p.id,"the Editor's Try");clearTimeout(G.propTryT);G.propTryT=setTimeout(function(){if(G.azProp&&G.azProp.by==="the Editor's Try")azPropOff()},4000)},ringAfter:300,ring:".az-prop|.azwalker|.azfab|.mascot"}});
ed.addEventListener("click",function(e){var t=e.target.closest("[data-propdemo]");if(!t)return;e.stopPropagation();showRowDemo("guide:props")},true);
