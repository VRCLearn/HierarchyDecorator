// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRCLearn.HierarchyDecorator.Editor
{
    [Serializable]
    internal sealed class ObjectRowColors : ISerializationCallbackReceiver
    {
        [Serializable]
        private sealed class Mark
        {
            public string key;
            public bool colored;
            public Color tint;
            public bool subtree;
            public RowKind kind;
        }

        [SerializeField] private List<Mark> marks = new List<Mark>();
        [NonSerialized] private Dictionary<string, Mark> index;
        private static readonly Dictionary<GameObject, string> Identities = new Dictionary<GameObject, string>();
        // Some Unity 6 prefab stages expose the file ID only through the editor's
        // read-only hint. Never generate an ID or modify the prefab to store a tint.
        private static readonly Func<UnityEngine.Object, ulong> SavedFileId =
            typeof(Unsupported).GetMethod("GetFileIDHint", BindingFlags.NonPublic | BindingFlags.Static,
                null, new[] { typeof(UnityEngine.Object) }, null)
                ?.CreateDelegate(typeof(Func<UnityEngine.Object, ulong>)) as Func<UnityEngine.Object, ulong>;
        private static string session;
        private static string Session
        {
            get
            {
                if (session == null)
                {
                    const string key = "VRCLearn.HierarchyDecorator.session";
                    session = SessionState.GetString(key, "");
                    if (session == "")
                    {
                        session = Guid.NewGuid().ToString("N") + "/";
                        SessionState.SetString(key, session);
                    }
                }
                return session;
            }
        }

        [InitializeOnLoadMethod]
        private static void Observe()
        {
            EditorApplication.hierarchyChanged += Identities.Clear;
            EditorSceneManager.sceneClosed += _ => Identities.Clear();
            PrefabStage.prefabSaved += obj =>
            {
                if (Promote(obj.scene))
                    HierarchyDecoratorData.instance.Persist();
            };
        }

        internal static string Identity(GameObject obj)
        {
            if (Identities.TryGetValue(obj, out string cached))
                return cached;
            var global = GlobalObjectId.GetGlobalObjectIdSlow(obj);
            string key;
            if (global.targetObjectId != 0 && global.assetGUID != default)
                key = global.ToString();
            else
            {
                key = null;
                var stage = PrefabStageUtility.GetPrefabStage(obj);
                if (stage != null && stage.IsPartOfPrefabContents(obj))
                {
                    var local = global.targetObjectId;
                    if (local == 0 && SavedFileId != null)
                        local = SavedFileId(obj);
                    if (local != 0)
                        key = AssetDatabase.AssetPathToGUID(stage.assetPath) + "/" + local + "/" + global.targetPrefabId;
                }
#if UNITY_6000_5_OR_NEWER
                key ??= Session + EntityId.ToULong(obj.GetEntityId());
#else
                key ??= Session + obj.GetInstanceID();
#endif
            }
            Identities[obj] = key;
            return key;
        }

        internal static GameObject ResolveTemporary(string key)
        {
            if (string.IsNullOrEmpty(key) || !key.StartsWith(Session, StringComparison.Ordinal))
                return null;
#if UNITY_6000_5_OR_NEWER
            return ulong.TryParse(key.Substring(Session.Length), out ulong id)
                ? EditorUtility.EntityIdToObject(EntityId.FromULong(id)) as GameObject : null;
#else
            return int.TryParse(key.Substring(Session.Length), out int id) ? EditorUtility.InstanceIDToObject(id) as GameObject : null;
#endif
        }

        internal static bool Promote(Scene scene)
        {
            Identities.Clear();
            var store = HierarchyDecoratorData.instance.RowColors;
            bool changed = false;
            foreach (Mark mark in store.marks)
            {
                var target = ResolveTemporary(mark.key);
                if (target == null || target.scene != scene)
                    continue;
                string next = Identity(target);
                if (mark.key == next)
                    continue;
                mark.key = next;
                changed = true;
            }
            if (changed)
                store.index = null;
            return changed;
        }

        internal bool HasMarks => marks.Count != 0;
        private Mark Find(GameObject obj) => HasMarks && obj != null ? FindKey(Identity(obj)) : null;

        private Mark FindKey(string key)
        {
            if (index == null)
            {
                index = new Dictionary<string, Mark>();
                foreach (var item in marks)
                    index[item.key] = item;
            }
            index.TryGetValue(key, out Mark result);
            return result;
        }

        internal bool TryGetColor(GameObject obj, out Color tint, out bool subtree)
        {
            var mark = Find(obj);
            tint = mark?.tint ?? default;
            subtree = mark != null && mark.subtree;
            return mark != null && mark.colored;
        }

        internal RowKind Kind(GameObject obj) => Find(obj)?.kind ?? RowKind.Object;

        private Mark Edit(GameObject obj)
        {
            var mark = Find(obj);
            if (mark != null)
                return mark;
            mark = new Mark { key = Identity(obj) };
            marks.Add(mark);
            index = null;
            return mark;
        }

        private void Compact()
        {
            marks.RemoveAll(m => !m.colored && m.kind == RowKind.Object);
            index = null;
        }

        internal void SetKind(GameObject obj, RowKind kind)
        {
            Edit(obj).kind = kind;
            Compact();
        }

        internal void SetColor(GameObject obj, Color? color, bool subtree)
        {
            var mark = Edit(obj);
            mark.colored = color.HasValue;
            mark.tint = color.GetValueOrDefault();
            mark.subtree = mark.colored && subtree;
            Compact();
        }

        internal void RemoveColor(Color tint)
        {
            foreach (var mark in marks)
                if (mark.tint.Equals(tint))
                    mark.colored = mark.subtree = false;
            Compact();
        }

        public void OnBeforeSerialize() { }
        public void OnAfterDeserialize() => index = null;
    }
}
