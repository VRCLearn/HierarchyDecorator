// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class ComponentIconProviders
    {
        private static readonly List<Func<Type, Texture2D>> Providers = Discover();

        private static List<Func<Type, Texture2D>> Discover()
        {
            var result = new List<Func<Type, Texture2D>>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            Array.Sort(assemblies, (a, b) => string.CompareOrdinal(a.FullName, b.FullName));
            foreach (var assembly in assemblies)
            {
                if (assembly.IsDynamic) continue;
                foreach (var metadata in assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
                {
                    if (metadata.Key != "UnityDecorator.ComponentIconProvider" || string.IsNullOrEmpty(metadata.Value))
                        continue;
                    var provider = assembly.GetType(metadata.Value);
                    var get = provider?.GetMethod("Get", BindingFlags.Public | BindingFlags.Static, null,
                        new[] { typeof(Type) }, null);
                    if (get == null || get.ReturnType != typeof(Texture2D) || get.ContainsGenericParameters) continue;
                    result.Add((Func<Type, Texture2D>)get.CreateDelegate(typeof(Func<Type, Texture2D>)));
                }
            }
            return result;
        }

        internal static bool Enabled => HierarchyPreferences.instance.options.useComponentIconOverrides;

        internal static Texture2D Get(Type type)
        {
            if (!Enabled) return null;
            for (int i = 0; i < Providers.Count; i++)
            {
                try
                {
                    var icon = Providers[i](type);
                    if (icon != null) return icon;
                }
                catch (Exception error)
                {
                    // A faulty extension must not interrupt the Hierarchy repaint loop.
                    Providers.RemoveAt(i--);
                    Debug.LogException(error);
                }
            }
            return null;
        }
    }
}
