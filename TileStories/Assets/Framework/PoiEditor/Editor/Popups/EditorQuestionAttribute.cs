using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace TileStories.Editor
{
    // Marks a question's id: a `const string` beside the code that asks it (EditorDecision). Discovered, never hand-listed.
    // Every request carries one (DecisionRequest.Id); Unattended_EveryDecisionReturnsItsSafeDefault holds a scenario per id.
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    internal sealed class EditorQuestionAttribute : Attribute
    {
    }

    // The registered question ids, read from the [EditorQuestion] fields by TypeCache
    internal static class EditorQuestions
    {
        public const string EditorAssembly = "TileStories.Editor";

        // The framework's questions: the ids declared in the Editor assembly
        public static List<string> All() => IdsIn(TypeCache.GetFieldsWithAttribute<EditorQuestionAttribute>(EditorAssembly));

        // Is this id declared anywhere (a test's own question included)?
        public static bool IsRegistered(string id) =>
            !string.IsNullOrEmpty(id) && IdsIn(TypeCache.GetFieldsWithAttribute<EditorQuestionAttribute>()).Contains(id);

        private static List<string> IdsIn(IEnumerable<System.Reflection.FieldInfo> fields) =>
            fields.Where(f => f.IsLiteral && f.FieldType == typeof(string)).Select(f => (string)f.GetRawConstantValue())
                .OrderBy(id => id, StringComparer.Ordinal).ToList();
    }
}
