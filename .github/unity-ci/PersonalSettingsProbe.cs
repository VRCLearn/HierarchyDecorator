using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace HierarchyDecoratorCI
{
    public static class PersonalSettingsProbe
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public |
            BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;
        private const string Output = "UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset";
        private const string Snapshot = "Logs/PersonalSettings.snapshot";

        public static void Run()
        {
            if (Application.isBatchMode || !File.Exists("ProjectSettings/PersonalSettingsProbe.enabled"))
                throw new InvalidOperationException("Run in a marked, disposable graphical project.");
            EditorApplication.update += Check;
        }

        private static void Check()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;
            EditorApplication.update -= Check;
            try
            {
                var settings = Type.GetType("VRCLearn.HierarchyDecorator.Editor.HierarchyPreferences, VRCLearn.HierarchyDecorator.Editor", true);
                var instance = settings.GetProperty("instance", Any).GetValue(null);
                var options = settings.GetField("options", Any).GetValue(instance);
                var limit = options.GetType().GetField("iconLimit", Any);
                if (!File.Exists(Snapshot))
                {
                    if (File.Exists(Output) || (int)limit.GetValue(options) != 0)
                        throw new InvalidOperationException("Expected a fresh project with default preferences.");
                    limit.SetValue(options, 7);
                    settings.GetMethod("Persist", Any).Invoke(instance, null);
                    File.Copy(Output, Snapshot);
                    Debug.Log("Personal settings saved from defaults.");
                }
                else
                {
                    if ((int)limit.GetValue(options) != 7 || File.ReadAllText(Output) != File.ReadAllText(Snapshot))
                        throw new InvalidOperationException("Saved preferences were lost or rewritten on startup.");
                    Debug.Log("Personal settings loaded unchanged.");
                }
                EditorApplication.Exit(0);
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                EditorApplication.Exit(1);
            }
        }
    }
}
