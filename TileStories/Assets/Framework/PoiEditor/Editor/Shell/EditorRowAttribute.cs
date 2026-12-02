using System;

namespace TileStories.Editor
{
    // [EditorRow] and [EditorRowOptions]: a row's own drawer and a code-owned list's provider.
    // EditorRow marks the hand-written drawer of one row of the index: `[EditorRow("<row id>")] static void X(EditorPartContext, EditorIndex.Row)`.
    // For a row whose storage is no plain field (a knob's keyed cells), a view, or a read-only value: it draws through the kit's
    // family drawers (EditorRowDrawers), handing its own value. A row is bound by its `field` in the index OR by one such drawer,
    // never both (EditorRowBinding). One method may draw several rows: one attribute per row id. Lives in <Domain>/Editor/.
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
    public sealed class EditorRowAttribute : Attribute
    {
        public string Id { get; }

        public EditorRowAttribute(string id) => Id = id;
    }

    // Marks the provider of a list the index names by `source` (a list owned by code, never copied into the index: the theme's
    // styles, a knob's options): `[EditorRowOptions("<source>")] static IReadOnlyList<EditorIndex.Option> X(EditorPartContext,
    // EditorIndex.Row)`. Every row naming that source reads it. Lives in the owner's <Domain>/Editor/.
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class EditorRowOptionsAttribute : Attribute
    {
        public string Source { get; }

        public EditorRowOptionsAttribute(string source) => Source = source;
    }
}
