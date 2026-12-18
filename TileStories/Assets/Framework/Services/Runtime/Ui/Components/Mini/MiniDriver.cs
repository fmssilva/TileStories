// Picks the Mini's face each tick (MiniRule.Face: the guide's while it speaks, else the card's), binds it, releases the one before and
using System.Collections.Generic;

namespace TileStories.Services
{
    public sealed class MiniDriver
    {
        private readonly List<IMiniFace> _faces = new();

        public MiniDriver(TsMini mini) => Mini = mini;

        public TsMini Mini { get; }
        public IMiniFace Current { get; private set; }
        public bool Shown => Current != null;
        public bool Enabled { get; set; } = true;

        public event System.Action Changed;

        public void Add(IMiniFace face)
        {
            if (!_faces.Contains(face)) _faces.Add(face);
        }

        public void Remove(IMiniFace face)
        {
            if (Current == face) Switch(null);
            _faces.Remove(face);
        }

        public void Tick()
        {
            IMiniFace pick = null;
            if (Enabled)
            {
                bool guide = false;
                foreach (var f in _faces) if (f.Kind == MiniFace.Guide && f.Wants) guide = true;
                var kind = MiniRule.Face(guide, _faces.Exists(f => f.Kind == MiniFace.Card && f.Wants));
                pick = _faces.Find(f => f.Kind == kind && f.Wants);
            }
            if (pick != Current) Switch(pick);
            Current?.Tick(Mini);
        }

        private void Switch(IMiniFace to)
        {
            bool appears = Current == null && to != null;
            Current?.Release(Mini);
            Mini.Clear();
            Current = to;
            Mini.style.display = to != null ? UnityEngine.UIElements.DisplayStyle.Flex : UnityEngine.UIElements.DisplayStyle.None;
            to?.Bind(Mini);
            if (appears && Mini.panel != null) UiEffects.Enter(Mini, EffectRoles.EnterPanel, pivot: new UnityEngine.Vector2(0.5f, 1f));
            Changed?.Invoke();
        }
    }
}
