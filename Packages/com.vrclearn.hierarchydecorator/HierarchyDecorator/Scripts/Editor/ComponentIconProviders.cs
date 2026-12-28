// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal static class ComponentIconProviders
    {
        private static readonly Func<Type, Texture2D> Resolve;
        private static readonly Func<Type, Component, Texture> Show;

        // Bind once per domain reload. Manual installs can omit the icon packages.
        static ComponentIconProviders()
        {
            var resolver = Type.GetType("VRCLearn.EditorIcons.IconResolver, VRCLearn.EditorIcons", false);
            if (resolver == null) return;

            const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
            var get = resolver.GetMethod("Get", flags, null, new[] { typeof(Type) }, null);
            var display = resolver.GetMethod("Display", flags, null, new[] { typeof(Type), typeof(Component) }, null);
            if (get?.ReturnType != typeof(Texture2D) || display?.ReturnType != typeof(Texture)) return;

            Resolve = (Func<Type, Texture2D>)get.CreateDelegate(typeof(Func<Type, Texture2D>));
            Show = (Func<Type, Component, Texture>)display.CreateDelegate(typeof(Func<Type, Component, Texture>));
        }

        internal static bool Enabled => HierarchyPreferences.instance.options.useComponentIconOverrides;

        internal static Texture2D Get(Type type) => Enabled ? Resolve?.Invoke(type) : null;

        internal static Texture Display(Type type, Component component) =>
            Enabled && Show != null
                ? Show(type, component)
                : EditorGUIUtility.ObjectContent(component, type).image;
    }
}
