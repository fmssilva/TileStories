# U-AR-PKG tablet probe (5 steps, for the developer's next tablet session)

What it checks: after AR Foundation / ARCore / ARKit 6.3.5 -> 6.4.3, Immersal 2.3.0 still locks on the wall and the camera image does not stutter.
Who: the developer holds the tablet; the Architect relays each step and reads the log.
Needs: our Android tablet on USB or wireless adb (`_6.7_Thursday_Device_Session.md`), the LivingRoom wall and its Immersal map, the dev apk built from this round (`TileStories/Builds/Android/TileStories-dev.apk`, DeviceBuild).

Note before the session: the project's Android Player settings have Multithreaded Rendering OFF (validation.txt). The 6.4.0 fix is for GLES3 + Multithreaded Rendering ON, so with today's settings that bug could not show; a stutter seen in step 3 has another cause (frame time, our own work per frame), not the old plugin bug.

| # | The developer does | Pass | Fail -> |
|---|---|---|---|
| 1 | Worker/Architect: `adb install -r TileStories/Builds/Android/TileStories-dev.apk`, then `adb logcat -c` and `adb logcat -s TileStories Unity > <scratchpad>/u-ar-pkg.log`. Developer opens TileStories on the tablet, allows the camera. | the app opens to the AR screen; camera image appears within 3 s; no crash | log: ARCore / XR loader lines; revert = round file «Revert» line |
| 2 | Stand 2 m in front of the LivingRoom wall, phone level, hold still for 10 s. | the wall locks (Immersal localisation; markers appear on the wall) within 10 s; log shows a tracking "found" line | 3 more tries moving slowly left-right; still no lock -> stop, it is the blocking result |
| 3 | Walk slowly sideways 2 m to the left and back to the right (10 s), watching the camera image. | the camera image moves smoothly: no freeze, no jump back, no repeated frame you can see | say where it stuttered (start, while walking, after a lock); keep the log |
| 4 | Turn the tablet away from the wall for 5 s, then back. | the wall locks again within 10 s; markers sit on the same tiles as in step 2 | note the drift in tiles; keep the log |
| 5 | Open one POI card from a marker, close it, then leave the app to the home screen and come back. | the card opens and closes; on return the camera resumes and the wall locks again | note which part failed; keep the log |

After: the Architect reads `<scratchpad>/u-ar-pkg.log` (never piped to the terminal) and writes Pass/Fail per step in the round's progress file.
