using System.Collections.Generic;

namespace TileStories.Wall
{
    // The dev hook of a wall session: the developer-only demo stages (the LOD demo field, the displacement demo, the search demo) that can
    // run instead of the wall's own markers. WallSession owns the seam and never names a demo: TileStories.DevTools (Editor and development
    // builds only) fills WallSession.DemoStagesFactory at load, and a release build has no stages, so the wall always runs its own markers.
    // The preview grids need no answer from the stages: they follow the session's lifecycle events (Spawned, MarkerLookChanged, EffectLookChanged).
    public interface IWallDemoStages
    {
        // (Re)build every stage from the session's config (a stage that turns off goes first, so it gives the camera back before another
        // stage takes it): the markers of the demo now on, or null when none is on and the wall runs its own
        IReadOnlyList<MarkerView> Rebuild();

        // True while any stage is built
        bool AnyOn { get; }

        // True while a stage on asks for LOD to stand still (its run_lod off): the session hands LODController its paused settings
        bool PausesLod { get; }
    }
}
