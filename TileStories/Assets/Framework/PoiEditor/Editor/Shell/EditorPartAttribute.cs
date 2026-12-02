using System;

namespace TileStories.Editor
{
    // Marks the hand-written drawer of one part of the index (EditorIndex.json's part id, the Lab's edPart or foldout id: "g:0", "s1",
    // "wall:time"), or of a list node's items ("places:pois"). The outline calls it where the index places that part. Two forms:
    //   - a domain's drawer: `static void Draw(EditorPartContext ctx)` on a class of its <Domain>/Editor/ folder (every new drawer);
    //   - the legacy form: an instance method of POIEditorToolWindow that takes nothing (the window's partial files, a list that
    //     only shrinks: PoiEditorPartialRatchetTests).
    // `Covers` names parts this drawer draws inside itself (Block Library holds the block templates), so the outline says where they
    // are instead of drawing them twice. `Count` names the method beside the drawer that counts a list node's items (the outline's
    // "(26 POIs)"): `static int X(EditorPartContext)` for a domain's drawer, an instance `int X()` of the window for a legacy one.
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class EditorPartAttribute : Attribute
    {
        public string Id { get; }
        public string[] Covers { get; set; } = Array.Empty<string>();
        // The counting method's name on the drawer's own type (nameof), or null
        public string Count { get; set; }

        public EditorPartAttribute(string id) => Id = id;
    }
}
