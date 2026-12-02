using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // One domain's way of re-applying its part of the wall config to a running wall.
    // Implemented once per domain, never by the window: a concrete, top-level class of the Editor assembly with a parameterless
    // constructor is found by LivePlayModeConfigPush and runs in its Order.
    public interface ILivePlayModeApplier
    {
        // Short name used in logs and tests
        string Name { get; }

        // Where it runs in a push, lowest first (today's at 10..130); two appliers never share one
        int Order { get; }

        // The wall documents it reads, by family (WallDataFileMap: "markers", "place", "card"...; "dev" = the developer switches): a
        // push whose edit touched none of them skips this domain without even taking its fingerprint
        System.Collections.Generic.IReadOnlyCollection<string> Families { get; }

        // Text that changes exactly when this domain's settings change (compared between pushes)
        string Fingerprint(WallConfigData config);

        // Re-apply this domain's settings from a private copy of the config to the running wall
        void Apply(WallSession session, WallConfigData configCopy);
    }
}
