using System;

namespace TileStories.Editor
{
    // Marks a POI Editor window method as the hand-written drawer of one part of the index (EditorIndex.json's part id, the Lab's edPart
    // or foldout id: "g:0", "s1", "wall:time"), or of a list node's items ("places:pois"). The outline calls it where the index places
    // that part. The method is an instance method of POIEditorToolWindow (a partial class, so it lives with its domain's Editor
    // folder), takes nothing and returns nothing. `Covers` names parts this drawer draws inside itself (Block Library holds the block
    // templates), so the outline says where they are instead of drawing them twice.
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class EditorPartAttribute : Attribute
    {
        public string Id { get; }
        public string[] Covers { get; set; } = Array.Empty<string>();

        public EditorPartAttribute(string id) => Id = id;
    }
}
