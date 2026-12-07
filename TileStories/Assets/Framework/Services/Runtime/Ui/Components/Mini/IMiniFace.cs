namespace TileStories.Services
{
    // One face of the Mini: what draws row 1 (name, photo, controls) and row 2 (caption). The driver binds the face that wants the Mini and
    // ticks it; the other faces are released. A face keeps no copy of the shell: it writes into it.
    public interface IMiniFace
    {
        MiniFace Kind { get; }

        // Whether this face has something to show now
        bool Wants { get; }

        void Bind(TsMini mini);
        void Release(TsMini mini);
        void Tick(TsMini mini);
    }
}
