using System;
using TileStories.Services;

namespace TileStories.Data
{
    // Marks a data field a visitor reads as words: it must be word cells.
    // A name, a label, a text: List<ScopeCell>.
    // Key `<lang>` for an interface word, `<lang>|<audience>` for a content word (_6.0 section 3, "Words: one shape"). A field declared
    // words by its scope ([Scoped(ScopeKind.Words)] or Ui) is visitor text by that and needs no mark. WordCellsGuardTests holds the rule; today's other shapes are
    // its shrink-only list, each with the block that migrates it.
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class VisitorTextAttribute : Attribute
    {
    }
}
