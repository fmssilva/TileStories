# Device-agnostic TileStories · study (30 Dec 2026)

The developer, 30 Dec: «the framework and app must be device agnostic: any phone or tablet, Android and iOS, with backups when a device lacks a feature (no AR → the wall image with a gyroscope "fake AR", like a 360 view of the wall)».
This is a study only: no Unity, no code. Facts were checked on disk (code, XR settings, the installed packages) and on the live web on 30 Dec 2026. Sources are listed in §10.

**Marks:** ✅ built · 🟢 decided or recommended · ⚠ conflict with a doc in force · 🔴 open, for the developer · 🔵 the developer said.

**Domain home:** no domain owns «Base AR» yet (the AR layer lives in `_1.1_Base_AR.md` + `_1-1_Base_AR_status.md`, which date from Phase 1). The world container owns the visitor's view of the wall (AR, flat wall, off-wall), so the study sits here. 🔴 D9 asks whether «Device & AR» should become its own small domain.

---

## 0 · The answer in 10 lines

1. **The app is already about 70 % device-agnostic in its design.** These exist: the phone's tier (`AppDevice`), the camera permission port, «a phone without AR» → the flat wall or Explore (App › 1.3.4), «Continue without camera» → the wall's photo, the visitor's «Use the photo» (`OwnPhoto`), and the gyro for panoramas (`DeviceAttitude`).
2. **The biggest blocker is one setting, not code.** ⚠ `AR Core Settings` has **ARCore = Required and Depth = Required**, and `AR Kit Settings` has **ARKit = Required**. As things stand, the Play Store hides the app from every phone without ARCore *and* from every ARCore phone without the Depth API (about 12–15 % of them). The app doesn't even use depth yet: there is no `AROcclusionManager` in any scene. → 🔴 D1.
3. ⚠ **The «GLES3 because of occlusion» hard fact is wrong.** The installed ARCore plugin (6.3.5) has run occlusion and environment probes under Vulkan since 6.1.0-pre.2 (Oct 2024). `web.md` §2.1 read an older changelog line (6.1.0-pre.1). **The real lock is Immersal.** Its project validation (SDK 2.3.0, `Error = true`) requires **Android = OpenGLES3 only** and **iOS = Metal only**. So GLES3 stays, for a different reason. On iOS, Metal is the only API anyway.
4. **iOS is the main gap in code.** Six Android-only ports fall back to Editor stand-ins on iOS. The worst is the camera permission: on iOS it would always answer «Allowed», so a refusal would never be seen. The secrets store keeps nothing between launches. A Mac with Xcode 26 and an Apple developer account are needed. → 🔴 D3.
5. **One owner for capabilities:** a new `DeviceCaps` snapshot in Services (§3) that the existing ports fill, plus one pure rule, `ViewModeRule` (in AppShell, beside `AppFlowRule`), that turns caps + settings into the visitor's mode. Today the facts are scattered across four places.
6. **Fake AR = «Look around»:** the wall's photo moves with the phone's turning. It reuses `FlatWallView` + `DeviceAttitude` + `PanoramaGyroFollower`, and a drag works as a fallback. The look is decided by mockup prints → 🔴 D4.
7. **Every device class gets the same stories.** Only the stage changes (live AR · photo + look around · photo + finger · Explore list) and the recipe tier (Full/Calm/Reduced/Still, which `DeviceTierRule` already runs).
8. **Rounds:** 7 rounds, about 2 S + 5 M. Only **U-AR-PKG (S)** belongs before 20 Jan (it was already in wall-life). The rest comes after the 25–31 Jan tests unless participants use their own phones (🔴 D2).

---

## 1 · What exists (checked on disk, 30 Dec)

