// The fun_fact block (_3.1 Tier 1): one small card per fact.
// Headed by its Heading, else «Did you know?»; flip (DC-308): a tap on the kit's tap turns a fact with a Back, its heading turns it
// back; postcard: the fact at once on a tilted card. The hint asks the Flip icon by function.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class FunFactBlockView : IBlockView
    {
        public sealed class Fact
        {
            public VisualElement Box;
            public TsText Heading;
            public VisualElement Hint;
            public Label HintWords;
            public CardTextView Text;
            public CardTextView Back;
            public bool Revealed;
            public bool Turns;
        }

        public VisualElement Root { get; }
        public IReadOnlyList<Fact> Facts => _facts.Shown;

        private readonly ElementPool<Fact> _facts;
        private string _variantClass;

        public FunFactBlockView()
        {
            Root = new VisualElement { name = "card-fun-fact" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-fun");
            _facts = new ElementPool<Fact>(_ => NewFact(), fact =>
            {
                fact.Text.Clear();
                fact.Back.Clear();
                fact.Box.RemoveFromHierarchy();
            });
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            bool flips = context.Variant == BuiltInBlocks.FunFactFlip;
            _variantClass = "card-fun--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            string cardHeading = context.Strings?.Get(CardStrings.Keys.FunFactLabel) ?? "";
            string hint = context.Strings?.Get(CardStrings.Keys.FunFactHint) ?? "";
            foreach (var item in read.Items(BuiltInBlocks.FunFactItemsField))
            {
                var paragraphs = GlossaryMarkup.Paragraphs(read.ItemText(item, BuiltInBlocks.FunFactTextField));
                if (paragraphs.Count == 0) continue;
                var back = flips ? GlossaryMarkup.Paragraphs(read.ItemText(item, BuiltInBlocks.FunFactBackField)) : new List<string>();
                var fact = _facts.Take();
                string own = read.ItemText(item, BuiltInBlocks.FunFactHeadingField);
                fact.Heading.Words = own.Length > 0 ? own : cardHeading;
                fact.Heading.style.color = StyleKeyword.Null;
                fact.HintWords.text = hint;
                fact.Text.Bind(paragraphs, context.Glossary);
                fact.Back.Bind(back, context.Glossary);
                fact.Turns = back.Count > 0;
                fact.Box.EnableInClassList("card-tap", fact.Turns);
                SetRevealed(fact, false);
                Root.Add(fact.Box);
            }
        }

        public void Unbind()
        {
            _facts.ReleaseAll();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void SetRevealed(Fact fact, bool revealed)
        {
            revealed &= fact.Turns;
            fact.Revealed = revealed;
            fact.Box.EnableInClassList("card-fun__box--revealed", revealed);
            fact.Text.Root.style.display = revealed ? DisplayStyle.None : DisplayStyle.Flex;
            fact.Back.Root.style.display = revealed ? DisplayStyle.Flex : DisplayStyle.None;
            fact.Hint.style.display = fact.Turns && !revealed ? DisplayStyle.Flex : DisplayStyle.None;
            if (!revealed) fact.Back.CloseDefinition();
            else fact.Text.CloseDefinition();
        }

        private void OnTap(Fact fact, bool heading)
        {
            if (!fact.Turns) return;
            if (!fact.Revealed) SetRevealed(fact, true);
            else if (heading) SetRevealed(fact, false);
        }

        private Fact NewFact()
        {
            var fact = new Fact
            {
                Box = new VisualElement(), Heading = new TsText("", "eyebrow") { Caps = true }, Hint = new VisualElement { pickingMode = PickingMode.Ignore },
                HintWords = new Label { pickingMode = PickingMode.Ignore },
                Text = new CardTextView("card-fun__paragraph"), Back = new CardTextView("card-fun__paragraph"),
            };
            fact.Box.AddToClassList("card-fun__box");
            fact.Heading.AddToClassList("card-fun__heading");
            fact.Hint.AddToClassList("card-fun__hint");
            fact.HintWords.AddToClassList("card-fun__hint-words");
            fact.Hint.Add(new TsIcon(TsIcons.Flip));
            fact.Hint.Add(fact.HintWords);
            fact.Box.Add(fact.Heading);
            fact.Box.Add(fact.Text.Root);
            fact.Box.Add(fact.Back.Root);
            fact.Box.Add(fact.Hint);
            TsTap.Hook(fact.Box, () => OnTap(fact, false), look: TsTap.Looks.None);
            TsTap.Hook(fact.Heading, () => OnTap(fact, true), look: TsTap.Looks.None);
            return fact;
        }
    }
}
