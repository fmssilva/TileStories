/* OT1 mockup inject, part 2 (page only): App tab state fixes the On tap needs */
(function(){if(window.OT1b)return;window.OT1b=1;var css=[
 /* OT-26 (App tab 1.2.4, fix: Open = the one Selected state). Glass: disc full of dark ink, light icon, no ring */
 ".ts-ibtn.ts-ibtn--open:not(.ts-ibtn--material-balloon) .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc{background:var(--ts-ink);color:var(--ts-sheet-open);box-shadow:0 2px 6px var(--ts-shadow-hard);translate:none}",
 /* Balloons: pressed onto its lip, the deep tone of its paper, a white icon */
 ".ts-style-balloons .ts-ibtn.ts-ibtn--open.ts-ibtn--material-balloon .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc{--hand-face:var(--ot1-deep,var(--ts-ink));--hand-lip:0;--hand-ring:none;border-image:var(--hand-up);translate:0 var(--ts-lip-m);color:var(--ts-on-accent)}",
 ".ts-ibtn--open .ts-ibtn__label{font-weight:800}",
 ".ts-style-balloons .ts-ibtn.ts-ibtn--open.ts-ibtn--material-balloon .ts-ibtn__disc, .ts-style-balloons .ts-ibtn.ts-ibtn--open.ts-ibtn--material-balloon .ts-ibtn__disc *{color:#fff !important}",
 /* OT-45 (App tab, fix): the short and the long line one stroke, same thickness and colour, both styles */
 ".ts-subrow__tab.ts-subrow__tab.ts-subrow__tab,.ts-subrow__rule.ts-subrow__rule.ts-subrow__rule{height:3px;border-image:none;background:var(--ts-accent);border-radius:2px}",
 /* OT-47 / OT-57 (App tab, new option Size: compact, the default for a second row): 32 pt seen, 44 pt hit */
 ".ts-subrow__subs .ts-btn.ts-btn{min-height:32px;height:32px;padding:0 10px;font-size:13px;gap:4px;position:relative}",
 ".ts-subrow__subs .ts-btn .ts-icon{width:16px;height:16px}",
 ".ts-subrow__subs .ts-btn::after{content:'';position:absolute;inset:-6px 0}",
 /* OT-27 / OT-C1 (App tab, new token Saved): the saved heart red in both styles */
 ".tapc .tap-b--on .ts-icon,.tapc [data-tapact=save][aria-pressed=true] .ts-icon{color:#D7263D;fill:#D7263D}"
].join("\n");["guide","story","media","save","play"].forEach(function(r){css+=" .ts-ibtn--role-"+r+"{--ot1-deep:var(--ot1-deep-"+r+")}"});
 /* the deep tone of a paper: its lip mixed 55 % with its ink, as plain rgb (the hand-drawn frame reads a plain colour) */
 window.OT1deep=function(){var cs=getComputedStyle(ph),rgb=function(v){var m=(v||"").match(/[\d.]+/g);return m?m.slice(0,3).map(Number):null};
  ["guide","story","media","save","play"].forEach(function(r){var a=rgb(cs.getPropertyValue("--ts-role-"+r+"-lip")),b=rgb(cs.getPropertyValue("--ts-role-"+r+"-ink"));
   var dk=a&&(0.2126*a[0]+0.7152*a[1]+0.0722*a[2])/255<0.3;if(a&&b)ph.style.setProperty("--ot1-deep-"+r,"rgb("+a.map(function(x,i){return dk?x:Math.round(x*0.55+b[i]*0.45)}).join(",")+")")})};
 var st=document.createElement("style");st.id="ot1css2";st.textContent=css;document.head.appendChild(st)})();""
