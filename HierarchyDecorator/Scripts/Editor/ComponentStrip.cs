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
        private static int count;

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
            Type type = c.GetType();
            if (Artwork.TryGetValue(type, out var icon) && icon != null)
                return icon;
            icon = VrcComponentIcons.GetIcon(type);
            if (icon == null && c is MonoBehaviour script)
                icon = ModularAvatarComponentIcons.GetIcon(type, MonoScript.FromMonoBehaviour(script));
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

        internal static int Collect(GameObject obj, HierarchyOptions options)
        {
            count = 0;
            obj.GetComponents(Attached);
            foreach (var component in Attached)
            {
                if (component == null && !options.missingScripts)
                    continue;
                if (component != null && ((!options.showTransform && component is Transform) ||
                    (component.hideFlags & HideFlags.HideInInspector) != 0))
                    continue;
                var type = component == null ? null : component.GetType();
                if (type != null && options.hiddenTypes.Contains(type.FullName))
                    continue;
                int i = 0;
                if (options.stackComponents)
                {
                    while (i < count && Slots[i].type != type)
                        i++;
                }
                else
                    i = count;
                if (i == count)
                {
                    if (Slots.Count <= i)
                        Slots.Add(new Group());
                    var fresh = Slots[count++];
                    fresh.items.Clear();
                    fresh.type = type;
                    fresh.first = null;
                    fresh.image = Icon(component);
                    if (type == null)
                        fresh.hint.tooltip = Text("Missing Script");
                    else
                    {
                        if (!Labels.TryGetValue(type, out var name))
                            Labels[type] = name = ObjectNames.NicifyVariableName(type.Name);
                        fresh.hint.tooltip = name;
                    }
                }
                Group group = Slots[i];
                group.items.Add(component);
                if (group.first == null && component != null && EditorUtility.GetObjectEnabled(component) >= 0)
                    group.first = component;
            }
            return count;
        }

        internal static void Draw(GameObject obj, Rect space, HierarchyOptions options)
        {
            int capacity = Mathf.FloorToInt(space.width / 17f);
            if (capacity < 1 || Collect(obj, options) == 0)
                return;
            int shown = options.iconLimit > 0 ? Mathf.Min(count, options.iconLimit) : count;
            if (count > capacity || shown < count && shown >= capacity)
                shown = Mathf.Min(shown, Mathf.Max(0, capacity - 1));
            if (shown < count)
            {
                if (space.width - shown * 17 < 25 && shown > 0)
                    shown--;
                float width = Mathf.Min(25, space.width);
                Rect extra = new Rect(space.xMax - width, space.y, width, space.height);
                Summary.Clear();
                for (int i = shown; i < count; i++)
                {
                    if (i > shown) Summary.Append('\n');
                    Summary.Append(Slots[i].hint.tooltip);
                }
                More.text = "+" + (count - shown);
                More.tooltip = Summary.ToString();
                if (GUI.Button(extra, More, EditorStyles.centeredGreyMiniLabel))
                    Choose(shown, count, extra);
                space.xMax -= width;
            }
            for (int i = 0; i < shown; i++)
            {
                var rect = new Rect(space.xMax - 17 * (shown - i), space.center.y - 8, 16, 16);
                var group = Slots[i];
                Event evt = Event.current;
                if (evt.type == EventType.Repaint)
                {
                    bool dim = !obj.activeInHierarchy || (group.first != null && EditorUtility.GetObjectEnabled(group.first) == 0);
                    if (group.image != null)
                        GUI.DrawTexture(rect, group.image, ScaleMode.ScaleToFit, true, 0,
                            new Color(1, 1, 1, dim ? 0.4f : 1f), 0, 0);
                    if (group.items.Count > 1)
                        EditorGUI.DrawRect(new Rect(rect.x + 4, rect.yMax - 1, 8, 1), Color.white);
                    GUI.Label(rect, group.hint, GUIStyle.none);
                    if (group.type != null)
                        EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
                }
                if (evt.type != EventType.MouseDown || !rect.Contains(evt.mousePosition) || group.type == null ||
                    evt.shift || evt.control || evt.command)
                    continue;
                if (evt.button == 1)
                {
                    var menu = new GenericMenu();
                    string type = group.type.FullName;
                    menu.AddItem(Content("Hide Component Type"), false, () =>
                    {
                        if (!options.hiddenTypes.Contains(type))
                            options.hiddenTypes.Add(type);
                        HierarchyPreferences.instance.Persist();
                    });
                    menu.ShowAsContext();
                }
                else if (evt.button == 0 && evt.alt)
                    Choose(i, i + 1, rect);
                else if (evt.button == 0 && options.componentSwitch && group.first != null)
                {
                    bool next = EditorUtility.GetObjectEnabled(group.first) == 0;
                    foreach (Component item in group.items)
                        Switch(item, next);
                }
                else
                    continue;
                evt.Use();
                return;
            }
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
                    string label = (++index) + "   " + ObjectNames.GetInspectorTitle(c);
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
