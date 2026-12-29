using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // VideoPreviewPool: at most Cap muted owners, one per tile in view.
    // a tile keeps its own, a 4th gets none until one is given (MD-698) back, a given-back owner serves the next tile (none made past the cap), Dispose drops every owner made.
    [Category("Media")]
    public class VideoPreviewPoolTests
    {
        [Test]
        public void Lease_OnePerTile_CappedAt3_ReleasedOneServesTheNext()
        {
            var dropped = new List<MediaVideoService>();
            var pool = new VideoPreviewPool(() => new MediaVideoService(null, () => null), dropped.Add);
            var a = pool.Lease("a");
            var b = pool.Lease("b");
            var c = pool.Lease("c");
            Assert.IsNotNull(a);
            Assert.IsNotNull(b);
            Assert.IsNotNull(c);
            Assert.AreSame(a, pool.Lease("a"), "a tile keeps its own owner");
            Assert.AreEqual(3, pool.Made);
            Assert.IsNull(pool.Lease("d"), "a 4th tile in view: its cover (cap 3)");
            pool.Release("b");
            Assert.AreSame(b, pool.Lease("d"), "the given-back owner serves the next tile");
            Assert.AreEqual(3, pool.Made, "none made past the cap");
            Assert.AreEqual(3, pool.Leased);
            pool.Dispose();
            Assert.AreEqual(3, dropped.Count, "every owner made is dropped");
            Assert.AreEqual(0, pool.Leased);
        }
    }
}
