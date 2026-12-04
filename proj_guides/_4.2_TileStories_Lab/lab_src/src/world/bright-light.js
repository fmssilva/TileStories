/* Bright light: the camera's mean brightness past a threshold turns the app's glass near solid outdoors.
   The wall may be outdoors (the developer, round L1c): in sun the camera's picture washes the glass and the plates out, so past the
   threshold the app takes its bright-light state, in tokens only (core/theme.js, the state option sun · bright, a class on every app
   root): the glass and the chips denser (near solid), the wall labels' contact shadow stronger. App › 1.2.1 Tokens › Glass › Bright light.
   - D.app.brightLight {mode: auto | off, threshold 0-1}: the author's rows.
   - camBrightness(): the camera frame's mean brightness, 0-1. Unity: AR Foundation light estimation,
     ARCameraFrameEventArgs.lightEstimation.averageBrightness (to check in the Unity 6.3 / AR Foundation docs: null where the platform does
     not estimate it, then Auto keeps the normal state; ARCore gives it as pixel intensity). Lab: LAB.camLight (Ask Azu's console ›
     Camera light, the ds_sun scene), else the wall's picture as it is (0.5).
   - Lab only: LAB.camLight also exposes the camera's picture (a filter on #camera), so the stress walls (a sunlit wall of white tiles, a
     shaded one) are real pixels behind the UI for the contrast walk (components/ds-scenes.js).
   Unity: BrightLightRule (plain C#: brightness, threshold -> state), ThemeController adds .ts-sun-bright. */
D.app.brightLight={mode:"auto",threshold:0.8};
LAB.camLight=null;
// The camera frame's mean brightness, 0-1 (the Lab's stand-in: the console's Camera light)
function camBrightness(){return LAB.camLight==null?0.5:+LAB.camLight}
// The light state the app draws in now: bright past the threshold (Auto), else normal
function sunNow(){var b=D.app.brightLight;return b&&b.mode!=="off"&&camBrightness()>=+b.threshold?"bright":"normal"}
// Lab: expose the camera's picture to the camera light (dark below 0.5, washed out to white above), then the state's class on every root
function camLightPaint(){var c=document.getElementById("camera"),v=LAB.camLight;if(c)c.style.filter=v==null?"":v>=0.5?"brightness("+(1+(v-0.5)*4.4).toFixed(2)+") contrast("+(1-(v-0.5)*1.3).toFixed(2)+")":"brightness("+(v/0.5).toFixed(2)+")";
  if(ph.classList.contains("ts-sun-bright")!==(sunNow()==="bright"))themeSwap()}
on("renderPhone.after",function(){camLightPaint()});
on("configChanged",function(){camLightPaint()});
/* the console's Camera light (Ask Azu's console, Lab only): the stand-in for the camera's brightness */
on("agConHtml.html",function(h){return h.replace(/<\/div>$/,"")+'<div class="agconb"><span class="uses">Camera light (Lab): 0 a shaded wall, 0.5 as photographed, 1 a sunlit wall of white tiles (Unity: AR Foundation light estimation); past 1.2.1 Bright light from, Bright light turns on</span>'+pslider("LAB.camLight",0,1,0.05)+'</div></div>'});
rowDemos({"LAB.camLight":{wall:true,wait:0,act:function(){camLightPaint()},ring:"#camera"},"D.app.brightLight.mode":{wall:true,wait:0,act:function(){LAB.camLight=0.95;camLightPaint()},ring:"#ph"},
  "D.app.brightLight.threshold":{wall:true,wait:0,act:function(){LAB.camLight=0.95;camLightPaint()},ring:"#ph"}});
/* the rows change what happens (the state past the threshold), not a drawing at the camera's usual light: behaviour for the self-test */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.brightLight\\.(mode|threshold)$|"));
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("bright.light",{cls:"notice",priority:5,pace:"state",silent:true,name:"Bright light (a silent state: the look changes, nothing is said)",node:"1.2.1",unity:"BrightLightRule"});
