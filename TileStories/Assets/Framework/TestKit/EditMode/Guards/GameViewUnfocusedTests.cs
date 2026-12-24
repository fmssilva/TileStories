using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TileStories.Editor.Tests
{
    // Play Mode never focuses a Game view; setting it opens nothing.
    // UnityBehind sets every Play Mode view to Play Unfocused after each domain reload and before Play starts;
    // the Editor row's demo button shows the Game view the same way, with Unity left behind.
    [Category("TestKit")]
    public class GameViewUnfocusedTests
    {
        // EXTERNAL: PlayModeView.enterPlayModeBehavior and its enum are internal (checked by reflection in 6000.3).
        private const BindingFlags Internal = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly Type PlayModeView = typeof(EditorWindow).Assembly.GetType("UnityEditor.PlayModeView");
        private static readonly Type GameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        private static PropertyInfo Behaviour => PlayModeView?.GetProperty("enterPlayModeBehavior", Internal);

        private EditorWindow _made;
        private EditorWindow _previouslyFocused;
        private Object[] _gameViewsBefore;

        [TearDown]
        public void TearDown()
        {
            if (_made != null) Object.DestroyImmediate(_made);
            _made = null;
            if (_gameViewsBefore != null)
                foreach (var view in Resources.FindObjectsOfTypeAll(GameView).Except(_gameViewsBefore)) ((EditorWindow)view).Close();
            _gameViewsBefore = null;
            if (_previouslyFocused != null) UnityBehind.Focus(_previouslyFocused);
            _previouslyFocused = null;
        }

        [Test]
        public void TheUnityApi_IsThere()
        {
            Assert.IsNotNull(PlayModeView, "UnityEditor.PlayModeView");
            Assert.IsNotNull(GameView, "UnityEditor.GameView");
            Assert.IsNotNull(Behaviour, "PlayModeView.enterPlayModeBehavior");
            CollectionAssert.Contains(Enum.GetNames(Behaviour.PropertyType), "PlayUnfocused");
        }

        [Test]
        public void UnityBehind_RunsAfterEveryDomainReload()
        {
            Assert.IsTrue(typeof(UnityBehind).IsDefined(typeof(InitializeOnLoadAttribute), false), "[InitializeOnLoad] on UnityBehind");
        }

        [Test]
        public void EveryOpenPlayModeView_IsUnfocused()
        {
            var views = Resources.FindObjectsOfTypeAll(PlayModeView);
            if (views.Length == 0) Assert.Ignore("no Play Mode view open");
            foreach (var view in views) Assert.AreEqual("PlayUnfocused", Behaviour.GetValue(view).ToString(), view.GetType().Name);
        }

        [Test]
        public void AFocusedView_IsSetBack_WithoutOpeningOrFocusingAWindow()
        {
            var focused = EditorWindow.focusedWindow;
            bool unityWasBehind = !UnityBehind.UnityInFront;
            _made = (EditorWindow)ScriptableObject.CreateInstance(GameView);
            Behaviour.SetValue(_made, Enum.Parse(Behaviour.PropertyType, "PlayFocused"));
            int windows = Resources.FindObjectsOfTypeAll<EditorWindow>().Length;

            Assert.IsTrue(UnityBehind.KeepPlayModeViewsUnfocused(), "a view was changed");

            Assert.AreEqual("PlayUnfocused", Behaviour.GetValue(_made).ToString());
            Assert.AreEqual(windows, Resources.FindObjectsOfTypeAll<EditorWindow>().Length, "no window opened");
            Assert.AreSame(focused, EditorWindow.focusedWindow, "no window focused");
            if (unityWasBehind) Assert.IsFalse(UnityBehind.UnityInFront, "Unity stayed behind");
        }

        [Test]
        public void ShowGameView_ShowsAnUnfocusedGameView_AndKeepsUnityBehind()
        {
            _previouslyFocused = EditorWindow.focusedWindow;
            _gameViewsBefore = Resources.FindObjectsOfTypeAll(GameView);
            bool unityWasBehind = !UnityBehind.UnityInFront;

            UnityBehind.ShowGameView();

            var views = Resources.FindObjectsOfTypeAll(GameView);
            Assert.Greater(views.Length, 0, "a Game view is there");
            foreach (var view in views) Assert.AreEqual("PlayUnfocused", Behaviour.GetValue(view).ToString(), "the Game view plays unfocused");
            if (unityWasBehind) Assert.IsFalse(UnityBehind.UnityInFront, "Unity stayed behind");
        }
    }
}
