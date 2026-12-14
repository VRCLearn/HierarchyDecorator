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

        // Both standalone packages use one Undo target. Only framework and Unity types cross assemblies.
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
                        if (File.Exists(Path))
                            JsonUtility.FromJsonOverwrite(File.ReadAllText(Path), data);
                        data.snapshot = JsonUtility.ToJson(data);
                        Undo.undoRedoPerformed += data.Persist;
                        Action<Color> save = data.SaveColor;
                        access = () => (data, data.colors, data.icons, data.lastColor, save);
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
        internal static void SaveChanges(Color last) => State.save(last);

        internal static void AddIcon(string guid, string label)
        {
            if (string.IsNullOrEmpty(guid) || Icons.Contains(guid))
                return;
            Undo.RegisterCompleteObjectUndo(Owner, label);
            Icons.Add(guid);
            SaveChanges(LastColor);
        }

        internal static void RemoveIcon(int index)
        {
            Undo.RegisterCompleteObjectUndo(Owner, SettingsLocalization.Text("Remove from Palette"));
            Icons.RemoveAt(index);
            SaveChanges(LastColor);
        }

        private void SaveColor(Color last)
        {
            lastColor = last;
            Persist();
        }

        private void Persist()
        {
            string json = JsonUtility.ToJson(this);
            if (snapshot == json)
                return;
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
            File.WriteAllText(Path, json);
            snapshot = json;
        }
    }
}
