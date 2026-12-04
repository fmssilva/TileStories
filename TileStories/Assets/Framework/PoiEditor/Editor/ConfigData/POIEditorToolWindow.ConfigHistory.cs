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
        // The wall's document families (every domain's), built once per window
        private WallDocumentFamilyRegistry Families => _families ??= AppDocumentFamilies.Build();
        private WallDocumentFamilyRegistry _families;

        // The wall's ONE document set: the config (this window's _config) and one record per record family. The dirty check, undo and
        // redo, Save and the live push read it. The records come with the load; a window handed only a config (a test's host) reads
        // them from the wall's data folder on first use.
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

        // Edits are found by comparing the documents around the drawing: the config's text and each record's
        private void DrawConfigMutationScope(Action drawContent, bool refreshRigOnChange)
        {
            if (_config == null)
            {
                drawContent?.Invoke();
                return;
            }

            // - drawing never writes (DrawingNeverWritesTests): Layout and Repaint cannot change the data, so they are not compared
            //   (most IMGUI events are these two; each comparison serialises the whole wall)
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

        // A popup (the curated symbol picker, a Details note) writes back from its OWN OnGUI, after
        // this window's DrawConfigMutationScope has already closed -- so the write skipped undo, the
        // unsaved flag, the rig refresh and the live Play Mode push. Every popup is built by one of
        // these two factories, which give its write-back a mutation scope of its own.
        private ExistingSymbolPickerPopup CreateSymbolPickerPopup(Action<string> assignKey)
        {
            EnsureDefaultIconLibraryLoaded();
            return new ExistingSymbolPickerPopup(_wallIconLibrary, _defaultIconLibrary,
                key => ApplyPopupEdit(() => assignKey(key)), IsStillEditing(_config));
        }

        // _3.1 step 13: the default-media key picker, filtered to one MediaKind, offering the wall's own default
        // library (if configured) and the Framework's shipped one
        private CardMediaDefaultPickerPopup CreateCardMediaDefaultPickerPopup(MediaKind kind, Action<string> assignKey)
        {
            var wall = CardMediaLibraryLookup.WallFrom(_config?.card_settings?.default_media_library_resources_path);
            var framework = CardMediaLibraryLookup.Framework;
            return new CardMediaDefaultPickerPopup(kind, wall, framework,
                key => ApplyPopupEdit(() => assignKey(key)), IsStillEditing(_config));
        }

        // _3.2 step 17b: the Card Starter picker of one point. A pick goes through ApplyCardStarter: the question first on a point with
        // blocks, then the starter inside ONE mutation scope. The point is held by id and found again on every pick; the picker closes once
        // the config it was opened on is replaced (undo, reload) or the point is gone. After the sets and Start from scratch, under a second
        // line, the wall's block templates (_3.3 R14.5): a template pick ADDS one block made from it (no question: nothing is replaced, and
        // it is one undo step), where a set replaces the point's blocks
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

        // Card Content's "+ From a template...": the wall's block templates (the built-ins, a line, the wall's own); a pick adds ONE block made
        // from it to the point, in one undo step. The point is held by id; the picker closes once the config or the point is gone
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

        // Same rule for a free-text note popup (one undo step per keystroke: its field lives in another window, see ActiveEditGesture)
        private EntryDetailsPopup CreateDetailsPopup(string title, Func<string> get, Action<string> set)
        {
            return new EntryDetailsPopup(title, get, value => ApplyPopupEdit(() => set(value)), IsStillEditing(_config));
        }

        // A popup stays open next to the window, but its get/set close over a row of the config it was
        // opened on. Undo/redo and a reload REPLACE _config, so after one that row is a dead copy: the
        // popup must close instead of writing into it. True while this window is alive and still holds
        // that same config object.
        private Func<bool> IsStillEditing(WallConfigData openedOn)
        {
            return () => this != null && openedOn != null && ReferenceEquals(_config, openedOn);
        }

        // Run a popup's edit inside a mutation scope, then repaint so the window shows the new value
        private void ApplyPopupEdit(Action edit)
        {
            _recordingPopupEdit = true;
            try { DrawConfigMutationScope(edit, refreshRigOnChange: true); }
            finally { _recordingPopupEdit = false; }
            Repaint();
        }

        // ---- Grouped undo: one history step per gesture, not per keystroke / drag frame ----
        private bool _recordingPopupEdit;

        // Which control the current edit comes from: the text field being typed in, or the control the mouse
        // holds (a slider drag). Null for a one-shot edit (a toggle click, a popup pick, a button) and for a
        // popup's edit -- a popup's controls live in ANOTHER window, so this window cannot see its focus.
        private string ActiveEditGesture()
        {
            if (_recordingPopupEdit) return null;
            if (EditorGUIUtility.editingTextField && GUIUtility.keyboardControl != 0) return "text:" + GUIUtility.keyboardControl;
            if (GUIUtility.hotControl != 0) return "drag:" + GUIUtility.hotControl;
            return null;
        }

        // A gesture ends as soon as focus / the mouse leaves its control, even for one event: typing into the
        // same cell again later is a NEW undo step (IMGUI control ids are stable, so the id alone can't tell)
        private void EndEditGestureIfFocusMoved()
        {
            if (_history.Gesture != null && ActiveEditGesture() != _history.Gesture)
                _history.EndGesture();
        }

        // Record one edit as a step of the per-document history; returns the document keys it changed (null = a whole-wall step)
        private IReadOnlyList<string> RecordConfigChange(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> after)
        {
            if (_isApplyingHistory)
                return null;

            var step = _history.Record(before, after, ActiveEditGesture());
            return step == null ? null : KeysOf(step);
        }

        // The whole set's documents: the config's (below) and the records' texts by their file keys
        private IReadOnlyDictionary<string, string> DocumentsOf(string configJson, SortedDictionary<string, string> records)
        {
            var config = DocumentsOf(configJson);
            if (records.Count == 0) return config;
            var all = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var document in config) all[document.Key] = document.Value;
            foreach (var record in records) all[record.Key] = record.Value;
            return all;
        }

        // The wall's documents (WallDataFiles.DocumentTexts) for a config text; a config that cannot split (a place id that is not a
        // file name, two places sharing an id -- a test's hand-made wall, a place half added) is one whole-wall document instead.
        // The last answer is kept: the next edit's "before" is this edit's "after".
        private IReadOnlyDictionary<string, string> DocumentsOf(string configJson)
        {
            if (configJson == _documentsJson) return _documents;
            _documents = (IReadOnlyDictionary<string, string>)WallDataFiles.DocumentTexts(configJson)
                ?? new SortedDictionary<string, string>(StringComparer.Ordinal) { [WholeWallDocument] = configJson };
            _documentsJson = configJson;
            return _documents;
        }

        // The key a whole-wall step uses (no family: the live push re-checks every domain)
        private const string WholeWallDocument = "#whole-wall";
        private string _documentsJson;
        private IReadOnlyDictionary<string, string> _documents;

        private static IReadOnlyList<string> KeysOf(DocumentHistory.Step step)
        {
            var keys = new List<string>(step.Keys);
            return keys.Contains(WholeWallDocument) ? null : keys;
        }

        // Forget the history; the records are read again with the next use (a config handed in without a load)
        private void InitializeConfigHistory()
        {
            _history.Clear();
            _documentsJson = null;
            _documents = null;
            _documentSet = null;
        }

        private bool CanUndoConfigChange() => _history.CanUndo;
        private bool CanRedoConfigChange() => _history.CanRedo;

        // How many steps undo can still take (the tests' window host reads it)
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

        // Put one step's documents back (their before on undo, their after on redo): only those documents change, the wall is
        // assembled again from them, then the rig and a running wall follow
        private void ApplyHistoryStep(DocumentHistory.Step step, bool undo)
        {
            var current = DocumentsOf(JsonUtility.ToJson(_config, prettyPrint: false), Documents.RecordTexts(Families));
            var restored = DocumentHistory.Applied(current, step, undo);
            var idsBefore = new HashSet<string>();
            foreach (var p in _config.pois ?? new List<POIData>()) if (p != null) idsBefore.Add(p.id);

            _isApplyingHistory = true;
            // - the records' documents go back to their records; the rest is the config
            Documents.RestoreRecords(restored, Families);
            foreach (string key in restored.Keys.Where(k => Families.Records.Any(f => f.Owns(k))).ToList()) restored.Remove(key);
            // - a whole-wall document left after the step means that side of it could not split: it is the wall
            _config = restored.TryGetValue(WholeWallDocument, out var whole)
                ? JsonUtility.FromJson<WallConfigData>(whole)
                : WallDataFiles.AssembleTexts(restored);
            TryResolveWallIconLibraryFromConfig();
            TryResolveWallFontLibraryFromConfig();
            _isApplyingHistory = false;

            _hasUnsavedChanges = true;
            // - an undone add or delete: the rig gains or loses that place's marker, as the running wall does (the places applier)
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
    }
}