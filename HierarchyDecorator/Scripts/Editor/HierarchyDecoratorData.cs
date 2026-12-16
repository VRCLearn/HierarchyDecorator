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
                    foreach (ObjectPin pin in instance.pins)
                    {
                        pin.ClearCache();
                        // An Undo record may predate the first save of this scene.
                        if (pin.IsTemporary && pin.Resolve() is GameObject live && live != null)
                            pin.UpdateIdentity(live);
                    }
                    instance.PruneTemporary();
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

        private void RecordBookmarkChange(string action)
        {
            Undo.IncrementCurrentGroup();
            Undo.RegisterCompleteObjectUndo(this, SettingsLocalization.Text(action));
        }

        internal void ToggleSceneBookmark(string guid)
        {
            bool remove = sceneBookmarks.Contains(guid);
            RecordBookmarkChange(remove ? "Remove Scene Bookmark" : "Bookmark Scene");
            if (remove)
                sceneBookmarks.Remove(guid);
            else
                sceneBookmarks.Add(guid);
            Persist();
        }

        internal bool Contains(string key) => pins.Exists(pin => pin.key == key);

        internal bool InsertBookmarks(IEnumerable<GameObject> targets, int gap)
        {
            int index = Math.Clamp(gap, 0, pins.Count);
            int start = index;
            foreach (GameObject target in targets)
            {
                if (!ObjectPin.Accepts(target))
                    continue;
                var pin = new ObjectPin();
                pin.UpdateIdentity(target);
                if (Contains(pin.key))
                    continue;
                if (index == start)
                    RecordBookmarkChange("Add Bookmark");
                pins.Insert(index++, pin);
            }
            if (start == index)
                return false;
            Persist();
            return true;
        }

        internal void MoveBookmark(string key, int gap)
        {
            int old = pins.FindIndex(pin => pin.key == key);
            if (old < 0 || gap < 0 || gap > pins.Count || old == gap || old + 1 == gap)
                return;
            RecordBookmarkChange("Move Bookmark");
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
            RecordBookmarkChange("Remove Bookmark");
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
        internal void ClearCache() => live = null;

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
