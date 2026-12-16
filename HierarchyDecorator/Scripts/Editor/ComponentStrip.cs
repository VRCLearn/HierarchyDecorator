// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class ComponentStrip
    {
        private sealed class Group
        {
            internal Type type;
            internal Texture image;
            internal readonly List<Component> items = new List<Component>();
            internal readonly GUIContent hint = new GUIContent();
            internal Component first;
        }

        // Reuse the working set for the next row. A popup takes its own snapshot.
        private static readonly List<Component> Attached = new List<Component>();
        private static readonly List<Group> Slots = new List<Group>();
        private static readonly Dictionary<Type, Texture> Artwork = new Dictionary<Type, Texture>();
        private static readonly Dictionary<Type, string> Labels = new Dictionary<Type, string>();
        private static readonly StringBuilder Summary = new StringBuilder();
        private static readonly GUIContent More = new GUIContent();
        private static readonly Dictionary<int, string> Counts = new Dictionary<int, string>();
        private static readonly GUIContent Missing = new GUIContent();
        private static bool darkSkin;
        private static bool useOverrides;
        private static int count;
        private static bool missing;
        private static readonly Action<Rect, UnityEngine.Object, int> ContextMenu =
            Delegate.CreateDelegate(typeof(Action<Rect, UnityEngine.Object, int>), typeof(EditorUtility),
                "DisplayObjectContextMenu", false, false) as Action<Rect, UnityEngine.Object, int>;

        internal static void Refresh()
        {
            Artwork.Clear();
            Labels.Clear();
            Attached.Clear();
            foreach (var slot in Slots)
            {
                slot.items.Clear();
                slot.first = null;
                slot.image = null;
            }
        }

        internal static Texture Icon(Component c)
        {
            if (c == null)
                return EditorGUIUtility.IconContent("console.warnicon.sml").image;
            bool dark = EditorGUIUtility.isProSkin;
            bool enabled = ComponentIconProviders.Enabled;
            if (darkSkin != dark || useOverrides != enabled)
            {
                darkSkin = dark;
                useOverrides = enabled;
                Artwork.Clear();
            }
            Type type = c.GetType();
            if (Artwork.TryGetValue(type, out var icon) && icon != null)
                return icon;
            icon = ComponentIconProviders.Get(type);
            if (icon == null)
                icon = EditorGUIUtility.ObjectContent(c, type).image;
            Artwork[type] = icon;
            return icon;
        }

        internal static bool Switch(Component component, bool enabled)
        {
            if (component == null || !HierarchyActions.Editable(component.gameObject) ||
                (component.hideFlags & HideFlags.NotEditable) != 0)
                return false;
            int state = EditorUtility.GetObjectEnabled(component);
            if (state < 0 || (state != 0) == enabled)
                return false;
            Undo.RecordObject(component, Text("Toggle Component"));
            EditorUtility.SetObjectEnabled(component, enabled);
            if (PrefabUtility.IsPartOfPrefabInstance(component))
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            EditorApplication.RepaintHierarchyWindow();
            return true;
        }

        private static string NameOf(Component item)
        {
            Type type = item.GetType();
            if (!Labels.TryGetValue(type, out var label))
                Labels[type] = label = ObjectNames.NicifyVariableName(type.Name);
            return label;
        }

        internal static int Collect(GameObject obj, HierarchyOptions options)
        {
            count = 0;
            missing = false;
            obj.GetComponents(Attached);
            foreach (var component in Attached)
            {
                if (component == null)
                {
                    missing = options.missingScripts;
                    continue;
                }
                Type type = component.GetType();
                if ((options.hideTransform && component is Transform) || !options.visibility.Allows(type))
                    continue;
                int slot = count;
                if (options.mergeSameComponents)
                {
                    for (int i = 0; i < count; i++)
                        if (Slots[i].type == type)
                        {
                            slot = i;
                            break;
                        }
                }
                if (slot == count)
                {
                    if (Slots.Count == count)
                        Slots.Add(new Group());
                    Group fresh = Slots[count++];
                    fresh.items.Clear();
                    fresh.type = type;
                    fresh.first = null;
                    fresh.image = Icon(component);
                    fresh.hint.tooltip = NameOf(component);
                }
                Group group = Slots[slot];
                group.items.Add(component);
                if (group.first == null && EditorUtility.GetObjectEnabled(component) >= 0)
                    group.first = component;
            }
            return count;
        }

        private static string Describe(int start, int end)
        {
            Summary.Clear();
            for (int i = start; i < end; i++)
            {
                foreach (var item in Slots[i].items)
                {
                    if (Summary.Length > 0)
                        Summary.Append('\n');
                    Summary.Append(NameOf(item));
                }
            }
            return Summary.ToString();
        }

        private static int Visible(int available, int limit)
        {
            int slots = Mathf.Max(0, available - (missing ? 1 : 0));
            int visible = Mathf.Min(slots, limit > 0 ? Mathf.Min(count, limit) : count);
            while (visible > 0 && visible < count && visible + (count - visible > 9 ? 2 : 1) > slots)
                visible--;
            return visible;
        }

        internal static float Draw(GameObject obj, Rect space, HierarchyOptions options)
        {
            const int size = 16;
            int capacity = Mathf.FloorToInt(space.width / size);
            if (capacity < 1 || (Collect(obj, options) == 0 && !missing))
                return space.xMax;
            int shown = Visible(capacity, options.iconLimit);
            Event evt = Event.current;
            var rect = new Rect(space.xMax, space.center.y - 8, size, size);
            for (int i = 0; i < shown; i++)
            {
                rect.x -= size;
                Group group = Slots[i];
                if (evt.type == EventType.Repaint)
                {
                    bool dim = !obj.activeInHierarchy || (options.componentSwitch && group.first != null &&
                        EditorUtility.GetObjectEnabled(group.first) == 0);
                    if (group.image != null)
                        GUI.DrawTexture(rect, group.image, ScaleMode.ScaleToFit, true, 0,
                            new Color(1, 1, 1, dim ? 0.4f : 1f), 0, 0);
                    if (group.items.Count > 1)
                    {
                        EditorGUI.DrawRect(new Rect(rect.x + 4, rect.yMax - 1, 8, 1), Color.white);
                        if (rect.Contains(evt.mousePosition))
                            group.hint.tooltip = Describe(i, i + 1);
                    }
                    GUI.Label(rect, group.hint, GUIStyle.none);
                    EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
                }
                if (evt.type != EventType.MouseDown || !rect.Contains(evt.mousePosition) || evt.control || evt.command)
                    continue;
                if (evt.button == 1)
                {
                    if (!evt.shift && group.items.Count == 1 && ContextMenu != null)
                        ContextMenu(rect, group.items[0], 0);
                    else
                        HideMenu(group, options.visibility);
                }
                else if (evt.button == 0 && evt.alt && !evt.shift)
                    Choose(i, i + 1, rect);
                else if (evt.button == 0 && !evt.shift && options.componentSwitch && group.first != null)
                {
                    bool next = EditorUtility.GetObjectEnabled(group.first) == 0;
                    foreach (Component item in group.items)
                        Switch(item, next);
                }
                else
                    continue;
                evt.Use();
                return rect.x;
            }
            int remaining = capacity - shown - (missing ? 1 : 0);
            if (shown < count && remaining > 0)
            {
                int width = size * (count - shown > 9 && remaining > 1 ? 2 : 1);
                var extra = new Rect(rect.x - width, rect.y, width, size);
                if (evt.type == EventType.Repaint)
                {
                    int hidden = count - shown;
                    if (!Counts.TryGetValue(hidden, out string text))
                        Counts[hidden] = text = "+" + hidden;
                    More.text = text;
                    More.tooltip = extra.Contains(evt.mousePosition) ? Describe(shown, count) : "";
                    GUI.Label(extra, More, EditorStyles.centeredGreyMiniLabel);
                    EditorGUIUtility.AddCursorRect(extra, MouseCursor.Link);
                }
                if (evt.type == EventType.MouseDown && evt.button == 0 && extra.Contains(evt.mousePosition))
                {
                    Choose(shown, count, extra);
                    evt.Use();
                }
                rect.x -= width;
            }
            if (missing && evt.type == EventType.Repaint)
            {
                rect.x -= size;
                Missing.image = Icon(null);
                Missing.tooltip = Text("Missing Script");
                GUI.Label(rect, Missing, GUIStyle.none);
            }
            return rect.x;
        }

        private static void HideMenu(Group group, ComponentPolicy policy)
        {
            var menu = new GenericMenu();
            var present = new HashSet<Type>();
            foreach (Component component in group.items)
            {
                Type type = component.GetType();
                if (!present.Add(type))
                    continue;
                string label = Text("Hide Component Type") + "  " + type.Name;
                menu.AddItem(new GUIContent(label), false, () =>
                {
                    Undo.RecordObject(HierarchyPreferences.instance, Text("Hide Component Type"));
                    policy.Set(ComponentPolicy.Key(type), false);
                    HierarchyPreferences.instance.Persist();
                });
            }
            menu.ShowAsContext();
        }

        private static void Choose(int first, int end, Rect rect)
        {
            Vector2 anchor = ComponentInspectorWindow.GetAnchor(rect);
            var menu = new GenericMenu();
            int index = 0;
            for (int i = first; i < end; i++)
            {
                foreach (var c in Slots[i].items)
                {
                    if (c == null)
                        continue;
                    if (first + 1 == end && Slots[i].items.Count == 1)
                    {
                        ComponentInspectorWindow.Open(c, anchor);
                        return;
                    }
                    string label = (++index) + "   " + ObjectNames.GetInspectorTitle(c).Replace('/', '／');
                    menu.AddItem(new GUIContent(label), false, () =>
                    {
                        if (c != null)
                            ComponentInspectorWindow.Open(c, anchor);
                    });
                }
            }
            if (index != 0)
                menu.ShowAsContext();
        }
    }
}
