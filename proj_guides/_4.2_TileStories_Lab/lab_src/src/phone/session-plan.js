/* Several phones on one wall: the shared session's pure rules (round 80 % · Play and extras, P10.12; study _4.5 E8, _4.5.1 §4.2's late joiner;
   Lab only for now: phone/shared-play.js sends them between two phone frames). Node-tested by tests/test14t.
   - Only the clock and the events are sent, never a world map, a name or a chat: each message is cleaned to its kind's own fields (the
     wall's time, a scene or a show started or ended, a find, the route's state), every other field dropped.
   - A find ticks once per phone: the session keeps, for each find, the phones that ticked it; a second tick from the same phone does nothing.
   - The late joiner: a phone joining a route in progress plays from the host's stop; at the end its rest view offers the stops it missed
     ("You joined at stop 4: hear the first three on the bench? about 3 min").
   Unity PROPOSED: SharedSessionRule (plain C#, EditMode-tested) under Netcode for GameObjects with Relay, or local Multipeer / Nearby
   Connections; the wall is the shared frame (each phone tracks it by itself). */
var SESSION_RULES={channel:"ts-session",phones_max:4,min_a_stop:1,
  /* each kind's fields: everything else is dropped (no names, no words, no chat, no world map); role and mode are the sender's (the roles,
     round The developer's notes: a Guide leads, a follower Follows or Explores, the big screen is a follower with no camera) */
  fields:{hello:["phone","role"],state:["phone","role","years","day","zoom","route"],clock:["phone","role","years","day","zoom"],event:["phone","role","what","id","t"],
    route:["phone","role","id","order","at","phase"],mode:["phone","role","mode"],bye:["phone"]},
  events:["scene","scene_end","show","show_end","find","story","story_end"],
  roles:["guide","follower","display"],modes:["follow","explore"]};
/* a message as it may be sent: its kind's fields only (a field with words in it, a name, a chat line never leaves the phone); null for a
   kind the session does not know, or an event it does not share */
function sessionClean(m){var F=m&&SESSION_RULES.fields[m.kind];if(!F)return null;if(m.kind==="event"&&SESSION_RULES.events.indexOf(m.what)<0)return null;var out={kind:m.kind};
  F.forEach(function(k){if(m[k]!==undefined)out[k]=m[k]});if(out.route)out.route={id:out.route.id,order:(out.route.order||[]).slice(),at:out.route.at,phase:out.route.phase};return out}
/* a find's tick: finds {find id: [phones]}; returns {ticked (true the first time this phone ticks it), finds, n (how many phones have)} */
function sessionFind(finds,id,phone){var f=Object.assign({},finds||{}),L0=(f[id]||[]).slice(),ticked=L0.indexOf(phone)<0;if(ticked)L0.push(phone);f[id]=L0;return{ticked:ticked,finds:f,n:L0.length}}
/* the late joiner's rest view: host {order (the stops' ids), at (the stop playing, its index)}, done (the stops this phone heard). Returns
   {at (the stop it joined at, 1-based), missed (the earlier stops it did not hear, in order), min (about a minute a stop), offer (true when
   any was missed)} */
function sessionJoinRest(host,done){var order=(host&&host.order)||[],at=Math.max(0,Math.min(order.length,+(host&&host.at)||0)),heard=done||[],missed=order.slice(0,at).filter(function(id){return heard.indexOf(id)<0});
  return{at:at+1,missed:missed,min:Math.max(1,Math.round(missed.length*SESSION_RULES.min_a_stop)),offer:missed.length>0}}
/* (round The developer's notes) does this phone apply a message: me {role ("" when the session has no roles), mode}, m the cleaned message.
   No roles: every phone applies every message (P10.12). With roles: the Guide's clock, scenes, shows and route lead a follower that
   Follows and the big screen; a follower that Explores keeps its own view and time (it only keeps the Guide's last state for "Back to
   the guide"); a find ticks on every phone; the Guide applies only the finds and the followers' modes (never their clock). */
function sessionApplies(me,m){if(!m)return false;var role=me&&me.role||"";if(!role||!m.role)return true;if(m.kind==="hello"||m.kind==="bye")return true;
  if(m.kind==="event"&&m.what==="find")return true;if(m.kind==="mode")return role==="guide";if(m.role!=="guide")return false;
  if(role==="display")return true;if(role==="follower")return(me.mode||"follow")==="follow";return false}
/* the Guide's roster: peers {phone: {role, mode}} -> {following, exploring, screens} */
function sessionRoster(peers){var r={following:0,exploring:0,screens:0};Object.keys(peers||{}).forEach(function(k){var x=peers[k]||{};if(x.role==="display")r.screens++;else if(x.role==="follower"){if(x.mode==="explore")r.exploring++;else r.following++}});return r}
