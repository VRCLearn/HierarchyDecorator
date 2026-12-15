// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal sealed class ComponentBrowser
    {
        private const int RowHeight = 19;
        private const int BrowserHeight = 15 * RowHeight + 34;
        private const int Excluded = 1;
        private const int Custom = 2;
        private static readonly string[] Sections =
            { "All", "Excluded", "Scripts", "General", "2D", "Animation", "Audio", "Mesh", "Physics", "Network", "UI" };
        private static readonly string[] Choices = { "Default", "Show", "Exclude" };
        private static readonly string[] Batch = { "Reset All", "Show All", "Exclude All" };

        private sealed class Entry
        {
            internal Type type;
            internal string key;
            internal int section;
            internal GUIContent label;
            internal Texture icon;
            internal bool useOverrides;
        }

        private readonly List<Entry> catalog = new List<Entry>();
        private readonly Dictionary<string, Entry> lookup = new Dictionary<string, Entry>();
        private readonly List<Entry> results = new List<Entry>();
        private Vector2 scroll;
        private string search = "";
        private int section;
        private SearchField searchField;
        private GUIStyle centered;
        private Vector2 categories;
        private bool revealGroup;

        private static int Section(Type type)
        {
            if (!ComponentPolicy.BuiltIn(type))
                return Custom;
            string name = type.Name;
            if (name.Contains("2D")) return 4;
            if (name.Contains("Anim") || name.Contains("Constraint")) return 5;
            if (name.Contains("Audio")) return 6;
            if (name.Contains("Mesh") || name.Contains("Renderer")) return 7;
            if (name.Contains("Collider") || name.Contains("Joint") || name.Contains("Rigidbody")) return 8;
            if (name.Contains("Network")) return 9;
            if (name.Contains("Canvas") || type.Namespace == "UnityEngine.UI" ||
                type.Namespace == "UnityEngine.EventSystems") return 10;
            return 3;
        }

        private void Discover()
        {
            if (catalog.Count > 0)
                return;
            foreach (Type type in TypeCache.GetTypesDerivedFrom<Component>())
            {
                if (type.IsAbstract || type.ContainsGenericParameters || type.FullName == null)
                    continue;
                var entry = new Entry { type = type, key = ComponentPolicy.Key(type), section = Section(type) };
                entry.label = new GUIContent(type.Name, entry.key);
                catalog.Add(entry);
                lookup[entry.key] = entry;
            }
            catalog.Sort((a, b) =>
            {
                int compare = string.Compare(a.type.Name, b.type.Name, StringComparison.OrdinalIgnoreCase);
                return compare != 0 ? compare : string.CompareOrdinal(a.key, b.key);
            });
        }

        private void Filter(ComponentPolicy policy, ScriptSet group)
        {
            results.Clear();
            bool Matches(Entry e) => e.key.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
            if (group != null || section == Excluded)
            {
                foreach (string key in group != null ? group.members : policy.blocked)
                {
                    if (!lookup.TryGetValue(key, out Entry entry))
                    {
                        string name = key.Split(',')[0];
                        entry = new Entry { key = key, label = new GUIContent(name, key) };
                    }
                    if (Matches(entry))
                        results.Add(entry);
                }
                return;
            }
            foreach (Entry entry in catalog)
                if ((section == 0 || section == entry.section) && Matches(entry))
                    results.Add(entry);
        }

        internal void Draw(DecoratorPanel panel, ComponentPolicy policy)
        {
            Discover();
            if (centered == null)
                centered = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
            panel.Section("Component Filters");
            Rect area = DecoratorPanel.Row(BrowserHeight);
            area.height = BrowserHeight;
            area.width = Mathf.Max(220, area.width);
            area.yMin += 4;
            GUI.Box(area, GUIContent.none, EditorStyles.helpBox);
            area = new Rect(area.x + 1, area.y + 1, area.width - 2, area.height - 2);
            float side = 86;
            foreach (var label in EnumLabels(Sections))
                side = Mathf.Max(side, Mathf.Ceil(EditorStyles.boldLabel.CalcSize(label).x) + 10 + ScrollbarWidth);
            side = Mathf.Min(side, Mathf.Floor(area.width * 0.42f));
            Sidebar(new Rect(area.x, area.y, side, area.height), policy, panel.Accent);
            area.xMin += side + 5;
            area.xMax -= 4;
            area.yMin += 4;
            area.yMax -= 3;
            ScriptSet group = section < Sections.Length ? null : policy.groups[section - Sections.Length];
            if (group == null || EditGroup(ref area, group, policy.groups))
            {
                Toolbar(ref area, policy, group);
                Grid(area, policy, group);
            }
            panel.Tip("Check to show, uncheck to exclude. Right-click for all rules.");
        }

        private static Rect Line(ref Rect area, float height = 18)
        {
            var line = new Rect(area.x, area.y, area.width, height);
            area.yMin += height + 3;
            return line;
        }

        private void Select(int index)
        {
            section = index;
            search = "";
            scroll = default;
            GUI.FocusControl(null);
        }

        private void Sidebar(Rect area, ComponentPolicy policy, Color accent)
        {
            EditorGUI.DrawRect(area, new Color(0, 0, 0, EditorGUIUtility.isProSkin ? 0.17f : 0.07f));
            var controls = new Rect(area.x + 6, area.y + 2, area.width - 9, 3 * RowHeight);
            GUI.Label(Line(ref controls, 16), Content("Show All",
                "Exclusions override Show All. With Show All off, only types set to Show appear."), EditorStyles.miniBoldLabel);
            EditorGUI.BeginChangeCheck();
            policy.unity = GUI.Toggle(Line(ref controls, 16), policy.unity,
                Content("Unity", "Show All Unity Components"), EditorStyles.toggle);
            policy.scripts = GUI.Toggle(Line(ref controls, 16), policy.scripts,
                Content("Scripts", "Show All Scripts"), EditorStyles.toggle);
            if (EditorGUI.EndChangeCheck())
                policy.Invalidate();
            EditorGUI.DrawRect(new Rect(area.x, controls.y, area.width, 1), new Color(0.5f, 0.5f, 0.5f, 0.24f));

            int count = Sections.Length + policy.groups.Count;
            if (section >= count)
                Select(0);
            var list = new Rect(area.x, controls.y + 2, area.width, area.yMax - controls.y - 26);
            bool changed = GUI.changed;
            var content = ScrollContent(list, count);
            if (revealGroup)
            {
                float y = section * RowHeight;
                categories.y = Mathf.Clamp(categories.y, y + RowHeight - list.height, y);
                revealGroup = false;
            }
            categories = GUI.BeginScrollView(list, categories, content);
            for (int i = 0; i < count; i++)
            {
                var cell = new Rect(0, i * RowHeight, content.width, RowHeight);
                bool selected = section == i;
                if (selected)
                {
                    Color fill = accent;
                    fill.a = 0.13f;
                    EditorGUI.DrawRect(cell, fill);
                    EditorGUI.DrawRect(new Rect(cell.x, cell.y, 2, cell.height), accent);
                }
                else if (cell.Contains(Event.current.mousePosition))
                    EditorGUI.DrawRect(cell, new Color(1, 1, 1, 0.06f));
                EditorGUIUtility.AddCursorRect(cell, MouseCursor.Link);
                if (GUI.Button(cell, GUIContent.none, GUIStyle.none) && !selected)
                    Select(i);
                cell.xMin += 7;
                GUIContent name;
                if (i < Sections.Length)
                    name = Content(Sections[i]);
                else
                {
                    string title = policy.groups[i - Sections.Length].title;
                    name = new GUIContent("•  " + title, title);
                }
                GUI.Label(cell, name, selected ? EditorStyles.boldLabel : EditorStyles.label);
            }
            GUI.EndScrollView();
            GUI.changed = changed;

            if (GUI.Button(new Rect(area.x + 4, area.yMax - 21, area.width - 8, 18),
                Content("Add Group"), EditorStyles.miniButton))
            {
                policy.groups.Add(new ScriptSet { title = Text("Scripts") + " " + (policy.groups.Count + 1) });
                Select(count);
                revealGroup = true;
                GUI.changed = true;
            }
        }

        private void Toolbar(ref Rect area, ComponentPolicy policy, ScriptSet group)
        {
            Rect searchBox = Line(ref area);
            bool stacked = searchBox.width < 330;
            Rect actions = stacked ? Line(ref area) : new Rect(searchBox.xMax - 207, searchBox.y, 207, searchBox.height);
            if (!stacked)
                searchBox.xMax = actions.x - 4;
            var count = new Rect(searchBox.xMax - 33, searchBox.y, 33, searchBox.height);
            searchBox.xMax = count.x - 3;
            bool changed = GUI.changed;
            if (searchField == null)
                searchField = new SearchField();
            string filter = searchField.OnGUI(searchBox, search);
            if (filter != search)
            {
                search = filter;
                scroll = default;
            }
            GUI.changed = changed;

            Filter(policy, group);
            GUI.Label(count, results.Count.ToString(), centered);
            using (new EditorGUI.DisabledScope(results.Count == 0))
            {
                var labels = EnumLabels(actions.width < 195 ? Choices : Batch);
                int action = GUI.Toolbar(actions, -1, labels, EditorStyles.miniButton);
                if (action < 0)
                    return;
                foreach (Entry entry in results)
                    policy.Set(entry.key, action == 0 ? (bool?)null : action == 1);
                GUI.changed = true;
                Filter(policy, group);
            }
        }

        private static float ScrollbarWidth => GUI.skin.verticalScrollbar.fixedWidth + GUI.skin.verticalScrollbar.margin.left;

        private static Rect ScrollContent(Rect viewport, int rows)
        {
            float height = rows * RowHeight;
            float width = viewport.width - (height > viewport.height ? ScrollbarWidth : 0);
            return new Rect(0, 0, width, height);
        }

        private void Grid(Rect area, ComponentPolicy policy, ScriptSet group)
        {
            if (results.Count == 0)
            {
                GUI.Label(area, Content("No components"), centered);
                return;
            }

            int columns = area.width >= 310 ? 2 : 1;
            int rows = (results.Count + columns - 1) / columns;
            var content = ScrollContent(area, rows);
            float width = Mathf.Floor(content.width / columns);
            bool changed = GUI.changed;
            scroll.y = Mathf.Clamp(scroll.y, 0, Mathf.Max(0, content.height - area.height));
            scroll = GUI.BeginScrollView(area, scroll, content);
            GUI.changed = changed;
            int first = Mathf.Max(0, Mathf.FloorToInt(scroll.y / RowHeight));
            int end = Mathf.Min(rows, Mathf.CeilToInt((scroll.y + area.height) / RowHeight));
            for (int column = 0; column < columns; column++)
            {
                for (int row = first; row < end; row++)
                {
                    int index = row + column * rows;
                    if (index >= results.Count)
                        break;
                    var cell = new Rect(column * width, row * RowHeight, width - 3, RowHeight);
                    DrawEntry(cell, results[index], policy, group);
                }
            }
            changed = GUI.changed;
            GUI.EndScrollView();
            GUI.changed = changed;
        }

        private static void DrawEntry(Rect cell, Entry entry, ComponentPolicy policy, ScriptSet group)
        {
            bool? rule = policy.Rule(entry.key);
            bool visible = entry.type == null ? rule == true : policy.Allows(entry.type);
            var e = Event.current;
            if (cell.Contains(e.mousePosition) && GUI.enabled)
            {
                EditorGUI.DrawRect(cell, new Color(1, 1, 1, 0.06f));
                if (e.type == EventType.ContextClick)
                {
                    RuleMenu(entry.key, rule).ShowAsContext();
                    e.Use();
                }
            }

            if (group != null)
            {
                if (GUI.Button(new Rect(cell.xMax - 18, cell.y, 18, 18),
                    Content("−", "Remove from Group"), EditorStyles.miniButton))
                {
                    group.members.Remove(entry.key);
                    GUI.changed = true;
                }
                cell.xMax -= 20;
            }
            if (GUI.Toggle(cell, visible, GUIContent.none, EditorStyles.toggle) != visible)
                policy.Set(entry.key, !visible);
            if (e.type != EventType.Repaint)
                return;
            if (entry.icon == null || entry.useOverrides != ComponentIconProviders.Enabled)
            {
                entry.useOverrides = ComponentIconProviders.Enabled;
                entry.icon = entry.type == null ? ComponentStrip.Icon(null) :
                    ComponentIconProviders.Get(entry.type) ?? EditorGUIUtility.ObjectContent(null, entry.type).image
                    ?? EditorGUIUtility.ObjectContent(null, typeof(MonoScript)).image;
            }
            var color = GUI.color;
            if (entry.type == null || !visible)
                GUI.color *= new Color(1, 1, 1, 0.62f);
            // Source textures can be much larger than one row. Measure the name separately.
            if (entry.icon != null)
                GUI.DrawTexture(new Rect(cell.x + 18, cell.y + 1, 16, 16), entry.icon, ScaleMode.ScaleToFit);
            cell.xMin += 35;
            var style = EditorStyles.label.CalcSize(entry.label).x > cell.width ? EditorStyles.miniLabel : EditorStyles.label;
            GUI.Label(cell, entry.label, style);
            GUI.color = color;
        }

        private static GenericMenu RuleMenu(string key, bool? rule)
        {
            var menu = new GenericMenu();
            for (int i = 0; i < Choices.Length; i++)
            {
                bool? target = i == 0 ? (bool?)null : i == 1;
                menu.AddItem(Content(Choices[i]), target == rule, () =>
                {
                    var prefs = HierarchyPreferences.instance;
                    Undo.RecordObject(prefs, Text("Component Filters"));
                    prefs.options.visibility.Set(key, target);
                    prefs.Persist();
                });
            }
            return menu;
        }

        private bool EditGroup(ref Rect area, ScriptSet group, List<ScriptSet> groups)
        {
            int index = section - Sections.Length;
            Rect row = Line(ref area);
            group.title = EditorGUI.TextField(new Rect(row.x, row.y, row.width - 78, 18), group.title);
            for (int delta = -1; delta <= 1; delta += 2)
            {
                int to = index + delta;
                using (new EditorGUI.DisabledScope(to < 0 || to >= groups.Count))
                {
                    if (GUI.Button(new Rect(row.xMax - (delta < 0 ? 74 : 49), row.y, 23, 18),
                        delta < 0 ? Content("↑", "Move Up") : Content("↓", "Move Down"), EditorStyles.miniButton))
                    {
                        groups[index] = groups[to];
                        groups[to] = group;
                        section += delta;
                        revealGroup = true;
                        GUI.changed = true;
                    }
                }
            }
            if (GUI.Button(new Rect(row.xMax - 24, row.y, 23, 18), Content("−", "Delete Group"), EditorStyles.miniButton))
            {
                groups.RemoveAt(index);
                Select(Custom);
                revealGroup = true;
                GUI.changed = true;
                return false;
            }

            var drop = Line(ref area, 28);
            GUI.Box(drop, GUIContent.none, EditorStyles.helpBox);
            GUI.Label(new Rect(drop.x, drop.y, drop.width - 32, drop.height),
                Content("Drop scripts here"), centered);
            var script = DecoratorPanel.PickAsset<MonoScript>(new Rect(drop.xMax - 27, drop.y + 5, 23, 18),
                null, Content("+", "Scripts"));
            if (script != null)
                group.Add(script);
            var e = Event.current;
            if (GUI.enabled && (e.type == EventType.DragUpdated || e.type == EventType.DragPerform) &&
                drop.Contains(e.mousePosition))
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                if (e.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();
                    foreach (var asset in DragAndDrop.objectReferences)
                        if (asset is MonoScript candidate && group.Add(candidate))
                            GUI.changed = true;
                }
                e.Use();
            }
            return true;
        }
    }
}
