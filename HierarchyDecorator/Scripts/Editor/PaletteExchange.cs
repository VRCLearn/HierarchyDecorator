// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using static VRCLearn.HierarchyDecorator.Editor.SettingsLocalization;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class PaletteExchange
    {
        [Serializable]
        private sealed class Swatches
        {
            public string format;
            public List<string> colors;
            public List<string> textures;
        }

        internal static string Export(HierarchyDecoratorData prefs)
        {
            return JsonUtility.ToJson(new Swatches
            {
                format = "VRCLearn.Palette.1",
                colors = prefs.PaletteColors.ConvertAll(ColorUtility.ToHtmlStringRGBA),
                textures = new List<string>(prefs.paletteIcons)
            }, true);
        }

        internal static bool Import(HierarchyDecoratorData prefs, string json)
        {
            if (string.IsNullOrEmpty(json) || json.Length > 262144)
                return false;
            Swatches data;
            try { data = JsonUtility.FromJson<Swatches>(json); }
            catch (ArgumentException) { return false; }
            if (data == null || data.format != "VRCLearn.Palette.1" || data.colors == null || data.textures == null)
                return false;
            var colors = new List<Color>();
            var icons = new List<string>();
            foreach (string token in data.colors)
            {
                if (token == null || token.Length != 8 || !ColorUtility.TryParseHtmlString("#" + token, out var c))
                    return false;
                if (!GameObjectIconWindow.IsPaletteColor(prefs, c) && !colors.Contains(c))
                    colors.Add(c);
            }
            foreach (string key in data.textures)
            {
                if (!Guid.TryParseExact(key, "N", out _))
                    return false;
                if (!icons.Contains(key) && !prefs.paletteIcons.Contains(key) &&
                    AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(key)) != null)
                    icons.Add(key);
            }
            if (icons.Count + colors.Count > 0)
            {
                Undo.RegisterCompleteObjectUndo(prefs, Text("Import Palette"));
                prefs.PaletteColors.AddRange(colors);
                prefs.paletteIcons.AddRange(icons);
                prefs.Persist();
            }
            return true;
        }

        internal static void Save()
        {
            string path = EditorUtility.SaveFilePanel(Text("Export Palette"), "", "HierarchyPalette", "json");
            if (string.IsNullOrEmpty(path))
                return;
            try { File.WriteAllText(path, Export(HierarchyDecoratorData.instance)); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                EditorUtility.DisplayDialog(Text("Export Palette"), ex.Message, "OK");
            }
        }

        internal static void Load()
        {
            string path = EditorUtility.OpenFilePanel(Text("Import Palette"), "", "json");
            if (string.IsNullOrEmpty(path))
                return;
            try
            {
                if (new FileInfo(path).Length > 262144 || !Import(HierarchyDecoratorData.instance, File.ReadAllText(path)))
                    EditorUtility.DisplayDialog(Text("Import Palette"), Text("Invalid palette"), "OK");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                EditorUtility.DisplayDialog(Text("Import Palette"), ex.Message, "OK");
            }
        }
    }
}
