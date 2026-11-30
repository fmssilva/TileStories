using System.Runtime.CompilerServices;

// The test assemblies read the dev harnesses' internal seams (OrientationGalleryTests -> OrientationGalleryHarness.SpawnEntry), as they
// read the runtime's (Wall/Runtime/AssemblyInfo.cs): the same three grants.
[assembly: InternalsVisibleTo("TileStories.Editor.Tests")]
[assembly: InternalsVisibleTo("TileStories.Editor.Tests.Live")]
[assembly: InternalsVisibleTo("TileStories.Tests.Runtime")]
