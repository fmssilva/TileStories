using System.Runtime.CompilerServices;

// The test assemblies read Find's internal seams, as they read the Wall's (Wall/Runtime/AssemblyInfo.cs): the same three grants.
[assembly: InternalsVisibleTo("TileStories.Editor.Tests")]
[assembly: InternalsVisibleTo("TileStories.Editor.Tests.Live")]
[assembly: InternalsVisibleTo("TileStories.Tests.Runtime")]
