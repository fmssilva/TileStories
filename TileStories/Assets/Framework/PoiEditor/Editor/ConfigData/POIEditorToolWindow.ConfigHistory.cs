// The POI Editor window's wall documents, their history and its popups.
// One document set (the config and a record per family); edits found by comparing the documents around the drawing; one undo step per gesture, per-document undo/redo; popups write in a mutation scope of their own;
// Scene handles edit through EditFromScene (one history step, the unsaved flag, the rig refresh, the live Play push; no open window = the edit alone).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        private WallDocumentFamilyRegistry Families => _families ??= AppDocumentFamilies.Build();
        private WallDocumentFamilyRegistry _families;

        private WallDocumentSet Documents
        {
            get
            {
                _documentSet ??= WallDataStore.LoadRecords(_wallDataFolder, Families);
                _documentSet.Config = _config;
                return _documentSet;
            }
        }
        private WallDocumentSet _documentSet;

        private void DrawConfigMutationScope(Action drawContent, bool refreshRigOnChange)
        {
            if (_config == null)
            {
                drawContent?.Invoke();
                return;
            }

            var e = Event.current;
            if (e != null && (e.type == EventType.Layout || e.type == EventType.Repaint) && !_recordingPopupEdit)
            {
                drawContent?.Invoke();
                return;
            }

            string before = JsonUtility.ToJson(_config, prettyPrint: false);
            var recordsBefore = Documents.RecordTexts(Families);
            drawContent?.Invoke();
            string after = JsonUtility.ToJson(_config, prettyPrint: false);
            var recordsAfter = Documents.RecordTexts(Families);

            if (before == after && DocumentHistory.Diff(recordsBefore, recordsAfter).Count == 0)
                return;

            var changed = RecordConfigChange(DocumentsOf(before, recordsBefore), DocumentsOf(after, recordsAfter));
            _hasUnsavedChanges = true;

            if (refreshRigOnChange)
                RefreshRigVisuals();

            LivePlayModeConfigPush.PushToRunningWall(_config, changed, Documents);
        }

        private ExistingSymbolPickerPopup CreateSymbolPickerPopup(Action<string> assignKey)
        {
            EnsureDefaultIconLibraryLoaded();
            return new ExistingSymbolPickerPopup(_wallIconLibrary, _defaultIconLibrary,
                key => ApplyPopupEdit(() => assignKey(key)), IsStillEditing(_config));
        }

        private CardMediaDefaultPickerPopup CreateCardMediaDefaultPickerPopup(MediaKind kind, Action<string> assignKey)
        {
            var wall = CardMediaLibraryLookup.WallFrom(_config?.card_settings?.default_media_library_resources_path);
            var framework = CardMediaLibraryLookup.Framework;
            return new CardMediaDefaultPickerPopup(kind, wall, framework,
                key => ApplyPopupEdit(() => assignKey(key)), IsStillEditing(_config));
        }

        private NamedOptionPickerPopup CreateCardStarterPickerPopup(string poiId)
        {
            POIData Point() => _config?.pois?.Find(p => p != null && p.id == poiId);
            var stillEditing = IsStillEditing(_config);
            var options = new List<NamedOptionPickerPopup.Option>(CardStarters.PickerOptions());
            var templateKeys = new List<string>();
            foreach (var template in BlockTemplates.All(_config?.card_settings, ElementRegistry.Shared))
            {
                options.Add(new NamedOptionPickerPopup.Option("+ " + BlockTemplates.NameOf(template),
                    TemplatePickerSuitsPrefix + BlockTemplates.Describe(template, ElementRegistry.Shared) + ". The card's blocks stay."));
                templateKeys.Add(template.key);
            }
            int sets = CardStarters.All.Count;
            return new NamedOptionPickerPopup(CardStarters.PickerKind, CardStarters.PickerTitle, options,
                new[] { CardStarters.SeparatorBefore, sets }, () => CardStarters.IndexOf(CardStarters.Matching(Point())),
                index =>
                {
                    if (index < sets) ApplyCardStarter(poiId, CardStarters.All[index]);
                    else ApplyPopupEdit(() => AddCardBlockFromTemplate(poiId, templateKeys[index - sets]));
                },
                () => stillEditing() && Point() != null);
        }

        private NamedOptionPickerPopup CreateBlockTemplatePickerPopup(string poiId)
        {
            POIData Point() => _config?.pois?.Find(p => p != null && p.id == poiId);
            var stillEditing = IsStillEditing(_config);
            var templates = BlockTemplates.All(_config?.card_settings, ElementRegistry.Shared);
            var options = new List<NamedOptionPickerPopup.Option>();
            var keys = new List<string>();
            int builtIns = 0;
            foreach (var template in templates)
            {
                options.Add(new NamedOptionPickerPopup.Option(BlockTemplates.NameOf(template), BlockTemplates.Describe(template, ElementRegistry.Shared)));
                keys.Add(template.key);
                if (BlockTemplates.IsBuiltIn(template.key)) builtIns++;
            }
            return new NamedOptionPickerPopup(BlockTemplates.PickerKind, BlockTemplates.PickerTitle, options, new[] { builtIns }, () => -1,
                index => ApplyPopupEdit(() => AddCardBlockFromTemplate(poiId, keys[index])),
                () => stillEditing() && Point() != null);
        }

        private EntryDetailsPopup CreateDetailsPopup(string title, Func<string> get, Action<string> set)
        {
            return new EntryDetailsPopup(title, get, value => ApplyPopupEdit(() => set(value)), IsStillEditing(_config));
        }

        private Func<bool> IsStillEditing(WallConfigData openedOn)
        {
            return () => this != null && openedOn != null && ReferenceEquals(_config, openedOn);
        }

        private void ApplyPopupEdit(Action edit)
        {
            _recordingPopupEdit = true;
            try { DrawConfigMutationScope(edit, refreshRigOnChange: true); }
            finally { _recordingPopupEdit = false; }
            Repaint();
        }

        private bool _recordingPopupEdit;

        private string ActiveEditGesture()
        {
            if (_recordingPopupEdit) return null;
            if (EditorGUIUtility.editingTextField && GUIUtility.keyboardControl != 0) return "text:" + GUIUtility.keyboardControl;
            if (GUIUtility.hotControl != 0) return "drag:" + GUIUtility.hotControl;
            return null;
        }

        private void EndEditGestureIfFocusMoved()
        {
            if (_history.Gesture != null && ActiveEditGesture() != _history.Gesture)
                _history.EndGesture();
        }

        private IReadOnlyList<string> RecordConfigChange(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> after)
        {
            if (_isApplyingHistory)
                return null;

            var step = _history.Record(before, after, ActiveEditGesture());
            return step == null ? null : KeysOf(step);
        }

        private IReadOnlyDictionary<string, string> DocumentsOf(string configJson, SortedDictionary<string, string> records)
        {
            var config = DocumentsOf(configJson);
            if (records.Count == 0) return config;
            var all = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var document in config) all[document.Key] = document.Value;
            foreach (var record in records) all[record.Key] = record.Value;
            return all;
        }

        private IReadOnlyDictionary<string, string> DocumentsOf(string configJson)
        {
            if (configJson == _documentsJson) return _documents;
            _documents = (IReadOnlyDictionary<string, string>)WallDataFiles.DocumentTexts(configJson)
                ?? new SortedDictionary<string, string>(StringComparer.Ordinal) { [WholeWallDocument] = configJson };
            _documentsJson = configJson;
            return _documents;
        }

        private const string WholeWallDocument = "#whole-wall";
        private string _documentsJson;
        private IReadOnlyDictionary<string, string> _documents;

        private static IReadOnlyList<string> KeysOf(DocumentHistory.Step step)
        {
            var keys = new List<string>(step.Keys);
            return keys.Contains(WholeWallDocument) ? null : keys;
        }

        private void InitializeConfigHistory()
        {
            _history.Clear();
            _documentsJson = null;
            _documents = null;
            _documentSet = null;
        }

        private bool CanUndoConfigChange() => _history.CanUndo;
        private bool CanRedoConfigChange() => _history.CanRedo;

        internal int UndoStepsLeft => _history.UndoStepsLeft;

        private void UndoConfigChange()
        {
            var step = _history.Undo();
            if (step != null) ApplyHistoryStep(step, undo: true);
        }

        private void RedoConfigChange()
        {
            var step = _history.Redo();
            if (step != null) ApplyHistoryStep(step, undo: false);
        }

        private void ApplyHistoryStep(DocumentHistory.Step step, bool undo)
        {
            var current = DocumentsOf(JsonUtility.ToJson(_config, prettyPrint: false), Documents.RecordTexts(Families));
            var restored = DocumentHistory.Applied(current, step, undo);
            var idsBefore = new HashSet<string>();
            foreach (var p in _config.pois ?? new List<POIData>()) if (p != null) idsBefore.Add(p.id);

            _isApplyingHistory = true;
            Documents.RestoreRecords(restored, Families);
            foreach (string key in restored.Keys.Where(k => Families.Records.Any(f => f.Owns(k))).ToList()) restored.Remove(key);
            _config = restored.TryGetValue(WholeWallDocument, out var whole)
                ? JsonUtility.FromJson<WallConfigData>(whole)
                : WallDataFiles.AssembleTexts(restored);
            TryResolveWallIconLibraryFromConfig();
            TryResolveWallFontLibraryFromConfig();
            _isApplyingHistory = false;

            _hasUnsavedChanges = true;
            ReconcileRigPlaces(idsBefore);
            RefreshRigVisuals();
            LivePlayModeConfigPush.PushToRunningWall(_config, KeysOf(step), Documents);
            Repaint();
        }

        private void HandleUndoShortcuts()
        {
            var e = Event.current;
            if (e == null || e.type != EventType.KeyDown)
                return;

            bool ctrl = e.control || e.command;
            if (!ctrl)
                return;

            if (e.keyCode == KeyCode.Z && !e.shift)
            {
                UndoConfigChange();
                e.Use();
            }
            else if ((e.keyCode == KeyCode.Z && e.shift) || e.keyCode == KeyCode.Y)
            {
                RedoConfigChange();
                e.Use();
            }
        }

        internal static bool EditFromScene(Action edit)
        {
            var window = FindOpenEditorWithConfig();
            if (window == null)
            {
                edit?.Invoke();
                return false;
            }
            window.ApplyPopupEdit(edit);
            return true;
        }

        internal static UnityEngine.Object SceneOwner() => FindOpenEditorWithConfig();

        internal static WallDocumentSet SceneDocuments() => FindOpenEditorWithConfig()?.Documents;
    }
}