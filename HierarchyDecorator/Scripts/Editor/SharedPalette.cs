// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal sealed class SharedPalette : ScriptableSingleton<SharedPalette>
    {
        private const string Path = "UserSettings/UnityDecorator/UnityDecorator.Palette.json";
        [SerializeField] private List<Color> colors = new List<Color>();
        [SerializeField] private Color lastColor = new Color32(137, 149, 166, 255);
        [SerializeField] private List<string> icons = new List<string>();
        [NonSerialized] private string snapshot;
        [NonSerialized] private string diskContents;
        [NonSerialized] private bool warned;
        [NonSerialized] private bool retryPending;

        [Serializable]
        private sealed class PaletteFile
        {
            public List<Color> colors = null;
            public Color lastColor = new Color(float.NaN, float.NaN, float.NaN, float.NaN);
            public List<string> icons = null;
        }

        // The first package owns the shared lists. Only Unity and framework types cross assemblies.
        private static Func<(ScriptableObject owner, List<Color> colors, List<string> icons, Color last, Action<Color> save)> access;

        private static (ScriptableObject owner, List<Color> colors, List<string> icons, Color last, Action<Color> save) State
        {
            get
            {
                if (access == null)
                {
                    var domain = AppDomain.CurrentDomain;
                    access = domain.GetData(Path) as Func<(ScriptableObject, List<Color>, List<string>, Color, Action<Color>)>;
                    if (access == null)
                    {
                        var data = instance;
                        data.ReadPalette();
                        data.snapshot = JsonUtility.ToJson(data);
                        // Observe changes to the shared object without recording palette actions in Undo.
                        Undo.undoRedoPerformed += data.Persist;
                        Action<Color> save = data.SaveColor;
                        access = () => (data, data.colors, data.icons, data.lastColor, save);
                        domain.SetData(Path, access);
                    }
                }
                return access();
            }
        }

        internal static List<Color> Colors => State.colors;
        internal static List<string> Icons => State.icons;
        internal static Color LastColor => State.last;

        private void SaveColor(Color last)
        {
            lastColor = last;
            Persist();
        }

        internal static void SaveChanges(Color last) => State.save(last);

        internal static void Remember(Color? selected)
        {
            if (selected.HasValue && !LastColor.Equals(selected.Value))
                SaveChanges(selected.Value);
        }

        internal static void RemoveColor(Color color, Color replacement)
        {
            if (Colors.Remove(color))
                SaveChanges(LastColor.Equals(color) ? replacement : LastColor);
        }

        internal static void AddIcon(string guid)
        {
            if (string.IsNullOrEmpty(guid) || Icons.Contains(guid)) return;
            Icons.Add(guid);
            SaveChanges(LastColor);
        }

        internal static void RemoveIcon(int index)
        {
            if (index < 0 || index >= Icons.Count) return;
            Icons.RemoveAt(index);
            SaveChanges(LastColor);
        }

        private static bool Valid(Color c) =>
            float.IsFinite(c.r) && float.IsFinite(c.g) && float.IsFinite(c.b) && float.IsFinite(c.a);

        private void ReadPalette()
        {
            try
            {
                if (!File.Exists(Path)) return;
                string text = File.ReadAllText(Path);
                var data = new PaletteFile();
                JsonUtility.FromJsonOverwrite(text, data);
                if (data.colors == null || data.icons == null || !Valid(data.lastColor) ||
                    data.colors.Exists(c => !Valid(c)) || data.icons.Exists(id => !Guid.TryParseExact(id, "N", out _)))
                {
                    Warn("Invalid palette data.");
                    return;
                }

                colors = data.colors;
                icons = data.icons;
                lastColor = data.lastColor;
                diskContents = text;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                Warn(ex.Message);
            }
        }

        private void Persist() => WritePalette(true);

        private void RetryWrite()
        {
            EditorApplication.delayCall -= RetryWrite;
            EditorApplication.quitting -= RetryWrite;
            AssemblyReloadEvents.beforeAssemblyReload -= RetryWrite;
            retryPending = false;
            WritePalette(false);
        }

        private void WritePalette(bool canDefer)
        {
            string json = JsonUtility.ToJson(this);
            if (snapshot == json) return;
            string temp = Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
                File.WriteAllText(temp, json);
                for (int attempt = 0; ; attempt++)
                {
                    try
                    {
                        if (!ReplacePalette(temp, json)) return;
                        break;
                    }
                    catch (IOException) when (attempt < 2 && File.Exists(temp))
                    {
                        // A brief Windows file lock can interrupt an otherwise valid replacement.
                    }
                }
                diskContents = snapshot = json;
                warned = false;
            }
            catch (IOException) when (canDefer)
            {
                // Retry the latest state once, without blocking the editor or queuing stale edits.
                if (retryPending) return;
                retryPending = true;
                EditorApplication.delayCall += RetryWrite;
                EditorApplication.quitting += RetryWrite;
                AssemblyReloadEvents.beforeAssemblyReload += RetryWrite;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
            {
                Warn(ex.Message);
            }
            finally
            {
                try { if (File.Exists(temp)) File.Delete(temp); }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { Warn(ex.Message); }
            }
        }

        private bool ReplacePalette(string temp, string json)
        {
            if (!File.Exists(Path))
            {
                File.Move(temp, Path);
                return true;
            }

            string current = File.ReadAllText(Path);
            if (current == json) return true;
            // Recheck the original file before every replacement, including retries.
            if (current != diskContents)
            {
                Warn("The palette file changed outside Unity or could not be read.");
                return false;
            }
            File.Replace(temp, Path, null);
            return true;
        }

        private void Warn(string reason)
        {
            if (warned) return;
            warned = true;
            Debug.LogWarning($"UnityDecorator: {Path} — {reason} Palette edits are in memory only. Check the file and reload the project.");
        }
    }
}
