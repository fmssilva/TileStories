// The fun_fact block: one TsPanel per fact, headed «Did you know?».
// flip (DC-308): a nested panel; a tap turns a fact with a Back (the hint is a text TsButton with the Flip icon), its heading
// turns it back. postcard: the fact at once on the theme's paper card (TsMaterial frame).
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
            public TsPanel Box;
            public TsText Heading;
            public TsButton Hint;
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
                fact.Hint.Words = hint;
                fact.Box.Kind = flips ? "nested" : "solid";
                fact.Box.Tilted = !flips;
                TsMaterial.Wear(fact.Box, flips ? "" : "frame");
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
                Box = new TsPanel("nested"), Heading = new TsText("", "eyebrow"),
                Text = new CardTextView("card-fun__paragraph", TsText.Block, TsText.Block + "--lead", TsText.Block + "--weight-regular"),
                Back = new CardTextView("card-fun__paragraph", TsText.Block, TsText.Block + "--lead", TsText.Block + "--weight-regular"),
            };
            fact.Hint = new TsButton("", clicked: () => OnTap(fact, false)) { Act = TsButton.QuietAct, Icon = TsIcons.Flip };
            fact.HintWords = fact.Hint.Q<TsText>(className: TsButton.Block + "__words");
            fact.Box.AddToClassList("card-fun__box");
            fact.Heading.AddToClassList("card-fun__heading");
            fact.Hint.AddToClassList("card-fun__hint");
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
