using System.Runtime.CompilerServices;

// The test assemblies read the card's internal seams (PoiCardHost's State, Events, Services, owner swaps), as they read the Wall's: the same three grants.
[assembly: InternalsVisibleTo("TileStories.Editor.Tests")]
[assembly: InternalsVisibleTo("TileStories.Editor.Tests.Live")]
[assembly: InternalsVisibleTo("TileStories.Tests.Runtime")]
