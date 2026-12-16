using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HierarchyDecoratorCI
{
    // Run only in a disposable project. In graphical mode, cancel then discard each dirty-scene prompt.
    public static class SceneSwitchProbe
    {
        private const string Folder = "Assets/SceneSwitchFixture";
        private static readonly List<string> Checks = new List<string>();
        private static readonly MethodInfo Open = Type.GetType("VRCLearn.HierarchyDecorator.Editor.HierarchySceneMenu, VRCLearn.HierarchyDecorator.Editor", true)
            .GetMethod("OpenScene", BindingFlags.Static | BindingFlags.NonPublic);

        [Serializable]
        private class Report
        {
            public bool success;
            public string unityVersion;
            public string error;
            public string[] checks;
        }

        private static void CheckPreferenceReset()
        {
            const string file = "UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset";
            var type = Type.GetType("VRCLearn.HierarchyDecorator.Editor.HierarchyPreferences, VRCLearn.HierarchyDecorator.Editor", true);
            var prefs = (UnityEngine.Object)type.GetProperty("instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy).GetValue(null);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            string original = EditorJsonUtility.ToJson(prefs);
            try
            {
                using (var serialized = new SerializedObject(prefs))
                {
                    serialized.FindProperty("options.navigation").boolValue = false;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
                type.GetMethod("Persist", flags).Invoke(prefs, null);
                string custom = File.ReadAllText(file);
                type.GetMethod("RestoreDefaults", flags).Invoke(prefs, null);
                Undo.FlushUndoRecordObjects();
                string reset = File.ReadAllText(file);
                Require(custom != reset, "Restore preferences changes navigation");
                Undo.PerformUndo();
                Require(File.ReadAllText(file) == custom, "Undo preferences reset persists to disk");
                Undo.PerformRedo();
                Require(File.ReadAllText(file) == reset, "Redo preferences reset persists to disk");
            }
            finally
            {
                Undo.ClearUndo(prefs);
                EditorJsonUtility.FromJsonOverwrite(original, prefs);
                type.GetMethod("Persist", flags).Invoke(prefs, null);
            }
        }

        public static void Run()
        {
            if (!File.Exists(Path.Combine(Application.dataPath, "../ProjectSettings/SceneSwitchProbe.enabled")))
                throw new InvalidOperationException("Use an explicitly enabled disposable project.");
            if (Application.isBatchMode) Check();
            else EditorApplication.update += WaitForEditor;
        }

        private static void WaitForEditor()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            EditorApplication.update -= WaitForEditor;
            Check();
        }

        private static void Check()
        {
            Exception failure = null;
            try
            {
                CheckPreferenceReset();
                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "SceneSwitchFixture");
                foreach (string name in new[] { "A", "B", "C" })
                {
                    Scene fixture = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                    Require(EditorSceneManager.SaveScene(fixture, PathFor(name)), "Saved fixture " + name);
                }

                CheckBookmarkHistory();

                foreach (NewSceneSetup setup in new[] { NewSceneSetup.DefaultGameObjects, NewSceneSetup.EmptyScene })
                {
                    Scene source = EditorSceneManager.NewScene(setup, NewSceneMode.Single);
                    Require(source.path == string.Empty && !source.isDirty, "Clean Untitled: " + setup);
                    Switch(source, "A");
                    Require(!source.IsValid() && SceneManager.sceneCount == 1 &&
                        SceneManager.GetActiveScene().path == PathFor("A"), "Replaced clean Untitled without a prompt: " + setup);
                }

                Scene saved = SceneManager.GetActiveScene();
                Switch(saved, "B");
                Require(!saved.IsValid() && SceneManager.GetActiveScene().path == PathFor("B"), "Replaced a clean saved scene");

                Scene other = EditorSceneManager.OpenScene(PathFor("A"), OpenSceneMode.Additive);
                var marker = new GameObject("Unrelated unsaved object");
                SceneManager.MoveGameObjectToScene(marker, other);
                EditorSceneManager.MarkSceneDirty(other);
                Scene sourceB = SceneManager.GetSceneByPath(PathFor("B"));
                SceneManager.SetActiveScene(sourceB);
                Switch(sourceB, "A");
                Require(SceneManager.GetActiveScene() == other && sourceB.isLoaded && SceneManager.sceneCount == 2,
                    "An already loaded scene becomes active without closing the source");
                Switch(sourceB, "C");
                Require(SceneManager.GetActiveScene() == other && SceneManager.GetSceneAt(0).path == PathFor("C") &&
                    SceneManager.GetSceneAt(1) == other && other.isDirty && marker != null,
                    "Replacing a non-active scene keeps the scene order and active dirty scene");
                Switch(SceneManager.GetSceneAt(0), "B");
                sourceB = SceneManager.GetSceneByPath(PathFor("B"));
                SceneManager.SetActiveScene(sourceB);
                Switch(sourceB, "C");
                Require(other.IsValid() && other.isDirty && marker != null && SceneManager.sceneCount == 2 &&
                    SceneManager.GetActiveScene().path == PathFor("C"), "Other dirty scene and its objects survive replacement");
                EditorSceneManager.CloseScene(other, true);

                if (!Application.isBatchMode)
                {
                    Scene dirtyUntitled = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                    CheckDirtyScene(dirtyUntitled, "Untitled");
                    CheckDirtyScene(SceneManager.GetActiveScene(), "saved");
                }
            }
            catch (Exception error) { failure = error; }

            string output = Path.Combine(Application.dataPath, "../Logs/SceneSwitchProbe");
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "result.json"), JsonUtility.ToJson(new Report
            {
                success = failure == null,
                unityVersion = Application.unityVersion,
                error = failure == null ? null : failure.ToString(),
                checks = Checks.ToArray()
            }, true));
            if (failure != null) Debug.LogException(failure);
            EditorApplication.Exit(failure == null ? 0 : 1);
        }

        private static void CheckDirtyScene(Scene source, string label)
        {
            var marker = new GameObject("Unsaved " + label + " object");
            EditorSceneManager.MarkSceneDirty(source);
            Debug.Log("SCENE_SWITCH_PROBE_CANCEL " + label);
            Switch(source, "B");
            Require(source.IsValid() && source.isDirty && marker != null, "Cancel preserves dirty " + label + " scene");
            Debug.Log("SCENE_SWITCH_PROBE_DISCARD " + label);
            Switch(source, "B");
            Require(!source.IsValid() && SceneManager.GetActiveScene().path == PathFor("B"), "Don't Save replaces dirty " + label + " scene");
            // Use C for the next source, so the following switch to B exercises replacement.
            Switch(SceneManager.GetActiveScene(), "C");
        }

        private static void CheckBookmarkHistory()
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static |
                BindingFlags.Instance | BindingFlags.FlattenHierarchy;
            const string file = "UserSettings/UnityDecorator/HierarchyDecorator.Data.asset";
            Type EditorType(string name) => Type.GetType("VRCLearn.HierarchyDecorator.Editor." + name +
                ", VRCLearn.HierarchyDecorator.Editor", true);
            Type type = EditorType("HierarchyDecoratorData");
            var store = (UnityEngine.Object)type.GetProperty("instance", flags).GetValue(null);
            object Call(string name, params object[] args) => type.GetMethod(name, flags).Invoke(store, args);
            var objects = SceneManager.GetActiveScene().GetRootGameObjects();
            string Key(GameObject obj) => GlobalObjectId.GetGlobalObjectIdSlow(obj).ToString();
            Color Last() => (Color)EditorType("SharedPalette").GetProperty("LastColor", flags).GetValue(null);
            string Snapshot() => EditorJsonUtility.ToJson(store) + "\n" + File.ReadAllText(file);
            Call("Persist");
            string original = Snapshot();
            EditorType("GameObjectIconWindow").GetMethod("ApplyColor", flags)
                .Invoke(null, new object[] { objects[0], (Color)new Color32(103, 151, 233, 255), false });
            string colored = Snapshot();
            Require(colored != original && Last() == (Color)new Color32(103, 151, 233, 255),
                "Applied row tint and remembered it before bookmarking");
            Require((bool)Call("InsertBookmarks", new[] { objects[1], objects[0] }, 0), "Bookmark two objects as one action");
            string added = Snapshot();
            Call("MoveBookmark", Key(objects[1]), 2);
            string moved = Snapshot();
            Call("RemoveBookmark", Key(objects[1]));
            string removed = Snapshot();
            Require(added != colored && moved != added && removed != moved, "All history steps change the fixture");
            Call("RemoveBookmark", Key(objects[1]));
            Call("MoveBookmark", Key(objects[0]), 0);
            Call("InsertBookmarks", new[] { objects[0] }, 0);
            foreach (var state in new[] { moved, added, colored, original })
            {
                Undo.PerformUndo();
                Require(Snapshot() == state && Last() == (Color)new Color32(103, 151, 233, 255),
                    "Undo one edit in memory and on disk without changing the recent color");
            }
            foreach (var state in new[] { colored, added, moved, removed })
            {
                Undo.PerformRedo();
                Require(Snapshot() == state, "Redo one edit in memory and on disk");
            }
            for (int i = 0; i < 4; i++) Undo.PerformUndo();
            Undo.ClearAll();

            var saved = objects[0];
            var extra = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var pending = new GameObject("Unsaved bookmark");
            SceneManager.MoveGameObjectToScene(pending, extra);
            System.Collections.IList Pins() => (System.Collections.IList)type.GetProperty("Pins", flags).GetValue(store);
            GameObject Target(int index) => (GameObject)EditorType("ObjectPin").GetMethod("Resolve", flags).Invoke(Pins()[index], null);
            Call("InsertBookmarks", new[] { saved, pending, pending }, 0);
            Require(Pins().Count == 2 && Target(1) == pending && !File.ReadAllText(file).Contains(pending.name),
                "Mixed bookmark batch omits unsaved entries on disk");
            string tempKey = (string)EditorType("ObjectPin").GetField("key", flags).GetValue(Pins()[1]);
            Call("MoveBookmark", tempKey, 0);
            Require(Target(0) == pending && Target(1) == saved, "Move a temporary bookmark before a saved object");
            Call("RemoveBookmark", tempKey);
            Undo.PerformUndo();
            Require(Pins().Count == 2 && Target(0) == pending && Target(1) == saved, "Undo temporary removal resolves the correct objects");
            Undo.PerformUndo();
            Require(Target(0) == saved && Target(1) == pending, "Undo mixed reorder resolves the correct objects");
            Undo.PerformUndo();
            Require(Snapshot() == original, "Undo mixed batch as one action");
            Undo.PerformRedo();
            Undo.PerformRedo();
            Require(Target(0) == pending && !File.ReadAllText(file).Contains(tempKey), "Redo restores only the in-memory temporary pin");
            Require(EditorSceneManager.SaveScene(extra, PathFor("Bookmarks")) && Target(0) == pending &&
                File.ReadAllText(file).Contains(Key(pending)), "First save persists the bookmark in place");
            Undo.PerformUndo();
            Require(Target(1) == pending && File.ReadAllText(file).Contains(Key(pending)), "Undo across first save retains the new identity");
            Undo.PerformRedo();
            Require(Target(0) == pending, "Redo after first save preserves ordering");
            EditorSceneManager.CloseScene(extra, true);
            Require(Pins().Count == 2 && Target(0) == null, "Closed saved scenes retain bookmarks");
            // Unity can drop Undo groups on scene close. Exercise an action recorded while it is closed.
            Call("MoveBookmark", Key(saved), 0);
            Require(Pins().Count == 2 && Target(0) == saved && Target(1) == null, "Reorder an unavailable bookmark");
            Undo.PerformUndo();
            Require(Pins().Count == 2 && Target(1) == saved && Target(0) == null, "Undo reorder with a closed scene");
            Undo.PerformRedo();
            Require(Pins().Count == 2 && Target(0) == saved && Target(1) == null, "Redo reorder with a closed scene");
            Undo.PerformUndo();
            extra = EditorSceneManager.OpenScene(PathFor("Bookmarks"), OpenSceneMode.Additive);
            Require(Target(0) != null && Target(0).scene == extra, "Reopen after Undo resolves the saved scene object");
            EditorSceneManager.CloseScene(extra, true);
            var discarded = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var discardedTarget = new GameObject("Discarded");
            SceneManager.MoveGameObjectToScene(discardedTarget, discarded);
            Call("InsertBookmarks", new[] { discardedTarget }, 0);
            EditorSceneManager.CloseScene(discarded, true);
            Require(Pins().Count == 2, "Closing an unsaved scene removes only its temporary bookmark");
            Undo.ClearAll();
            string pinnedKey = (string)EditorType("ObjectPin").GetField("key", flags).GetValue(Pins()[0]);
            Call("RemoveBookmark", pinnedKey);
            Call("RemoveBookmark", Key(saved));

            // An additive scene can take its own Undo steps with it on close.
            void Tint(GameObject obj, bool region) => EditorType("GameObjectIconWindow").GetMethod("ApplyColor", flags)
                .Invoke(null, new object[] { obj, (Color)new Color32(103, 151, 233, 255), region });
            Type palette = EditorType("GameObjectIconWindow");
            var swatches = (List<Color>)EditorType("SharedPalette").GetProperty("Colors", flags).GetValue(null);
            Color32 earlierColor = new Color32(6, 24, 107, 255);
            Color32 laterColor = new Color32(37, 53, 118, 255);
            int paletteGroup = Undo.GetCurrentGroup();
            palette.GetMethod("AddPaletteColor", flags).Invoke(null, new object[] { earlierColor });
            Require(Undo.GetCurrentGroup() == paletteGroup, "Adding a swatch does not start an Undo group");
            string firstScene = AssetDatabase.AssetPathToGUID(saved.scene.path);
            Call("ToggleSceneBookmark", firstScene);
            Tint(saved, false);
            Call("InsertBookmarks", new[] { saved, objects[1] }, 0);
            Call("MoveBookmark", Key(objects[1]), 0);
            extra = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var later = new GameObject("Later bookmark");
            SceneManager.MoveGameObjectToScene(later, extra);
            Call("InsertBookmarks", new[] { later }, 0);
            Require(EditorSceneManager.SaveScene(extra, PathFor("Later")), "Save later bookmark in another scene");
            string laterKey = Key(later);
            string laterScene = AssetDatabase.AssetPathToGUID(extra.path);
            Call("ToggleSceneBookmark", laterScene);
            Tint(later, true);
            var other = Type.GetType("VRCLearn.ProjectDecorator.Editor.FolderDecorationPopup, VRCLearn.ProjectDecorator.Editor");
            (other ?? palette).GetMethod("AddPaletteColor", flags).Invoke(null, new object[] { laterColor });
            EditorSceneManager.CloseScene(extra, true);
            Undo.PerformUndo();
            Require(Pins().Count == 3 && Target(1) == saved && File.ReadAllText(file).Contains(laterKey),
                "Undo an earlier move without replacing a closed scene bookmark");
            Undo.PerformUndo();
            Require(Pins().Count == 1 && File.ReadAllText(file).Contains(laterKey),
                "Undo an earlier addition keeps only the later bookmark");
            Undo.PerformUndo();
            string remaining = File.ReadAllText(file);
            Require(!remaining.Contains(Key(saved)) && remaining.Contains(laterKey) && remaining.Contains("subtree: 1"),
                "Undo earlier row color preserves later region");
            Undo.PerformUndo();
            remaining = File.ReadAllText(file);
            Require(!remaining.Contains(firstScene) && remaining.Contains(laterScene),
                "Undo earlier scene bookmark preserves later scene");
            Require(swatches.Contains(earlierColor) && swatches.Contains(laterColor) && Last().Equals((Color)laterColor),
                "Undoing decorations keeps both swatches and the newer selection");
            Undo.PerformRedo();
            Undo.PerformRedo();
            Require(File.ReadAllText(file).Contains(Key(saved)) && File.ReadAllText(file).Contains("subtree: 1"),
                "Redo row color keeps both tints");
            Undo.PerformRedo();
            Undo.PerformRedo();
            Require(Pins().Count == 3 && Target(2) == saved && File.ReadAllText(file).Contains(laterKey),
                "Redo earlier edits keeps the later bookmark at the front");
            Require(Last().Equals((Color)laterColor), "Redo older colors preserves later selection");
            palette.GetMethod("RemovePaletteColor", flags).Invoke(null, new object[] { (Color)earlierColor });
            palette.GetMethod("RemovePaletteColor", flags).Invoke(null, new object[] { (Color)laterColor });
            Call("RemoveBookmark", laterKey);
            Call("RemoveBookmark", Key(objects[1]));
            Call("RemoveBookmark", Key(saved));
            Undo.ClearAll();
        }

        private static string PathFor(string name) => Folder + "/" + name + ".unity";

        private static void Switch(Scene source, string name)
        {
            Debug.Log("SCENE_SWITCH_PROBE_OPEN source=" + source.path + " dirty=" + source.isDirty + " target=" + name);
            Open.Invoke(null, new object[] { source, AssetDatabase.AssetPathToGUID(PathFor(name)) });
        }

        private static void Require(bool condition, string check)
        {
            if (!condition) throw new InvalidOperationException(check);
            Checks.Add(check);
            Debug.Log("SCENE_SWITCH_PROBE_OK " + check);
        }
    }
}
