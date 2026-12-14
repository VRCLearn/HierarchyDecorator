// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal sealed class HeadingPanel
    {
        private ReorderableList list;

        private void Bind(List<Heading> headings)
        {
            if (list != null && ReferenceEquals(list.list, headings))
                return;
            list = new ReorderableList(headings, typeof(Heading), true, false, true, true)
            {
                headerHeight = 3,
                elementHeight = 24,
                index = 0,
                drawElementCallback = (rect, index, active, focused) =>
                {
                    var entry = headings[index];
                    entry.enabled = EditorGUI.Toggle(new Rect(rect.x, rect.y + 3, 16, 18), entry.enabled);
                    if (Event.current.type != EventType.Repaint)
                        return;
                    var preview = new Rect(rect.x + 20, rect.y + 2, rect.width - 20, 19);
                    if (entry.enabled)
                        EditorGUI.DrawRect(preview, entry.Background);
                    string label = entry.title;
                    if (!entry.divider)
                        label = entry.Format(label);
                    if (entry.enabled)
                        entry.Lettering.Draw(preview, new GUIContent(label, entry.pattern), false, false, false, false);
                    else
                        GUI.Label(preview, label, EditorStyles.centeredGreyMiniLabel);
                },
                onAddCallback = control =>
                {
                    headings.Add(new Heading { title = Text("New Style") });
                    control.index = headings.Count - 1;
                    GUI.changed = true;
                },
                onRemoveCallback = control =>
                {
                    headings.RemoveAt(control.index);
                    control.index = Mathf.Min(control.index, headings.Count - 1);
                    GUI.changed = true;
                },
                onReorderCallback = _ => GUI.changed = true
            };
        }

        internal void Draw(DecoratorPanel panel, HierarchyTheme theme)
        {
            panel.Tip("Drag to reorder. The first matching style wins.");
            Bind(theme.headings);
            list.DoList(DecoratorPanel.Row(list.GetHeight()));
            if (list.index < 0 || list.index >= theme.headings.Count)
                return;

            var rule = theme.headings[list.index];
            rule.title = EditorGUI.TextField(panel.Input("Style Name"), rule.title);
            panel.Toggle("Regular Expression", ref rule.regularExpression);
            rule.pattern = EditorGUI.TextField(panel.Input(rule.regularExpression ? "Expression" : "Prefix"), rule.pattern);
            if (rule.regularExpression)
                panel.Tip("Match from the start. Captured groups form the displayed text.");
            else
                panel.Toggle("Require Space After Prefix", ref rule.requireSpace);
            if (rule.Problem != null)
                EditorGUILayout.HelpBox(Text(rule.Problem), MessageType.Warning);
            panel.Toggle("Divider Only", ref rule.divider);
            if (!rule.divider)
            {
                var fontRect = panel.Input("Font");
                var caption = rule.font != null ? new GUIContent(rule.font.name, AssetDatabase.GetAssetPath(rule.font))
                    : Content("Default", "Font");
                rule.font = DecoratorPanel.PickAsset(fontRect, rule.font, caption);
                var evt = Event.current;
                if ((evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform) &&
                    fontRect.Contains(evt.mousePosition) && DragAndDrop.objectReferences.Length == 1 &&
                    DragAndDrop.objectReferences[0] is Font font && EditorUtility.IsPersistent(font))
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Link;
                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();
                        rule.font = font;
                        GUI.changed = true;
                    }
                    evt.Use();
                }
                rule.size = Mathf.Clamp(EditorGUI.IntField(panel.Input("Font Size"), rule.size), 1, 128);
                rule.weight = (FontStyle)EditorGUI.Popup(panel.Input("Font Style"), (int)rule.weight,
                    EnumLabels(new[] { "Normal", "Bold", "Italic", "Bold Italic" }));
                rule.anchor = (TextAnchor)EditorGUI.Popup(panel.Input("Alignment"), (int)rule.anchor,
                    EnumLabels(new[] { "Top Left", "Top Center", "Top Right", "Middle Left", "Middle Center",
                        "Middle Right", "Bottom Left", "Bottom Center", "Bottom Right" }));
                rule.casing = (LetterCase)EditorGUI.Popup(panel.Input("Letter Case"), (int)rule.casing,
                    EnumLabels(new[] { "Original", "Uppercase", "Lowercase" }));
                rule.inkLight = EditorGUI.ColorField(panel.Input("Light Text"), rule.inkLight);
                rule.inkDark = EditorGUI.ColorField(panel.Input("Dark Text"), rule.inkDark);
            }
            rule.paperLight = EditorGUI.ColorField(panel.Input("Light Background"), rule.paperLight);
            rule.paperDark = EditorGUI.ColorField(panel.Input("Dark Background"), rule.paperDark);
        }
    }
}
