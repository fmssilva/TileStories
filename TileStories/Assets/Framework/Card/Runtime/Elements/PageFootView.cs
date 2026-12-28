// The page foot: Previous and Next as kit page links.
// A side with no neighbour keeps its place undrawn, so Next stays on the right; the host decides what a tap turns to.
using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PageFootView
    {
        public const string RootClass = "ts-page-foot";

        public VisualElement Root { get; }
        public TsPageLink Previous { get; }
        public TsPageLink Next { get; }
        public TsText PreviousLabel => Previous.Label;
        public TsText PreviousName => Previous.Name;
        public TsText NextLabel => Next.Label;
        public TsText NextName => Next.Name;

        private Action _onPrevious;
        private Action _onNext;

        public PageFootView()
        {
            Root = new VisualElement { name = "ts-page-foot" };
            Root.AddToClassList(RootClass);
            Previous = new TsPageLink(false, () => _onPrevious?.Invoke()) { name = "ts-page-previous" };
            Next = new TsPageLink(true, () => _onNext?.Invoke()) { name = "ts-page-next" };
            Previous.AddToClassList(RootClass + "__card");
            Root.Add(Previous);
            Root.Add(Next);
        }

        public void Show(string previousLabel, string previousName, Action onPrevious, string nextLabel, string nextName, Action onNext)
        {
            _onPrevious = onPrevious;
            _onNext = onNext;
            Previous.Show(previousLabel, previousName);
            Next.Show(nextLabel, nextName);
        }
    }
}
