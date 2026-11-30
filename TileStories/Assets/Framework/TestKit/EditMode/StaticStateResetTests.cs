using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // StaticState.ResetAll, owner by owner: state put there through the owner's own API is gone after the call, back to what a fresh
    // domain holds. ResetAll clears the statics of the open Editor too (its selection listeners, the palettes its scene configured), so
    // every test runs between a snapshot of every listed member and its restore: the run and the developer's Editor keep their state.
    public class StaticStateResetTests
    {
        private StaticSnapshot _snapshot;

        [SetUp]
        public void TakeTheSnapshot() => _snapshot = StaticSnapshot.Take();

        [TearDown]
        public void PutItBack() => _snapshot.Restore();

        // Every Entry names members its owner really declares (the snapshot reaches each one)
        [Test]
        public void EveryEntry_NamesStaticsItsOwnerDeclares()
        {
            Assert.Greater(StaticState.Entries.Count, 0, "precondition: StaticState lists its owners");
            foreach (var entry in StaticState.Entries)
                foreach (string member in entry.Members)
                    Assert.IsNotNull(StaticSnapshot.FieldOf(entry.Owner, member), entry.Owner.Name + "." + member + " is a static of " + entry.Owner.Name);
        }

        [Test]
        public void TheMarkerPalettes_ForgetTheWallsConfiguration()
        {
            CategoryPalette.Configure(new[] { new CategoryStyleEntry { key = "m0_category", color_hex = "#FF0000", icon_key = "m0_icon" } });
            BadgeCategoryPalette.Configure(new[] { new BadgeCategoryEntry { key = "m0_badge", color_hex = "#00FF00" } });
            MarkerHierarchyResolver.Configure(new[] { new HierarchyLevelEntry { key = "m0_level", priority = 3 } });
            StatusRamp.Configure(new[] { new OutlineLevelEntry { key = "m0_status", pct = 0.5f } }, MarkerOutlineMode.PerType, Color.white);
            Assert.IsTrue(CategoryPalette.TryResolveConfigured("m0_category", out _, out _), "precondition: the category is configured");
            Assert.IsTrue(BadgeCategoryPalette.TryResolve("m0_badge", out _), "precondition: the badge is configured");
            Assert.IsTrue(MarkerHierarchyResolver.TryResolvePriority("m0_level", out _), "precondition: the level is configured");
            Assert.IsTrue(StatusRamp.TryResolveByKey("m0_status", out _), "precondition: the status level is configured");

            StaticState.ResetAll();

            Assert.IsFalse(CategoryPalette.TryResolveConfigured("m0_category", out _, out _));
            Assert.IsFalse(BadgeCategoryPalette.TryResolve("m0_badge", out _));
            Assert.IsFalse(MarkerHierarchyResolver.TryResolvePriority("m0_level", out _));
            Assert.IsFalse(StatusRamp.TryResolveByKey("m0_status", out _));
            CollectionAssert.AreEqual(StatusRamp.Levels, StatusRamp.ActiveLevels, "the stock ramp is back");
        }

        [Test]
        public void TheSelection_IsCleared_AndItsListenersAreDropped()
        {
            int heard = 0;
            SelectionEventBus.OnMarkerSelected += _ => heard++;
            SelectionEventBus.OnSelectionCleared += () => heard++;
            SelectionEventBus.OnClusterSelected += _ => heard++;
            SelectionEventBus.Select("m0_poi");
            Assert.AreEqual("m0_poi", SelectionEventBus.CurrentPoiId, "precondition: a point is selected");
            Assert.AreEqual(1, heard, "precondition: the listener heard the selection");

            StaticState.ResetAll();

            Assert.IsNull(SelectionEventBus.CurrentPoiId);
            SelectionEventBus.Select("m0_other");
            SelectionEventBus.Clear();
            SelectionEventBus.SelectCluster(new[] { "m0_a", "m0_b" });
            Assert.AreEqual(1, heard, "no listener of before the reset hears anything after it");
        }

        [Test]
        public void TheZoom_IsBackAtOne()
        {
            ARZoomState.SetZoom(3f, 1f, 4f);
            Assert.AreEqual(3f, ARZoomState.ZoomFactor, "precondition: zoomed in");

            StaticState.ResetAll();

            Assert.AreEqual(1f, ARZoomState.ZoomFactor);
        }

        [Test]
        public void TheTheme_ForgetsItsMode_ItsMarkedScreens_AndItsListeners()
        {
            int heard = 0;
            ThemeController.ModeChanged += () => heard++;
            var root = new VisualElement();
            ThemeController.Apply(root);
            StaticSnapshot.FieldOf(typeof(ThemeController), "Mode").SetValue(null, "dark");
            Assert.That(((IList)StaticSnapshot.FieldOf(typeof(ThemeController), "Marked").GetValue(null)).Contains(root), "precondition: the root is marked");

            StaticState.ResetAll();

            Assert.AreEqual("", ThemeController.Mode, "the theme's own default again");
            Assert.AreEqual(0, ((IList)StaticSnapshot.FieldOf(typeof(ThemeController), "Marked").GetValue(null)).Count, "no screen is marked");
            Assert.IsNull(StaticSnapshot.FieldOf(typeof(ThemeController), "ModeChanged").GetValue(null), "no listener is left");
            Assert.AreEqual(0, heard);
        }

        [Test]
        public void ThePanoramasSensor_HasNoUser()
        {
            int before = DeviceAttitude.Users;
            DeviceAttitude.Begin();
            Assert.AreEqual(before + 1, DeviceAttitude.Users, "precondition: a view follows the sensor");

            StaticState.ResetAll();

            Assert.AreEqual(0, DeviceAttitude.Users);
        }

        [Test]
        public void TheEditorsVoicePhrase_IsTheDefaultAgain()
        {
            DebugTranscriber.EditorPhrase = "m0_lantern";

            StaticState.ResetAll();

            Assert.AreEqual(DebugTranscriber.DefaultEditorPhrase, DebugTranscriber.EditorPhrase);
        }

        [Test]
        public void TheWarnOnceFlags_WarnAgain()
        {
            var unknownStyle = new Regex(@"\[VoiceIndicator\] unknown voice indicator_style ""m0_style""");
            StaticSnapshot.FieldOf(typeof(VoiceActivityIndicatorView), "s_unknownStyleLogged").SetValue(null, false);
            LogAssert.Expect(LogType.Warning, unknownStyle);
            VoiceActivityIndicatorView.ParseStyle("m0_style");
            VoiceActivityIndicatorView.ParseStyle("m0_style");   // once: the second says nothing
            var warned = (HashSet<string>)StaticSnapshot.FieldOf(typeof(MarkerOverlapResolver), "_warnedOnce").GetValue(null);
            warned.Add("m0_warning");

            StaticState.ResetAll();

            LogAssert.Expect(LogType.Warning, unknownStyle);
            VoiceActivityIndicatorView.ParseStyle("m0_style");
            Assert.AreEqual(0, warned.Count, "the displacement warnings are forgotten");
            LogAssert.NoUnexpectedReceived();
        }

        // A copy of every member StaticState lists, put back after the test (a collection refilled in place: others hold it)
        private sealed class StaticSnapshot
        {
            private readonly List<(FieldInfo Field, object Value, object Contents)> _saved = new();

            public static FieldInfo FieldOf(Type owner, string member)
            {
                const BindingFlags Any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                // - an auto-property or an event keeps its value in a compiler-made field: the event's own name, "<Name>k__BackingField"
                return owner.GetField(member, Any) ?? owner.GetField("<" + member + ">k__BackingField", Any);
            }

            public static StaticSnapshot Take()
            {
                var snapshot = new StaticSnapshot();
                foreach (var entry in StaticState.Entries)
                    foreach (string member in entry.Members)
                    {
                        var field = FieldOf(entry.Owner, member);
                        if (field == null) continue;   // EveryEntry_NamesStaticsItsOwnerDeclares names it
                        object value = field.GetValue(null);
                        snapshot._saved.Add((field, value, CopyOf(value)));
                    }
                return snapshot;
            }

            public void Restore()
            {
                foreach (var (field, value, contents) in _saved)
                {
                    if (!field.IsInitOnly) field.SetValue(null, value);
                    if (contents != null) Refill(value, contents);
                }
            }

            // A new collection holding the same items, or null when the value is not a collection
            private static object CopyOf(object value)
            {
                if (value == null || value is string || !(value is IEnumerable) || value.GetType().IsArray) return null;
                object copy = Activator.CreateInstance(value.GetType());
                Refill(copy, value);
                return copy;
            }

            // Make `target` hold exactly the items of `source`
            private static void Refill(object target, object source)
            {
                target.GetType().GetMethod("Clear", Type.EmptyTypes).Invoke(target, null);
                if (target is IDictionary dictionary)
                    foreach (DictionaryEntry item in (IDictionary)source) dictionary.Add(item.Key, item.Value);
                else if (target is IList list)
                    foreach (object item in (IEnumerable)source) list.Add(item);
                else
                    target.GetType().GetMethod("UnionWith").Invoke(target, new[] { source });
            }
        }
    }
}
