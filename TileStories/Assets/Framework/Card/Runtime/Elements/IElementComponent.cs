// One element component, its bind context and the surface it draws on.
// The context carries languages, glossary, media scope, the element's definition, the row whose STYLE applies (a Custom preview's
// link row), the surface and the family colour token (_3.3 R14.2, R17.1); nothing names the sheet (R15.2).
using UnityEngine.UIElements;
using TileStories.Data;

namespace TileStories.Card
{
    public enum ElementSurface { Page, Preview }

    public sealed class ElementBindContext
    {
        public BlockBindContext Block;
        public ElementKindDefinition Element;
        public BlockItemData StyleRow;
        public ElementSurface Surface;
        public bool Compact;
        public string FamilyToken;

        public string Language => Block?.Language;
        public TileStories.Services.WordAt At => Block?.At ?? TileStories.Services.WordAt.Author;

        public string StyleOf(string key, ElementRow content)
        {
            var field = Element?.Field(key);
            if (field?.Options == null) return "";
            foreach (var row in StyleRow != null ? new[] { new ElementRow(StyleRow), content } : new[] { content })
            {
                string value = field.Current(row.Value(key));
                foreach (string option in field.Options)
                    if (option == value) return value;
            }
            return field.ChoiceDefault ?? field.Options[0];
        }
    }

    public interface IFramedPictures
    {
        System.Collections.Generic.IReadOnlyList<VisualElement> Pictures { get; }
    }

    public interface IElementComponent
    {
        VisualElement Root { get; }

        void Bind(ElementRow row, ElementBindContext context);

        void Unbind();
    }
}
