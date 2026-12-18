// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    // Each package ships its own panel so it works without any other Decorator installed.
    internal sealed class DecoratorPanel
    {
        private readonly string product;
        private readonly Color accent;
        private string[] pages;
        private int page;
        private GUIStyle tabSource;
        private GUIStyle tab;
        private GUIStyle keyLabel;

        internal Color Accent => accent;

        internal DecoratorPanel(string product, Color accent, params string[] pages)
        {
            this.product = product;
            this.accent = accent;
            this.pages = pages;
        }

        internal void SetPages(string[] names)
        {
            pages = names;
            page = Mathf.Clamp(page, 0, names.Length - 1);
        }

        internal int Begin(Action restore)
        {
            UnityDecoratorHome.PackageHeader(product, accent, restore, "https://github.com/VRCLearn/" + product);
            if (tabSource != EditorStyles.label)
            {
                tabSource = EditorStyles.label;
                tab = new GUIStyle(tabSource) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
                keyLabel = null;
            }
            Rect strip = Row(28);
            EditorGUI.DrawRect(strip, new Color(0, 0, 0, EditorGUIUtility.isProSkin ? 0.17f : 0.07f));
            float width = strip.width / pages.Length;
            for (int i = 0; i < pages.Length; i++)
            {
                var cell = new Rect(strip.x + width * i, strip.y, width, strip.height);
                if (page == i)
                {
                    var fill = accent;
                    fill.a = 0.13f;
                    EditorGUI.DrawRect(cell, fill);
                    EditorGUI.DrawRect(new Rect(cell.x, cell.yMax - 2, width, 2), accent);
                }
                else if (cell.Contains(Event.current.mousePosition))
                    EditorGUI.DrawRect(cell, new Color(1, 1, 1, 0.06f));
                EditorGUIUtility.AddCursorRect(cell, MouseCursor.Link);
                if (GUI.Button(cell, SettingsLocalization.Content(pages[i]), tab) && page != i)
                {
                    GUI.FocusControl(null);
                    page = i;
                    GUIUtility.ExitGUI();
                }
            }
            return page;
        }

        internal void Section(string label)
        {
            Rect r = Row(32);
            r.y += 5;
            GUI.Label(r, SettingsLocalization.Content(label), EditorStyles.boldLabel);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 5, r.width, 1), new Color(0.5f, 0.5f, 0.5f, 0.24f));
        }

        internal void Toggle(string label, ref bool value, string shortcut = null)
        {
            Rect r = Row(22);
            var check = new Rect(r.xMax - 16, r.y + 2, 16, 18);
            Caption(r, label, shortcut, check.xMin - 9);
            value = EditorGUI.Toggle(check, value);
            if (GUI.enabled && Event.current.type == EventType.MouseDown && Event.current.button == 0 &&
                r.Contains(Event.current.mousePosition) && !check.Contains(Event.current.mousePosition))
            {
                value = !value;
                GUI.changed = true;
                Event.current.Use();
            }
        }

        private void Caption(Rect row, string label, string shortcut, float right)
        {
            var caption = new Rect(row.x, row.y + 2, Mathf.Max(0, row.width - 20), 18);
            if (shortcut != null)
            {
                keyLabel ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
                var key = new GUIContent(shortcut);
                float width = Mathf.Max(22, Mathf.Ceil(keyLabel.CalcSize(key).x) + 12);
                var badge = new Rect(right - width, row.y + 3, width, 16);
                caption.xMax = Mathf.Max(caption.xMin, badge.xMin - 4);
                EditorGUI.DrawRect(badge, EditorGUIUtility.isProSkin ? new Color(1, 1, 1, 0.08f) : new Color(0, 0, 0, 0.08f));
                GUI.Label(badge, key, keyLabel);
            }
            string text = SettingsLocalization.Text(label);
            GUI.Label(caption, new GUIContent(text, text));
        }


        internal void Shortcut(string label, string shortcut)
        {
            Rect r = Row(22);
            Caption(r, label, shortcut, r.xMax - 25);
        }

        internal void Tip(string message)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(10);
                GUILayout.Label(SettingsLocalization.Text(message), EditorStyles.wordWrappedMiniLabel);
                GUILayout.Space(10);
            }
        }

        internal void Guides(ref bool enabled, ref Color color, ref bool dashedAncestors, ref bool horizontal)
        {
            Toggle("Hierarchy Lines", ref enabled);
            using (new EditorGUI.DisabledScope(!enabled))
            {
                color = EditorGUI.ColorField(Input("Line Color"), color);
                Toggle("Dashed Ancestor Lines", ref dashedAncestors);
                Toggle("Horizontal Lines", ref horizontal);
            }
        }

        internal Rect Input(string label, string tooltip = null)
        {
            Rect r = Row(23);
            float width = Mathf.Min(132f, r.width * 0.46f);
            r.y += 2;
            r.height = 18;
            GUI.Label(new Rect(r.x, r.y, r.width - width - 4, 18), SettingsLocalization.Content(label, tooltip ?? label));
            r.xMin = r.xMax - width;
            return r;
        }

        // The editor's null ObjectField caption follows its own language. Use our
        // panel language for the button, and let Unity handle asset selection.
        internal static T PickAsset<T>(Rect rect, T value, GUIContent caption) where T : UnityEngine.Object
        {
            int id = GUIUtility.GetControlID(FocusType.Passive, rect);
            if (GUI.Button(rect, caption, EditorStyles.miniButton))
                EditorGUIUtility.ShowObjectPicker<T>(value, false, "", id);
            var evt = Event.current;
            if (evt.type == EventType.ExecuteCommand && evt.commandName == "ObjectSelectorClosed" &&
                EditorGUIUtility.GetObjectPickerControlID() == id)
            {
                var selected = EditorGUIUtility.GetObjectPickerObject() as T;
                GUI.changed |= selected != value;
                evt.Use();
                return selected;
            }
            return value;
        }

        internal static Rect Row(float height) => UnityDecoratorHome.Row(height);
    }
}
