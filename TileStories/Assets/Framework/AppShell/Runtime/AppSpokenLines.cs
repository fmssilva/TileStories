// Every line the guide can say, composed from every domain's registrations.
using TileStories.Guide;

namespace TileStories.AppShell
{
    // Every line the guide can say, composed from every domain's registrations.
    // The spoken-lines registry, composed: AppShell is the composition root, a domain whose lines the guide says registers its source
    // and adds its line here (CompositionRootGuardTests fails on a source nobody composes). VoicePackImporter and 7.1.2's Coverage read it.
    public static class AppSpokenLines
    {
        // Every domain's lines, the guide's first
        public static SpokenLineRegistry Build()
        {
            var lines = new SpokenLineRegistry();
            GuideRegistrations.Register(lines);
            AppShellRegistrations.Register(lines);
            return lines;
        }
    }
}
