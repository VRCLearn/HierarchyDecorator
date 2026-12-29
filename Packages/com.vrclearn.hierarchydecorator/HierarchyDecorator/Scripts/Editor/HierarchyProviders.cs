// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Register = System.Action<System.Func<UnityEngine.GameObject, float>, System.Action<UnityEngine.GameObject, UnityEngine.Rect>>;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class HierarchyProviders
    {
        private sealed class Provider
        {
            internal Func<GameObject, float> width;
            internal Action<GameObject, Rect> draw;
            internal bool failed;
        }

        private static readonly List<Provider> Providers = new List<Provider>();
        internal static bool Any => Providers.Count != 0;

        // Run once after the providers' own InitializeOnLoad constructors have subscribed.
        internal static void Discover()
        {
            EditorApplication.update -= Discover;
            const BindingFlags flags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Static |
                BindingFlags.ExactBinding;
            var entries = new List<MethodInfo>();
            var signature = new[] { typeof(Register) };
            foreach (var type in TypeCache.GetTypesWithAttribute<InitializeOnLoadAttribute>())
            {
                if (type.ContainsGenericParameters)
                    continue;
                try
                {
                    var entry = type.GetMethod("RegisterHierarchyDecorator", flags, null, signature, null);
                    if (entry != null && entry.ReturnType == typeof(void) && !entry.ContainsGenericParameters)
                        entries.Add(entry);
                }
                catch (AmbiguousMatchException ex)
                {
                    Debug.LogException(ex);
                }
            }
            entries.Sort((a, b) => string.CompareOrdinal(a.DeclaringType.AssemblyQualifiedName,
                b.DeclaringType.AssemblyQualifiedName));
            foreach (var entry in entries)
            {
                int start = Providers.Count;
                try
                {
                    var register = (Action<Register>)entry.CreateDelegate(typeof(Action<Register>));
                    register(Add);
                }
                catch (Exception ex)
                {
                    Providers.RemoveRange(start, Providers.Count - start);
                    Debug.LogException(ex);
                }
            }
            if (Any)
                EditorApplication.RepaintHierarchyWindow();
        }

        private static void Add(Func<GameObject, float> width, Action<GameObject, Rect> draw)
        {
            if (width == null || draw == null)
                throw new ArgumentNullException(width == null ? nameof(width) : nameof(draw));
            Providers.Add(new Provider { width = width, draw = draw });
        }

        internal static float Draw(GameObject obj, Rect row, float left, float right)
        {
            foreach (var provider in Providers)
            {
                if (provider.failed)
                    continue;
                try
                {
                    float width = provider.width(obj);
                    // Reject non-finite sizes and never give a control a partial hit area.
                    if (!(width > 0 && width <= right - left))
                        continue;
                    var rect = new Rect(right - width, row.y, width, row.height);
                    right = rect.x - 2;
                    var color = GUI.color;
                    var background = GUI.backgroundColor;
                    var content = GUI.contentColor;
                    bool enabled = GUI.enabled;
                    try
                    {
                        provider.draw(obj, rect);
                    }
                    finally
                    {
                        GUI.color = color;
                        GUI.backgroundColor = background;
                        GUI.contentColor = content;
                        GUI.enabled = enabled;
                    }
                }
                catch (Exception ex) when (!(ex is ExitGUIException))
                {
                    // A broken provider must not flood the Console on every visible row.
                    provider.failed = true;
                    Debug.LogException(ex);
                }
            }
            return right;
        }
    }
}
