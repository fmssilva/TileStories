using System;
using UnityEngine;

namespace TileStories.Services
{
    // The Media pages, reached from below Media (MD-30, 364): the wall's On tap and the guide open them through this port, never through
    // a Media type. Subject = "poi:<id>" or "wall"; item = a record id ("" = the gallery); originPath = the show address of the piece the
    // page grows from. MediaService implements it.
    public interface IMediaPort
    {
        bool Open(string subject, string item, string originPath);
        void Close();
        bool IsOpen { get; }
    }

    // The session's port: Resolve (set at boot by the app's composition root, AppMediaHost) maps the session's object to its Media
    // service; null = no Media in this app
    public static class MediaPort
    {
        public static Func<GameObject, IMediaPort> Resolve;

        public static IMediaPort For(GameObject session) => session == null ? null : Resolve?.Invoke(session);

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Resolve = null;
    }
}
