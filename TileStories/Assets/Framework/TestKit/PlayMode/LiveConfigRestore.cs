using System;
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Puts a running wall's config back to a snapshot through the live push's appliers.
    // Puts a running wall's config back to a snapshot through the POI Editor's own live push (the ILivePlayModeApplier set, in its
    // Order): only the domains whose fingerprint moved are re-applied, so a test's in-place edit of the running config is undone the
    // way a live edit would undo it, and a domain added later is covered with no list here. The appliers live in the Editor assembly,
    // which this one cannot reference: TestKit/EditMode/LiveConfigRestoreHook sets Apply after every domain load.
    public static class LiveConfigRestore
    {
        // (running wall, snapshot) -> the names of the domains re-applied; set by the Editor test assembly
        public static Func<WallSession, WallConfigData, List<string>> Apply { get; set; }

        // Re-apply every domain of `session` whose settings differ from `snapshot`; returns their names
        public static List<string> To(WallSession session, WallConfigData snapshot)
        {
            Assert.IsNotNull(Apply, "the Editor test assembly set LiveConfigRestore.Apply (LiveConfigRestoreHook)");
            return Apply(session, snapshot);
        }
    }
}
