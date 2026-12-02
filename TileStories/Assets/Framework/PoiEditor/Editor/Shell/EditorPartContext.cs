using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // What the POI Editor gives a static part drawer: the window behind an EditorPartContext.
    // The window implements it; a test may hand a context a host of its own.
    public interface IEditorPartHost
    {
        // The family's record of the wall being edited
        T Record<T>(WallDocumentFamily<T> family) where T : class, new();
        // The wall's languages, in order
        IReadOnlyList<string> Languages { get; }
        // The wall's data folder ("Assets/Apps/LivingRoom/Data")
        string DataFolder { get; }
        // Run an edit made outside the draw pass (a popup's write-back) as one undo step, with the unsaved mark and the live push
        void Edit(Action edit);
        // A framed section foldout in the window's look; returns the new state
        bool FramedFoldout(bool expanded, string title, Action content);
        void Repaint();
    }

    // What a static part drawer draws with: `[EditorPart(id)] static void Draw(EditorPartContext ctx)` in <Domain>/Editor/.
    // The record by family, the wall's languages and data folder, the edit scope, foldouts whose state is kept by part id in
    // SessionState (it survives a compile; collapsed by default), the scope cell and repaint. An edit made while drawing needs no
    // call: the window compares the wall's documents around every part. The kit's rows are the window's static rows
    // (POIEditorToolWindow.DrawToggleField...), called as they are.
    public sealed class EditorPartContext
    {
        private const string FoldoutKeyPrefix = "TileStories.EditorPart.";

        private readonly IEditorPartHost _host;
        private ScopeOptions _scope;

        // The part's id in the index ("wall:time")
        public string PartId { get; }

        // A test's probe: every foldout the context draws, by "<part id>/<key>" ("<part id>" for the framed one), with its title
        public static Action<string, string> FoldoutProbe;

        public EditorPartContext(string partId, IEditorPartHost host)
        {
            PartId = partId;
            _host = host;
        }

        public T Record<T>(WallDocumentFamily<T> family) where T : class, new() => _host.Record(family);
        public IReadOnlyList<string> Languages => _host.Languages;
        public string DataFolder => _host.DataFolder;
        public void Edit(Action edit) => _host.Edit(edit);
        public void Repaint() => _host.Repaint();

        // The scope cell the part shows and edits: the wall's first language until the scope bar picks it; a test may set it
        public ScopeOptions Scope
        {
            get => _scope ?? new ScopeOptions(lang: Languages != null && Languages.Count > 0 ? Languages[0] : "en");
            set => _scope = value;
        }

        // The part's framed section foldout; its state is the part's
        public void FramedFoldout(string title, Action content)
        {
            FoldoutProbe?.Invoke(PartId, title);
            bool open = IsOpen(PartId, null);
            bool now = _host.FramedFoldout(open, title, content);
            if (now != open) SetOpen(PartId, null, now);
        }

        // A plain foldout inside the part, its state kept under key (an item's id); returns whether it is open
        public bool Foldout(string key, string title)
        {
            FoldoutProbe?.Invoke(PartId + "/" + key, title);
            bool open = IsOpen(PartId, key);
            bool now = EditorGUILayout.Foldout(open, title, true);
            if (now != open) SetOpen(PartId, key, now);
            return now;
        }

        // A part's foldout state (key null: its framed foldout); collapsed until opened
        public static bool IsOpen(string partId, string key) => SessionState.GetBool(StateKey(partId, key), false);

        public static void SetOpen(string partId, string key, bool open)
        {
            if (open) SessionState.SetBool(StateKey(partId, key), true);
            else SessionState.EraseBool(StateKey(partId, key));
        }

        private static string StateKey(string partId, string key) => FoldoutKeyPrefix + partId + (key == null ? "" : "/" + key);
    }
}
