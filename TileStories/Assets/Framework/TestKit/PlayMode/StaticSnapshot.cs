using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TileStories.AppShell;

namespace TileStories.Tests
{
    // Every static StaticState lists, copied and put back: the tests' one statics snapshot.
    // A copy of every static StaticState lists, put back on Restore: the one statics snapshot of the tests (no second list).
    // StaticStateResetTests brackets each test with it; SearchSceneFixture takes one per loaded wall scene, restores it after each test
    // and names what still differs (SceneLeakGuard). A collection is refilled in place: others hold the same object.
    public sealed class StaticSnapshot
    {
        private readonly List<(FieldInfo Field, object Value, object Contents)> _saved = new();

        // The field behind a member StaticState names: the field itself, or an auto-property's / event's compiler-made one
        public static FieldInfo FieldOf(Type owner, string member)
        {
            const BindingFlags Any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            return owner.GetField(member, Any) ?? owner.GetField("<" + member + ">k__BackingField", Any);
        }

        // Copy every listed member now
        public static StaticSnapshot Take()
        {
            var snapshot = new StaticSnapshot();
            foreach (var entry in StaticState.Entries)
                foreach (string member in entry.Members)
                {
                    var field = FieldOf(entry.Owner, member);
                    if (field == null) continue;   // StaticStateResetTests.EveryEntry_NamesStaticsItsOwnerDeclares names it
                    object value = field.GetValue(null);
                    snapshot._saved.Add((field, value, CopyOf(value)));
                }
            return snapshot;
        }

        // Put every member back as it was taken
        public void Restore()
        {
            foreach (var (field, value, contents) in _saved)
            {
                if (!field.IsInitOnly) field.SetValue(null, value);
                if (contents != null) Refill(value, contents);
            }
        }

        // The members whose value is not what this snapshot holds now ("Owner.member"), in StaticState's order
        public List<string> Differences()
        {
            var changed = new List<string>();
            foreach (var (field, value, contents) in _saved)
            {
                object now = field.GetValue(null);
                if (!Same(value, contents, now)) changed.Add(field.DeclaringType.Name + "." + MemberName(field));
            }
            return changed;
        }

        private static string MemberName(FieldInfo field)
        {
            string name = field.Name;
            return name.StartsWith("<") ? name.Substring(1, name.IndexOf('>') - 1) : name;
        }

        // Same as taken: the same object (a delegate: the same subscribers) and, for a collection, the same items
        private static bool Same(object value, object contents, object now)
        {
            if (value is Delegate || now is Delegate) return Equals(value, now);
            if (contents == null) return Equals(value, now);
            if (!ReferenceEquals(value, now)) return false;
            if (contents is IDictionary saved && now is IDictionary live)
                return saved.Count == live.Count && saved.Keys.Cast<object>().All(k => live.Contains(k) && Equals(saved[k], live[k]));
            var before = ((IEnumerable)contents).Cast<object>().ToList();
            var after = ((IEnumerable)now).Cast<object>().ToList();
            // - a list keeps its order; a set only its items
            return now is IList ? before.SequenceEqual(after) : before.Count == after.Count && new HashSet<object>(after).SetEquals(before);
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
