using System;

namespace TileStories.Data
{
    // A wall data field only the Editor reads (`_6.3_M1_Data_Kit/runtime_bake.md` section 4): it stays in Apps/<Wall>/Data for the
    // author, and the bake resets it to its default (which drops it) before writing the device copy. The reason says why no runtime
    // code needs it; AuthorOnlyFieldsTests pins the list, so adding one is a reviewed change.
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class AuthorOnlyAttribute : Attribute
    {
        public readonly string Reason;

        public AuthorOnlyAttribute(string reason) => Reason = reason;
    }
}
