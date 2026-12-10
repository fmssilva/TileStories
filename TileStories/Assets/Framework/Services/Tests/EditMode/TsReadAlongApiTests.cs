using System;
using System.Reflection;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // The text API TsReadAlong reads the glyph boxes from (DC-176; the U-DC14 spike): TextElement.PostProcessTextVertices, an
    // Action<GlyphsEnumerable> whose glyphs each hold their quad's vertices. The newest UITK text API moves between Unity versions:
    // an upgrade that changes it fails here first, not in the painter.
    [Category("Services")]
    public class TsReadAlongApiTests
    {
        [Test]
        public void PostProcessTextVertices_IsAWritableActionOfGlyphsEnumerable()
        {
            var prop = typeof(TextElement).GetProperty("PostProcessTextVertices", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(prop, "TextElement.PostProcessTextVertices is gone");
            Assert.AreEqual(typeof(Action<TextElement.GlyphsEnumerable>), prop.PropertyType);
            Assert.IsTrue(prop.CanRead && prop.CanWrite);
        }

        [Test]
        public void AGlyph_HoldsItsQuadsVertices_AndTheEnumerableCountsThem()
        {
            var vertices = typeof(TextElement.Glyph).GetField("vertices", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(vertices, "TextElement.Glyph.vertices is gone");
            Assert.AreEqual(typeof(NativeSlice<Vertex>), vertices.FieldType);
            Assert.IsNotNull(typeof(TextElement.GlyphsEnumerable).GetField("Count", BindingFlags.Public | BindingFlags.Instance), "GlyphsEnumerable.Count");
            Assert.IsNotNull(typeof(TextElement.GlyphsEnumerable).GetMethod("GetEnumerator"), "GlyphsEnumerable.GetEnumerator");
        }
    }
}
