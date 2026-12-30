// The Pager: side-by-side pages in a clipped row, tallest page sets height.
// Previous / Next sit at its ends, shown only when they go somewhere, so they never move; ShowNav alone serves a client
// that swaps one page, the pager hidden whole with nothing to turn.
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPager : VisualElement
    {
        public const string Block = "ts-pager";
        public const string PageClass = Block + "__page";

        private readonly VisualElement _clip = new() { name = "clip" };
        private readonly VisualElement _track = new() { name = "track" };
        private readonly VisualElement _nav = new() { name = "nav", pickingMode = PickingMode.Ignore };

        public event Action<int> Turned;
        private int _turns;

        public TsPager()
        {
            AddToClassList(Block);
            _clip.AddToClassList(Block + "__clip");
            _track.AddToClassList(Block + "__track");
            _nav.AddToClassList(Block + "__nav");
            _clip.Add(_track);
            hierarchy.Add(_clip);
            Previous = new TsButton("", clicked: () => Turn(Index - 1)) { Act = TsButton.SecondaryAct, name = "previous" };
            Next = new TsButton("", clicked: () => Turn(Index + 1)) { Act = TsButton.MainAct, name = "next" };
            _nav.Add(Previous);
            _nav.Add(Next);
            hierarchy.Add(_nav);
        }

        public override VisualElement contentContainer => _track;

        public TsButton Previous { get; }
        public TsButton Next { get; }
        public VisualElement Nav => _nav;
        public VisualElement Track => _track;
        public int Index { get; private set; }
        public int Count => _track.childCount;
        public IEnumerable<VisualElement> Pages => _track.Children();

        public T Put<T>(T page) where T : VisualElement
        {
            page.AddToClassList(PageClass);
            _track.Add(page);
            return page;
        }

        public void ClearPages()
        {
            _track.Clear();
            Index = 0;
            _track.style.left = StyleKeyword.Null;
        }

        public void Show(int index, bool raise = false)
        {
            if (Count == 0) return;
            Index = Math.Clamp(index, 0, Count - 1);
            _track.style.left = Length.Percent(-100f * Index);
            int i = 0;
            foreach (var page in _track.Children()) page.style.visibility = i++ == Index ? Visibility.Visible : Visibility.Hidden;
            ShowNav(Index, Count);
            if (raise) Turned?.Invoke(Index);
        }

        public void ShowNav(int index, int count)
        {
            Index = Math.Clamp(index, 0, Math.Max(0, count - 1));
            _turns = count;
            Previous.style.visibility = Index > 0 ? Visibility.Visible : Visibility.Hidden;
            Next.style.visibility = Index < count - 1 ? Visibility.Visible : Visibility.Hidden;
            _nav.style.display = count > 1 ? DisplayStyle.Flex : DisplayStyle.None;
            if (Count == 0) style.display = count > 1 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Turn(int to)
        {
            if (Count > 0) Show(to, true);
            else if (to >= 0 && to < _turns) { ShowNav(to, _turns); Turned?.Invoke(Index); }
        }
    }
}
