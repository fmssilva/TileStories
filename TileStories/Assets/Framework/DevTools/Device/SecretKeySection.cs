using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The dev panel's paste-once key section: masked field, Save, Remove, status.
    // One key pasted once into the device's secret store (the dev panel's Ask and live voice sections): a masked field for the key,
    // plain fields for what goes with it (Azure's region), Save and Remove, and a status line that says whether a key is stored,
    // never the key. The field empties after Save; a blank key stores nothing; nothing here logs a value.
    public sealed class SecretKeySection : VisualElement
    {
        private readonly ISecretStore _secrets;
        private readonly string _key;
        private readonly List<(string Name, TextField Field)> _extra = new List<(string, TextField)>();

        // secrets: the device's store; key: the secret's name; id: the elements' name prefix ("ask-key"); extra: (name, label) of the
        // plain values kept with the key
        public SecretKeySection(ISecretStore secrets, string key, string id, params (string Name, string Label)[] extra)
        {
            _secrets = secrets;
            _key = key;
            KeyField = new TextField { name = id + "-field", isPasswordField = true, maskChar = '*' };
            KeyField.style.marginTop = 8; KeyField.style.marginLeft = 0; KeyField.style.marginRight = 0;
            Add(KeyField);
            foreach (var (name, label) in extra)
            {
                var field = new TextField(label) { name = id + "-" + name };
                field.style.marginTop = 6; field.style.marginLeft = 0; field.style.marginRight = 0;
                Add(field);
                _extra.Add((name, field));
            }
            SaveButton = DevPanelParts.Action("Save key", id + "-save", Save);
            RemoveButton = DevPanelParts.Action("Remove key", id + "-remove", Remove);
            var row = DevPanelParts.Row(8);
            row.name = id + "-buttons";
            row.Add(SaveButton); row.Add(RemoveButton);
            Add(row);
            Status = DevPanelParts.Text("", 13, DevPanelParts.Good, id + "-status");
            Status.style.marginTop = 10;
            Add(Status);
        }

        public TextField KeyField { get; }
        public Button SaveButton { get; }
        public Button RemoveButton { get; }
        public Label Status { get; }

        // A plain field kept with the key, by its secret name
        public TextField Extra(string name) => _extra.Find(e => e.Name == name).Field;

        // Say whether a key is stored (never the key)
        public void Refresh() => Status.text = _secrets.Has(_key) ? "A key is stored on this device." : "No key stored.";

        // Keep the pasted key (and the plain values written) and empty the key's field; a blank key stores nothing
        public void Save()
        {
            string key = (KeyField.value ?? "").Trim();
            if (key.Length == 0) { Status.text = "Paste a key first."; return; }
            bool kept = _secrets.Put(_key, key);
            foreach (var (name, field) in _extra)
            {
                string v = (field.value ?? "").Trim();
                if (v.Length > 0) kept &= _secrets.Put(name, v);
            }
            KeyField.SetValueWithoutNotify("");
            if (kept) Refresh();
            else Status.text = "The device refused to store the key.";
        }

        // Forget the key and its plain values
        public void Remove()
        {
            _secrets.Remove(_key);
            foreach (var (name, field) in _extra)
            {
                _secrets.Remove(name);
                field.SetValueWithoutNotify("");
            }
            KeyField.SetValueWithoutNotify("");
            Refresh();
        }
    }
}
