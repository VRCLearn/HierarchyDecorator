// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class ComponentIconProviders
    {
        private static readonly Dictionary<Type, List<Rule>> Rules = new Dictionary<Type, List<Rule>>();
        private static Dictionary<Type, MonoScript> scripts;

        private sealed class Rule
        {
            internal string guid;
            internal long fileId;
            internal Func<Texture2D> draw;
        }

        static ComponentIconProviders()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            Array.Sort(assemblies, (a, b) => string.CompareOrdinal(a.FullName, b.FullName));
            foreach (var assembly in assemblies)
            {
                if (assembly.IsDynamic) continue;
                foreach (var metadata in assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
                {
                    if (metadata.Key != "UnityDecorator.ComponentIconRules" || string.IsNullOrEmpty(metadata.Value))
                        continue;
                    try
                    {
                        var method = assembly.GetType(metadata.Value)?.GetMethod("RegisterRules",
                            BindingFlags.Public | BindingFlags.Static, null,
                            new[] { typeof(Action<Type, string, long, Func<Texture2D>>) }, null);
                        if (method == null || method.ReturnType != typeof(void) || method.ContainsGenericParameters) continue;
                        method.Invoke(null, new object[] { (Action<Type, string, long, Func<Texture2D>>)Add });
                    }
                    catch (Exception error) { Debug.LogException(error); }
                }
            }
            EditorApplication.projectChanged += () => scripts = null;
        }

        private static void Add(Type type, string guid, long fileId, Func<Texture2D> draw)
        {
            if (type == null || draw == null || (guid == null ? fileId != 0 : !Guid.TryParseExact(guid, "N", out _)))
                throw new ArgumentException("Invalid component icon rule.");
            if (!Rules.TryGetValue(type, out var list)) Rules.Add(type, list = new List<Rule>());
            list.Add(new Rule { guid = guid, fileId = fileId, draw = draw });
        }

        internal static bool Enabled => HierarchyPreferences.instance.options.useComponentIconOverrides;

        // Cache script references only. The assigned icon can change without a domain reload.
        private static MonoScript Script(Type type)
        {
            if (scripts == null)
            {
                scripts = new Dictionary<Type, MonoScript>();
                foreach (var script in MonoImporter.GetAllRuntimeMonoScripts())
                {
                    if (!script) continue;
                    var scriptType = script.GetClass();
                    if (scriptType != null) scripts[scriptType] = script;
                }
            }
            return scripts.TryGetValue(type, out var source) ? source : null;
        }

        internal static Texture2D Get(Type type) => Resolve(type, out _);

        internal static Texture Display(Type type, Component component)
        {
            var replacement = Resolve(type, out var original);
            if (replacement != null) return replacement;
            if (original != null) return original;
            return EditorGUIUtility.ObjectContent(component, type).image;
        }

        private static Texture2D Resolve(Type type, out Texture2D original)
        {
            original = null;
            if (!Enabled || type == null || Rules.Count == 0) return null;
            var current = type;
            while (current != null && !Rules.ContainsKey(current)) current = current.BaseType;
            if (current == null) return null;

            // Always read the concrete script, even when the rule belongs to a base class.
            var script = Script(type);
            if (!script) return null;
            var source = EditorGUIUtility.GetIconForObject(script);
            original = source as Texture2D;
            string guid = null;
            long fileId = 0;
            if (!ReferenceEquals(source, null) && (!source ||
                !AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source, out guid, out fileId) ||
                string.IsNullOrEmpty(guid))) return null;

            for (; current != null; current = current.BaseType)
            {
                if (!Rules.TryGetValue(current, out var list)) continue;
                for (int index = 0; index < list.Count; index++)
                {
                    var rule = list[index];
                    if (rule.fileId != fileId || !string.Equals(rule.guid, guid, StringComparison.OrdinalIgnoreCase))
                        continue;
                    try
                    {
                        var icon = rule.draw();
                        if (icon != null) return icon;
                    }
                    catch (Exception error)
                    {
                        list.RemoveAt(index--);
                        Debug.LogException(error);
                    }
                }
            }
            return null;
        }
    }
}
