// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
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

        static HierarchyCanvas()
        {
            if (Application.isBatchMode)
                return;
            EditorApplication.update += HierarchyProviders.Discover;
#if UNITY_6000_4_OR_NEWER
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += Row;
#else
            EditorApplication.hierarchyWindowItemOnGUI += Row;
#endif
            AssemblyReloadEvents.beforeAssemblyReload += () =>
            {
                if (treeLinePattern != null)
                    UnityEngine.Object.DestroyImmediate(treeLinePattern);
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
            if (e.type == EventType.MouseDown || e.rawType == EventType.MouseDrag ||
                e.rawType == EventType.MouseLeaveWindow || e.rawType == EventType.Ignore ||
                (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape))
                GameObjectIconWindow.CancelRowPress();
            if (e.rawType == EventType.MouseUp || e.type == EventType.Ignore)
                HierarchyActions.EndSwipe();
            // IMGUI buttons need consistent control IDs across rows, including on drag-out and release.
            bool handleRow = e.type == EventType.Repaint ||
                (e.mousePosition.y >= row.yMin && e.mousePosition.y < row.yMax &&
                (e.type == EventType.MouseDown || e.type == EventType.MouseDrag || e.type == EventType.KeyDown ||
                    e.rawType == EventType.MouseUp || e.type == EventType.ContextClick));
            if (!handleRow && !HierarchyProviders.Any)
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
                if (handleRow && (s.scenes || s.theme.sceneHighlight))
                    SceneRow(id, row, s);
                return;
            }
            if (row.width <= 1 || (obj.hideFlags & HideFlags.HideInHierarchy) != 0)
                return;
            var rename = EditorGUIUtility.editingTextField ? HierarchyToolbar.RenameField(window, obj) : null;

            string name = obj.name;
            RowTitle title = s.headers ? s.theme.Resolve(name) : default;
            bool styled = title.rule != null;
            bool flat = HierarchyToolbar.InSearch(window);
            float right = row.xMax - 2;
            var preview = s.decorations ? GameObjectIconWindow.GetRowPreview(obj) : default;
            Texture customIcon = preview.HasIcon ? preview.Icon
                : s.decorations || title.ReplacesLabel ? EditorGUIUtility.GetIconForObject(obj) : null;
            var bounds = row;
            bounds.xMax = right;
            Label.text = title.ReplacesLabel ? title.text : name;
            float textEnd;
            if (title.ReplacesLabel)
            {
                bounds.xMin += customIcon != null ? 18 : 8;
                float width = title.rule.Lettering.CalcSize(Label).x;
                textEnd = ((int)title.rule.anchor % 3) switch
                {
                    0 => bounds.x + width + 3,
                    1 => bounds.center.x + width / 2 + 3,
                    _ => right
                };
            }
            else
                textEnd = row.x + 22 + EditorStyles.label.CalcSize(Label).x;

            if (e.type == EventType.Repaint)
            {
                // Measure the original label for layout even while Unity draws the editable name.
                if (rename != null)
                    Label.text = string.Empty;
                if (title.ReplacesLabel || s.alternate)
                    Background(row, bounds, obj, title, s.theme, customIcon, window);
                if (s.decorations || title.rule?.divider == true)
                    Paint(row, obj, prefs, flat, textEnd, title, customIcon, window);
                if (s.lines && !flat)
                    Guides(row, obj.transform, s);
            }

            var iconInput = row;
            if (HierarchyProviders.Any)
            {
                right = HierarchyProviders.Draw(obj, row, textEnd, right);
                if (!handleRow || e.type == EventType.Used)
                    return;
                if (right < row.xMax - 2)
                    iconInput.xMax = right;
            }
            if (e.type == EventType.KeyDown)
            {
                if (rename == null)
                    HierarchyActions.Shortcut(window, obj, iconInput, s);
                return;
            }
            if (s.active && row.x >= 48 &&
                (!s.activeOnHover || e.type != EventType.Repaint ||
                    (HoveringActivationRow(row, e.mousePosition) && EditorWindow.mouseOverWindow == window)) &&
                PrefabStageUtility.GetCurrentPrefabStage() == null)
            {
                HierarchyActions.Activation(window, obj, new Rect(32, row.center.y - 8, 16, 16), s);
                if (e.type == EventType.Used)
                    return;
            }
            if (!s.minimal || row.Contains(e.mousePosition) || Selection.Contains(obj))
            {
                right = HierarchyDetails.Draw(obj, row, textEnd, right, styled, s);
                if (s.components && (!styled || s.theme.showIcons) && right >= textEnd + 16)
                    right = ComponentStrip.Draw(obj, new Rect(textEnd, row.y, right - textEnd, row.height), s);
            }
            if (rename != null && e.type == EventType.Repaint && right < row.xMax - 2)
                HierarchyToolbar.LimitRenameField(rename, right - 2);
            if (rename == null && s.decorations && e.type != EventType.Used)
                GameObjectIconWindow.HandleRowInput(iconInput, obj, window);
        }

        private static bool HoveringActivationRow(Rect row, Vector2 mouse)
        {
            // Unity's row starts after the indentation and the activation control.
            row.xMin = 0;
            return row.Contains(mouse);
        }

        private static Color CanvasColor => EditorGUIUtility.isProSkin
            ? new Color32(56, 56, 56, 255) : new Color32(200, 200, 200, 255);

        private static Color Opaque(Color paper)
        {
            if (paper.a >= 1)
                return paper;
            var result = Color.Lerp(CanvasColor, paper, paper.a);
            result.a = 1;
            return result;
        }

        private static void ObjectIcon(Rect row, GameObject obj, Texture icon)
        {
            var slot = new Rect(row.x, row.center.y - 8, 16, 16);
            GUI.DrawTexture(slot, icon, ScaleMode.ScaleToFit);
            if (PrefabUtility.IsAddedGameObjectOverride(obj))
            {
                var overlay = EditorGUIUtility.FindTexture("PrefabOverlayAdded Icon");
                if (overlay != null)
                    GUI.DrawTexture(slot, overlay, ScaleMode.ScaleToFit);
            }
        }

        private static void Background(Rect row, Rect bounds, GameObject obj, RowTitle title,
            HierarchyTheme theme, Texture icon, EditorWindow window)
        {
            bool selected = HierarchyToolbar.Highlighted(window, obj);
            if (!title.ReplacesLabel && selected)
                return;

            // Leave Unity's foldout, visibility, picking and prefab indicators clickable.
            Color paper = Opaque(title.ReplacesLabel ? title.rule.Background : theme.Stripe(row));
            var area = row;
            if (!title.ReplacesLabel || obj.transform.parent == null)
            {
                // Unity reserves the first 34 points for visibility, picking and overrides.
                float end = row.x - (obj.transform.childCount > 0 ? Indent : 0);
                if (end > 34)
                    EditorGUI.DrawRect(new Rect(34, row.y, end - 34, row.height), paper);
            }
            if (title.ReplacesLabel)
            {
                // The row callback reserves the prefab button even on ordinary objects.
                // Their native label can still extend into that final column.
                if (!PrefabUtility.IsAnyPrefabInstanceRoot(obj))
                {
                    GUIStyle arrow = GUI.skin.GetStyle("ArrowNavigationRight");
                    area.xMax += arrow.fixedWidth + arrow.margin.horizontal;
                }
                EditorGUI.DrawRect(area, paper);
                if (selected)
                    EditorGUI.DrawRect(area, new Color(0.2f, 0.44f, 0.8f, 0.42f));
                if (icon != null)
                    ObjectIcon(row, obj, icon);
                title.rule.Lettering.Draw(bounds, Label, false, false, false, false);
                if (!obj.activeInHierarchy)
                    EditorGUI.DrawRect(area, new Color(paper.r, paper.g, paper.b, 0.42f));
            }
            else
            {
                // Keep the native icon (including prefab overlays) and replace only the name.
                area.xMin += 16;
                EditorGUI.DrawRect(area, paper);
                DrawName(area, obj);
            }
            if (area.Contains(Event.current.mousePosition) && !selected)
                EditorGUI.DrawRect(area, new Color(0.5f, 0.5f, 0.5f, 0.16f));
        }

        private static void DrawName(Rect area, GameObject obj)
        {
            var previous = GUI.contentColor;
            var ink = Color.white;
            if (PrefabUtility.IsPartOfPrefabInstance(obj))
                ink = PrefabUtility.IsPrefabAssetMissing(obj) ? new Color(1f, 0.42f, 0.42f)
                    : EditorGUIUtility.isProSkin ? new Color(0.55f, 0.81f, 1f) : new Color(0.15f, 0.48f, 0.88f);
            if (!obj.activeInHierarchy)
                ink.a *= 0.48f;
            GUI.contentColor = ink;
            EditorStyles.label.Draw(area, Label, false, false, false, false);
            GUI.contentColor = previous;
        }

        private static void SceneRow(RowId id, Rect row, HierarchyOptions options)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (!HierarchyActions.SceneId(scene).Equals(id))
                    continue;
                var theme = options.theme;
                if (theme.sceneHighlight && Event.current.type == EventType.Repaint)
                {
                    int h = Mathf.Clamp(theme.sceneThickness, 1, 16);
                    EditorGUI.DrawRect(new Rect(row.x - 48, row.center.y - h / 2f, 34, h), theme.sceneColor);
                }
                if (!options.scenes || !HierarchySceneMenu.CanSwitch)
                    return;
                Label.text = string.IsNullOrEmpty(scene.name) ? Text("Untitled") : scene.name;
                var style = scene == SceneManager.GetActiveScene() ? EditorStyles.boldLabel : EditorStyles.label;
                if (!scene.isLoaded)
                    Label.text += " (not loaded)";
                float width = style.CalcSize(Label).x + (scene.isDirty ? 12 : 4);
                var area = new Rect(row.x + 18, row.y, Mathf.Min(width + 16, row.width - 38), row.height);
                if (area.width < 10)
                    return;
                if (Event.current.type == EventType.Repaint)
                {
                    EditorGUIUtility.AddCursorRect(area, MouseCursor.Link);
                    GUI.Label(new Rect(area.xMax - 15, row.y, 15, row.height), Content("▾", "Switch Scene"),
                        EditorStyles.centeredGreyMiniLabel);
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

        private static void Paint(Rect row, GameObject obj, HierarchyPreferences prefs, bool flat, float textEnd,
            RowTitle title, Texture icon, EditorWindow window)
        {
            ObjectRowColors data = HierarchyDecoratorData.instance.RowColors;
            var s = prefs.options;
            Color? tint = s.decorations ? ColorFor(obj, data, out _) : null;
            // Move the paint boundary only. Unity still owns the original row and foldout hit areas.
            var fill = row;
            float gutter = s.active && row.x >= 48 ? 48 : 34;
            float origin = row.x - row.height;
            if (!flat)
                fill.xMin = Mathf.Min(row.x, Mathf.Max(gutter, origin));
            bool inherited = false;
            if (s.decorations && !flat && (data.HasMarks || GameObjectIconWindow.HasRegionPreview))
            {
                float column = origin;
                float right = fill.xMin;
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
                    if (right <= gutter)
                        break;
                    column = Mathf.Max(gutter, column);
                    var band = ancestor.Value;
                    band.a = EditorGUIUtility.isProSkin ? 0.24f : 0.16f;
                    EditorGUI.DrawRect(new Rect(column, row.y, right - column, row.height), band);
                    right = column;
                }
            }

            if (title.rule?.divider == true && !tint.HasValue)
                tint = title.rule.Background;
            bool replaceIcon = !title.ReplacesLabel && icon != null;
            bool replaceName = !title.ReplacesLabel && tint.HasValue && row.width > 16;
            var nameArea = row;
            nameArea.xMin += 16;
            nameArea.xMax = Mathf.Min(row.xMax, textEnd);
            var foldout = tint.HasValue && !flat && HasChildren(obj.transform) ? GUI.skin.FindStyle("IN Foldout") : null;
            bool? expanded = foldout != null ? HierarchyToolbar.IsExpanded(window, obj) : null;
            if (expanded.HasValue)
                RestoreSlot(new Rect(fill.x, row.y, row.x - fill.x, row.height), row, obj, window, s);
            if (replaceIcon || replaceName)
            {
                // Clear only the native foreground we redraw, keeping prefab badges and selection.
                var slot = row;
                if (!replaceIcon) slot.xMin = nameArea.xMin;
                slot.xMax = replaceName ? nameArea.xMax : row.x + 16;
                RestoreSlot(slot, row, obj, window, s);
            }
            if (tint.HasValue)
            {
                Color bg = tint.Value;
                bg.a = inherited ? (EditorGUIUtility.isProSkin ? 0.24f : 0.16f)
                    : (EditorGUIUtility.isProSkin ? 0.56f : 0.40f);
                EditorGUI.DrawRect(fill, bg);
                // The Hierarchy callback follows the native foldout. Repaint only its visual, never its control.
                if (expanded.HasValue)
                {
                    var arrow = new Rect(row.x - Indent, row.y, foldout.fixedWidth, row.height);
                    foldout.Draw(arrow, arrow.Contains(Event.current.mousePosition), false, expanded.Value, false);
                }
                if (title.rule?.divider == true)
                {
                    Color rule = tint.Value;
                    rule.a = 0.85f;
                    EditorGUI.DrawRect(new Rect(fill.x, fill.y, fill.width, 1), rule);
                }
            }
            if (replaceName)
                DrawName(nameArea, obj);
            if (replaceIcon)
            {
                var original = GUI.color;
                if (!obj.activeInHierarchy)
                    GUI.color = original * new Color(1, 1, 1, 0.48f);
                ObjectIcon(row, obj, icon);
                GUI.color = original;
            }
        }

        private static void RestoreSlot(Rect slot, Rect row, GameObject obj, EditorWindow window, HierarchyOptions s)
        {
            bool selected = HierarchyToolbar.Highlighted(window, obj);
            EditorGUI.DrawRect(slot, s.alternate && !selected ? Opaque(s.theme.Stripe(row)) : CanvasColor);
            if (selected)
                GUI.skin.FindStyle("TV Selection")?.Draw(slot, false, false, true, HierarchyToolbar.TreeFocused(window));
            else if (row.Contains(Event.current.mousePosition))
                EditorGUI.DrawRect(slot, new Color(0.5f, 0.5f, 0.5f, 0.16f));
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
                DrawTreeSegment(column, y, continues ? row.yMax : row.center.y, false, pixel);
                if (s.horizontal)
                    DrawTreeSegment(row.center.y, column + (continues ? pixel : 0),
                        HasChildren(node) ? arrow - 6 : row.x - 3, true, pixel);
                for (Transform branch = node.parent; branch.parent != null; branch = branch.parent)
                {
                    column -= Indent;
                    if (Sibling(branch, 1))
                        DrawTreeSegment(column, row.y, row.yMax, false, pixel, s.dashedAncestors);
                }
            }
            finally
            {
                GUI.color = saved;
            }
        }

        private static void DrawTreeSegment(float axis, float start, float end, bool horizontal, float pixel, bool dashed = false)
        {
            axis = Mathf.Round(axis / pixel) * pixel;
            start = Mathf.Round(start / pixel) * pixel;
            float length = Mathf.Round(end / pixel) * pixel - start;
            if (length <= 0f)
                return;
            Rect rect = horizontal ? new Rect(start, axis, length, pixel) : new Rect(axis, start, pixel, length);
            if (!dashed)
            {
                GUI.DrawTexture(rect, EditorGUIUtility.whiteTexture);
                return;
            }

            // Repeat one opaque texel and one gap along the ancestor column in a single draw.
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
            float repeats = length / 4f;
            Rect uv = new Rect(0f, 1f - repeats, 0.5f, repeats);
            GUI.DrawTextureWithTexCoords(rect, treeLinePattern, uv);
        }
    }
}
