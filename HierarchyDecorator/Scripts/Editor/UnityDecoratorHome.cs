// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Compilation;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEngine;
using UnityEngine.Networking;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal sealed class UnityDecoratorHome : SettingsProvider
    {
        private const string Root = "UnityDecorator";
        private readonly Tool[] tools;
        private readonly Tool utilities;
        private static Tool currentPackage;
        private static GUIStyle versionStyle;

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
            var installed = pages.Select(t => new Tool(t)).ToArray();
            utilities = installed.SingleOrDefault(tool => tool.Name == "Utilities");
            tools = installed.Where(tool => tool != utilities).ToArray();
            keywords = installed.Select(t => t.Name).Concat(new[] { Root, "Language", "GitHub",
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
                repository = id.Split('.')[1];
                Name = repository == Root ? "Utilities" : repository;
                Version = PackageInfo.FindForAssembly(assembly)?.version ?? AssetVersion(id);
            }

            private readonly string repository;
            private UnityWebRequest request;
            private string status = "Check for Updates";
            private string latest;
            private string releaseUrl;

            internal Rect DrawUpdate(Rect row)
            {
                float width = Mathf.Min(row.width * 0.48f, Mathf.Max(100,
                    EditorStyles.miniButton.CalcSize(new GUIContent(SettingsLocalization.Text("Check for Updates"))).x + 10));
                var button = new Rect(row.xMax - width, row.center.y - 10, width, 20);
                string label = releaseUrl == null ? SettingsLocalization.Text(status) : latest + " ↗";
                string hint = repository + (latest == null ? "" : " · GitHub " + latest) + "\n" +
                    SettingsLocalization.Text(releaseUrl == null ? "Check for Updates" : "Open Release");
                using (new EditorGUI.DisabledScope(request != null))
                {
                    if (GUI.Button(button, new GUIContent(label, hint), EditorStyles.miniButton))
                    {
                        if (releaseUrl != null) Application.OpenURL(releaseUrl);
                        else Check();
                    }
                }
                row.xMax = button.x - 6;
                return row;
            }

            private void Check()
            {
                status = "Checking…";
                latest = null;
                try
                {
                    request = UnityWebRequest.Get("https://api.github.com/repos/VRCLearn/" +
                        Uri.EscapeDataString(repository) + "/releases/latest");
                    request.timeout = 10;
                    request.SetRequestHeader("User-Agent", "UnityDecorator-Editor");
                    request.SendWebRequest();
                    EditorApplication.update += Poll;
                    AssemblyReloadEvents.beforeAssemblyReload += Cancel;
                }
                catch (InvalidOperationException)
                {
                    Cancel();
                }
            }

            private void Poll()
            {
                if (!request.isDone) return;
                try
                {
                    status = Result(request.responseCode, request.result == UnityWebRequest.Result.Success
                        ? request.downloadHandler.text : null);
                }
                finally
                {
                    Cancel();
                    UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
                }
            }

            internal void Cancel()
            {
                if (request == null) return;
                EditorApplication.update -= Poll;
                AssemblyReloadEvents.beforeAssemblyReload -= Cancel;
                request.Dispose();
                request = null;
                if (status == "Checking…") status = "Check failed";
            }

            [Serializable]
            private sealed class Release
            {
                public string tag_name = "";
                public bool draft = false;
                public bool prerelease = false;
            }

            private string Result(long code, string json)
            {
                latest = releaseUrl = null;
                if (code == 404) return "No public release";
                if (code == 403 || code == 429) return "Access limited";
                if (code != 200 || string.IsNullOrEmpty(json)) return "Check failed";

                Release release;
                try { release = JsonUtility.FromJson<Release>(json); }
                catch (ArgumentException) { return "Check failed"; }
                if (release == null || release.draft || release.prerelease) return "Check failed";
                string tag = release.tag_name;
                if (string.IsNullOrEmpty(tag)) return "Check failed";
                string number = tag.StartsWith("v", StringComparison.Ordinal) ? tag.Substring(1) : tag;
                if (!TryVersion(number, out var remote)) return "Check failed";
                latest = "v" + number;
                string local = (Version ?? "").Split('+')[0];
                if (!TryVersion(local.Split('-')[0], out var installed)) return "Unknown version";
                if (installed > remote) return "Local is newer";
                if (installed == remote && !local.Contains("-")) return "Up to date";
                releaseUrl = "https://github.com/VRCLearn/" + Uri.EscapeDataString(repository) +
                    "/releases/tag/" + tag;
                return "Open Release";
            }

            private static bool TryVersion(string text, out System.Version value)
            {
                return System.Version.TryParse(text, out value) && value.Build >= 0 &&
                    value.Revision == -1 && value.ToString() == text;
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

        private static GUIStyle titleStyle;

        internal static Rect Row(float height)
        {
            Rect row = EditorGUILayout.GetControlRect(false, height, GUIStyle.none);
            row.xMin += 10;
            row.xMax = Mathf.Max(row.xMin + 1, row.xMax - 10);
            return row;
        }

        internal static void PackageHeader(string title, Color accent, Action restore, string repository)
        {
            currentPackage ??= new Tool(typeof(UnityDecoratorHome));
            DrawHeader(title, currentPackage.Version, accent, restore, repository);
        }

        private static void DrawHeader(string title, string version, Color accent, Action restore,
            string repository, UnityDecoratorHome home = null)
        {
            Rect header = Row(42);
            titleStyle ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 15, alignment = TextAnchor.MiddleLeft };
            if (home != null)
                home.DrawMark(header);
            else
                EditorGUI.DrawRect(new Rect(header.x, header.y + 12, 4, 18), accent);

            float start = header.x + (home == null ? 11 : 35);
            bool showUtilities = home?.utilities != null;
            string reset = SettingsLocalization.Text("Restore Defaults");
            float resetWidth = Mathf.Max(65, EditorStyles.miniButton.CalcSize(new GUIContent(reset)).x + 10);
            float room = header.xMax - start - (showUtilities ? 72 : 0);
            float titleWidth = titleStyle.CalcSize(new GUIContent(title)).x;
            bool compact = header.width < 360 || room < titleWidth + resetWidth + 78;
            if (compact) resetWidth = 28;
            float linkWidth = compact ? 28 : 68;
            var link = new Rect(header.xMax - linkWidth, header.y + 11, linkWidth, 20);
            var defaults = new Rect(link.x - 4 - resetWidth, link.y, resetWidth, 20);
            float end = defaults.x - 6;
            if (showUtilities)
            {
                var shortcut = new Rect(defaults.x - 72, link.y, 68, 20);
                end = shortcut.x - 6;
                if (GUI.Button(shortcut, home.utilities.Name, EditorStyles.miniButton))
                {
                    SettingsService.OpenUserPreferences(Root + "/" + home.utilities.Name);
                    GUIUtility.ExitGUI();
                }
            }
            DrawTitle(new Rect(start, header.y, Mathf.Max(0, end - start), header.height),
                title, titleStyle, version);

            string hint = restore == null ? "No settings to reset" :
                home == null ? "Restore Default Settings" : "Reset shared language to Auto";
            using (new EditorGUI.DisabledScope(restore == null))
            {
                if (GUI.Button(defaults, new GUIContent(compact ? "↺" : reset, SettingsLocalization.Text(hint)),
                    EditorStyles.miniButton))
                {
                    restore();
                    GUIUtility.ExitGUI();
                }
            }
            if (GUI.Button(link, new GUIContent(compact ? "↗" : "GitHub ↗",
                SettingsLocalization.Text("GitHub Repository")), EditorStyles.miniButton))
                Application.OpenURL(repository);
        }

        private static void RestoreLanguage()
        {
            if (EditorUtility.DisplayDialog(SettingsLocalization.Text("Restore Defaults"),
                SettingsLocalization.Text("Reset shared language to Auto"),
                SettingsLocalization.Text("Restore"), SettingsLocalization.Text("Cancel")))
                SettingsLocalization.Language = SettingsLanguage.Auto;
        }

        private static void DrawTitle(Rect area, string title, GUIStyle style, string version)
        {
            if (string.IsNullOrEmpty(version))
            {
                GUI.Label(area, title, style);
                return;
            }

            versionStyle ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft };
            var label = new GUIContent("v" + version);
            float titleWidth = Mathf.Ceil(style.CalcSize(new GUIContent(title)).x);
            float versionWidth = Mathf.Ceil(versionStyle.CalcSize(label).x);
            var badge = area;
            if (titleWidth + 6 + versionWidth <= area.width)
            {
                badge.xMin += titleWidth + 6;
                area.width = titleWidth;
            }
            else
            {
                badge.yMin = area.center.y + 1;
                area.yMax = badge.yMin;
            }
            GUI.Label(area, title, style);
            GUI.Label(badge, label, versionStyle);
        }

        public override void OnDeactivate()
        {
            utilities?.Cancel();
            foreach (var tool in tools) tool.Cancel();
            base.OnDeactivate();
        }

        public override void OnGUI(string searchContext)
        {
            DrawHeader(Root, utilities?.Version, Color.clear, RestoreLanguage, "https://github.com/VRCLearn", this);
            var row = Row(22);
            float width = Mathf.Min(155, row.width * 0.55f);
            GUI.Label(new Rect(row.x, row.y, row.width - width, 18), SettingsLocalization.Text("Language"));
            int selected = EditorGUI.Popup(new Rect(row.xMax - width, row.y, width, 18),
                (int)SettingsLocalization.Language, SettingsLocalization.LanguageNames);
            SettingsLocalization.Language = (SettingsLanguage)selected;

            if (utilities != null)
                GUI.Label(utilities.DrawUpdate(Row(24)), Root);

            if (tools.Length == 0) return;

            GUILayout.Space(12);
            GUI.Label(Row(20), SettingsLocalization.Text("Installed Tools"), EditorStyles.boldLabel);
            var nameStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleLeft };
            var right = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
            foreach (var tool in tools)
            {
                var line = Row(31);
                EditorGUI.DrawRect(new Rect(line.x, line.y, line.width, 1), new Color(0.5f, 0.5f, 0.5f, 0.25f));
                line = tool.DrawUpdate(line);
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
