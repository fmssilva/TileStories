/* The panels' look (round 21, 21.6; the developer, 2026-11-13: "the AI Guide panels, the minimal and the half screen, are black and too flat.
   Maybe make them more light, smooth, immersive, technological, with some light shapes and colours, 3D shapes, light and gradients and a
   little motion"; their references: a pastel glass app with soft pink-blue gradient cards on white, and a dark pill button with a soft
   green glow and a gradient edge). One option for the Mini, the open panel and the teleprompter together (Guide › 7.1 The mascot ›
   Speech on screen › The panels' look; there because it is the surface the mascot's words are read on): Light glass (frosted white
   glass, soft pastel light shapes drifting very slowly behind, a fine bright rim and a soft inner light at its foot), Aurora (deep blue
   glass with coloured light drifting, a softly glowing mint rim, Play a dark pill with a green glow), Dark (round 11's Ink glass, kept),
   and Follows the theme (Light glass in light, Aurora in dark; the default). The drift is one slow loop of 26-28 s, off with Reduce
   Motion; every word 4.5:1 or more over the worst backdrop and the brightest light shape (test9z's arithmetic). The Look (Ink glass,
   Paper glass, Player sheet, Teleprompter) is still the panel's layout; the panels' look dresses Ink glass (the default) and the
   teleprompter; the other Looks keep their own paper surfaces.
   Unity: the glass a pre-blurred backdrop (a URP blur of the camera into a RenderTexture, sampled under the panel; a frosted texture when
   blur is off), the light shapes gradient sprites moved by a slow DOTween loop, the rim a 9-slice border image, the inner light a
   gradient image; one USS class per look on the dock's and the teleprompter's root (sk-light, sk-aurora, sk-dark). */
/* The mode decides the panels (the one dark mode, merge P1b.1): Light glass in light mode; in dark mode the panel component's Dark panels'
   light (App › 1.2 › Components › Panel, call 28 G36: one option, the guide's panels the uses that take it): Aurora (the default) or None
   (the panel alone, the old Ink glass). No panel has a light / dark setting of its own; Guide › 7.2 shows a reference to the option. */
function pSkin(){return themeMode()!=="dark"?"light":compOptFor("panel","light",{lit:true})==="aurora"?"aurora":"dark"}
on("dock.cls",function(c){return c+" sk-"+pSkin()});
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  addRows(d,"s7cap",edRefRow("The panels in dark mode","@D.app.components.panel.light","1.2.7","ap:c:panel"));
  return d.innerHTML});
/* the phone's signature (the self-test): the dock's surface as the visitor sees it in dark mode, where the option dresses it */
on("modelSig.sig",function(h){return sigWant(/D\.app\.components\.panel\.light/)?h+'#skin:'+compOptFor("panel","light",{lit:true}):h});
