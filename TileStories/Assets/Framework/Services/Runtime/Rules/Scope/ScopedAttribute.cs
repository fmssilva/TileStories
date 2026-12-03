using System;

namespace TileStories.Services
{
    // What a cell field of a Data record varies by, declared on the field (the Lab's SCOPE_FIELDS row, said in code): a kind
    // (Design = Style x Mode; Words = Language x Audience; Ui = Language) or its own dimensions. Every List<ScopeCell> field of
    // TileStories.Data carries it, or is allow-listed with its reason (ScopedCellsGuardTests). The Editor reads them once
    // (ScopedFields) into one ScopeDeclarations; the scope bar's empty-cell count walks the documents with them.
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class ScopedAttribute : Attribute
    {
        // The kind, or null when the field names its own dimensions
        public readonly ScopeKind? Kind;
        public readonly ScopeDimension[] Dimensions;

        public ScopedAttribute(ScopeKind kind)
        {
            Kind = kind;
            Dimensions = new ScopeDimension[0];
        }

        public ScopedAttribute(params ScopeDimension[] dimensions)
        {
            Kind = null;
            Dimensions = dimensions ?? new ScopeDimension[0];
        }

        // The declaration it makes for a path
        public ScopeField Field(string path) => Kind.HasValue ? new ScopeField(path, Kind.Value) : new ScopeField(path, Dimensions);
    }
}
