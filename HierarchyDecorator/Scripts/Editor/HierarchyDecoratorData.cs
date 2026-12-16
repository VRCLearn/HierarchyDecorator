// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    [FilePath("UserSettings/UnityDecorator/HierarchyDecorator.Data.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class HierarchyDecoratorData : ScriptableSingleton<HierarchyDecoratorData>
    {
        [SerializeField] internal ObjectRowColors RowColors = new ObjectRowColors();
        [SerializeField] private List<ObjectPin> pins = new List<ObjectPin>();
        [SerializeField] private List<string> sceneBookmarks = new List<string>();
        [NonSerialized] private string snapshot;
        internal IReadOnlyList<ObjectPin> Pins => pins;
        internal IReadOnlyList<string> SceneBookmarks => sceneBookmarks;
        internal static event Action Changed;

        private void OnEnable() => snapshot = EditorJsonUtility.ToJson(this);

        internal void Persist()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(GetFilePath()));
            // Undo needs the complete toolbar order. Only stable identities belong on disk.
            var ordered = pins;
            try
            {
                if (ordered.Exists(item => item.IsTemporary))
                    pins = ordered.FindAll(item => !item.IsTemporary);
                Save(true);
            }
            finally
            {
                pins = ordered;
            }
            snapshot = EditorJsonUtility.ToJson(this);
            Changed?.Invoke();
            EditorApplication.RepaintHierarchyWindow();
        }

        [InitializeOnLoadMethod]
        private static void Observe()
        {
            Undo.undoRedoPerformed += () =>
            {
                if (instance.snapshot != EditorJsonUtility.ToJson(instance))
                {
                    instance.RowColors.OnAfterDeserialize();
                    instance.Persist();
                }
            };
            EditorApplication.hierarchyChanged += RemoveLostPins;
            EditorSceneManager.sceneClosed += _ => RemoveLostPins();
            EditorSceneManager.sceneSaved += scene =>
            {
                bool changed = ObjectRowColors.Promote(scene);
                foreach (ObjectPin pin in instance.pins)
                {
                    GameObject obj = pin.Resolve();
                    if (obj != null && obj.scene == scene)
                        changed |= pin.UpdateIdentity(obj);
                }
                if (changed)
                    instance.Persist();
            };
        }

        private static void RemoveLostPins()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && instance.PruneTemporary())
                instance.Persist();
        }

        private bool PruneTemporary() => pins.RemoveAll(pin => pin.IsTemporary && pin.Resolve() == null) != 0;

        // Closing an additive scene can discard its Undo groups while leaving older ones intact.
        // Give Unity the affected bookmarks and their neighbours, never a snapshot of the toolbar.
        private sealed class BookmarkUndo : ScriptableSingleton<BookmarkUndo>
        {
            [Serializable]
            private sealed class Edit
            {
                public ObjectPin[] items;
                public ObjectPin left, right;
                public bool remove, move;
            }

            [SerializeField] private string edit;
            [NonSerialized] private string applied;

            private void OnEnable()
            {
                applied = edit;
                Undo.undoRedoPerformed += Replay;
            }

            private void OnDisable() => Undo.undoRedoPerformed -= Replay;

            // A negative position denotes absence. The destination gap precedes removal of a moved item.
            internal static void Record(List<ObjectPin> list, ObjectPin[] items, int from, int gap)
            {
                Edit At(int position, int skip)
                {
                    int next = position + skip;
                    return new Edit
                    {
                        items = items, remove = position < 0, move = from >= 0 && gap >= 0,
                        left = position > 0 ? list[position - 1] : null,
                        right = position >= 0 && next < list.Count ? list[next] : null
                    };
                }

                var step = instance;
                string label = from < 0 ? "Add Bookmark" : gap < 0 ? "Remove Bookmark" : "Move Bookmark";
                Undo.IncrementCurrentGroup();
                // Only this serialized edit participates in native Undo. The live list may have newer entries.
                step.edit = JsonUtility.ToJson(At(from, items.Length));
                Undo.RecordObject(step, SettingsLocalization.Text(label));
                step.edit = JsonUtility.ToJson(At(gap, 0));
                Undo.FlushUndoRecordObjects();
                step.applied = step.edit;
            }

            private void Replay()
            {
                if (edit == applied) return;
                applied = edit;
                var change = JsonUtility.FromJson<Edit>(edit);
                if (change?.items == null) return;
                var store = HierarchyDecoratorData.instance;
                var list = store.pins;
                void Resolve(ObjectPin pin)
                {
                    if (pin != null && pin.IsTemporary && pin.Resolve() is GameObject obj && obj != null)
                        pin.UpdateIdentity(obj);
                }
                Resolve(change.left);
                Resolve(change.right);
                int Find(ObjectPin entry) => entry == null ? -1 : list.FindIndex(item => item.key == entry.key);
                var insert = new List<ObjectPin>();
                foreach (var entry in change.items)
                {
                    Resolve(entry);
                    if (entry.IsTemporary && entry.Resolve() == null) continue;
                    int index = Find(entry);
                    if (change.remove)
                    {
                        if (index >= 0) list.RemoveAt(index);
                    }
                    else if (change.move)
                    {
                        if (index < 0) continue;
                        insert.Add(list[index]);
                        list.RemoveAt(index);
                    }
                    else if (index < 0) insert.Add(entry);
                }
                if (insert.Count != 0)
                {
                    int next = Find(change.right);
                    int previous = Find(change.left);
                    list.InsertRange(next >= 0 ? next : previous >= 0 ? previous + 1 : list.Count, insert);
                }
                store.Persist();
            }
        }

        internal void ToggleSceneBookmark(string guid)
        {
            bool remove = sceneBookmarks.Contains(guid);
            Undo.IncrementCurrentGroup();
            Undo.RecordObject(this, SettingsLocalization.Text(remove ? "Remove Scene Bookmark" : "Bookmark Scene"));
            if (remove)
                sceneBookmarks.Remove(guid);
            else
                sceneBookmarks.Add(guid);
            Undo.FlushUndoRecordObjects();
            Persist();
        }

        internal bool Contains(string key) => pins.Exists(pin => pin.key == key);

        internal bool InsertBookmarks(IEnumerable<GameObject> targets, int gap)
        {
            int index = Math.Clamp(gap, 0, pins.Count);
            var added = new List<ObjectPin>();
            foreach (GameObject target in targets)
            {
                if (!ObjectPin.Accepts(target))
                    continue;
                var pin = new ObjectPin();
                pin.UpdateIdentity(target);
                if (!Contains(pin.key) && !added.Exists(other => other.key == pin.key))
                    added.Add(pin);
            }
            if (added.Count == 0)
                return false;
            BookmarkUndo.Record(pins, added.ToArray(), -1, index);
            pins.InsertRange(index, added);
            Persist();
            return true;
        }

        internal void MoveBookmark(string key, int gap)
        {
            int old = pins.FindIndex(pin => pin.key == key);
            if (old < 0 || gap < 0 || gap > pins.Count || old == gap || old + 1 == gap)
                return;
            BookmarkUndo.Record(pins, new[] { pins[old] }, old, gap);
            var pin = pins[old];
            pins.RemoveAt(old);
            pins.Insert(gap > old ? gap - 1 : gap, pin);
            Persist();
        }

        internal void RemoveBookmark(string key)
        {
            int index = pins.FindIndex(pin => pin.key == key);
            if (index < 0)
                return;
            BookmarkUndo.Record(pins, new[] { pins[index] }, index, -1);
            pins.RemoveAt(index);
            Persist();
        }
    }

    [Serializable]
    internal sealed class ObjectPin
    {
        public string key;
        public string label;
        [NonSerialized] private GameObject live;

        internal bool IsTemporary => !GlobalObjectId.TryParse(key, out _);

        internal static bool Accepts(GameObject obj) => obj != null && !EditorUtility.IsPersistent(obj) &&
            obj.scene.IsValid() && obj.scene.isLoaded && !EditorApplication.isPlayingOrWillChangePlaymode &&
            PrefabStageUtility.GetPrefabStage(obj) == null && !EditorSceneManager.IsPreviewScene(obj.scene) &&
            (obj.hideFlags & (HideFlags.HideInHierarchy | HideFlags.DontSaveInEditor)) == 0;

        internal bool UpdateIdentity(GameObject obj)
        {
            string next = ObjectRowColors.Identity(obj);
            bool changed = key != next || label != obj.name;
            live = obj;
            label = obj.name;
            key = next;
            return changed;
        }

        internal GameObject Resolve()
        {
            if (live != null)
                return live;
            if (GlobalObjectId.TryParse(key, out var id))
                live = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as GameObject;
            else
                live = ObjectRowColors.ResolveTemporary(key);
            return live;
        }

        internal string Location(GameObject obj)
        {
            if (obj == null)
            {
                string path = GlobalObjectId.TryParse(key, out var id) ? AssetDatabase.GUIDToAssetPath(id.assetGUID.ToString()) : "";
                return path + "/" + label;
            }
            string full = obj.name;
            for (Transform p = obj.transform.parent; p != null; p = p.parent)
                full = p.name + "/" + full;
            return obj.scene.path + "/" + full;
        }
    }
}
