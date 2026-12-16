// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using PaletteWriter = System.Action<string, UnityEngine.Color, UnityEngine.Color[], string[], bool>;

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

        [Serializable]
        private sealed class PaletteFile
        {
            public List<Color> colors = null;
            public Color lastColor = new Color(float.NaN, float.NaN, float.NaN, float.NaN);
            public List<string> icons = null;
        }

        // One editor-wide owner records edits. Only Unity and framework types cross assemblies.
        private static Func<(ScriptableObject owner, List<Color> colors, List<string> icons, Color last, PaletteWriter write)> access;

        private static (ScriptableObject owner, List<Color> colors, List<string> icons, Color last, PaletteWriter write) State
        {
            get
            {
                if (access == null)
                {
                    var domain = AppDomain.CurrentDomain;
                    access = domain.GetData(Path) as Func<(ScriptableObject, List<Color>, List<string>, Color, PaletteWriter)>;
                    if (access == null)
                    {
                        var data = instance;
                        data.ReadPalette();
                        data.snapshot = JsonUtility.ToJson(data);
                        PaletteWriter write = data.Commit;
                        access = () => (PaletteUndo.instance, data.colors, data.icons, data.lastColor, write);
                        domain.SetData(Path, access);
                    }
                }
                return access();
            }
        }

        internal static ScriptableObject Owner => State.owner;
        internal static List<Color> Colors => State.colors;
        internal static List<string> Icons => State.icons;
        internal static Color LastColor => State.last;

        [Serializable]
        private struct Edit
        {
            public Color[] swatches;
            public string[] textures;
            public int colorIndex, iconIndex;
            public bool remove;
            public Color last;
            public int fromSelection, toSelection;
        }

        private sealed class PaletteUndo : PersonalUndo<PaletteUndo>
        {
            // Two identical colors can belong to different selections across a scene close.
            [SerializeField] internal int selection;
            [SerializeField] private int sequence;

            internal static void Record(string label, Color current, ref Edit next)
            {
                next.fromSelection = instance.selection;
                next.toSelection = current.Equals(next.last) ? instance.selection : ++instance.sequence;
                var previous = next;
                previous.remove = !next.remove;
                previous.fromSelection = next.toSelection;
                previous.toSelection = next.fromSelection;
                previous.last = current;
                RecordChange(label, previous, next);
            }

            protected override void Apply(string value) => SharedPalette.instance.Apply(JsonUtility.FromJson<Edit>(value));
        }

        private void Commit(string label, Color last, Color[] swatches, string[] textures, bool remove)
        {
            var edit = new Edit
            {
                swatches = swatches, textures = textures, remove = remove,
                colorIndex = remove && swatches != null ? colors.IndexOf(swatches[0]) : colors.Count,
                iconIndex = remove && textures != null ? icons.IndexOf(textures[0]) : icons.Count,
                last = last
            };
            PaletteUndo.Record(label, lastColor, ref edit);
            Apply(edit);
        }

        private void Apply(Edit edit)
        {
            // An older swatch or icon action must leave newer entries and selections alone.
            void Update<T>(List<T> list, T[] items, int index)
            {
                if (items == null) return;
                foreach (T item in items)
                {
                    if (edit.remove) list.Remove(item);
                    else if (!list.Contains(item)) list.Insert(Mathf.Clamp(index++, 0, list.Count), item);
                }
            }
            Update(colors, edit.swatches, edit.colorIndex);
            Update(icons, edit.textures, edit.iconIndex);
            var history = PaletteUndo.instance;
            if (history.selection == edit.fromSelection)
            {
                lastColor = edit.last;
                history.selection = edit.toSelection;
            }
            Persist();
        }

        internal static void Remember(Color? selected, string label)
        {
            if (selected.HasValue && !LastColor.Equals(selected.Value))
                State.write(label, selected.Value, null, null, false);
        }

        internal static void Add(string label, Color last, Color[] swatches, string[] textures)
        {
            Undo.IncrementCurrentGroup();
            State.write(label, last, swatches, textures, false);
        }

        internal static void RemoveColor(Color color, Color replacement)
        {
            if (!Colors.Contains(color)) return;
            Undo.IncrementCurrentGroup();
            State.write(SettingsLocalization.Text("Remove from Palette"), LastColor.Equals(color) ? replacement : LastColor,
                new[] { color }, null, true);
        }

        internal static void AddIcon(string guid, string label)
        {
            if (!string.IsNullOrEmpty(guid) && !Icons.Contains(guid))
                Add(label, LastColor, null, new[] { guid });
        }

        internal static void RemoveIcon(int index)
        {
            if (index < 0 || index >= Icons.Count) return;
            Undo.IncrementCurrentGroup();
            State.write(SettingsLocalization.Text("Remove from Palette"), LastColor, null, new[] { Icons[index] }, true);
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

        private void Persist()
        {
            string json = JsonUtility.ToJson(this);
            if (snapshot == json) return;
            snapshot = json;
            string temp = Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
                File.WriteAllText(temp, json);
                if (File.Exists(Path))
                {
                    // A malformed file or a change outside Unity must never be silently overwritten.
                    if (diskContents == null || File.ReadAllText(Path) != diskContents)
                    {
                        Warn("The palette file changed outside Unity or could not be read.");
                        return;
                    }
                    File.Replace(temp, Path, null);
                }
                else File.Move(temp, Path);
                diskContents = json;
                warned = false;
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

        private void Warn(string reason)
        {
            if (warned) return;
            warned = true;
            Debug.LogWarning($"UnityDecorator: {Path} — {reason} Palette edits are in memory only. Check the file and reload the project.");
        }
    }
}
