// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class HierarchyDecoratorPreferences
    {
        private const string Name = "HierarchyDecorator";
        private const string Root = "Tools/UnityDecorator/" + Name + "/";
        private const string Path = "UnityDecorator/" + Name;
        // Unity can take the parent priority from any child. Keep three consecutive
        // slots per tool in a high range so independently installed tools stay ordered.
        private const int Order = 100003;
        private static readonly DecoratorPanel Panel = new DecoratorPanel(Name,
            UnityDecoratorHome.Hierarchy, "General", "Visual", "Components");

        private static readonly HeadingPanel Headings = new HeadingPanel();
        private static readonly ComponentBrowser Browser = new ComponentBrowser();
        private static readonly List<IHierarchySettingsPage> Extensions = new List<IHierarchySettingsPage>();
        private static Vector2[] scroll;

        private static void Discover()
        {
            foreach (var type in TypeCache.GetTypesDerivedFrom<IHierarchySettingsPage>())
            {
                if (type.IsAbstract || type.ContainsGenericParameters || type.GetConstructor(Type.EmptyTypes) == null)
                    continue;
                try
                {
                    var page = (IHierarchySettingsPage)Activator.CreateInstance(type);
                    if (!string.IsNullOrWhiteSpace(page.Title))
                        Extensions.Add(page);
                }
                catch (Exception error)
                {
                    Debug.LogException(error);
                }
            }
            Extensions.Sort((a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order)
                : string.CompareOrdinal(a.GetType().FullName, b.GetType().FullName));
            var names = new List<string> { "General", "Visual", "Components" };
            foreach (var extension in Extensions)
                names.Add(extension.Title);
            Panel.SetPages(names.ToArray());
            scroll = new Vector2[names.Count];
        }

        [MenuItem(Root + "Settings", false, Order)]
        private static void Open() => SettingsService.OpenUserPreferences(Path);

        [SettingsProvider]
        internal static SettingsProvider Provider() => new SettingsProvider(Path, SettingsScope.User)
        {
            guiHandler = _ => Render(),
            keywords = new HashSet<string> { Name, "Bookmarks", "Hierarchy", "Components", "Navigation", "Tags", "Layers", "Styles", "Scripts" }
        };

        internal static void Render()
        {
            var prefs = HierarchyPreferences.instance;
            var o = prefs.options;
            if (scroll == null)
                Discover();
            int page = Panel.Begin(Restore);
            using (var content = new EditorGUILayout.ScrollViewScope(scroll[page]))
            {
                scroll[page] = content.scrollPosition;
                if (page >= 3)
                    Extensions[page - 3].Draw();
                else
                {
                    switch (Event.current.type)
                    {
                        case EventType.MouseDown:
                        case EventType.MouseDrag:
                        case EventType.MouseUp:
                        case EventType.KeyDown:
                        case EventType.ExecuteCommand:
                        case EventType.DragPerform:
                            Undo.RecordObject(prefs, Name);
                            break;
                    }
                    EditorGUI.BeginChangeCheck();
                    switch (page)
                    {
                        case 0: General(o); break;
                        case 1: Visual(o); break;
                        case 2: Components(o); break;
                    }
                    if (EditorGUI.EndChangeCheck())
                        prefs.Persist();
                }
                GUILayout.Space(12);
            }
        }

        private static void General(HierarchyOptions o)
        {
            Panel.Section("Navigation");
            Panel.Toggle("Object Bookmarks", ref o.navigation);
            using (new EditorGUI.DisabledScope(!o.navigation))
                Panel.Toggle("Show Bookmark Names", ref o.showBookmarkNames);
            Panel.Toggle("Collapse Button", ref o.collapse);
            Panel.Toggle("Scene Selector", ref o.scenes);
            Panel.Tip("Drag objects to bookmark them. Drag to reorder, middle-click to remove. Click a scene name to switch scenes.");
            Panel.Section("Active State");
            Panel.Toggle("Active Toggles", ref o.active);
            using (new EditorGUI.DisabledScope(!o.active))
            {
                Panel.Toggle("Show Only on Hover", ref o.activeOnHover);
                Panel.Toggle("Use Dots", ref o.dot);
                Panel.Toggle("Swipe to Toggle", ref o.swipe);
                using (new EditorGUI.DisabledScope(!o.swipe))
                {
                    Panel.Toggle("Match Initial State", ref o.sameState);
                    Panel.Toggle("Selection Only", ref o.selectionOnly);
                    o.depth = (SwipeDepth)EditorGUI.Popup(Panel.Input("Swipe Depth"), (int)o.depth,
                        EnumLabels(new[] { "All", "Same Depth", "Same or Deeper", "Same or Shallower" }));
                }
            }
            Panel.Tip("Shift-click a selected object to toggle the selection. Selection Only limits swipes when multiple objects are selected.");
            Panel.Section("Object Details");
            Panel.Toggle("Tags", ref o.tags);
            if (o.tags)
            {
                Panel.Toggle("Hide Untagged", ref o.hideUntagged);
                Ink("Tag Color", o.tagColor);
            }
            Panel.Toggle("Layers", ref o.layers);
            if (o.layers)
            {
                Panel.Toggle("Apply Layer to Children", ref o.childLayers);
                if (o.childLayers)
                    Panel.Toggle("Include All Descendants", ref o.includeDescendants);
                Ink("Layer Color", o.layerColor);
            }
            if (o.layers && o.tags)
                o.layout = (DetailLayout)EditorGUI.Popup(Panel.Input("Layout"), (int)o.layout,
                    EnumLabels(new[] { "Tag Left", "Layer Left", "Tag Above", "Layer Above" }));
            Panel.Section("Hierarchy");
            Panel.Guides(ref o.lines, ref o.lineColor, ref o.dashedAncestors, ref o.horizontal);
            Panel.Section("Shortcuts");
            Panel.Toggle("Hover Shortcuts", ref o.shortcuts);
            using (new EditorGUI.DisabledScope(!o.shortcuts))
            {
                Panel.Shortcut("Toggle Active State", "A");
                Panel.Shortcut("Focus Object", "F");
                Panel.Shortcut("Set Default Parent", "D");
                Panel.Shortcut("Clear Default Parent", "Shift + D");
                Panel.Shortcut("Expand or Collapse", "E");
                Panel.Shortcut("Isolate Branch", "Shift + E");
                Panel.Shortcut("Collapse All Branches", Application.platform == RuntimePlatform.OSXEditor ? "Cmd + Shift + E" : "Ctrl + Shift + E");
                Panel.Toggle("Delete with Confirmation", ref o.deleteShortcut, "X");
            }
        }

        private static void Ink(string title, LabelColor label)
        {
            label.mode = (LabelInk)EditorGUI.Popup(Panel.Input(title), (int)label.mode,
                EnumLabels(new[] { "Default", "Solid Color", "By Name" }));
            if (label.mode == LabelInk.Custom)
                label.color = EditorGUI.ColorField(Panel.Input("Solid Color"), label.color);
            if (label.mode != LabelInk.ByName)
                return;
            label.hue = EditorGUI.Slider(Panel.Input("Hue"), label.hue, 0, 1);
            label.saturation = EditorGUI.Slider(Panel.Input("Saturation"), label.saturation, 0, 1);
            label.value = EditorGUI.Slider(Panel.Input("Brightness"), label.value, 0, 2);
        }

        private static void Visual(HierarchyOptions o)
        {
            var theme = o.theme;
            Panel.Section("Object Decorations");
            Panel.Toggle("Colors and Icons", ref o.decorations, Text("Alt + Click"));
            if (o.decorations)
                Panel.Tip("Alt-click a row. Colors are personal. Hold Alt to include children. Icons change the object itself.");
            Panel.Toggle("Minimal Mode", ref o.minimal);
            Panel.Tip("Minimal mode shows details on hovered or selected rows.");
            Panel.Section("Background");
            Panel.Toggle("Alternating Rows", ref o.alternate);
            if (o.alternate)
            {
                theme.lightEven = EditorGUI.ColorField(Panel.Input("Light Even Rows"), theme.lightEven);
                theme.lightOdd = EditorGUI.ColorField(Panel.Input("Light Odd Rows"), theme.lightOdd);
                theme.darkEven = EditorGUI.ColorField(Panel.Input("Dark Even Rows"), theme.darkEven);
                theme.darkOdd = EditorGUI.ColorField(Panel.Input("Dark Odd Rows"), theme.darkOdd);
            }
            Panel.Toggle("Scene Highlight", ref theme.sceneHighlight);
            if (theme.sceneHighlight)
            {
                theme.sceneColor = EditorGUI.ColorField(Panel.Input("Highlight Color"), theme.sceneColor);
                theme.sceneThickness = EditorGUI.IntSlider(Panel.Input("Thickness"), theme.sceneThickness, 1, 16);
            }
            Panel.Section("Heading Styles");
            Panel.Toggle("Automatic Headings", ref o.headers);
            if (o.headers)
            {
                Panel.Toggle("Tags on Headings", ref theme.showTags);
                Panel.Toggle("Layers on Headings", ref theme.showLayers);
                Panel.Toggle("Component Icons on Headings", ref theme.showIcons);
                Headings.Draw(Panel, theme);
            }
            Panel.Section("Palette");
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(10);
                if (GUILayout.Button(Text("Import Palette"), EditorStyles.miniButton))
                    PaletteExchange.Load();
                if (GUILayout.Button(Text("Export Palette"), EditorStyles.miniButton))
                    PaletteExchange.Save();
                GUILayout.Space(10);
            }
        }

        private static void Components(HierarchyOptions o)
        {
            Panel.Section("Component Icons");
            Panel.Toggle("Show Component Icons", ref o.components);
            using (new EditorGUI.DisabledScope(!o.components))
            {
                Panel.Toggle("Enable Icon Packs", ref o.useComponentIconOverrides);
                Panel.Toggle("Click to Toggle", ref o.componentSwitch);
                Panel.Toggle("Allow Multiple Windows per Component", ref o.allowMultipleWindows);
                using (new EditorGUI.DisabledScope(!o.allowMultipleWindows))
                    o.windowsPerComponent = Mathf.Max(2, EditorGUI.DelayedIntField(
                        Panel.Input("Windows per Component",
                            "Each tool counts windows separately for each component instance. At the limit, an existing window gets focus."),
                        o.windowsPerComponent));
                Panel.Toggle("Hide Transform", ref o.hideTransform);
                Panel.Toggle("Merge Same Components", ref o.mergeSameComponents);
                Panel.Toggle("Missing Script Warning", ref o.missingScripts);
                o.iconLimit = Mathf.Max(0, EditorGUI.IntField(Panel.Input("Icon Limit"), o.iconLimit));
                Panel.Tip("Zero means unlimited. Alt-click to inspect, right-click for the component menu, Shift-right-click to hide a type.");
                Browser.Draw(Panel, o.visibility);
            }
        }

        [MenuItem(Root + "Restore Default Settings…", false, Order + 2)]
        private static void Restore()
        {
            if (EditorUtility.DisplayDialog(Text("Restore Default Settings"),
                    string.Format(Text("Restore the default settings for {0}? Your data, language and other tools’ settings will be kept."), Name),
                    Text("Restore"), Text("Cancel")))
                HierarchyPreferences.instance.RestoreDefaults();
        }

        private const string Locale = Root + "Language/";
        [MenuItem(Locale + "Auto", false, Order + 1)]
        private static void Auto() => Language = SettingsLanguage.Auto;
        [MenuItem(Locale + "English", false, Order + 1)]
        private static void English() => Language = SettingsLanguage.English;
        [MenuItem(Locale + "日本語", false, Order + 1)]
        private static void Japanese() => Language = SettingsLanguage.Japanese;
        [MenuItem(Locale + "한국어", false, Order + 1)]
        private static void Korean() => Language = SettingsLanguage.Korean;
        [MenuItem(Locale + "繁體中文", false, Order + 1)]
        private static void Traditional() => Language = SettingsLanguage.TraditionalChinese;
        [MenuItem(Locale + "简体中文", false, Order + 1)]
        private static void Simplified() => Language = SettingsLanguage.SimplifiedChinese;

        [MenuItem(Locale + "Auto", true)]
        [MenuItem(Locale + "English", true)]
        [MenuItem(Locale + "日本語", true)]
        [MenuItem(Locale + "한국어", true)]
        [MenuItem(Locale + "繁體中文", true)]
        [MenuItem(Locale + "简体中文", true)]
        private static bool CheckLanguage()
        {
            for (int i = 0; i < LanguageNames.Length; ++i)
                Menu.SetChecked(Locale + LanguageNames[i], i == (int)Language);
            return true;
        }
    }
}
