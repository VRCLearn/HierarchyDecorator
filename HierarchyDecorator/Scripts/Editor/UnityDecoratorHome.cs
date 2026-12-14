// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Compilation;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal sealed class UnityDecoratorHome : SettingsProvider
    {
        private const string Root = "UnityDecorator";
        private readonly Tool[] tools;

        internal static readonly Color32 Animation = new Color32(232, 117, 117, 255);
        internal static readonly Color32 Hierarchy = new Color32(90, 196, 163, 255);
        internal static readonly Color32 Project = new Color32(107, 186, 227, 255);
        internal static readonly Color32 Inspector = new Color32(235, 203, 101, 255);

        private static Color AccentFor(string name)
        {
            switch (name)
            {
                case "AnimationDecorator": return Animation;
                case "HierarchyDecorator": return Hierarchy;
                case "ProjectDecorator": return Project;
                case "InspectorDecorator": return Inspector;
                default: return Color.gray;
            }
        }

        private const string MarkGuid = "ba53e1a502214c6b9cce0c7857d8de6d";
        private Texture2D mark;

        private void DrawMark(Rect header)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (mark == null)
                mark = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(MarkGuid));
            if (mark != null)
                GUI.DrawTexture(new Rect(header.x, header.center.y - 10, 28, 20), mark);
        }

        // Each package is standalone. Elect one page owner in the same order as the sidebar.
        [SettingsProviderGroup]
        private static SettingsProvider[] Register()
        {
            var pages = TypeCache.GetTypesDerivedFrom<SettingsProvider>()
                .Where(t => t.Name == nameof(UnityDecoratorHome) &&
                    t.Assembly.GetName().Name.StartsWith("VRCLearn.", StringComparison.Ordinal))
                .OrderBy(t => t.Assembly.GetName().Name, StringComparer.Ordinal).ToArray();
            if (pages.Length == 0 || pages[0] != typeof(UnityDecoratorHome))
                return Array.Empty<SettingsProvider>();

            return new SettingsProvider[] { new UnityDecoratorHome(pages) };
        }

        private UnityDecoratorHome(Type[] pages) : base(Root, SettingsScope.User)
        {
            tools = pages.Select(t => new Tool(t)).ToArray();
            keywords = tools.Select(t => t.Name).Concat(new[] { Root, "Language", "GitHub",
                "言語", "언어", "語言", "语言" });
        }

        private sealed class Tool
        {
            internal readonly string Name;
            internal readonly string Version;

            internal Tool(Type page)
            {
                var assembly = page.Assembly;
                string id = assembly.GetName().Name;
                Name = id == "VRCLearn.UnityDecorator.Editor" ? "Utilities" : id.Split('.')[1];
                Version = PackageInfo.FindForAssembly(assembly)?.version ?? AssetVersion(id);
            }

            // UnityPackage installs include the manifest alongside the imported source tree.
            private static string AssetVersion(string id)
            {
                string path = CompilationPipeline.GetAssemblyDefinitionFilePathFromAssemblyName(id);
                if (string.IsNullOrEmpty(path)) return string.Empty;
                for (string dir = Path.GetDirectoryName(path); !string.IsNullOrEmpty(dir); dir = Path.GetDirectoryName(dir))
                {
                    string file = Path.Combine(dir, "package.json");
                    if (!File.Exists(file)) continue;
                    try
                    {
                        var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(file));
                        if (manifest != null && manifest.name == "com.vrclearn." + id.Split('.')[1].ToLowerInvariant())
                            return manifest.version;
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
                    {
                        return string.Empty;
                    }
                }
                return string.Empty;
            }

            [Serializable]
            private sealed class Manifest
            {
                public string name = "";
                public string version = "";
            }
        }

        public override void OnGUI(string searchContext)
        {
            using (new EditorGUILayout.VerticalScope(new GUIStyle { padding = new RectOffset(10, 10, 4, 10) }))
            {
                var header = EditorGUILayout.GetControlRect(false, 38);
                DrawMark(header);
                GUI.Label(new Rect(header.x + 35, header.y, Mathf.Max(0, header.width - 127), 38),
                    Root, new GUIStyle(EditorStyles.boldLabel) { fontSize = 15, alignment = TextAnchor.MiddleLeft });
                if (GUI.Button(new Rect(header.xMax - 88, header.y + 10, 88, 18), "GitHub ↗", EditorStyles.miniButton))
                    Application.OpenURL("https://github.com/VRCLearn");

                var row = EditorGUILayout.GetControlRect(false, 22);
                float width = Mathf.Min(155, row.width * 0.55f);
                GUI.Label(new Rect(row.x, row.y, row.width - width, 18), SettingsLocalization.Text("Language"));
                int selected = EditorGUI.Popup(new Rect(row.xMax - width, row.y, width, 18),
                    (int)SettingsLocalization.Language, SettingsLocalization.LanguageNames);
                SettingsLocalization.Language = (SettingsLanguage)selected;

                GUILayout.Space(12);
                EditorGUILayout.LabelField(SettingsLocalization.Text("Installed Tools"), EditorStyles.boldLabel);
                var nameStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleLeft };
                var right = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
                foreach (var tool in tools)
                {
                    var line = EditorGUILayout.GetControlRect(false, 31);
                    EditorGUI.DrawRect(new Rect(line.x, line.y, line.width, 1), new Color(0.5f, 0.5f, 0.5f, 0.25f));
                    Color accent = AccentFor(tool.Name);
                    if (line.Contains(Event.current.mousePosition))
                    {
                        Color hover = accent;
                        hover.a = EditorGUIUtility.isProSkin ? 0.15f : 0.24f;
                        EditorGUI.DrawRect(line, hover);
                    }
                    EditorGUI.DrawRect(new Rect(line.x, line.y + 8, 4, 16), accent);
                    EditorGUIUtility.AddCursorRect(line, MouseCursor.Link);
                    float versionWidth = right.CalcSize(new GUIContent(tool.Version)).x + 8;
                    GUI.Label(new Rect(line.x + 11, line.y, Mathf.Max(0, line.width - versionWidth - 31), 31), tool.Name, nameStyle);
                    GUI.Label(new Rect(line.xMax - versionWidth - 18, line.y, versionWidth, 31), tool.Version, right);
                    GUI.Label(new Rect(line.xMax - 14, line.y, 14, 31), "›", EditorStyles.boldLabel);
                    if (GUI.Button(line, GUIContent.none, GUIStyle.none))
                    {
                        SettingsService.OpenUserPreferences(Root + "/" + tool.Name);
                        GUIUtility.ExitGUI();
                    }
                }
            }
        }
    }
}
