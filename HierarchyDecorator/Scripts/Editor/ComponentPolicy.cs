// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    [Serializable]
    internal sealed class ScriptSet
    {
        public string title = "";
        public List<string> members = new List<string>();

        internal bool Add(MonoScript script)
        {
            var type = script != null ? script.GetClass() : null;
            if (type == null || type.IsAbstract || type.ContainsGenericParameters ||
                !typeof(Component).IsAssignableFrom(type) || ComponentPolicy.BuiltIn(type))
                return false;
            string id = ComponentPolicy.Key(type);
            if (members.Contains(id))
                return false;
            members.Add(id);
            return true;
        }
    }

    [Serializable]
    internal sealed class ComponentPolicy
    {
        public bool unity = true;
        public bool scripts = true;
        public bool byIcon = true;
        public List<string> allowed = new List<string>();
        public List<string> blocked = new List<string>();
        public List<ScriptSet> groups = new List<ScriptSet>();
        [NonSerialized] private Dictionary<Type, bool> visibility;
        [NonSerialized] private HashSet<string> include;
        [NonSerialized] private HashSet<string> exclude;

        internal static string Key(Type type) => type.FullName + ", " + type.Assembly.GetName().Name;

        internal static bool BuiltIn(Type type) =>
            type.Assembly.FullName.StartsWith("Unity", StringComparison.Ordinal);

        internal bool Allows(Type type)
        {
            if (visibility == null)
                visibility = new Dictionary<Type, bool>();
            if (visibility.TryGetValue(type, out bool visible))
                return visible;
            return visibility[type] = Rule(Key(type)) ?? (BuiltIn(type) ? unity : scripts);
        }

        internal bool? Rule(string id)
        {
            if (include == null)
            {
                include = new HashSet<string>(allowed);
                exclude = new HashSet<string>(blocked);
            }
            if (exclude.Contains(id)) return false;
            if (include.Contains(id)) return true;
            return null;
        }

        internal void Set(string id, bool? visible)
        {
            if (visible == true && !allowed.Contains(id))
                allowed.Add(id);
            if (visible == false && !blocked.Contains(id))
                blocked.Add(id);
            if (visible != true)
                allowed.Remove(id);
            if (visible != false)
                blocked.Remove(id);
            Invalidate();
        }

        internal void Invalidate()
        {
            visibility = null;
            include = null;
            exclude = null;
        }
    }
}
