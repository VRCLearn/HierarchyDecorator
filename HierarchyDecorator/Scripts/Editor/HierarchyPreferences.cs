// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal enum SwipeDepth { All, Same, Deeper, Shallower }

    [Serializable]
    internal sealed class HierarchyOptions
    {
        public bool navigation = true;
        public bool showBookmarkNames;
        public bool collapse = true;
        public bool scenes = true;
        public bool decorations = true;
        public bool components = true;
        public bool componentSwitch = true;
        public bool useComponentIconOverrides = true;
        public bool allowMultipleWindows = true;
        public int windowsPerComponent = 3;
        public bool hideTransform = true;
        public ComponentPolicy visibility = new ComponentPolicy();
        public bool mergeSameComponents;
        public bool missingScripts = true;
        public int iconLimit;
        public bool active = true;
        public bool activeOnHover;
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
        public bool dashedAncestors = true;
        public bool horizontal = true;
        public bool headers = true;
        public HierarchyTheme theme = new HierarchyTheme();
    }

    [FilePath("UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class HierarchyPreferences : ScriptableSingleton<HierarchyPreferences>
    {
        [SerializeField] internal HierarchyOptions options = new HierarchyOptions();
        [NonSerialized] private string snapshot;
        internal static event Action Changed;

        private void OnEnable() => snapshot = EditorJsonUtility.ToJson(this);
        internal void RestoreDefaults()
        {
            Undo.IncrementCurrentGroup();
            Undo.RecordObject(this, SettingsLocalization.Text("Restore Default Settings"));
            options = new HierarchyOptions();
            Persist();
        }

        internal void Persist()
        {
            options.theme.Invalidate();
            options.visibility.Invalidate();
            Directory.CreateDirectory(Path.GetDirectoryName(GetFilePath()));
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
                    instance.Persist();
                }
            };
        }
    }
}
