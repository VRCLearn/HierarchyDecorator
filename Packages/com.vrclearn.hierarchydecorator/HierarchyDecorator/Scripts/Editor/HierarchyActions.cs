// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;
#if UNITY_6000_3_OR_NEWER
using RowId = UnityEngine.EntityId;
#else
using RowId = System.Int32;
#endif

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class HierarchyActions
    {
        private const BindingFlags Flags = HierarchyToolbar.Flags;
        private static readonly PropertyInfo Tree = HierarchyToolbar.WindowType?.GetProperty("sceneHierarchy", Flags);
        private static readonly MethodInfo Fold = Tree?.PropertyType.GetMethod("CollapseAll", Flags, null, Type.EmptyTypes, null);
        private static readonly MethodInfo Expand = Tree?.PropertyType.GetMethod("ExpandTreeViewItem", Flags, null,
            new[] { typeof(RowId), typeof(bool) }, null);
        private static readonly MethodInfo Expanded = Tree?.PropertyType.GetMethod("GetExpandedIDs", Flags);
        private static readonly MethodInfo DefaultParent = typeof(EditorUtility).GetMethod("SetDefaultParentObject", Flags,
            null, new[] { typeof(GameObject) }, null);
        private static readonly MethodInfo ClearParent = typeof(EditorUtility).GetMethod("ClearDefaultParentObject", Flags,
            null, new[] { typeof(Scene) }, null);

        internal static void NextUpdate(Action action)
        {
            EditorApplication.update += Run;

            void Run()
            {
                EditorApplication.update -= Run;
                action();
            }
        }

        internal static RowId Id(GameObject obj)
        {
#if UNITY_6000_3_OR_NEWER
            return obj.GetEntityId();
#else
            return obj.GetInstanceID();
#endif
        }

        internal static RowId SceneId(Scene scene)
        {
#if UNITY_6000_4_OR_NEWER
            return EntityId.FromULong(scene.handle.GetRawData());
#elif UNITY_6000_3_OR_NEWER
            return (int)scene.handle;
#else
            return scene.handle;
#endif
        }

        internal static void Collapse(EditorWindow owner)
        {
            if (owner == null || Tree?.GetValue(owner) is not object tree || Fold == null || Expand == null)
                return;
            Fold.Invoke(tree, null);
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded)
                    Expand.Invoke(tree, new object[] { SceneId(scene), true });
            }
            owner.Repaint();
        }

        internal static void Isolate(EditorWindow owner, GameObject obj)
        {
            if (owner == null || obj == null || Tree?.GetValue(owner) is not object tree || Expand == null)
                return;
            if (!obj.scene.IsValid() || !obj.scene.isLoaded)
                return;

            // Limit a single click to this scene. Keep the expanded state of other scenes.
            void FoldBranch(Transform root, bool open)
            {
                if (root.childCount > 0)
                    Expand.Invoke(tree, new object[] { Id(root.gameObject), open });
            }

            Transform path = null;
            for (Transform node = obj.transform; node != null; node = node.parent)
            {
                for (int i = 0; i < node.childCount; ++i)
                {
                    Transform child = node.GetChild(i);
                    if (child != path)
                        FoldBranch(child, false);
                }
                path = node;
            }
            foreach (GameObject root in obj.scene.GetRootGameObjects())
                if (root.transform != path)
                    FoldBranch(root.transform, false);
            var chain = new Stack<Transform>();
            for (var item = obj.transform; item != null; item = item.parent)
                chain.Push(item);
            while (chain.Count > 0)
                FoldBranch(chain.Pop(), true);
            owner.Repaint();
        }

        private static void ToggleBranch(EditorWindow owner, GameObject obj)
        {
            if (Tree?.GetValue(owner) is not object tree || Expand == null || Expanded == null)
                return;
            RowId id = Id(obj);
            bool open = Expanded.Invoke(tree, null) is RowId[] ids && Array.IndexOf(ids, id) >= 0;
            Expand.Invoke(tree, new object[] { id, !open });
            owner.Repaint();
        }

        internal static bool Editable(GameObject obj) => obj != null && obj.scene.IsValid() && obj.scene.isLoaded &&
            !EditorUtility.IsPersistent(obj) && (obj.hideFlags & HideFlags.NotEditable) == 0;

        internal static void Shortcut(EditorWindow window, GameObject obj, Rect row, HierarchyOptions options)
        {
            Event evt = Event.current;
            if (!options.shortcuts || evt.type != EventType.KeyDown || evt.alt || EditorGUIUtility.editingTextField ||
                window == null || window != EditorWindow.focusedWindow || window != EditorWindow.mouseOverWindow ||
                !row.Contains(evt.mousePosition) || HierarchyToolbar.InSearch(window) || HierarchyToolbar.InRename(window))
                return;
            bool modifier = evt.control || evt.command;
            if (modifier && !(evt.shift && evt.keyCode == KeyCode.E))
                return;
            bool shift = evt.shift;
            Action action;
            switch (evt.keyCode)
            {
                case KeyCode.E:
                    if (modifier) action = () => Collapse(window);
                    else if (shift) action = () => Isolate(window, obj);
                    else action = () => ToggleBranch(window, obj);
                    break;
                case KeyCode.F when !shift:
                    action = () =>
                    {
                        var view = SceneView.lastActiveSceneView;
                        if (view != null)
                        {
                            var bounds = new Bounds(obj.transform.position, Vector3.one * 0.25f);
                            foreach (Renderer r in obj.GetComponentsInChildren<Renderer>(true))
                                bounds.Encapsulate(r.bounds);
                            view.Frame(bounds, false);
                        }
                    };
                    break;
                case KeyCode.A when !shift && Editable(obj):
                    action = () => SetActive(obj, !obj.activeSelf, false);
                    break;
                case KeyCode.D when Editable(obj) && !EditorApplication.isPlayingOrWillChangePlaymode:
                    if (DefaultParent == null || ClearParent == null)
                        return;
                    action = () =>
                    {
                        if (shift) ClearParent.Invoke(null, new object[] { obj.scene });
                        else DefaultParent.Invoke(null, new object[] { obj });
                    };
                    break;
                case KeyCode.X when !shift && options.deleteShortcut && Editable(obj):
                    if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                        (PrefabUtility.IsPartOfPrefabInstance(obj) && !PrefabUtility.IsOutermostPrefabInstanceRoot(obj)))
                        return;
                    action = () =>
                    {
                        if (Editable(obj) && EditorUtility.DisplayDialog(Text("Delete Object"), obj.name,
                            Text("Delete"), Text("Cancel")))
                            Undo.DestroyObjectImmediate(obj);
                    };
                    break;
                default:
                    return;
            }
            evt.Use();
            NextUpdate(() =>
            {
                if (window != null && obj != null)
                    action();
            });
        }

        internal static void SetActive(GameObject obj, bool active, bool selection)
        {
            if (!Editable(obj))
                return;
            GameObject[] targets = selection && Selection.Contains(obj) ? Selection.gameObjects : new[] { obj };
            foreach (var target in targets)
            {
                if (!Editable(target) || target.activeSelf == active)
                    continue;
                Undo.RecordObject(target, Text("Active State"));
                target.SetActive(active);
                if (PrefabUtility.IsPartOfPrefabInstance(target))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            }
            EditorApplication.RepaintHierarchyWindow();
        }

        private static EditorWindow swipeOwner;
        private static int originDepth;
        private static int undoGroup;
        private static bool desired;
        private static bool limitToSelection;
        private static readonly HashSet<GameObject> Visited = new HashSet<GameObject>();

        internal static void EndSwipe()
        {
            if (Visited.Count == 0)
                return;
            if (Undo.GetCurrentGroup() == undoGroup)
                Undo.CollapseUndoOperations(undoGroup);
            Visited.Clear();
            swipeOwner = null;
        }

        internal static void Activation(EditorWindow window, GameObject obj, Rect cell, HierarchyOptions s)
        {
            Event e = Event.current;
            if (e.type == EventType.Repaint)
            {
                if (s.dot)
                {
                    Color tint = obj.activeSelf ? new Color(0.39f, 0.79f, 0.63f) : Color.gray;
                    GUI.DrawTexture(new Rect(cell.center.x - 4, cell.center.y - 4, 8, 8),
                        EditorGUIUtility.whiteTexture, ScaleMode.StretchToFill, true, 0, tint, 0, 4);
                }
                else
                {
                    // The leftmost two points belong to the prefab override marker.
                    var check = cell;
                    check.xMin += 2;
                    EditorStyles.toggle.Draw(check, false, false, obj.activeSelf, false);
                }
                EditorGUIUtility.AddCursorRect(cell, MouseCursor.Link);
                return;
            }
            if (!cell.Contains(e.mousePosition) || !Editable(obj) || e.button != 0 || e.alt || e.control || e.command)
                return;
            if (e.type == EventType.MouseDown)
            {
                EndSwipe();
                desired = !obj.activeSelf;
                if (s.swipe && !e.shift)
                {
                    Undo.IncrementCurrentGroup();
                    undoGroup = Undo.GetCurrentGroup();
                    limitToSelection = s.selectionOnly && Selection.gameObjects.Length > 1;
                    originDepth = Depth(obj);
                    Visited.Add(obj);
                    swipeOwner = window;
                }
                if (!s.swipe || e.shift || !limitToSelection || Selection.Contains(obj))
                    SetActive(obj, desired, e.shift);
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && Visited.Count > 0 && window == swipeOwner && s.swipe)
            {
                int depth = Depth(obj);
                if (Visited.Add(obj) && (!s.sameState || obj.activeSelf != desired) &&
                    (!limitToSelection || Selection.Contains(obj)) &&
                    (s.depth == SwipeDepth.All || depth == originDepth ||
                     s.depth == SwipeDepth.Deeper && depth > originDepth || s.depth == SwipeDepth.Shallower && depth < originDepth))
                    SetActive(obj, !obj.activeSelf, false);
                e.Use();
            }
        }

        private static int Depth(GameObject obj)
        {
            int n = 0;
            for (var p = obj.transform.parent; p != null; p = p.parent)
                n++;
            return n;
        }
    }
}
