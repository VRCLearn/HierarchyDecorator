// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using UnityEngine;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class HierarchyDecoratorPreferences
    {
        private const string Name = "HierarchyDecorator";
        private const string Root = "Tools/UnityDecorator/" + Name + "/";
        private const string Path = "Preferences/" + Name;
        // Unity may derive the parent priority from any child. Reserve 10–29 for
        // Hierarchy, 30–49 for Inspector, 50–69 for Project and 70–89 for Animation.
        private const int Order = 10;
        private static readonly DecoratorPanel Panel = new DecoratorPanel(Name,
            new Color32(90, 196, 163, 255), "General", "Visual", "Components");

        [MenuItem(Root + "Settings", false, Order)]
        private static void Open() => SettingsService.OpenUserPreferences(Path);

        [SettingsProvider]
        internal static SettingsProvider Provider() => new SettingsProvider(Path, SettingsScope.User)
        {
            guiHandler = _ => Render(),
            keywords = new System.Collections.Generic.HashSet<string> { Name, "Bookmarks", "Hierarchy", "Components", "Navigation" }
        };

        internal static void Render()
        {
            var prefs = HierarchyPreferences.instance;
            var o = prefs.options;
            int page = Panel.Begin();
            EditorGUI.BeginChangeCheck();
            switch (page)
            {
                case 0: General(o); break;
                case 1: Visual(o); break;
                case 2: Components(o); break;
            }
            if (EditorGUI.EndChangeCheck())
                prefs.Persist();
            Panel.End(Restore);
        }

        private static void General(HierarchyOptions o)
        {
            Panel.Section("Navigation");
            Panel.Toggle("Object Bookmarks", ref o.navigation);
            Panel.Toggle("Collapse Button", ref o.collapse);
            Panel.Toggle("Scene Selector", ref o.scenes);
            Panel.Tip("Drag objects onto the toolbar. Click a scene name to switch scenes.");
            Panel.Section("Active State");
            Panel.Toggle("Active Toggles", ref o.active);
            using (new EditorGUI.DisabledScope(!o.active))
            {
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
            Panel.Section("Shortcuts");
            Panel.Toggle("Hover Shortcuts", ref o.shortcuts);
            Panel.Tip("A active · F focus · D default parent · Shift+D clear · E expand · Shift+E isolate · Ctrl/Cmd+Shift+E collapse all");
            using (new EditorGUI.DisabledScope(!o.shortcuts))
                Panel.Toggle("X to Delete with Confirmation", ref o.deleteShortcut);
        }

        private static void Visual(HierarchyOptions o)
        {
            Panel.Section("Object Decorations");
            Panel.Toggle("Colors and Icons", ref o.decorations);
            Panel.Tip("Alt-click a row for styles. Hold Alt when choosing a color to include children.");
            Panel.Toggle("Heading Prefix", ref o.headers);
            using (new EditorGUI.DisabledScope(!o.headers))
            {
                o.prefix = EditorGUI.TextField(Panel.Input("Prefix"), o.prefix);
                o.headerColor = EditorGUI.ColorField(Panel.Input("Heading Color"), o.headerColor);
            }
            Panel.Section("Hierarchy");
            Panel.Guides(ref o.lines, ref o.lineColor, ref o.direct, ref o.ancestors, ref o.horizontal);
            Panel.Toggle("Alternating Rows", ref o.alternate);
            Panel.Toggle("Minimal Mode", ref o.minimal);
            Panel.Tip("Minimal mode shows details on hovered or selected rows.");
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
                Panel.Toggle("Click to Toggle", ref o.componentSwitch);
                Panel.Toggle("Show Transform", ref o.showTransform);
                Panel.Toggle("Stack by Type", ref o.stackComponents);
                Panel.Toggle("Missing Script Warning", ref o.missingScripts);
                o.iconLimit = Mathf.Clamp(EditorGUI.IntField(Panel.Input("Icon Limit"), o.iconLimit), 0, 99);
                Panel.Tip("Alt-click to inspect. Right-click to hide a type. Zero means no limit.");
                if (o.hiddenTypes.Count > 0)
                {
                    Panel.Section("Hidden Types");
                    for (int i = o.hiddenTypes.Count - 1; i >= 0; i--)
                        if (GUI.Button(Panel.Input(o.hiddenTypes[i].Substring(o.hiddenTypes[i].LastIndexOf('.') + 1)),
                            Text("Show"), EditorStyles.miniButton))
                        {
                            o.hiddenTypes.RemoveAt(i);
                            GUI.changed = true;
                        }
                }
            }
            Panel.Section("Object Details");
            Panel.Toggle("Tags", ref o.tags);
            Panel.Toggle("Layers", ref o.layers);
            using (new EditorGUI.DisabledScope(!o.layers))
                Panel.Toggle("Apply Layer to Children", ref o.childLayers);
        }

        [MenuItem(Root + "Restore Default Settings…", false, Order + 18)]
        private static void Restore()
        {
            if (EditorUtility.DisplayDialog(Text("Restore Default Settings"), Text("Restore the default Hierarchy settings?"),
                Text("Restore"), Text("Cancel")))
                HierarchyPreferences.instance.RestoreDefaults();
        }

        private const string Locale = Root + "Language/";
        [MenuItem(Locale + "Auto", false, Order + 1)]
        private static void Auto() => Language = SettingsLanguage.Auto;
        [MenuItem(Locale + "English", false, Order + 2)]
        private static void English() => Language = SettingsLanguage.English;
        [MenuItem(Locale + "日本語", false, Order + 3)]
        private static void Japanese() => Language = SettingsLanguage.Japanese;
        [MenuItem(Locale + "한국어", false, Order + 4)]
        private static void Korean() => Language = SettingsLanguage.Korean;
        [MenuItem(Locale + "繁體中文", false, Order + 5)]
        private static void Traditional() => Language = SettingsLanguage.TraditionalChinese;
        [MenuItem(Locale + "简体中文", false, Order + 6)]
        private static void Simplified() => Language = SettingsLanguage.SimplifiedChinese;
    }
}
