# Plan tracker: Lab round, merge P2.1 + P2.2 (the one voice service, coverage and the composed lines)

Brief: `__AI_worker.md` "And now". Spec: `lab_src/VOICE_MAP.md` §2, §3, §5 items 1-2; merge plan §5 calls 2-5, 8, 12.
Lab: `proj_guides/_4.2_TileStories_Lab/lab_src`. No git writes.

P2.1 · the voice service
1. [x] State: `D.guide.voice` {set, live{provider,ids,model}, device{en,pt}, noRec, speed, speeds, answers{spoken}},
       `D.app.settings.guide` {voice, speed, captions, music, mascot}, `P.guide` {voice, speed, captions, music, musicVol, mute}
       in core/state.js; old keys gone (voiceSet, voice "recorded"/"device", speed, noRec, voice_en/pt, agent.liveVoice /
       elevenModel / voiceOut, musicVis, P.vis.speed/music/musicVol, P.guideMute); guideSetting reads P only where offered.
2. [x] `services/voice.js`: pure `guideVoiceFor(ctx)` (rules 1-7), AudioSpeedRule presets, `say(text,onWord,onEnd,{kind,from})`,
       the current line for every source (replaces G.sayArgs / G.sayLine / G.sayNow), `voiceNow()`, controls voicePause /
       voiceResume / voiceSeek / voiceSpeed / voiceMute / voiceStop / voiceKeep+voiceRestore, the watchdog, device voices.
3. [x] `services/voice-live.js`: Azure + ElevenLabs providers (from agent/live-voice.js and mouth.js's lvAzure), voices from
       the resolver, never from the keys file; the published page (no key) labels the device voice.
4. [x] Callers: person (resume, watchdog), controls (chip, seeks), game-ask (Back to the game), present (beat resume seeks),
       answers by kind (agent, camera-ask, ask, service gdHowAsk as a line), Settings' voice list, mute, Forget, music.
       guide/voice.js and agent/live-voice.js deleted; MODULES updated.
5. [x] Bug: audience's Guidance preset becomes a read (`gdInForce()`), never written into D.guidance.
P2.2 · coverage and the composed lines
6. [x] `services/voice-coverage.js`: the registry (`voice.lines`, each owner adds its lines with where/owner/how),
       `voiceCoverage(id)`, `voicesOffered()`; guide/voice-script.js deleted; owners: mascot-profile, tour, person, tell-more,
       saved-place, tour-end, game-ask, guidance catalog + present.
7. [x] Composed lines per §3 + call 12: Don't say it!'s result split + counts enumerated; quiz callback split + enumerated;
       scores per n; Tell me (guess, card checks); flipped backs; Spoken items; a year's distance / points in view / answers live.
8. [x] voicebench: export_script reads the registry; render both Azure sets (+ --mouth); one pack call; Gemini's 8 MP3s deleted.
P2 close
9. [x] Captures (3 voices x step/tip/answer/Back to the game; published no-key; coverage list), judged.
10. [x] Tests: test10l 23/0 (MUTATE 9 red), test10m 14/0 (MUTATE 6 red), test10n 12/0 (MUTATE 4 red); speech files green alone
        (8i 8n 8r 9a 9b 9c 9da 9f 9x 9z, + 9o); self-test every walk ok=2069 behaviour=2163 bad=0 (7.0 min); CORE 24 files: 22 green,
        test10b (an old Settings tap) and test9r (renamed keys) fixed and green alone (17/0, 28/0).
11. [x] Docs: PROTOTYPE_STRUCTURE, README, STATE_MAP, VOICE_MAP (rows done), voicebench/README.
