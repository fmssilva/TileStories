namespace TileStories.AppShell
{
    // How the app opens: the real launch (Start, then the wall), or straight on the wall (tests, a developer's tick)
    public enum LaunchPreset
    {
        Real,
        Wall,
    }

    // The launch preset: Real, or Wall for runs that must begin on the wall.
    // Wall = straight home: no Start, no page, nothing asked, nothing written. The two test assemblies' SetUpFixtures set it for
    // their run (44 test files load the wall's scene and must not meet Start); an entry fixture sets Real on its own isolated visitor
    // state. In the Editor's own Play Mode: Real, unless TileStories > Dev > Play starts on the wall is ticked.
    public static class AppLaunch
    {
        public static LaunchPreset Preset { get; set; } = LaunchPreset.Real;

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Preset = LaunchPreset.Real;
    }
}