| Piece | Where | State |
|---|---|---|
| Phone tier: RAM hint → 3 s warm-up measure → live step, thermal (Adaptive Performance), frame guard | `Services/Runtime/Device/AppDevice.cs`, `Rules/Device/DeviceTierRule.cs`, `Records/DeviceTierRecords.cs`; Editor row `app.policy.performance.device-tier` (`DeviceRows.cs`) | ✅ built. The GPU class is always `""` (no lookup). Policy: low < 3 GB or > 25 ms; high ≥ 6 GB or < 12 ms |
| Battery saver → tier one step down + Calm floor | Lab `services/device-state.js`; Unity `PowerSaveRule` registration only | ⚠ Lab only: no Android `isPowerSaveMode` plugin, no iOS `isLowPowerModeEnabled` |
| Camera permission port (Ask / Allowed / Denied, Open Settings, «don't ask again») | `Services/Runtime/Device/ICameraPermission.cs` | ✅ Android. ⚠ **iOS falls to `StandInCameraPermission` = always Allowed** |
| «Continue without camera» → the wall's photo; refused → «Continue with the photo / Open Settings»; `CamLater` remembered | `AppShell/Runtime/Onboarding/AppLaunchHost.cs`, `AppFlowRule` | ✅ built |
| A phone without AR → App › 1.3.4 `noAR` = `flat` (photo) or `explore` (list); `noCam` the same | `AppShellSettings.main.noAR/noCam`, `AppFlowRule.FlatWall/CameraOn/ArOn`, `AppLaunchHost.OnNoArChanged` | ✅ built |
| AR supported? `ARSession.state != Unsupported` after `CheckAvailability` | `Wall/Runtime/Tracking/ImmersalWallTracker.cs` (`IWallTracker.ArSupported`), `WallArSessionHost.NoAr` + `NoArStandIn` (dev) | ✅ built. `NeedsInstall` (ARCore Optional) is not handled yet |
| The flat wall: orthographic camera on the photo, 1-finger pan, pinch 1×..Max, markers kept at screen size, Look/See through | `Wall/Runtime/FlatWall/World/FlatWallView.cs`, `FlatWallRule` | ✅ built (no gyro) |
| Visitor «Use the photo» in the AR panel (session only) | `AppLaunchHost.OwnPhoto`, `ArStatusRule` (`Flat`) | ✅ built, not remembered |
| Setting `wall.photo` (visitor, off) «the wall in AR (later)» | `domains/settings/keys.md` group 3 | ⚠ key registered, **no reader** (the Lab's `P.prefs.arOff` is the model) |
| Gyro: Input System `AttitudeSensor`, on/off by users, «no sensor → drag» | `Media/Runtime/Preview/DeviceAttitude.cs`, `PanoramaGyroRule`/`PanoramaGyroFollower`; setting `media.gyro` | ✅ built, but it lives in **Media** (a device port in a domain) |
| Off the wall / lost tracking / relocalising | `WallArSessionHost`, `ArSessionRule`, `OffWallFlow` (world container R7) | ✅ built |
| Graphics: Android `0b` = **OpenGLES3 only**, manual; iOS = Metal, automatic | `ProjectSettings.asset` `m_BuildTargetGraphicsAPIs` | ✅ (see §5) |
| XR: Android loader ARCore, iOS loader ARKit; **ARCore Required, Depth Required, ARKit Required** | `Assets/XR/Settings/AR Core Settings.asset`, `AR Kit Settings.asset` (`m_Requirement: 0`, `m_Depth: 0`; enum 0 = Required, read in the package source) | ⚠ **store filter**, §6 |
| Packages: AR Foundation / ARCore / ARKit **6.3.5**, Immersal **2.3.0** (declares AR Foundation 5.2.2, overridden), URP 17.3, min Android API 30, iOS 15.0 | `Packages/manifest.json`, `ProjectSettings.asset` | ⚠ ARCore < 6.4.0 (the GLES3 + MT stutter fix, wall-life hard facts) |
| Android-only native paths: camera permission, secrets (Keystore), app version, logcat log, dark-mode appearance, session export/share, pack sources, media audio, back key | `ICameraPermission`, `SecretStore`, `AppVersion`, `TsLog`, `IDeviceAppearance`/`AppProfileHost`, `ISessionExport`, `PackSources`, `MediaAudioPlayer`, `AppScreensHost` | ⚠ **iOS: all fall to stand-ins** (§7) |
| Haptics | `Plugins/NiceVibrations` (Android + iOS) | ✅ cross-platform |

---

## 2 · Capability matrix (feature × device class × fallback)

**Device classes** (the market at 30 Dec 2026; shares are from §10, and the others are judgement):

| Id | Class | Examples | Est. share of visitors' phones (PT) |
|---|---|---|---|
| **A1** | Android ARCore + Depth | the dev tablet if certified, most mid/high Android since ~2020 | large |
| **A2** | Android ARCore, no Depth | older or cheap certified phones (≈ 12–15 % of ARCore devices) | small |
| **A3** | Android **without ARCore** | cheap phones, uncertified tablets, Huawei without Google services | small–medium |
| **I1** | iPhone / iPad A12+ without LiDAR | iPhone XR … 16e, most iPads | large |
| **I2** | iPhone / iPad Pro with LiDAR | iPhone 12 Pro+ Pro models, iPad Pro | small |
| **I0** | iOS 15+ A9–A11 (ARKit, no people occlusion) | iPhone 6s–X still on iOS 15–16 | very small |
| **X** | Overlays on any class: camera refused · no gyro · Low tier · hot / throttling · battery saver · offline | — | — |

| Feature | A1 | A2 | A3 | I1 | I2 | I0 | Fallback when missing | Owner |
|---|---|---|---|---|---|---|---|---|
| Camera feed | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ | camera refused / none → the wall's photo (✅) or Explore (`noCam`) | `ICameraPermission` |
| 6DoF tracking (ARCore / ARKit) | ✔ | ✔ | ✘ | ✔ | ✔ | ✔ | **Photo + Look around** (gyro), else photo + finger (`noAR`) | `IWallTracker.ArSupported` |
| Immersal wall lock | ✔ | ✔ | ✘ (needs ARCore/ARKit) | ✔ | ✔ | ✔ | as above; failed lock → `OffWallFlow` → «Use the photo» (✅) | `ImmersalWallTracker` |
| Occlusion: people in front of the wall | ✔ (env. depth) | ✘ | ✘ | ✔ (human segmentation) | ✔ (LiDAR) | ✘ | **effects without occlusion** (the wall's plane is known; the wall never needs depth) | new `DeviceCaps.Depth` |
| Light estimation (tint of halos) | ✔ | ✔ | — | ✔ | ✔ | ✔ | fixed tint (today's) | later, wall-life «TRY» |
| Gyro / attitude | ✔ | ✔ | mostly ✔ | ✔ | ✔ | ✔ | no sensor → finger drag (✅ in Media) | `DeviceAttitude` (→ Services) |
| GPU / CPU headroom | tier | tier | tier | tier | tier | tier | `DeviceTierRule`: Low = 1 loop, Calm, no showcase (✅) | `AppDevice` |
| Thermal | AP Android | AP Android | AP Basic | AP Apple | AP Apple | AP Apple | Calm → Still (✅ rule); ⚠ provider per platform (§5) | `IThermalState` |
| Battery saver | plugin | plugin | plugin | `isLowPowerModeEnabled` | same | same | tier −1 + Calm floor (Lab ✅, Unity ✘) | new port |
| Video decoder | 1 | 1 | 1 | 1+ | 1+ | 1 | wall-life rule: 1 decoder (✅ hard fact) | Media |
| Haptics | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ | silent | NiceVibrations ✅ |
| Network (guide voice, packs) | — | — | — | — | — | — | offline forms (✅ Services `offline`) | Services |

**The visitor's mode per class (what they see):**

| Class | Default mode | Visitor can switch to |
|---|---|---|
| A1, I1, I2 | Live AR, occlusion on where the tier is Mid/High | Photo + Look around (`wall.photo`) |
| A2, I0 | Live AR without occlusion | Photo + Look around |
| A3 | **Photo + Look around** (App › 1.3.4 `noAR` = `flat`; new default with the gyro) or Explore (`noAR` = `explore`) | photo + finger (gyro off) |
| Camera refused (any) | Photo (+ Look around) or Explore (`noCam`) | «Turn on the camera» (✅ Explore row and mark) |
| No gyro (any non-AR) | photo + finger | — |
| Low tier / hot / saver (any) | same mode, lighter recipe tier | — (never a visitor setting, 🔵 1 Dec) |

---

## 3 · One owner in code

**Today the capability facts sit in four places:** `AppDevice` (Services: tier), `CameraAccess` (Services: permission), `IWallTracker.ArSupported` / `WallArSessionHost.NoAr` (Wall: AR), `DeviceAttitude.Available` (Media: gyro). The mode decision lives in `AppFlowRule` (AppShell: `CameraOn`, `ArOn`, `FlatWall`) and `ArStatusRule` (Wall: `Flat`).

🟢 **Recommendation (WHERE = Services, HOW = one snapshot + ports, the same pattern as `AppDevice`):**

- **`Services/Runtime/Device/DeviceCaps.cs`** is a static snapshot with one `Changed` event. It holds the platform (Android/iOS/Editor) · `Camera` (`CameraPermission`, read from `CameraAccess`) · `Ar` (`Unknown · Checking · NeedsInstall · Unsupported · Ready`) · `Depth` (`None · People · Environment`) · `Gyro` (bool) · `Tier` (read from `AppDevice`) · `Thermal` · `PowerSave` · `GraphicsApi` (`SystemInfo.graphicsDeviceType`, for logs and the study export).
  - Services never references AR Foundation. **Wall writes `Ar` and `Depth`** through `DeviceCaps.ReportAr(...)` from `WallArSessionHost`, because Wall depends on Services and not the other way round. `NoArStandIn` stays the dev stand-in.
  - `DeviceAttitude` **moves from Media to `Services/Runtime/Device/`**. It is a device port, the gyro panorama and Look around both read it, and Media keeps `PanoramaGyroRule`.
  - New ports with stand-ins: `IPowerSave` (Android `PowerManager.isPowerSaveMode`, iOS `NSProcessInfo.lowPowerModeEnabled`) and the iOS ports of §7.
- **`AppShell/Runtime/Rules/Onboarding/ViewModeRule.cs`** is pure. It takes caps + App › 1.3.4 (`noAR`, `noCam`, the new `lookAround`) + the visitor's `wall.photo` / `wall.gyro` + the session's `OwnPhoto`, and returns **`LiveAr · PhotoLook · PhotoTouch · Explore`**. `AppFlowRule.FlatWall/ArOn` and `ArStatusRule.Flat` call it, so there is **one** decision with one table test over the §2 matrix.
- **Never:** a domain asking `SystemInfo` or `ARSession` itself. A domain reads `DeviceCaps` or `AppDevice.Tier`, which is the same rule as `AppDevice`'s «never measured again by a domain».
- **Dev panel:** «Simulate device» sets the stand-ins (No AR · No depth · No gyro · Camera refused · Low tier · Hot · Saver). The Lab's Preview strip already has Battery saver and A call, and `NoArStandIn` exists.

---

## 4 · Editor rows, settings keys, data, navigation

**Editor rows** (skill `editor-rows`; modes, not per-field clicks):
- **App › 1.3.4 «A phone without AR»** ✅ exists (`noAR`: The flat wall · Explore). Add **«Look around by turning the phone» (On · Off; default On)**, which applies to the flat wall in every no-AR or no-camera case. ▶ opens the Look-around demo.
- **App › 1.3.4 «Without the camera»** ✅ exists (`noCam`). It reads the same Look around.
- **App › 1.5 › Performance › «The phone's tier»** ✅ exists (read only). Add the read-only sibling **«This device»**: in Play Mode the live `DeviceCaps` line («Android · ARCore ready · depth: environment · gyro · Mid (measured) · GLES3»); in Edit Mode the §2 matrix in words. Add ▶ «Simulate» (the dev stand-ins), so every fallback can be printed in the Editor.
- **No per-device author settings** (🔵 1 Dec 2026: «never a per-device developer setting»). The tier numbers stay in `app/policy.json › effects.tiers`.

**Settings keys** (visitor; group 3 «The wall»; generated into `settings/keys.md`):
| id | kind | default | reader | state |
|---|---|---|---|---|
| `wall.photo` | bool | off | `ViewModeRule` (forces Photo mode; remembers today's session-only `OwnPhoto`) | ⚠ exists, no reader → U-VIEW-MODE |
| `wall.gyro` | bool | on | `ViewModeRule` / `FlatWallView` (Look around on/off) | new |
| `motion.reduce` | choice | phone | already lowers the recipe form (✅) | exists |
- 🟢 **Yes, the visitor can force «screen mode».** Settings › The wall › «See the wall: Live camera · The photo» (the Lab's `settings_ar_live/photo`), shown only when AR is possible. The AR panel's «Use the photo» (✅) writes the same key.
- **Not keys:** the tier, occlusion on/off, the graphics API. These are device facts, never choices.

**Data:**
- `app/app.json › main` gains `lookAround` (bool, default true) beside `noAR`/`noCam`.
- **Per wall: nothing new is required.** The flat wall uses `wall.json › photo` + the POIs (✅). **Optional:** `wall.json › around` (a 360 equirect of the street or room around the wall, which `PanoramaPiece` already plays) for the D4-C form only.
- **The study export** (`ISessionExport`) adds the `DeviceCaps` line per session (class, mode, tier), so the 25–31 Jan results can be read per device.

**Navigation of the fallbacks** (the visitor's path; `AppFlowRule` already runs the first half):
```
Start → (camera page?) ─ Allowed ─→ AR check ─ Ready ──────────→ Live AR ─(lost > N s)→ Off the wall → «Use the photo» → PhotoLook
                    │                       ├ NeedsInstall → «Get AR for this phone» (Play Services for AR) → Ready / declined → PhotoLook
                    │                       └ Unsupported ─→ App 1.3.4 noAR: flat → PhotoLook (gyro) | PhotoTouch (no gyro / off) · explore → Explore
                    ├ Continue without camera / Refused ─→ App 1.3.4 noCam: flat → PhotoLook | explore → Explore  (+ «Turn on the camera» mark ✅)
Settings › The wall: Live camera ⇄ The photo (wall.photo) · Look around On/Off (wall.gyro)
```
- PhotoLook and PhotoTouch show **the same markers, On tap, cards, wall life (AS/ON on the photo's plane: `FlatWallView` already seats the world layers), guide and games**. Only the stage changes.
- A one-line notice the first time, from the kit's system message: «This phone shows the wall as a photo: turn the phone to look around.» That uses the one unprompted manager, and the words go in App words.

---

## 5 · Graphics: Vulkan vs GLES3, iOS / Metal

| Question | Answer (checked 30 Dec) | Mark |
|---|---|---|
| Does ARCore occlusion need GLES3? | **No.** ARCore XR plugin 6.1.0-pre.2 (9 Oct 2024) «Added support for occlusion and environment probes when using the Vulkan Graphics API». The installed 6.3.5 loader creates `ARCore-Occlusion` unconditionally. `web.md` §2.1 quoted 6.1.0-pre.1's removal line from the 6.5 changelog's history. | ⚠ fix the hard fact |
| So why GLES3? | **Immersal SDK 2.3.0** `ImmersalProjectValidation`: «Graphics API must be set to OpenGLES3» on Android (exactly one API) and «Metal» on iOS, as an **Error**. Its native pose plugin reads the camera image through that path. | 🟢 GLES3 stays on Android (the reason is Immersal) |
| Lock-in? | Only as long as Immersal is. Leaving it would open Vulkan → Gaussian splats (moholo, Vulkan-only), compute (GPU boids, VFX Graph). **Not worth it before the thesis.** Revisit when Immersal ships Vulkan or a lane needs compute. | 🟢 |
| Unity 6.6+ | OpenGL ES **3.1 becomes the minimum** (3.0 deprecated, «Use OpenGL ES 3.0 shaders» stays as an escape hatch). Our min API 30 phones all have ES 3.1+. | note for the upgrade |
| iOS | **Metal only** (Immersal and Apple). Metal has compute, so compute or VFX Graph *could* run on iOS. 🟢 **Keep one recipe set**: the wall-life recipes stay GLES3-safe on both platforms, with no iOS-only effects. | 🟢 |
| ARCore plugin version | Installed **6.3.5** (11 May 2026). **6.4.0** (3 Dec 2025) fixed the camera-background stutter on GLES3 + multithreaded rendering. Latest 6.5.1 (27 Aug 2026). | ⚠ → U-AR-PKG before 20 Jan |
| Thermal on iOS | Adaptive Performance is a built-in module in 6.3 (in the manifest). The *Basic* provider (FrameTimingManager) runs on Android + iOS. The Android and Apple providers are separate (one per platform). `AdaptivePerformanceThermal` needs a check that it works on iOS. | 🔴 small, U-IOS-PORTS |

---

## 6 · Store reach (the setting that hides the app)

- The ARCore plugin's own tooltip: «Required: will make app only downloadable by devices with ARCore support» and, for Depth, «only downloadable by devices with depth support». Ours: **both Required**. ARKit Required adds `arkit` to `UIRequiredDeviceCapabilities` (low impact, because every iOS 15 device has ARKit).
- **AR Optional (Google's guide):** the manifest's `com.google.ar.core` meta-data = `optional` and no `android.hardware.camera.ar` uses-feature. The app installs everywhere, and **Play Services for AR is not auto-installed**: the app checks availability and asks for the install. AR Foundation exposes this as `ARSessionState.NeedsInstall` / `ARSession.Install()` (and the session's *Attempt Update*). Our `ImmersalWallTracker` treats only `Unsupported` as no-AR, so `NeedsInstall` needs one more branch (→ U-DEV-CAPS).
- **For the thesis tests on the dev tablet, nothing changes** (it is ARCore-certified). The change matters the day any other phone installs the app.

---

## 7 · iOS gaps (code that silently becomes a stand-in)

| Port | Today on iOS | Needs |
|---|---|---|
| `CameraAccess` | `StandInCameraPermission` = **Allowed**: the camera page is skipped and a refusal is never detected | `IosCameraPermission`: `Application.HasUserAuthorization(WebCam)` / `RequestUserAuthorization`, + a tiny `.mm` for *denied vs not asked* (`AVAuthorizationStatus`) and «Open Settings» (`UIApplicationOpenSettingsURLString`). iOS never re-asks: Try again → Settings |
| `DeviceSecrets` | `MemorySecretStore`: forgets the visitor's tokens each launch | Keychain store (`.mm`, kSecClass GenericPassword) |
| `IDeviceAppearance` | stand-in: the phone's dark mode is not followed | `UITraitCollection.userInterfaceStyle` |
| `AppVersion`, `TsLog` | 0 / no device log | `CFBundleShortVersionString`; os_log or file |
| `ISessionExport` | no share | `UIActivityViewController` |
| `PackSources`, `MediaAudioPlayer`, `AppScreensHost` (Android branch) | the generic path, probably fine | check each on a device |
| Thermal / power save | Basic provider; no low-power flag | Apple provider or Basic; `lowPowerModeEnabled` |
| Build | no Mac in the project | **a Mac with Xcode 26** (needed by the ARKit plugin 6.4), an Apple developer account (99 USD a year), an iPhone to test with |

🟢 **Rule from now on:** every new device port ships with an Android implementation, an iOS implementation (or an explicit `// iOS: stand-in until U-IOS-PORTS` line listed in this table), and the stand-in. `round_check` could flag any `RuntimePlatform.Android ?` that has no iOS branch (cheap guard, see U-IOS-PORTS).

---

## 8 · What changes in wall-life «hard facts» (`_wall-life.md` §1, line 14 and line 225)

Replace:
> Android só GLES3 (e a oclusão do ARCore não corre em Vulkan, `web.md` §2.1)

with:
> **Android só GLES3 porque o Immersal 2.3 o exige** (validação com erro; iOS = Metal). A oclusão do ARCore corre em Vulkan desde o plugin 6.1 (o `web.md` §2.1 leu uma linha antiga). Unity 6.6 → GLES 3.1 mínimo. **A oclusão é opcional por aparelho** (só A1/I1/I2, Mid/High): toda a receita tem de ficar bem **sem** oclusão. **Uma só receita para Android e iOS** (nada só-Metal).

Also:
- «toda a vida da parede ≤ 6 ms GPU no tablet» → **per tier**: the tablet's number is the Mid budget; Low runs the Calm form with 1 loop (already in `DeviceTierPolicy`). Add a **Low-tier print** to each recipe's acceptance (one print in the Calm form).
- The flat wall is a stage for every recipe: AS/ON recipes must also read on the **photo** (PhotoLook), with no camera feed behind them. THROUGH/SCREEN are unchanged.
- Line 225 «ARCore XR ≥ 6.4.0» stays and becomes the round **U-AR-PKG** below.
- `web.md` §2.1 rows 1 and 11 and `howto.md`/`github.md` «Gaussian splats: GLES3, rejected» stay rejected, but the reason becomes «Immersal requires GLES3».

---

## 9 · Risks

| Risk | Effect | Guard |
|---|---|---|
| Switching to ARCore Optional breaks the tablet's first run (`NeedsInstall` unhandled) | black screen at the first AR start | U-DEV-CAPS handles `NeedsInstall` first, then U-STORE-REACH flips the setting; device check |
| Upgrading AR Foundation to 6.4/6.5 breaks Immersal (built against 5.2.2) | no lock | U-AR-PKG on a branch; lock test on the LivingRoom map; roll back with `git update-ref` |
| Gyro drift or a wrong anchor in Look around | the wall slides off | re-anchor on the first reading (✅ `PanoramaGyroFollower`), clamp to the wall's bounds (✅ `FlatWallRule.Clamp`), «Recentre» = double-tap (the same gesture as the container) |
| Look around feels like a fake «AR» and disappoints | trust | call it «The wall as a photo», never AR; prints decide the look (D4) |
| iOS built without a Mac | can't | D3 |
| Occlusion added later costs GPU on Mid | frame guard steps down | occlusion only on Mid/High, off when the guard steps; measured at the tablet session |
| `DeviceAttitude` move breaks Media's panorama | regression | a move round with Media's existing gyro tests (`MediaPreviewMoveTests`) |
| Huawei phones without Google services (A3) | no ARCore, and no Play Store either | out of scope (sideload only); they fall into A3 behaviour if installed |

---

## 10 · Sources (live, 30 Dec 2026)

- ARCore XR plugin changelog 6.5 (6.5.1, 27 Aug 2026; 6.4.0, 3 Dec 2025; 6.1.0-pre.2, 9 Oct 2024 «occlusion and environment probes with Vulkan»): https://docs.unity3d.com/Packages/com.unity.xr.arcore@6.5/changelog/CHANGELOG.html. Also the local copy: `TileStories/Library/PackageCache/com.unity.xr.arcore@c47b8141d7e9/CHANGELOG.md` and `Runtime/ARCoreLoader.cs`.
- Immersal SDK 2.3.0 graphics rule: `TileStories/Library/PackageCache/com.immersal.core@5b0f144e2350/Editor/ImmersalProjectValidation.cs` l. 377–416.
- ARCore / ARKit Required vs Optional tooltips: `…/com.unity.xr.arcore@…/Editor/ARCoreSettings.cs`, `…/com.unity.xr.arkit@…/Editor/ARKitSettings.cs`.
- Google, AR Optional / Required and the install prompt: https://developers.google.com/ar/develop/unity-arf/enable-arcore · https://developers.google.com/ar/develop/java/enable-arcore
- Google, ARCore devices (Depth API on > 85 % of active devices, Nov 2026; localised pages say 88 %, May 2026): https://developers.google.com/ar/devices
- Google, Vulkan with AR Foundation (API 29+, AR Foundation ≥ 6.1.0-pre.2): https://developers.google.com/ar/develop/unity-arf/vulkan/developer-guide
- AR Foundation 6.3 session availability and fallback (`CheckAvailability`, `Unsupported`): https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.3/manual/features/session/platform-support.html
- ARKit occlusion (people A12+, environment depth LiDAR): https://docs.unity3d.com/Packages/com.unity.xr.arkit@6.1/manual/arkit-occlusion.html · https://developer.apple.com/documentation/arkit/occluding-virtual-content-with-people
- ARKit plugin 6.4 needs Xcode 26: https://docs.unity3d.com/Packages/com.unity.xr.arkit@6.4/manual/index.html
- Unity 6.6 Android: GLES 3.1 minimum: https://docs.unity3d.com/Manual/android-requirements-and-compatibility.html
- Unity 6.3 Adaptive Performance (built-in module, Basic provider on Android + iOS, Apple provider): https://docs.unity3d.com/Manual/com.unity.modules.adaptiveperformance.html
- iOS authorizations in Unity: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-developing/ios-authorizations-in-unity
- «Magic window» (device orientation drives the camera, no AR): https://developers.google.cn/vr/develop/unity/guides/magic-window
- In the project: R4 (`_4.2_TileStories_Lab/research/R4_ar_mural_competitors.md`: AR and panorama views were the favourite features in a heritage study; platform death → own the runtime), wall-life `web.md` §2.1.

---

## 11 · 🔴 Decisions for the developer (each with the recommendation)

- 🔴 **D1 · Store reach.** Set ARCore **Optional**, Depth **Optional**, ARKit **Optional**, and handle `NeedsInstall`. 🟢 **Yes**, after U-DEV-CAPS and before any phone other than the tablet installs the app. Nothing changes for the tablet.
- 🔴 **D2 · When.** 🟢 Only **U-AR-PKG** before 20 Jan (it was already planned). U-DEV-CAPS + U-VIEW-MODE + U-LOOK-AROUND after the 25–31 Jan tests, **unless participants will use their own phones** (then before 25 Jan, with D1). *Will participants use their own phones?*
- 🔴 **D3 · iOS.** 🟢 Keep the code iOS-clean now (§7 rule, stand-ins listed). Build for iOS in **February** (after the tests), which needs a Mac with Xcode 26, an Apple developer account (99 USD a year) and an iPhone. *Do you have, or can you borrow, a Mac and an iPhone?*
- 🔴 **D4 · The look of «Look around» (fake AR)**, decided by mockup prints (a look → prints, rule 7):
  - **A**: the photo pans as the phone turns (the flat wall + gyro; markers and wall life on it). 🟢 Recommended: S/M, reuses everything.
  - **B**: A + a slight perspective tilt and 2.5D layers (the wall «in a room»), shared with U-WALL-BACKDROP (no black bars). Later.
  - **C**: a 360 of the street or room around the wall, with the wall in it (needs a 360 photo per wall; `PanoramaPiece` exists). Only for walls that have one.
- 🔴 **D5 · Visitor «screen mode».** 🟢 **Yes:** Settings › The wall › «See the wall: Live camera · The photo» (`wall.photo`, which exists) + «Look around» (`wall.gyro`, new, On). The AR panel's «Use the photo» remembers it.
- 🔴 **D6 · Default for a phone without AR** (App › 1.3.4 `noAR`). 🟢 **The flat wall + Look around** (today's default `flat`, plus the gyro), not Explore.
- 🔴 **D7 · A «camera on but no AR» mode** (the live camera behind a floating photo). 🟢 **No.** It looks broken (nothing lines up), and R4's competitors don't do it either.
- 🔴 **D8 · Occlusion (people walking in front of the wall).** 🟢 Add it **after 20 Jan**, at the tablet session, as optional per device (A1/I1/I2, Mid/High). Every recipe stays good without it.
- 🔴 **D9 · Domain home.** 🟢 Keep this study under the world container and make the rounds world-container rounds. Open a small «Device & AR» domain only if iOS starts (D3).
- 🟢 **Fix now (no decision needed, an error in a doc in force):** the wall-life hard fact «GLES3 because of occlusion» → «GLES3 because of Immersal» (§8).

---

## 12 · Rounds (sizes; S builds at once, M/L wait for the plan go)

| # | Round | Size | What | Depends | When |
|---|---|---|---|---|---|
| 1 | **U-AR-PKG** | S | AR Foundation / ARCore / ARKit 6.3.5 → **6.5.x** (≥ 6.4.0); check that the Immersal lock still works on the LivingRoom map; Immersal project validation green; GLES3-only stays; DeviceBuild | — | **before 20 Jan** (wall-life line 225) |
| 2 | **U-DEV-CAPS** | M | `DeviceCaps` + `ReportAr` from Wall (`NeedsInstall` → install prompt); `DeviceAttitude` → Services; `IPowerSave` Android; App › 1.5 «This device» row + ▶ Simulate; dev-panel stand-ins; EditMode table test over the §2 matrix | — | after the tests (D2) |
| 3 | **U-VIEW-MODE** | M | `ViewModeRule` (LiveAr · PhotoLook · PhotoTouch · Explore) under `AppFlowRule`/`ArStatusRule`; `wall.photo` reader; Settings «See the wall» row (kit, no look args); first-time notice; prints in 4 looks | 2 | after the tests |
| 4 | **U-LOOK-AROUND** | M | `FlatWallView` follows `DeviceAttitude` (D4-A): anchor at the first reading, clamp, double-tap recentre, drag adds an offset; `wall.gyro` + App › 1.3.4 row; ▶ demo; prints (mockup first, skill `design-study`) | 2, 3, D4 | after the tests |
| 5 | **U-STORE-REACH** | S | ARCore/Depth/ARKit Optional; manifest check (no `camera.ar` uses-feature); device check that the tablet still starts AR | 2 | with D1 |
| 6 | **U-IOS-PORTS** | M | the §7 table: camera permission, Keychain, appearance, version, log, share, thermal provider; `round_check` guard for Android-only branches | — (code); a Mac for the device check | Feb (D3) |
| 7 | **U-OCCLUSION** | S | `AROcclusionManager` optional by `DeviceCaps.Depth` + tier; off when the guard steps; tablet ms | 1, 2 | tablet session (D8) |

The world container's **R12** (tablet spike) can carry 1's lock check and 7's ms. **U-WALL-BACKDROP** (no black bars) and 4 share `FlatWallView`: build them back to back, or merge them if D4 = B.
