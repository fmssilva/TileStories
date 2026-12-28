// The Picture link: a link to a media item, picture first.
// Stacked: a plate with the picture over the words, no arrow (a card in a strip of places).
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPictureLink : Button
    {
        public const string Block = "ts-plink";

        private readonly VisualElement _picture = new() { name = "picture", pickingMode = PickingMode.Ignore };
        private readonly TsText _tag = new("", "small") { UnityBox = true, name = "tag", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsText _words = new("", "label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _next = new(TsIcons.Next) { name = "next", pickingMode = PickingMode.Ignore };

        public TsTap Answer { get; }

        public TsPictureLink() : this(null, "", "") { }

        public TsPictureLink(Texture2D picture, string tag, string words, Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            text = "";
            _picture.AddToClassList(Block + "__picture");
            _tag.AddToClassList(Block + "__tag");
            _words.AddToClassList(Block + "__words");
            _next.AddToClassList(Block + "__next");
            Add(_picture);
            Add(_tag);
            Add(_words);
            Add(_next);
            Picture = picture;
            Tag = tag;
            Words = words;
            Answer = TsTap.Hook(this, null);
        }

        [UxmlAttribute] public bool Stacked { get => ClassListContains(Block + "--stacked"); set => EnableInClassList(Block + "--stacked", value); }

        public VisualElement PictureBox => _picture;
        public TsText WordsText => _words;

        [UxmlAttribute] public Texture2D Picture { get => _picture.style.backgroundImage.value.texture; set { _picture.style.backgroundImage = value; _picture.EnableInClassList(Block + "__picture--none", value == null); } }
        [UxmlAttribute] public string Tag { get => _tag.text; set { _tag.text = value ?? ""; _tag.style.display = string.IsNullOrEmpty(value) ? DisplayStyle.None : DisplayStyle.Flex; } }
        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
    }
}
