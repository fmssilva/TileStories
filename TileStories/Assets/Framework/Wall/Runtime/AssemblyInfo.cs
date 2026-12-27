// The Wall runtime's internals, opened to its tests and DevTools.
// The EditMode, Live and PlayMode test assemblies assert on internal cluster and LOD seams; TileStories.DevTools (the Wall/Dev demos) applies a faces edit (WallSession.ApplyFaces).
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("TileStories.Editor.Tests")]
[assembly: InternalsVisibleTo("TileStories.Editor.Tests.Live")]
[assembly: InternalsVisibleTo("TileStories.Tests.Runtime")]
[assembly: InternalsVisibleTo("TileStories.DevTools")]
