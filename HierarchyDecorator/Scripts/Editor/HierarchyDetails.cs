// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal enum DetailLayout { TagLeft, LayerLeft, TagTop, LayerTop }
    internal enum LabelInk { Standard, Custom, ByName }

    [Serializable]
    internal sealed class LabelColor
    {
        public LabelInk mode;
        public Color color;
        public float hue;
        public float saturation = 0.5f;
        public float value = 2f;

        internal Color Resolve(string label)
        {
            if (mode == LabelInk.Standard)
                return EditorStyles.miniLabel.normal.textColor;
            if (mode == LabelInk.Custom)
                return color;

            // Stable across projects and domain reloads, independent of the runtime's string hash.
            uint key = 2166136261;
            foreach (char c in label)
                key = unchecked((key ^ c) * 16777619);
            return Color.HSVToRGB(Mathf.Repeat(hue + (key & 65535) / 65536f, 1), saturation, value, true);
        }
    }

    internal static class HierarchyDetails
    {
        private const float Width = 48;
        private static readonly GUIContent Caption = new GUIContent();
        private static GUIStyle full, half;

        // Capture the selection on opening the menu. Unity may change it while a menu is open.
        internal static GameObject[] Targets(GameObject clicked)
        {
            var selected = Selection.gameObjects;
            return selected.Length > 1 ? selected : new[] { clicked };
        }

        internal static void Assign(GameObject[] roots, string tag, int layer, bool children, bool descendants)
        {
            bool settingLayer = tag == null;
            if (settingLayer && (layer < 0 || layer > 31))
                return;
            var affected = new HashSet<GameObject>();
            foreach (GameObject root in roots)
            {
                if (!HierarchyActions.Editable(root))
                    continue;
                affected.Add(root);
                if (!settingLayer || !children)
                    continue;
                if (descendants)
                {
                    foreach (var node in root.GetComponentsInChildren<Transform>(true))
                        affected.Add(node.gameObject);
                }
                else
                {
                    for (int i = 0; i < root.transform.childCount; i++)
                        affected.Add(root.transform.GetChild(i).gameObject);
                }
            }

            string undo = Text(settingLayer ? "Layers" : "Tags");
            foreach (var obj in affected)
            {
                if (!HierarchyActions.Editable(obj) || (settingLayer ? obj.layer == layer : obj.tag == tag))
                    continue;
                Undo.RecordObject(obj, undo);
                if (settingLayer)
                    obj.layer = layer;
                else
                    obj.tag = tag;
                if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
            }
            EditorApplication.RepaintHierarchyWindow();
        }

        internal static float Draw(GameObject obj, Rect row, float left, float right, bool heading, HierarchyOptions options)
        {
            bool tags = options.tags && (!heading || options.theme.showTags);
            bool layers = options.layers && (!heading || options.theme.showLayers);
            float available = right - left;
            if ((!tags && !layers) || available < Width)
                return right;

            var cell = new Rect(right - Width, row.y, Width, row.height);
            if (tags && layers)
            {
                if (options.layout == DetailLayout.TagTop || options.layout == DetailLayout.LayerTop)
                {
                    bool tagOnTop = options.layout == DetailLayout.TagTop;
                    cell.height /= 2;
                    Control(obj, cell, tagOnTop, options, true);
                    cell.y += cell.height;
                    Control(obj, cell, !tagOnTop, options, true);
                }
                else
                {
                    bool rightIsTag = options.layout == DetailLayout.LayerLeft;
                    Control(obj, cell, rightIsTag, options, false);
                    if (available >= Width * 2)
                    {
                        cell.x -= Width;
                        Control(obj, cell, !rightIsTag, options, false);
                    }
                }
            }
            else
                Control(obj, cell, tags, options, false);

            return cell.x - 1;
        }

        private static GUIStyle MakeStyle(bool stacked) => new GUIStyle(EditorStyles.miniLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = stacked ? 8 : 10,
            clipping = TextClipping.Clip,
            padding = new RectOffset(1, 1, 0, 0),
            fixedHeight = 0
        };

        private static void Control(GameObject obj, Rect cell, bool tag, HierarchyOptions options, bool stacked)
        {
            Event e = Event.current;
            if (e.type != EventType.Repaint && (e.type != EventType.MouseDown || !cell.Contains(e.mousePosition)))
                return;
            string current = tag ? obj.tag : LayerMask.LayerToName(obj.layer);
            if (string.IsNullOrEmpty(current))
                current = obj.layer.ToString();

            if (e.type == EventType.Repaint)
            {
                EditorGUIUtility.AddCursorRect(cell, MouseCursor.Link);
                var style = stacked ? (half ??= MakeStyle(true)) : (full ??= MakeStyle(false));
                Color ink = (tag ? options.tagColor : options.layerColor).Resolve(current);
                if (!obj.activeInHierarchy)
                    ink.a *= 0.45f;
                style.normal.textColor = ink;
                Caption.text = tag && options.hideUntagged && current == "Untagged" ? string.Empty : current;
                Caption.tooltip = current;
                GUI.Label(cell, Caption, style);
                return;
            }

            if ((e.button != 0 && e.button != 1) || e.alt || !HierarchyActions.Editable(obj))
                return;
            var targets = Targets(obj);
            if (targets.Length == 1)
                Selection.activeGameObject = obj;
            var menu = new GenericMenu();
            foreach (string choice in tag ? InternalEditorUtility.tags : InternalEditorUtility.layers)
            {
                string pickedTag = tag ? choice : null;
                int pickedLayer = tag ? -1 : LayerMask.NameToLayer(choice);
                menu.AddItem(new GUIContent(choice), choice == current,
                    () => Assign(targets, pickedTag, pickedLayer, options.childLayers, options.includeDescendants));
            }
            e.Use();
            menu.DropDown(cell);
        }
    }
}
