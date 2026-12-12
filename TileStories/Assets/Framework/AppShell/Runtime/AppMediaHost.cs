using TileStories.Card;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // Media's composition at boot (AppBoot): the port the domains below Media open it through (MediaPort.Resolve: a session's object →
    // its MediaService) and the card's files of a place for the implicit set (MediaService.FilesOf: CardMediaFilesRule over the shared
    // block registry). The one place that names both Card and Media for this.
    public static class AppMediaHost
    {
        public static void Compose()
        {
            MediaPort.Resolve = go => go == null ? null : MediaService.Of(go.GetComponent<WallSession>());
            MediaService.FilesOf = (place, settings) => CardMediaFilesRule.Files(place, settings, BlockRegistry.Shared);
        }
    }
}
