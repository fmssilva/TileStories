// A fixed path for the demo pages' top bars.
// Three pages, so the head shows its path line; every other router call does nothing.
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.DevTools
{
    public sealed class DemoPathRouter : IScreenRouter
    {
        private readonly PathCrumbNames _crumb;

        public DemoPathRouter(string place, string previous, int pages = 3) =>
            _crumb = new PathCrumbNames { Base = "Explore", BaseKey = "explore", Place = place, Previous = previous, Pages = pages };

        public string View => "";
        public string Stop => "";
        public string Here => "";
        public bool OwnsBackKey => false;
        public PathCrumbNames Crumb() => _crumb;
        public IReadOnlyList<PathRow> List() => Array.Empty<PathRow>();
        public void Go(string screen, string stop = null, bool reset = false) { }
        public void SheetTo(string stop) { }
        public bool Open(string overlay) => false;
        public bool Close(string overlay) => false;
        public bool IsOpen(string overlay) => false;
        public string Back() => "";
        public void Visit(string address, string kind, string jump = "", bool start = false, object state = null) { }
        public void Keep(string address, object state, string now = null) { }
        public bool ReturnTo(string address) => false;
        public void ClosePath() { }
        public void BeginGuide() { }
        public void EndGuide() { }
        public event Action<string, object> PageReturned { add { } remove { } }
        public event Action PathChanged { add { } remove { } }
    }
}
