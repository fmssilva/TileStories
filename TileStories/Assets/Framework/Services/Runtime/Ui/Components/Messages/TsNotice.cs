using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A system notice or toast: the app speaking about itself.
    // A system notice or toast (the Lab's components/messages.js "message"): the app speaking about itself, never the wall -- the
    // inverse plate with its status disc (info, warn, ok) and its words, or a toast on the ink glass. The third label family (system
    // notices: inverse plate + status disc), apart from app chrome (glass, sans, pills) and wall content (serif, arch).
    [UxmlElement]
    public partial class TsNotice : VisualElement
    {
        public const string Block = "ts-message";
        public static readonly string[] Kinds = { "system", "toast" };
        public static readonly string[] Statuses = { "info", "warn", "ok" };

        private readonly Label _words = new() { name = "words", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _disc = new() { name = "status", pickingMode = PickingMode.Ignore };
        private string _kind = "system", _status = "info";

        public TsNotice() : this("") { }

        public TsNotice(string words, string kind = "system", string status = "info")
        {
            AddToClassList(Block);
            _disc.AddToClassList(Block + "__status");
            Add(_disc);
            _words.AddToClassList(Block + "__words");
            Add(_words);
            Words = words;
            Kind = kind;
            Status = status;
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "system"; TsParts.Modifier(this, Block, Kinds, _kind); } }
        [UxmlAttribute] public string Status { get => _status; set { _status = Array.IndexOf(Statuses, value) >= 0 ? value : "info"; TsParts.Modifier(this, Block, Statuses, _status); } }
    }
}
