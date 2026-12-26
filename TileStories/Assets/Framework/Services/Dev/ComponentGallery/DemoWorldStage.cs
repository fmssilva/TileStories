// A demo's world without a wall: items laid in a host.
// Stands in for the world container (WorldLayer) on the App tab's item page and scroll page demos (1.2.6, World moments): Takes every item, lays its picture,
// its Over box and a World bar (TsCommandRows) in the host; Print lays a scroll page's slots past its line in a row there (U-MD11); no aids, no flight. Current only while its host is on a panel (UseIn).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public sealed class DemoWorldStage : IWorldStage
    {
        private readonly VisualElement _host;
        private int _holds;

        private DemoWorldStage(VisualElement host) => _host = host;

        public static void UseIn(VisualElement host)
        {
            var stage = new DemoWorldStage(host);
            WorldStage.Use(stage);
            host.RegisterCallback<DetachFromPanelEvent>(_ => { if (ReferenceEquals(WorldStage.Current, stage)) WorldStage.Use(null); });
        }

        public bool Inert => _holds > 0;

        public IDisposable Hold()
        {
            _holds++;
            return new Undo(() => _holds--);
        }

        public PlaceState StateOf(string placeId) => PlaceState.Rest;
        public void Enter(string placeId, PlaceState state) { }
        public bool ReturnLaid() => false;
        public void Return(string owner) { }
        public WorldGround Ground => WorldGround.Photo;
        public bool Sees(string itemId) => false;
        public IWorldSight SeeThrough(string itemId, Texture picture, float amount) => null;
        public bool Takes(string itemId) => !string.IsNullOrEmpty(itemId);

        public IWorldLaid Lay(WorldAsk ask) => ask == null ? null : new Laid(_host, ask.Picture);

        public IWorldPrint Print(WorldPrintAsk ask) => ask == null ? null : new Printed(_host, ask);

        private sealed class Printed : IWorldPrint
        {
            private readonly VisualElement _row = new() { name = "demo-printed", pickingMode = PickingMode.Ignore };
            private readonly WorldPrintAsk _ask;
            private IReadOnlyList<WorldSlot> _slots = Array.Empty<WorldSlot>();
            private readonly IVisualElementScheduledItem _tick;

            public event Action<string> Tapped { add { } remove { } }

            public Printed(VisualElement host, WorldPrintAsk ask)
            {
                _ask = ask;
                _row.style.flexDirection = FlexDirection.Row;
                host.Add(_row);
                _tick = _row.schedule.Execute(Draw).Every(TsItemPage.ClockMs);
            }

            public void Use(IReadOnlyList<WorldSlot> slots) => _slots = slots ?? Array.Empty<WorldSlot>();

            private void Draw()
            {
                double? line = _ask.Line?.Invoke();
                int n = 0;
                for (int i = 0; i < _slots.Count; i++)
                {
                    var r = _slots[i]?.Slot?.Invoke();
                    bool past = i < _ask.Lead || r.HasValue && line.HasValue && (_ask.Across ? r.Value.L + r.Value.W / 2 : r.Value.T + r.Value.H / 2) < line.Value;
                    if (!past) continue;
                    var picture = n < _row.childCount ? (Image)_row[n] : Add();
                    picture.image = _slots[i].Picture;
                    n++;
                }
                while (_row.childCount > n) _row.RemoveAt(_row.childCount - 1);
            }

            private Image Add()
            {
                var picture = new Image { name = "demo-printed-picture", scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                TsStage.Piece(picture);
                _row.Add(picture);
                return picture;
            }

            public void Dispose()
            {
                _tick.Pause();
                _row.RemoveFromHierarchy();
            }
        }

        private sealed class Laid : IWorldLaid
        {
            private readonly VisualElement _root = new() { name = "demo-laid", pickingMode = PickingMode.Ignore };
            private readonly Image _picture = new() { name = "demo-laid-picture", scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };

            public TsCommandRows Bar { get; } = new() { name = "demo-laid-bar", Form = TsCommandRows.World };
            public VisualElement Over { get; } = new() { name = "demo-laid-over", pickingMode = PickingMode.Ignore };
            public Texture Picture { set => _picture.image = value; }
            public bool Away { set => _root.style.display = value ? DisplayStyle.None : DisplayStyle.Flex; }
            public event Action Closed { add { } remove { } }

            public Laid(VisualElement host, Texture picture)
            {
                _picture.image = picture;
                TsStage.Piece(_picture);
                _root.Add(_picture);
                _root.Add(Over);
                _root.Add(Bar);
                host.Add(_root);
            }

            public void Dispose() => _root.RemoveFromHierarchy();
        }

        private sealed class Undo : IDisposable
        {
            private Action _undo;
            public Undo(Action undo) => _undo = undo;
            public void Dispose() { _undo?.Invoke(); _undo = null; }
        }
    }
}
