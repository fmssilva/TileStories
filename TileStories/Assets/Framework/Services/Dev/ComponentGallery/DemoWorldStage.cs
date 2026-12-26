// A demo's world without a wall: items laid in a host.
// Stands in for the world container (WorldLayer) on the App tab's item page demo (1.2.6, World moment): Takes every item, lays its picture
// and a World bar (TsCommandRows) in the host; no aids, no flight. Current only while its host is on a panel (UseIn).
using System;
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

        private sealed class Laid : IWorldLaid
        {
            private readonly VisualElement _root = new() { name = "demo-laid", pickingMode = PickingMode.Ignore };
            private readonly Image _picture = new() { name = "demo-laid-picture", scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };

            public TsCommandRows Bar { get; } = new() { name = "demo-laid-bar", Form = TsCommandRows.World };
            public Texture Picture { set => _picture.image = value; }
            public bool Away { set => _root.style.display = value ? DisplayStyle.None : DisplayStyle.Flex; }
            public event Action Closed { add { } remove { } }

            public Laid(VisualElement host, Texture picture)
            {
                _picture.image = picture;
                TsStage.Piece(_picture);
                _root.Add(_picture);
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
