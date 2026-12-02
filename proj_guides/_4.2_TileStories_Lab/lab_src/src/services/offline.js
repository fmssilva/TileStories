/* The offline forms registry: each feature's form without a network, registered by its owner.
   What it does offline or on a slow network.
   One record per feature (round L2c; the network rule's data, services/network.js netForm reads it): offlineFormDef(id, {name, owner
   (its module), screens (the screens it shows on: main, explore, card, you, album, ask, settings, start), forms {mobile, slow, offline}
   (each the form it takes there, in the Editor's words; a network it leaves out: it works as usual)}). A domain registers its own at load,
   so a new feature that needs the network lists its form here with no change to the network's code. App › 1.5 › Without a network shows
   one row per form, and the console's net_forms walks each screen offline (screen/shell-scenes.js).
   Unity: OfflineFormRegistry (Services; each domain's Host registers its OfflineForm at boot), read by OfflineRule */
var OFFLINE_FORMS=[];
function offlineFormDef(id,spec){OFFLINE_FORMS=OFFLINE_FORMS.filter(function(f){return f.id!==id});spec.id=id;spec.forms=spec.forms||{};OFFLINE_FORMS.push(spec)}
// One feature's record, or null
function offlineForm(id){return OFFLINE_FORMS.filter(function(f){return f.id===id})[0]||null}
// The forms a screen shows without a network (or on another network): the records whose screens hold it
function offlineFormsOn(screen){return OFFLINE_FORMS.filter(function(f){return(f.screens||[]).indexOf(screen)>=0})}
