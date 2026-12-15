using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Picture link: a link to a media item inside words, its picture in front.
    // The App tab's Picture link (md-09, md-16; MD-582, ahead of the Lab): a capsule on the field's edge -- the target's picture in a round
    // left end, its kind tag in small caps (or an icon), the target's name in the link colour and a › at its end. One default form; a tap
    // opens the target (the client's). Media.uss.
    [UxmlElement]
    public partial class TsPictureLink : Button
    {
        public const string Block = "ts-plink";

        private readonly VisualElement _picture = new() { name = "picture", pickingMode = PickingMode.Ignore };
        private readonly TsText _tag = new("", "small") { UnityBox = true, name = "tag", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsText _words = new("", "label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _next = new("next") { name = "next", pickingMode = PickingMode.Ignore };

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
        }

        [UxmlAttribute] public Texture2D Picture { get => _picture.style.backgroundImage.value.texture; set { _picture.style.backgroundImage = value; _picture.EnableInClassList(Block + "__picture--none", value == null); } }
        [UxmlAttribute] public string Tag { get => _tag.text; set { _tag.text = value ?? ""; _tag.style.display = string.IsNullOrEmpty(value) ? DisplayStyle.None : DisplayStyle.Flex; } }
        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
    }
}
