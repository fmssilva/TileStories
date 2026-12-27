# Leak repro (27 Dez)
- Before the fix (09:07, AppPath 1 case -> CardGallery 1 case -> FixtureLeakGuardTests): CardGallery's first test red by the guard:
  `BeforeTest : TileStories.Tests.AppPathSceneTests left behind: AppScreensDocument (kept alive, a UIDocument); ResourceManagerCallbacks (kept alive); DelayedActionManager (kept alive)`.
  The two Addressables singletons went on the guard's allowlist (made at the first load, kept for the app's life).
- After `AppTestScene.Leave` (09:09): 5/5 green (`repro_green.xml`).
