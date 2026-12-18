// One face of the Mini: what draws row 1 (name, photo, controls) and row 2 (caption).
namespace TileStories.Services
{
    public interface IMiniFace
    {
        MiniFace Kind { get; }

        bool Wants { get; }

        void Bind(TsMini mini);
        void Release(TsMini mini);
        void Tick(TsMini mini);
    }
}
