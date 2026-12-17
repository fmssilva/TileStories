using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace TileStories.Editor.Tests
{
    // Typing a comma between two keywords in a keyword list field gives two keywords.
    // Real keystrokes into the real field drawn in a host window.
    [Category("PoiEditor")]
    public class KeywordListFieldTypingTests
    {
        private static readonly MethodInfo Draw = typeof(POIEditorToolWindow).GetMethod("DrawKeywordListField",
            BindingFlags.NonPublic | BindingFlags.Static);

        private sealed class Host : EditorWindow
        {
            public static List<string> Keywords = new();
            public static Rect FieldRect;
            public static int Repaints;
            public static bool Editing;

            private void OnGUI()
            {
                Keywords = (List<string>)Draw.Invoke(null, new object[] { Keywords, new[] { GUILayout.Width(320f) } });
                if (Event.current.type == EventType.Repaint)
                {
                    FieldRect = GUILayoutUtility.GetLastRect();
                    Editing = EditorGUIUtility.editingTextField && GUIUtility.keyboardControl != 0;
                    Repaints++;
                }
            }
        }

        private Host _host;

        [SetUp]
        public void SetUp()
        {
            Assert.IsNotNull(Draw, "DrawKeywordListField must exist");
            Host.Keywords = new List<string>();
            Host.Repaints = 0;
            _host = ScriptableObject.CreateInstance<Host>();
            UnityBehind.ShowUtility(_host);
            _host.position = new Rect(60f, 60f, 420f, 120f);
            UnityBehind.Focus(_host);
        }

        [TearDown]
        public void TearDown()
        {
            if (_host != null) _host.Close();
            GUIUtility.keyboardControl = 0;
        }

        private IEnumerator Repaint()
        {
            int before = Host.Repaints;
            _host.Repaint();
            for (int i = 0; i < 120 && Host.Repaints == before; i++)
                yield return null;
            Assert.Greater(Host.Repaints, before, "the host window must have repainted");
        }

        private void ClickAndType(string text)
        {
            Vector2 centre = Host.FieldRect.center;
            _host.SendEvent(new Event { type = EventType.MouseDown, button = 0, clickCount = 1, mousePosition = centre });
            _host.SendEvent(new Event { type = EventType.MouseUp, button = 0, clickCount = 1, mousePosition = centre });
            PoiEditorWindowHost.PaintNow(_host);
            Assert.IsTrue(Host.Editing, "precondition: the click must start editing the keyword field (" + PoiEditorWindowHost.FocusNow + ")");
            foreach (char c in text)
            {
                _host.SendEvent(new Event { type = EventType.KeyDown, character = c, keyCode = KeyCode.None });
                PoiEditorWindowHost.PaintNow(_host);
            }
        }

        [UnityTest]
        public IEnumerator TypingTwoKeywordsWithACommaBetween_GivesTwoKeywords()
        {
            yield return Repaint();
            int paintsBefore = Host.Repaints;
            ClickAndType("castle, tower");
            Assert.GreaterOrEqual(Host.Repaints - paintsBefore, 1 + "castle, tower".Length,
                "precondition: the field was painted after the click and after every key, inside the tick");

            CollectionAssert.AreEqual(new[] { "castle", "tower" }, Host.Keywords,
                "typing 'castle, tower' must give two keywords (the comma must survive until the next word)");
        }
    }
}
