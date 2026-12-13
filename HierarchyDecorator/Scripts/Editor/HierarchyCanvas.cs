// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Reflection;
using UnityEditor;
using UnityEditorInternal;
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
    [InitializeOnLoad]
    internal static class HierarchyCanvas
    {
        private const float Indent = 14f;
        private static readonly GUIContent Label = new GUIContent();
        private static readonly PropertyInfo View = typeof(EditorWindow).Assembly.GetType("UnityEditor.GUIView")
            ?.GetProperty("current", HierarchyToolbar.Flags);
        private static readonly PropertyInfo Tab = typeof(EditorWindow).Assembly.GetType("UnityEditor.HostView")
            ?.GetProperty("actualView", HierarchyToolbar.Flags);
        private static Texture2D treeLinePattern;
        private const float TextTintStrength = 0.27f;
        private static Texture2D foregroundTint;
        private static GUIStyle small;

        static HierarchyCanvas()
        {
            if (Application.isBatchMode)
                return;
#if UNITY_6000_4_OR_NEWER
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += Row;
#else
            EditorApplication.hierarchyWindowItemOnGUI += Row;
#endif
            AssemblyReloadEvents.beforeAssemblyReload += () =>
            {
                if (treeLinePattern != null)
                    UnityEngine.Object.DestroyImmediate(treeLinePattern);
                if (foregroundTint != null)
                    UnityEngine.Object.DestroyImmediate(foregroundTint);
            };
            SettingsLocalization.LanguageChanged += EditorApplication.RepaintHierarchyWindow;
            EditorApplication.projectChanged += ComponentStrip.Refresh;
            EditorApplication.hierarchyChanged += ComponentStrip.Refresh;
        }

        private static EditorWindow CurrentWindow()
        {
            var view = View?.GetValue(null);
            return view != null && Tab?.DeclaringType.IsInstanceOfType(view) == true ? Tab.GetValue(view) as EditorWindow : null;
        }

#if UNITY_6000_4_OR_NEWER
        private static void Row(RowId id, Rect row)
#else
        private static void Row(int id, Rect row)
#endif
        {
            Event e = Event.current;
            if (e.rawType == EventType.MouseUp || e.type == EventType.Ignore)
                HierarchyActions.EndSwipe();
            if (e.type != EventType.Repaint && e.type != EventType.MouseDown && e.type != EventType.MouseDrag &&
                e.type != EventType.KeyDown && e.rawType != EventType.MouseUp && e.type != EventType.ContextClick)
                return;
            if (e.type != EventType.Repaint && (e.mousePosition.y < row.yMin || e.mousePosition.y >= row.yMax))
                return;
            var window = CurrentWindow();
            if (window == null || !HierarchyToolbar.WindowType.IsInstanceOfType(window))
                return;
            var prefs = HierarchyPreferences.instance;
            HierarchyOptions s = prefs.options;
#if UNITY_6000_3_OR_NEWER
            GameObject obj = EditorUtility.EntityIdToObject(id) as GameObject;
#else
            GameObject obj = EditorUtility.InstanceIDToObject(id) as GameObject;
#endif
            if (obj == null)
            {
                if (s.scenes)
                    SceneRow(id, row);
                return;
            }
            if (row.width <= 1 || (obj.hideFlags & HideFlags.HideInHierarchy) != 0)
                return;
            if (EditorGUIUtility.editingTextField && HierarchyToolbar.InRename(window))
                return;

            if (e.type == EventType.KeyDown)
            {
                HierarchyActions.Shortcut(window, obj, row, s);
                return;
            }

            string name = obj.name;
            Label.text = name;
            float textEnd = row.x + 22 + EditorStyles.label.CalcSize(Label).x;
            float right = row.xMax - 2;
            bool flat = HierarchyToolbar.InSearch(window);
            if (e.type == EventType.Repaint)
            {
                if (s.alternate)
                {
                    bool even = (Mathf.RoundToInt(row.y / row.height) & 1) == 0;
                    var wash = EditorGUIUtility.isProSkin ? Color.white : Color.black;
                    wash.a = even ? 0.045f : 0.009f;
                    EditorGUI.DrawRect(new Rect(0, row.y, row.xMax, row.height), wash);
                }
                if (s.decorations)
                    Paint(row, obj, prefs, flat, textEnd);
                if (s.lines && !flat)
                    Guides(row, obj.transform, s);
            }

            if (s.active && right - row.x > 40)
            {
                right -= 17;
                var cell = new Rect(right, row.center.y - 8, 16, 16);
                HierarchyActions.Activation(window, obj, cell, s);
                if (e.type == EventType.Used)
                    return;
            }
            if (!s.minimal || row.Contains(e.mousePosition) || Selection.Contains(obj))
            {
                if (s.layers)
                    Badge(obj, row, ref right, textEnd, false, s.childLayers);
                if (s.tags)
                    Badge(obj, row, ref right, textEnd, true, false);
                if (s.components && right > textEnd + 16)
                    ComponentStrip.Draw(obj, new Rect(textEnd, row.y, right - textEnd, row.height), s);
            }
            if (s.decorations && e.type != EventType.Used)
                GameObjectIconWindow.HandleRowInput(row, obj);
        }

        private static void SceneRow(RowId id, Rect row)
        {
            if (!HierarchySceneMenu.CanSwitch)
                return;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (!HierarchyActions.SceneId(scene).Equals(id))
                    continue;
                Label.text = string.IsNullOrEmpty(scene.name) ? "Untitled" : scene.name;
                float width = EditorStyles.boldLabel.CalcSize(Label).x + (scene.isDirty ? 12 : 4);
                var area = new Rect(row.x + 18, row.y, Mathf.Min(width + 16, row.width - 56), row.height);
                if (area.width < 10)
                    return;
                if (Event.current.type == EventType.Repaint)
                {
                    EditorGUIUtility.AddCursorRect(area, MouseCursor.Link);
                    GUI.Label(new Rect(area.xMax - 15, row.y, 15, row.height), "▾", EditorStyles.centeredGreyMiniLabel);
                }
                if (Event.current.type == EventType.MouseDown && Event.current.button == 0 &&
                    Event.current.clickCount == 1 && Event.current.modifiers == EventModifiers.None &&
                    area.Contains(Event.current.mousePosition))
                {
                    Event.current.Use();
                    HierarchySceneMenu.Show(GUIUtility.GUIToScreenRect(area), scene);
                }
                return;
            }
        }

        private static void Badge(GameObject obj, Rect row, ref float right, float left, bool tag, bool children)
        {
            if (right - left < 48)
                return;
            string value = tag ? obj.tag : LayerMask.LayerToName(obj.layer);
            if (string.IsNullOrEmpty(value))
                value = obj.layer.ToString();
            small ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
            Label.text = value;
            float width = Mathf.Min(right - left, Mathf.Clamp(small.CalcSize(Label).x + 8, 44, 86));
            right -= width;
            Rect r = new Rect(right, row.y, width - 2, row.height);
            if (Event.current.type == EventType.Repaint)
                EditorGUI.DrawRect(new Rect(r.x, r.y + 1, r.width, r.height - 2), new Color(0.55f, 0.55f, 0.55f, 0.14f));
            if (!GUI.Button(r, Label, small) || !HierarchyActions.Editable(obj))
                return;
            var menu = new GenericMenu();
            foreach (string item in tag ? InternalEditorUtility.tags : InternalEditorUtility.layers)
            {
                menu.AddItem(new GUIContent(item), item == value, () =>
                {
                    if (!HierarchyActions.Editable(obj))
                        return;
                    if (tag)
                    {
                        Undo.RecordObject(obj, Text("Tags"));
                        obj.tag = item;
                        if (PrefabUtility.IsPartOfPrefabInstance(obj))
                            PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
                    }
                    else
                        SetLayer(obj, LayerMask.NameToLayer(item), children);
                });
            }
            menu.DropDown(r);
        }

        internal static void SetLayer(GameObject obj, int layer, bool children)
        {
            if (layer < 0 || layer > 31 || !HierarchyActions.Editable(obj))
                return;
            foreach (Transform node in children ? obj.GetComponentsInChildren<Transform>(true) : new[] { obj.transform })
            {
                var target = node.gameObject;
                if (!HierarchyActions.Editable(target) || target.layer == layer)
                    continue;
                Undo.RecordObject(target, Text("Layers"));
                target.layer = layer;
                if (PrefabUtility.IsPartOfPrefabInstance(target))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            }
        }

        private static Color? ColorFor(GameObject obj, ObjectRowColors data, out bool subtree)
        {
            var preview = GameObjectIconWindow.GetRowPreview(obj);
            if (preview.HasColor)
            {
                subtree = preview.ColorRegion;
                return preview.Color;
            }
            return data.TryGetColor(obj, out Color color, out subtree) ? color : (Color?)null;
        }

        private static void Paint(Rect row, GameObject obj, HierarchyPreferences prefs, bool flat, float textEnd)
        {
            ObjectRowColors data = prefs.RowColors;
            RowKind kind = data.Kind(obj);
            var s = prefs.options;
            if (kind == RowKind.Object && s.headers && !string.IsNullOrEmpty(s.prefix) &&
                Label.text.StartsWith(s.prefix, StringComparison.Ordinal))
                kind = RowKind.Divider;

            Color? tint = ColorFor(obj, data, out _);
            bool inherited = false;
            if (!flat && (data.HasMarks || GameObjectIconWindow.HasRegionPreview))
            {
                float column = row.x;
                float right = row.x;
                for (var parent = obj.transform.parent; parent != null; parent = parent.parent)
                {
                    column -= Indent;
                    var ancestor = ColorFor(parent.gameObject, data, out bool region);
                    if (!region || !ancestor.HasValue)
                        continue;
                    if (!tint.HasValue)
                    {
                        tint = ancestor;
                        inherited = true;
                    }
                    if (column < 0)
                        break;
                    var band = ancestor.Value;
                    band.a = EditorGUIUtility.isProSkin ? 0.24f : 0.16f;
                    EditorGUI.DrawRect(new Rect(column, row.y, right - column, row.height), band);
                    right = column;
                }
            }

            if (kind == RowKind.Divider && !tint.HasValue)
                tint = s.headerColor;
            if (tint.HasValue)
            {
                Color bg = tint.Value;
                // Preserve the native prefab name, overrides, selection and rename overlay.
                bg.a = inherited ? (EditorGUIUtility.isProSkin ? 0.24f : 0.16f)
                    : (EditorGUIUtility.isProSkin ? 0.56f : 0.40f);
                TintRow(row, bg, textEnd);
                if (kind == RowKind.Divider)
                {
                    Color rule = tint.Value;
                    rule.a = 0.85f;
                    EditorGUI.DrawRect(new Rect(row.x, row.y, row.width, 1), rule);
                }
            }
            var preview = GameObjectIconWindow.GetRowPreview(obj);
            if (kind == RowKind.Folder || preview.HasIcon)
            {
                var icon = preview.HasIcon ? preview.Icon : EditorGUIUtility.IconContent("Folder Icon").image;
                var r = new Rect(row.x, row.y, row.height, row.height);
                if (icon == null)
                    icon = EditorGUIUtility.IconContent("GameObject Icon").image;
                if (icon != null)
                    GUI.DrawTexture(r, icon, ScaleMode.ScaleToFit);
            }
        }

        // Unity has already drawn the text and prefab state when this callback runs.
        // Keep the gutter and empty part of the row saturated, with a soft dip under
        // the foreground. Unity remains the only renderer of names and prefab badges.
        private static void TintRow(Rect row, Color tint, float textEnd)
        {
            if (foregroundTint == null)
            {
                const int size = 64;
                foregroundTint = new Texture2D(size, 1, TextureFormat.RGBA32, false)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    wrapMode = TextureWrapMode.Clamp
                };
                for (int i = 0; i < size; i++)
                {
                    float alpha = Mathf.SmoothStep(TextTintStrength, 1, i / (size - 1f));
                    foregroundTint.SetPixel(i, 0, new Color(1, 1, 1, alpha));
                }
                foregroundTint.Apply(false, true);
            }
            float start = row.x + row.height;
            float end = Mathf.Max(textEnd, start);
            float fade = Mathf.Min(72, Mathf.Max(0, row.xMax - end));
            Color previous = GUI.color;
            GUI.color *= tint;
            GUI.DrawTextureWithTexCoords(new Rect(row.x, row.y, row.height, row.height),
                foregroundTint, new Rect(1, 0, -1, 1));
            GUI.color = previous;
            Color underText = tint;
            underText.a *= TextTintStrength;
            if (row.xMax > start)
                EditorGUI.DrawRect(new Rect(start, row.y, Mathf.Min(row.xMax, end) - start, row.height), underText);
            if (fade > 0)
                GUI.DrawTexture(new Rect(end, row.y, fade, row.height), foregroundTint,
                    ScaleMode.StretchToFill, true, 0, tint, 0, 0);
            if (row.xMax > end + fade)
                EditorGUI.DrawRect(new Rect(end + fade, row.y, row.xMax - end - fade, row.height), tint);
        }

        private static bool Sibling(Transform node, int step)
        {
            Transform parent = node.parent;
            for (int i = node.GetSiblingIndex() + step; i >= 0 && i < parent.childCount; i += step)
                if ((parent.GetChild(i).gameObject.hideFlags & HideFlags.HideInHierarchy) == 0)
                    return true;
            return false;
        }

        private static bool HasChildren(Transform node)
        {
            for (int i = 0; i < node.childCount; i++)
                if ((node.GetChild(i).gameObject.hideFlags & HideFlags.HideInHierarchy) == 0)
                    return true;
            return false;
        }

        private static void Guides(Rect row, Transform node, HierarchyOptions s)
        {
            if (node.parent == null)
                return;
            float pixel = 1f / EditorGUIUtility.pixelsPerPoint;
            float arrow = row.x - row.height / 2;
            float column = arrow - Indent;
            bool continues = Sibling(node, 1);
            Color saved = GUI.color;
            Color ink = s.lineColor;
            ink.a *= 0.6f;
            GUI.color *= ink;
            try
            {
                float y = Sibling(node, -1) ? row.y : row.y - Mathf.Max(0, row.height / 2 - 4);
                DrawTreeSegment(column, y, continues ? row.yMax : row.center.y, false, s.direct, pixel);
                if (s.horizontal)
                    DrawTreeSegment(row.center.y, column + (continues ? pixel : 0),
                        HasChildren(node) ? arrow - 6 : row.x - 3, true, s.direct, pixel);
                for (Transform branch = node.parent; branch.parent != null; branch = branch.parent)
                {
                    column -= Indent;
                    if (Sibling(branch, 1))
                        DrawTreeSegment(column, row.y, row.yMax, false, s.ancestors, pixel);
                }
            }
            finally
            {
                GUI.color = saved;
            }
        }

        private static void DrawTreeSegment(float axis, float start, float end, bool horizontal, TreeLineStyle style, float pixel)
        {
            axis = Mathf.Round(axis / pixel) * pixel;
            start = Mathf.Round(start / pixel) * pixel;
            float length = Mathf.Round(end / pixel) * pixel - start;
            if (length <= 0f)
                return;
            Rect rect = horizontal ? new Rect(start, axis, length, pixel) : new Rect(axis, start, pixel, length);
            if (style == TreeLineStyle.Solid)
            {
                GUI.DrawTexture(rect, EditorGUIUtility.whiteTexture);
                return;
            }

            // Repeat one opaque texel and one gap in either direction in a single draw.
            if (treeLinePattern == null)
            {
                treeLinePattern = new Texture2D(2, 2, TextureFormat.RGBA32, false)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Repeat
                };
                treeLinePattern.SetPixel(0, 1, Color.white);
                treeLinePattern.SetPixel(0, 0, Color.clear);
                treeLinePattern.SetPixel(1, 1, Color.clear);
                treeLinePattern.SetPixel(1, 0, Color.clear);
                treeLinePattern.Apply(false, true);
            }
            float repeats = length / (style == TreeLineStyle.Dotted ? 2f : 4f);
            Rect uv = horizontal ? new Rect(0f, 0.5f, repeats, 0.5f) : new Rect(0f, 1f - repeats, 0.5f, repeats);
            GUI.DrawTextureWithTexCoords(rect, treeLinePattern, uv);
        }
    }
}
