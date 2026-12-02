using System;

namespace TileStories.Data
{
    // Marks a data field a visitor reads as words: it must be word cells.
    // A name, a label, a text: List<ScopeCell>.
    // Key `<lang>` for an interface word, `<lang>|<audience>` for a content word (_6.0 section 3, "Words: one shape"). A {lang, value}
    // list (LocalizedEntry) is visitor text by its type and needs no mark. WordCellsGuardTests holds the rule; today's other shapes are
    // its shrink-only list, each with the block that migrates it.
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class VisitorTextAttribute : Attribute
    {
    }
}
