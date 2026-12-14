// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal enum TreeLineStyle { Solid, Dash, Dotted }
    internal enum RowKind { Object, Folder, Divider }
    internal enum SwipeDepth { All, Same, Deeper, Shallower }

    [Serializable]
    internal sealed class HierarchyOptions
    {
        public bool navigation = true;
        public bool collapse = true;
        public bool scenes = true;
        public bool decorations = true;
        public bool components = true;
        public bool componentSwitch = true;
        public bool showTransform = true;
        public ComponentPolicy visibility = new ComponentPolicy();
        public bool stackComponents;
        public bool missingScripts = true;
        public int iconLimit;
        public bool active = true;
        public bool dot;
        public bool swipe = true;
        public bool sameState = true;
        public bool selectionOnly = true;
        public SwipeDepth depth;
        public bool tags;
        public bool layers;
        public bool childLayers = true;
        public bool includeDescendants;
        public bool hideUntagged;
        public DetailLayout layout;
        public LabelColor tagColor = new LabelColor { color = new Color32(143, 239, 255, 255) };
        public LabelColor layerColor = new LabelColor { color = new Color32(193, 255, 172, 255) };
        public bool shortcuts;
        public bool deleteShortcut;
        public bool minimal;
        public bool alternate;
        public bool lines = true;
        public Color lineColor = Color.grey;
        public TreeLineStyle direct;
        public TreeLineStyle ancestors = TreeLineStyle.Dash;
        public bool horizontal = true;
        public bool headers = true;
        public HierarchyTheme theme = new HierarchyTheme();
    }

    [FilePath("UserSettings/HierarchyDecorator.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class HierarchyPreferences : ScriptableSingleton<HierarchyPreferences>
    {
        [SerializeField] internal HierarchyOptions options = new HierarchyOptions();
        [SerializeField] internal ObjectRowColors RowColors = new ObjectRowColors();
        [SerializeField] internal List<Color> PaletteColors = new List<Color>();
        [SerializeField] internal Color PaletteColor = new Color32(137, 149, 166, 255);
        [SerializeField] private List<ObjectPin> pins = new List<ObjectPin>();
        [SerializeField] private List<string> sceneBookmarks = new List<string>();
        [SerializeField] internal List<string> paletteIcons = new List<string>();
        [NonSerialized] private string snapshot;
        internal IReadOnlyList<ObjectPin> Pins => pins;
        internal IReadOnlyList<string> SceneBookmarks => sceneBookmarks;
        internal static event Action Changed;

        private void OnEnable() => snapshot = EditorJsonUtility.ToJson(this);
        internal void RestoreDefaults()
        {
            Undo.RegisterCompleteObjectUndo(this, SettingsLocalization.Text("Restore Default Settings"));
            options = new HierarchyOptions();
            Persist();
        }

        internal void Persist()
        {
            options.theme.Invalidate();
            options.visibility.Invalidate();
            Directory.CreateDirectory("UserSettings");
            Save(true);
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

        internal void ToggleSceneBookmark(string guid)
        {
            bool remove = sceneBookmarks.Contains(guid);
            Undo.RecordObject(this, SettingsLocalization.Text(remove ? "Remove Scene Bookmark" : "Bookmark Scene"));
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
                if (!Contains(pin.key))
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
            var pin = pins[old];
            pins.RemoveAt(old);
            pins.Insert(gap > old ? gap - 1 : gap, pin);
            Persist();
        }

        internal void RemoveBookmark(string key)
        {
            if (pins.RemoveAll(pin => pin.key == key) > 0)
                Persist();
        }
    }

    [Serializable]
    internal sealed class ObjectPin
    {
        public string key;
        public string label;
        [NonSerialized] private GameObject live;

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
