using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // Pinning the run's frame sets the same fixed size on every open Game view.
    [Category("TestKit")]
    public class FixedFrameForTheRunTests
    {
        private EditorWindow _extraGameView;
        private EditorWindow _previouslyFocused;

        [TearDown]
        public void TearDown()
        {
            if (_extraGameView != null) _extraGameView.Close();
            _extraGameView = null;
            if (_previouslyFocused != null) UnityBehind.Focus(_previouslyFocused);
            _previouslyFocused = null;
        }

        [Test]
        public void PinningTheFrame_SetsTheSameFixedSize_OnEveryOpenGameView_NotJustTheFirst()
        {
            _previouslyFocused = EditorWindow.focusedWindow;
            var gameViewType = System.Type.GetType("UnityEditor.GameView,UnityEditor");
            Assert.IsNotNull(gameViewType, "UnityEditor.GameView must exist to open a second one for this test");
            _extraGameView = (EditorWindow)ScriptableObject.CreateInstance(gameViewType);
            UnityBehind.ShowUtility(_extraGameView);

            var allGameViews = Resources.FindObjectsOfTypeAll(typeof(EditorWindow))
                .Where(w => w.GetType().Name == "GameView")
                .Cast<EditorWindow>()
                .ToList();
            Assert.GreaterOrEqual(allGameViews.Count, 2, "a second, real Game view window is open for this test");

            var selectedSizeIndexProperty = gameViewType.GetProperty("selectedSizeIndex",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var originalIndices = allGameViews.Select(gv => (int)selectedSizeIndexProperty.GetValue(gv, null)).ToList();
            try
            {
                foreach (var gv in allGameViews) selectedSizeIndexProperty.SetValue(gv, 0, null);

                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    var indices = allGameViews.Select(gv => (int)selectedSizeIndexProperty.GetValue(gv, null)).ToList();
                    Assert.AreNotEqual(0, indices[0], "the pin actually moved the size away from the forced baseline");
                    for (int i = 1; i < indices.Count; i++)
                        Assert.AreEqual(indices[0], indices[i],
                            $"'{allGameViews[i].titleContent.text}' was pinned to the same fixed size as '{allGameViews[0].titleContent.text}'");
                }
            }
            finally
            {
                for (int i = 0; i < allGameViews.Count; i++)
                    if (allGameViews[i] != null) selectedSizeIndexProperty.SetValue(allGameViews[i], originalIndices[i], null);
            }
        }
    }
}
