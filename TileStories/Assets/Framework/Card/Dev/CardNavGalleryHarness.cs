// Phase A harness of the card's navigation: one CardNavGalleryDefinitions entry at a time, at Full.
// It drives the CardGalleryHarness beside it on the real sheet; Left / Right step, Space shows again (Play Mode).
// The measuring instruments (ThemePixelSetTests, TypefaceMeasureTests) drive Show(index) directly.
using UnityEngine;
using UnityEngine.InputSystem;
using TileStories.Services;

namespace TileStories.Card
{
    [RequireComponent(typeof(CardGalleryHarness))]
    public sealed class CardNavGalleryHarness : MonoBehaviour
    {
        public CardGalleryHarness Gallery => _gallery != null ? _gallery : _gallery = GetComponent<CardGalleryHarness>();
        public int Index { get; private set; }
        public CardNavGalleryDefinitions.Entry Shown => CardNavGalleryDefinitions.All[Index];

        private CardGalleryHarness _gallery;

        private void Start() => Show(0);

        public void Show(int index)
        {
            var entries = CardNavGalleryDefinitions.All;
            Index = (index % entries.Count + entries.Count) % entries.Count;
            var entry = entries[Index];
            Gallery.EnsureBuilt();
            Gallery.Language = entry.Case.Language;
            Gallery.ShowPoi(CardNavGalleryDefinitions.Poi(entry), CardNavGalleryDefinitions.Wall(entry), null, SheetStopRule.Stop.Full);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.rightArrowKey.wasPressedThisFrame) Show(Index + 1);
            if (keyboard.leftArrowKey.wasPressedThisFrame) Show(Index - 1);
            if (keyboard.spaceKey.wasPressedThisFrame) Show(Index);
        }
    }
}
