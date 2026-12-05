/* 0.10 Editor preferences (round E1; 0.9 is a retired number): how the Editor behaves on this computer, never saved to the wall. One fold between the scope bar
   (Edit as) and the tabs, beside the Phone preview, folded by default and remembered. A registry: each owner joins its preference with
   edPref(id, {label, options [[value, words]], get, set, help}) and keeps its state (kit.js: Filling an empty field, A pick in the phone's
   Settings, The other language under a word; editor/demo.js: Show each row's demo; editor/shell.js: Follow my edits; editor/accordion.js:
   One section open at a time); the fold draws them in the order they join.
   Unity: the POI Editor's Editor preferences fold under the scope bar, each in EditorPrefs (ScopeBarPrefs today holds two). */
var ED_PREFS=[];
function edPref(id,o){ED_PREFS.push(Object.assign({id:id},o))}
var EDPREFS_KEY="tilestories.lab.edprefs";
LAB.edPrefsOpen=labStore(EDPREFS_KEY)==="open";
// The fold: its head (one line) and, open, one row per preference
function edPrefsHtml(){return'<button type="button" class="lab-pv__head" data-edprefs="1" aria-expanded="'+!!LAB.edPrefsOpen+'"><b>Editor preferences</b> <span class="sub">· this computer only, never saved to the wall</span></button>'+
  (LAB.edPrefsOpen?'<div class="edprefs__body">'+ED_PREFS.map(function(p){var v=String(p.get());
    return'<div class="pgrp" data-pref="'+p.id+'" title="'+esc(p.help||"")+'"><span class="pl">'+esc(p.label)+'</span>'+
      segOf(p.options.map(function(o){return{attrs:'data-prefv="'+p.id+'|'+o[0]+'"',label:esc(o[1]),on:v===o[0]}}),"pseg")+'</div>'}).join("")+'</div>':"")}
function edPrefsPaint(){var b=document.getElementById("edprefs");if(!b)return;b.classList.toggle("open",!!LAB.edPrefsOpen);b.innerHTML=edPrefsHtml()}
on("renderEditor.after",edPrefsPaint);
document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("#edprefs [data-edprefs],#edprefs [data-prefv]");if(!t)return;e.stopPropagation();
  if(t.dataset.edprefs){LAB.edPrefsOpen=!LAB.edPrefsOpen;labStore(EDPREFS_KEY,LAB.edPrefsOpen?"open":"folded");edPrefsPaint();return}
  var q=t.dataset.prefv.split("|"),p=ED_PREFS.filter(function(x){return x.id===q[0]})[0];if(!p)return;p.set(q[1]);edPrefsPaint()},true);
