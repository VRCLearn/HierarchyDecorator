// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    [InitializeOnLoad]
    internal sealed class HierarchyToolbar
    {
        internal const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        internal static readonly Type WindowType = typeof(EditorWindow).Assembly.GetType("UnityEditor.SceneHierarchyWindow");
        private static readonly MethodInfo Windows = WindowType?.GetMethod("GetAllSceneHierarchyWindows", Flags);
        private static readonly PropertyInfo Searching = WindowType?.GetProperty("hasSearchFilter", Flags);
        private static readonly PropertyInfo Editing = WindowType?.GetProperty("hasSearchFilterFocus", Flags);
        private static readonly MethodInfo Find = WindowType?.GetMethod("FocusSearchField", Flags);
        private static readonly PropertyInfo Tree = WindowType?.GetProperty("sceneHierarchy", Flags);
        private static readonly PropertyInfo TreeControl = Tree?.PropertyType.GetProperty("treeViewKeyboardControlID", Flags);
        private static readonly PropertyInfo TreeState = Tree?.PropertyType.GetProperty("treeViewState", Flags);
        private static readonly PropertyInfo Expanded = TreeState?.PropertyType.GetProperty("expandedIDs", Flags);
        private static readonly PropertyInfo Selected = TreeState?.PropertyType.GetProperty("selectedIDs", Flags);
        private static readonly MethodInfo Renaming = Tree?.PropertyType.GetMethod("IsRenaming", Flags);
        private static readonly PropertyInfo RenameOverlay = TreeState?.PropertyType.GetProperty("renameOverlay", Flags);
        private static readonly PropertyInfo RenameTarget = RenameOverlay?.PropertyType.GetProperty("userData", Flags);
        private static readonly PropertyInfo EditField = RenameOverlay?.PropertyType.GetProperty("editFieldRect", Flags);
        private static readonly Dictionary<EditorWindow, HierarchyToolbar> Active = new Dictionary<EditorWindow, HierarchyToolbar>();
        private static readonly List<EditorWindow> Closed = new List<EditorWindow>();
        private static double scan;
        private static GUIStyle buttonStyle;
        private readonly EditorWindow owner;
        private readonly IMGUIContainer bar;
        private readonly ObjectBookmarks bookmarks = new ObjectBookmarks(ObjectBookmarks.Reveal);
        private double searchStart;
        private bool doubleClick;
        private bool prefab;

        static HierarchyToolbar()
        {
            if (Application.isBatchMode || Windows == null || Find == null)
                return;
            EditorApplication.update += Tick;
            Selection.selectionChanged += RepaintBookmarks;
            EditorApplication.hierarchyChanged += Invalidate;
            EditorApplication.projectChanged += Invalidate;
            HierarchyPreferences.Changed += Invalidate;
            HierarchyDecoratorData.Changed += Invalidate;
            LanguageChanged += Invalidate;
            AssemblyReloadEvents.beforeAssemblyReload += () =>
            {
                foreach (var toolbar in Active.Values)
                    toolbar.bar.RemoveFromHierarchy();
                Active.Clear();
            };
        }

        internal static bool InSearch(EditorWindow window) => Searching?.GetValue(window) is true;
        internal static bool? IsExpanded(EditorWindow window, GameObject obj)
        {
            if (Tree?.GetValue(window) is object tree && TreeState?.GetValue(tree) is object state &&
                Expanded?.GetValue(state) is IList ids)
                return ids.Contains(HierarchyActions.Id(obj));
            return null;
        }

        // Two Hierarchy windows can paint different selections, even for the same scene.
        internal static bool Highlighted(EditorWindow window, GameObject obj) => Selection.Contains(obj) &&
            Tree?.GetValue(window) is object tree && TreeState?.GetValue(tree) is object state &&
            Selected?.GetValue(state) is IList ids && ids.Contains(HierarchyActions.Id(obj));

        internal static bool TreeFocused(EditorWindow window) => window.hasFocus &&
            GUIUtility.keyboardControl != 0 && Tree?.GetValue(window) is object tree &&
            TreeControl?.GetValue(tree) is int control && GUIUtility.keyboardControl == control;
        internal static bool InRename(EditorWindow window) => Tree?.GetValue(window) is object tree && Renaming?.Invoke(tree, null) is true;

        internal static object RenameField(EditorWindow window, GameObject obj)
        {
            return Tree?.GetValue(window) is object tree && Renaming?.Invoke(tree, null) is true &&
                TreeState?.GetValue(tree) is object state && RenameOverlay?.GetValue(state) is object overlay &&
                HierarchyActions.Id(obj).Equals(RenameTarget?.GetValue(overlay)) ? overlay : null;
        }

        internal static void LimitRenameField(object overlay, float right)
        {
            // Unity paints the native editor after all row callbacks. Keep its input and paint bounds identical.
            if (EditField?.GetValue(overlay) is Rect field && right > field.xMin && right < field.xMax)
            {
                field.xMax = right;
                EditField.SetValue(overlay, field);
            }
        }

        private static void RepaintBookmarks()
        {
            foreach (var entry in Active.Values)
                entry.bar.MarkDirtyRepaint();
        }

        private static void Invalidate()
        {
            scan = 0;
            foreach (var entry in Active.Values)
            {
                entry.bookmarks.Invalidate();
                entry.bar.MarkDirtyRepaint();
            }
        }

        private static void Tick()
        {
            if (EditorApplication.timeSinceStartup < scan)
                return;
            scan = EditorApplication.timeSinceStartup + 0.15;
            var s = HierarchyPreferences.instance.options;
            bool enabled = s.navigation || s.collapse;
            foreach (var kv in Active)
                if (kv.Key == null || !enabled || kv.Value.bar.parent == null)
                    Closed.Add(kv.Key);
            foreach (var key in Closed)
            {
                Active[key].bar.RemoveFromHierarchy();
                Active.Remove(key);
            }
            Closed.Clear();
            if (!enabled || !(Windows.Invoke(null, null) is IList windows))
                return;
            foreach (EditorWindow w in windows)
            {
                if (w == null || w.rootVisualElement.panel == null)
                    continue;
                if (!Active.TryGetValue(w, out var strip))
                    Active.Add(w, strip = new HierarchyToolbar(w));
                strip.UpdateVisibility();
            }
        }

        private HierarchyToolbar(EditorWindow window)
        {
            owner = window;
            bar = new IMGUIContainer(Draw) { name = "HierarchyDecorator.Navigation", focusable = false };
            bar.style.position = Position.Absolute;
            // Keep Unity's Create menu and its prefab-stage controls in the native window.
            bar.style.left = 38;
            bar.style.top = bar.style.right = 0;
            bar.style.height = EditorGUIUtility.singleLineHeight + 2;
            bar.RegisterCallback<MouseMoveEvent>(_ => bar.MarkDirtyRepaint());
            bar.RegisterCallback<MouseLeaveEvent>(_ => bar.MarkDirtyRepaint());
            bar.RegisterCallback<DragLeaveEvent>(_ => { bookmarks.ClearDrop(); bar.MarkDirtyRepaint(); });
            bar.RegisterCallback<AttachToPanelEvent>(_ => bar.schedule.Execute(bar.BringToFront));
            owner.rootVisualElement.Add(bar);
        }

        private void UpdateVisibility()
        {
            bool search = InSearch(owner) || (EditorWindow.focusedWindow == owner && EditorGUIUtility.editingTextField &&
                Editing?.GetValue(owner) is true) ||
                searchStart > EditorApplication.timeSinceStartup;
            bool inPrefab = PrefabStageUtility.GetCurrentPrefabStage() != null;
            if (inPrefab != prefab)
            {
                prefab = inPrefab;
                bar.style.right = prefab ? new StyleLength(StyleKeyword.Auto) : new StyleLength(0f);
                bar.style.width = prefab ? new StyleLength(23) : new StyleLength(StyleKeyword.Auto);
            }
            bool show = !search && owner.position.width >= 115 && (!prefab || HierarchyPreferences.instance.options.collapse);
            var next = show ? DisplayStyle.Flex : DisplayStyle.None;
            if (bar.style.display.value != next)
                bar.style.display = next;
        }

        private void Draw()
        {
            float height = bar.contentRect.height;
            float width = bar.contentRect.width;
            if (width < (prefab ? 22 : 44) || height <= 0 || owner == null)
                return;
            if (Event.current.type == EventType.Repaint)
                EditorStyles.toolbar.Draw(new Rect(0, 0, width, height), false, false, false, false);
            var s = HierarchyPreferences.instance.options;
            float left = 0;
            if (s.collapse)
            {
                var button = new Rect(0, 0, 23, height);
                var e = Event.current;
                if (e.type == EventType.MouseDown && button.Contains(e.mousePosition))
                    doubleClick = e.clickCount == 2;
                if (Button(button, Content("", "Click to focus the selected branch. Double-click to collapse all.")))
                {
                    if (doubleClick)
                        HierarchyActions.Collapse(owner);
                    else
                        HierarchyActions.Isolate(owner, Selection.activeGameObject);
                    doubleClick = false;
                }
                if (Event.current.type == EventType.Repaint)
                {
                    Color ink = EditorGUIUtility.isProSkin ? new Color(0.77f, 0.77f, 0.77f) : new Color(0.27f, 0.27f, 0.27f);
                    for (int i = 0; i < 4; i++)
                    {
                        EditorGUI.DrawRect(new Rect(7 + i, height * 0.5f - 6 + i, 8 - i * 2, 1), ink);
                        EditorGUI.DrawRect(new Rect(7 + i, height * 0.5f + 5 - i, 8 - i * 2, 1), ink);
                    }
                }
                left += 23;
            }
            if (prefab)
                return;
            if (s.navigation)
            {
                var area = new Rect(left, 0, Mathf.Max(0, width - left - 23), height);
                var obj = Selection.activeGameObject;
                string key = obj != null && obj.scene.IsValid() && HierarchyDecoratorData.instance.Pins.Count > 0
                    ? ObjectRowColors.Identity(obj) : null;
                bookmarks.Draw(area, key);
                if (HierarchyDecoratorData.instance.Pins.Count == 0 && area.width > 98 && area.Contains(Event.current.mousePosition))
                    GUI.Label(area, Text("Drop objects here"), EditorStyles.centeredGreyMiniLabel);
            }
            if (Button(new Rect(width - 23, 0, 23, height), Icon("Search Icon", "Search Hierarchy")))
            {
                owner.Focus();
                searchStart = EditorApplication.timeSinceStartup + 0.4;
                UpdateVisibility();
                HierarchyActions.NextUpdate(() =>
                {
                    if (owner == null)
                        return;
                    Find.Invoke(owner, null);
                    owner.Repaint();
                });
            }
        }

        internal static bool Button(Rect rect, GUIContent content)
        {
            if (Event.current.type == EventType.Repaint && rect.Contains(Event.current.mousePosition))
                Highlight(rect, false);
            buttonStyle ??= new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset() };
            return GUI.Button(rect, content, buttonStyle);
        }

        internal static void Highlight(Rect rect, bool active)
        {
            var tint = EditorGUIUtility.isProSkin ? Color.white : Color.black;
            tint.a = active ? 0.15f : 0.08f;
            GUI.DrawTexture(new Rect(rect.x + 1, rect.y + 2, rect.width - 2, rect.height - 4),
                EditorGUIUtility.whiteTexture, ScaleMode.StretchToFill, true, 0, tint, 0, 4);
        }
    }
}
