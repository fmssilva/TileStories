using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor
{
    // Opens and focuses Editor windows without raising Unity over the developer's app.
    // Windows open unfocused, keyboard focus moves inside Unity only, the Game view row shows it the same way;
    // every Play Mode view is set to Play Unfocused after each domain reload and before Play starts (none open: one opens behind).
    [InitializeOnLoad]
    public static class UnityBehind
    {
        static UnityBehind()
        {
            EditorApplication.delayCall += () => KeepPlayModeViewsUnfocused();
            EditorApplication.playModeStateChanged -= BeforePlay;
            EditorApplication.playModeStateChanged += BeforePlay;
        }

        public static bool UnityInFront => ForegroundProcessId() == CurrentProcessId;

        public static T OpenUtility<T>(string title) where T : EditorWindow
        {
            var window = ScriptableObject.CreateInstance<T>();
            window.titleContent = new GUIContent(title);
            ShowUtility(window);
            return window;
        }

        public static void ShowUtility(EditorWindow window)
        {
            IntPtr otherApp = OtherAppInFront();
            if (otherApp == IntPtr.Zero || ShowPopupWithMode == null) window.ShowUtility();
            else ShowPopupWithMode.Invoke(window, new[] { UtilityMode, (object)false });
            GiveBack(otherApp);
        }

        public static void Focus(EditorWindow window)
        {
            if (UnityInFront) window.Focus();
            else FocusView(window);
        }

        public static bool KeepPlayModeViewsUnfocused()
        {
            if (EnterPlayModeBehavior == null) return false;
            bool changed = false;
            foreach (var view in Resources.FindObjectsOfTypeAll(PlayModeView))
            {
                if (Equals(EnterPlayModeBehavior.GetValue(view), PlayUnfocused)) continue;
                EnterPlayModeBehavior.SetValue(view, PlayUnfocused);
                changed = true;
            }
            return changed;
        }

        public static bool PlayModeViewsUnfocused()
        {
            if (EnterPlayModeBehavior == null || GameView == null) return false;
            if (Resources.FindObjectsOfTypeAll(PlayModeView).Length > 0) return KeepPlayModeViewsUnfocused();
            OpenGameView();
            return true;
        }

        public static void ShowGameView()
        {
            if (GameView == null) return;
            var views = Resources.FindObjectsOfTypeAll(GameView);
            if (views.Length == 0) OpenGameView();
            else Focus((EditorWindow)views[0]);
        }

        private static void BeforePlay(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode) PlayModeViewsUnfocused();
        }

        private static void OpenGameView()
        {
            var gameView = (EditorWindow)ScriptableObject.CreateInstance(GameView);
            EnterPlayModeBehavior?.SetValue(gameView, PlayUnfocused);
            ShowUtility(gameView);
        }

        private static IntPtr OtherAppInFront()
        {
            IntPtr window = ForegroundWindow();
            return window != IntPtr.Zero && ForegroundProcessId() != CurrentProcessId ? window : IntPtr.Zero;
        }

        private static void GiveBack(IntPtr otherApp)
        {
            if (otherApp != IntPtr.Zero && UnityInFront) SetFront(otherApp);
        }

        private static void FocusView(EditorWindow window)
        {
            IntPtr otherApp = OtherAppInFront();
            foreach (IntPtr view in ViewsTitled(window.titleContent.text))
            {
                SetKeyboardFocus(view);
                if (EditorWindow.focusedWindow == window) break;
            }
            GiveBack(otherApp);
        }

        // EXTERNAL: EditorWindow.ShowPopupWithMode(ShowMode, giveFocus) and PlayModeView.enterPlayModeBehavior are internal.
        private const BindingFlags Internal = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly MethodInfo ShowPopupWithMode = typeof(EditorWindow).GetMethod("ShowPopupWithMode", Internal);
        private static readonly object UtilityMode = Enum.Parse(typeof(EditorWindow).Assembly.GetType("UnityEditor.ShowMode"), "Utility");
        private static readonly Type PlayModeView = typeof(EditorWindow).Assembly.GetType("UnityEditor.PlayModeView");
        private static readonly Type GameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        private static readonly PropertyInfo EnterPlayModeBehavior = PlayModeView?.GetProperty("enterPlayModeBehavior", Internal);
        private static readonly object PlayUnfocused = EnterPlayModeBehavior == null ? null : Enum.Parse(EnterPlayModeBehavior.PropertyType, "PlayUnfocused");

        private static readonly int CurrentProcessId = System.Diagnostics.Process.GetCurrentProcess().Id;

#if UNITY_EDITOR_WIN
        private const string ViewClass = "UnityGUIViewWndClass";

        private delegate bool ChildVisitor(IntPtr window, IntPtr data);

        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern int GetWindowThreadProcessId(IntPtr window, out int processId);
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr window);
        // EXTERNAL: SetFocus on a GUIView's own child window gives it Unity's keyboard focus without activating Unity (GUIView.Focus activates it).
        [DllImport("user32.dll")] private static extern IntPtr SetFocus(IntPtr window);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string className, string title);
        [DllImport("user32.dll")] private static extern bool EnumChildWindows(IntPtr parent, ChildVisitor visitor, IntPtr data);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr window, System.Text.StringBuilder name, int capacity);

        private static IntPtr ForegroundWindow() => GetForegroundWindow();

        private static int ForegroundProcessId()
        {
            GetWindowThreadProcessId(GetForegroundWindow(), out int processId);
            return processId;
        }

        private static void SetFront(IntPtr window) => SetForegroundWindow(window);

        private static void SetKeyboardFocus(IntPtr view) => SetFocus(view);

        private static List<IntPtr> ViewsTitled(string title)
        {
            var views = new List<IntPtr>();
            for (IntPtr top = FindWindowEx(IntPtr.Zero, IntPtr.Zero, null, title); top != IntPtr.Zero; top = FindWindowEx(IntPtr.Zero, top, null, title))
            {
                GetWindowThreadProcessId(top, out int processId);
                if (processId != CurrentProcessId) continue;
                EnumChildWindows(top, (child, _) =>
                {
                    var name = new System.Text.StringBuilder(64);
                    GetClassName(child, name, name.Capacity);
                    if (name.ToString() == ViewClass) views.Add(child);
                    return true;
                }, IntPtr.Zero);
            }
            return views;
        }
#else
        private static IntPtr ForegroundWindow() => IntPtr.Zero;
        private static int ForegroundProcessId() => UnityEditorInternal.InternalEditorUtility.isApplicationActive ? CurrentProcessId : 0;
        private static void SetFront(IntPtr window) { }
        private static void SetKeyboardFocus(IntPtr view) { }
        private static List<IntPtr> ViewsTitled(string title) => new List<IntPtr>();
#endif
    }
}
