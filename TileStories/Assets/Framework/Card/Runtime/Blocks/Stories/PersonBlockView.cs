// The person block: name, role and text beside the person's initial.
// The initial is a TsAvatarButton (Initials). row: in line with the card; card: the same on a nested TsPanel, the name
// larger (title role).
using System.Globalization;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PersonBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public TsAvatarButton Monogram { get; }
        public TsText Name { get; }
        public TsText Role { get; }
        public CardTextView Text { get; }
        public TsPanel Panel { get; }

        private readonly TsBeside _top;
        private string _variantClass;

        public PersonBlockView()
        {
            Root = new VisualElement { name = "card-person" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-person");
            Monogram = new TsAvatarButton(AvatarBadgeRule.S) { focusable = false, pickingMode = PickingMode.Ignore };
            Name = new TsText("", "heading");
            Role = new TsText("", "caption") { Quiet = true };
            _top = new TsBeside(Monogram);
            _top.Body.Add(Name);
            _top.Body.Add(Role);
            Text = new CardTextView("card-person__paragraph");
            Panel = new TsPanel("nested");
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-person--" + context.Variant;
            Root.AddToClassList(_variantClass);
            bool card = context.Variant == BuiltInBlocks.PersonCard;
            VisualElement box = card ? Panel : Root;
            if (card) Root.Add(Panel);
            box.Add(_top);
            box.Add(Text.Root);
            var read = new BlockFieldReader(instance, context.At);
            string name = read.Text(BuiltInBlocks.PersonNameField);
            Name.Words = name;
            Name.Role = card ? "title" : "heading";
            Monogram.Initials = InitialOf(name);
            string role = read.Text(BuiltInBlocks.PersonRoleField);
            Role.Words = role;
            Role.style.display = role.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            var paragraphs = GlossaryMarkup.Paragraphs(read.Text(BuiltInBlocks.PersonTextField));
            Text.Bind(paragraphs, context.Glossary);
            Text.Root.style.display = paragraphs.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Unbind()
        {
            Text.Clear();
            Panel.RemoveFromHierarchy();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public static string InitialOf(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            var e = StringInfo.GetTextElementEnumerator(name.Trim());
            string first = null;
            while (e.MoveNext())
            {
                string element = e.GetTextElement();
                first ??= element;
                if (char.IsLetter(element, 0)) return element.ToUpperInvariant();
            }
            return first ?? "";
        }
    }
}
