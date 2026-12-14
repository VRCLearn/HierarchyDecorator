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
        private bool compact;
        private GUIStyle title;
        private GUIStyle tab;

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
            if (title == null)
            {
                title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 15, alignment = TextAnchor.MiddleLeft };
                tab = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
            }
            // Layout receives a placeholder rect. Keep the same number of controls on every IMGUI pass.
            Rect header = Row(compact ? 63 : 42);
            if (Event.current.type == EventType.Repaint && compact != (header.width < 355))
            {
                compact = header.width < 355;
                EditorWindow.focusedWindow?.Repaint();
            }
            EditorGUI.DrawRect(new Rect(header.x, header.y + 12, 4, 18), accent);
            GUI.Label(new Rect(header.x + 11, header.y, header.width - (compact ? 11 : 171), 42), product, title);
            Rect tools = compact ? new Rect(header.x, header.y + 38, header.width, 18)
                : new Rect(header.xMax - 157, header.y + 12, 157, 18);
            var locale = new Rect(tools.x, tools.y, tools.width - 62, 18);
            SettingsLocalization.Language = (SettingsLanguage)EditorGUI.Popup(locale, (int)SettingsLocalization.Language,
                SettingsLocalization.LanguageNames);
            if (GUI.Button(new Rect(tools.xMax - 57, tools.y, 27, 18),
                SettingsLocalization.Content("↺", "Restore Default Settings"), EditorStyles.miniButton))
            {
                restore();
                GUIUtility.ExitGUI();
            }
            if (GUI.Button(new Rect(tools.xMax - 27, tools.y, 27, 18),
                new GUIContent("↗", SettingsLocalization.Text("GitHub Repository")), EditorStyles.miniButton))
                Application.OpenURL("https://github.com/VRCLearn/" + product);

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

        internal void Toggle(string label, ref bool value)
        {
            Rect r = Row(22);
            var text = SettingsLocalization.Content(label);
            var check = new Rect(r.xMax - 16, r.y + 2, 16, 18);
            GUI.Label(new Rect(r.x, r.y + 2, Mathf.Max(0, r.width - 20), 18), text);
            value = EditorGUI.Toggle(check, value);
            if (GUI.enabled && Event.current.type == EventType.MouseDown && Event.current.button == 0 &&
                r.Contains(Event.current.mousePosition) && !check.Contains(Event.current.mousePosition))
            {
                value = !value;
                GUI.changed = true;
                Event.current.Use();
            }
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

        internal void Guides(ref bool enabled, ref Color color, ref TreeLineStyle branch,
            ref TreeLineStyle ancestor, ref bool horizontal)
        {
            Toggle("Hierarchy Lines", ref enabled);
            using (new EditorGUI.DisabledScope(!enabled))
            {
                var options = SettingsLocalization.EnumLabels(new[] { "Solid", "Dashed", "Dotted" });
                color = EditorGUI.ColorField(Input("Line Color"), color);
                branch = (TreeLineStyle)EditorGUI.Popup(Input("Direct Branches"), (int)branch, options);
                ancestor = (TreeLineStyle)EditorGUI.Popup(Input("Ancestor Lines"), (int)ancestor, options);
                Toggle("Horizontal Lines", ref horizontal);
            }
        }

        internal Rect Input(string label)
        {
            Rect r = Row(23);
            float width = Mathf.Min(132f, r.width * 0.46f);
            r.y += 2;
            r.height = 18;
            GUI.Label(new Rect(r.x, r.y, r.width - width - 4, 18), SettingsLocalization.Content(label));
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

        internal static Rect Row(float height)
        {
            Rect r = EditorGUILayout.GetControlRect(false, height, GUIStyle.none);
            r.xMin += 10;
            r.xMax = Mathf.Max(r.xMin + 1, r.xMax - 10);
            return r;
        }
    }
}
