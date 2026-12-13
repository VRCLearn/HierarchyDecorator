// Run only in a disposable SDK project with a real graphics device.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace HierarchyDecoratorCI
{
    public static class SdkIconProbe
    {
        private const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Public |
            BindingFlags.Static | BindingFlags.Instance | BindingFlags.FlattenHierarchy;
        private const string Namespace = "VRCLearn.HierarchyDecorator.Editor";
        private static Type EditorType(string name) => Type.GetType(Namespace + "." + name + ", " + Namespace, true);

        private static readonly string[] Samples =
        {
            "VRC.SDK3.Avatars.Components.VRCAvatarDescriptor",
            "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBone",
            "VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBoneCollider",
            "VRC.SDK3.Dynamics.Contact.Components.VRCContactReceiver",
            "VRC.SDK3.Dynamics.Contact.Components.VRCContactSender",
            "VRC.SDK3.Dynamics.Constraint.Components.VRCParentConstraint",
            "nadena.dev.modular_avatar.core.ModularAvatarMergeAnimator",
            "nadena.dev.modular_avatar.core.ModularAvatarMergeArmature",
            "nadena.dev.modular_avatar.core.ModularAvatarObjectToggle",
            "nadena.dev.modular_avatar.core.ModularAvatarMenuInstaller"
        };

        public static void Run()
        {
            if (!Application.isBatchMode || !File.Exists("ProjectSettings/SdkIconProbe.enabled"))
                throw new InvalidOperationException("Use an explicitly marked, disposable batch project.");
            var log = new List<string>();
            int exit = 1;
            try
            {
                if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                    throw new InvalidOperationException("SDK icon composition needs a graphics device.");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Type preferences = EditorType("HierarchyPreferences");
                object prefs = preferences.GetProperty("instance", Flags).GetValue(null);
                var options = preferences.GetField("options", Flags).GetValue(prefs);
                var strip = EditorType("ComponentStrip");
                foreach (string name in Samples)
                {
                    Type type = AppDomain.CurrentDomain.GetAssemblies()
                        .Select(a => a.GetType(name, false)).FirstOrDefault(t => t != null);
                    if (type == null)
                        throw new InvalidOperationException("Required SDK component missing " + name);
                    var host = new GameObject(type.Name);
                    host.SetActive(false);
                    try
                    {
                        var component = host.AddComponent(type);
                        var image = strip.GetMethod("Icon", Flags).Invoke(null, new object[] { component }) as Texture;
                        var count = (int)strip.GetMethod("Collect", Flags).Invoke(null, new[] { host, options });
                        object expected = name.StartsWith("nadena.", StringComparison.Ordinal)
                            ? EditorType("ModularAvatarComponentIcons").GetMethod("GetIcon", Flags)
                                .Invoke(null, new object[] { type, MonoScript.FromMonoBehaviour((MonoBehaviour)component) })
                            : EditorType("VrcComponentIcons").GetMethod("GetIcon", Flags).Invoke(null, new object[] { type });
                        if (count < 1 || image == null || !ReferenceEquals(image, expected) ||
                            image.width == 0 || image.height == 0)
                            throw new InvalidOperationException("Missing or misrouted SDK icon for " + name);
                        log.Add("PASS " + type.Name + " " + image.name);
                    }
                    finally
                    {
                        Object.DestroyImmediate(host);
                    }
                }
                if (scene.rootCount != 0)
                    throw new InvalidOperationException("Unexpected objects in SDK fixture.");
                exit = 0;
            }
            catch (Exception error)
            {
                log.Add(error.ToString());
                Debug.LogException(error);
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/sdk-icons.txt", log);
            EditorApplication.Exit(exit);
        }
    }
}
