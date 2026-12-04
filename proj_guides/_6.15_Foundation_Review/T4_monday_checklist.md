# Monday 7 Dec · tablet on the printed wall (~45 min) · from T4 (0fea13c)
Pass lines are proposals; they become budgets afterwards.

**Before**
- Pair wireless adb: `adb pair <IP:port>` (code on the tablet), then `adb connect <IP:port>`.
- Install: `adb install -r TileStories/Builds/Android/TileStories-dev.apk`.
- Clear the log with `adb logcat -c`, then run `adb logcat -s TileStories > <scratchpad>/monday/logcat.txt` for the whole session.
- Open the app in front of the wall. Tap the frame-time line (top right) to open Developer settings.

**Order** (tablet portrait first; repeat 3 and 4 in landscape)
1. **Study › Consent Yes.** This starts the session file.
2. **Tracking spike › Start log.**
   - **Hold still 5 s, twice:** hold the tablet with both hands at ~1.5 m. Pass: ≤ 2 mm and ≤ 0.2°.
   - **Cover the camera 3 s:** check `relocalised secs=`. Pass: ≤ 3 s, with the markers back in the same place.
   - **Lock 10 s, unlock:** read the state lines.
   - **Next zone:** walk 3 m away and back, or to zone 2.
   - **Drift walk:** tap Left end, walk to Right end, return and tap Back at left, then Done. Pass: span error ≤ 5 cm and loop ≤ 3 cm. If it shows `surface=virtual-wall`, aim at a textured spot.
3. **Frame time › Run all** (~1 min 40 s), then again in landscape. Pass: p95 ≤ 33.3 ms, p50 ≤ 16.7 ms, max ≤ 100 ms. Note the memory and the warmth after 5 min.
4. **Contrast capture** under Room, then Sun, then Shade, plus once with a card at Half.
   - Pass: every top, bar and label text shows `pass=yes`.
   - If the analysis takes over 1500 ms, also run "Worst + p5 only".
   - Then `adb pull /sdcard/Android/data/pt.tilestories.app/files/t4/`.
5. **Text size:** set Android font size to small, default and large. Check that the card, panel and labels follow.
6. **Marker LOD:** tape at 1, 2, 3 and 5 m. At each, note which markers and labels show and whether they're readable.
7. **Session export:** Study › Export sessions (share sheet). Fallback: `adb pull /sdcard/Android/data/pt.tilestories.app/files/sessions/`.
8. **Immersal Mapper:** map zone 1 and note the map id (it feeds M3c's real tracker).

**Afterwards:** `grep -E "Tracking:|FrameRun:|Contrast:|\[Study\]" logcat.txt`, plus the PNG pairs in `t4/`.

**Decided:** Monday measures ARCore states and VIO drift, then maps the wall. Immersal localisation timing waits for M3c with the new map (the scene still has the living-room map and the mock provider).
