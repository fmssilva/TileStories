using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's one router: every screen, sheet stop and overlay change goes through RouterRule here.
    // One RouterState; each call asks the pure rule and raises one Changed per change it made, in order. The launch's rule
    // (AppFlowRule) moves the same state and hands its changes to Raise. Nothing is saved and nothing is logged (the v1 event list
    // has no screen event). WallPictureOn: the camera's picture is there (true until the camera's own block).
    public sealed class AppRouter : IScreenRouter
    {
        private readonly AppScreenSet _set;

        public RouterState State { get; } = new RouterState();
        public bool WallPictureOn { get; set; } = true;

        // One change of what the phone shows
        public event Action<RouterChange> Changed;

        public AppRouter(AppScreenSet set) => _set = set ?? throw new ArgumentNullException(nameof(set));

        public string View => State.View;
        public string Stop => State.Stop;

        public void Go(string screen, string stop = null, bool reset = false) => Raise(RouterRule.Go(State, screen, _set.Screens, stop, reset));

        public void SheetTo(string stop) => Raise(RouterRule.SheetTo(State, stop, WallPictureOn, _set.Screens));

        public bool Open(string overlay) => Overlay(overlay, true);

        public bool Close(string overlay) => Overlay(overlay, false);

        public bool IsOpen(string overlay) => RouterRule.IsOpen(State, overlay);

        // Back: the top overlay, the open sheet, the screen before; null when there is nothing to go back to
        public string Back()
        {
            var changes = new List<RouterChange>();
            string left = RouterRule.Back(State, WallPictureOn, _set.Screens, _set.Overlays, changes);
            Raise(changes);
            return left;
        }

        // Tell the listeners of changes a rule already made on State (the launch's)
        public void Raise(IEnumerable<RouterChange> changes)
        {
            foreach (var c in new List<RouterChange>(changes)) Changed?.Invoke(c);
        }

        private bool Overlay(string overlay, bool on)
        {
            var changes = new List<RouterChange>();
            bool now = RouterRule.SetOverlay(State, overlay, on, _set.Overlays, changes);
            Raise(changes);
            return now;
        }
    }
}
