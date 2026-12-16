// Companion checks for the disposable graphical Hierarchy probe.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HierarchyDecoratorCI
{
    public static partial class HierarchyProbe
    {
        private static void ClickIn(EditorWindow target, float x, float y)
        {
            foreach (var type in new[] {EventType.MouseDown, EventType.MouseUp})
                target.SendEvent(new Event {type = type, button = 0, clickCount = 1, mousePosition = new Vector2(x, y)});
        }

        private static IEnumerable<float> IconChecks(GameObject target)
        {
            const string path = "Assets/ProbeSymbol.asset";
            var asset = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (asset == null)
            {
                asset = new Texture2D(16,16,TextureFormat.RGBA32,false) { filterMode = FilterMode.Point };
                for (int y = 0; y < 16; ++y)
                    for (int x = 0; x < 16; ++x)
                        asset.SetPixel(x, y, x >= 5 && x <= 10 && y >= 5 && y <= 10 ? Color.magenta : Color.clear);
                asset.Apply();
                AssetDatabase.CreateAsset(asset,path);
            }
            var picker = HD("GameObjectIconWindow");
            Call(picker,"ApplyIcon",target,asset);
            Check(EditorGUIUtility.GetIconForObject(target) == asset, "Assigned project icon stored on object");
            window.Repaint();
            yield return 0.5f;
            var pixels = Capture("icon-check",window);
            float scale = EditorGUIUtility.pixelsPerPoint;
            int width = Mathf.RoundToInt(window.position.width * scale);
            var bounds = Rows[target.GetInstanceID()];
            Color32 Sample(int offset)
            {
                int y = Mathf.FloorToInt(bounds.center.y * scale);
                int x = Mathf.FloorToInt((bounds.x + offset) * scale);
                return pixels[pixels.Length - (y + 1) * width + x];
            }
            Color32 center = Sample(8);
            Check(center.r > 210 && center.b > 210 && center.g < 42, "Assigned icon visible on a regular row");
            Check(Sample(2).Equals(Sample(130)) && Sample(13).Equals(Sample(130)),
                "Transparent project icon pixels do not leak the native cube");
            var previous = Selection.activeGameObject;
            Selection.activeGameObject = target;
            window.Repaint();
            yield return 0.35f;
            pixels = Capture("icon-selected",window);
            Check(Sample(2).Equals(Sample(130)) && Sample(8).Equals(center),
                "Transparent icon keeps native selection background");
            Selection.activeGameObject = previous;
            yield return 0.2f;
            Click(new Vector2(bounds.x + 38, bounds.center.y));
            yield return 0.3f;
            pixels = Capture("icon-focused",window);
            Check(Selection.activeGameObject == target && Sample(2).Equals(Sample(130)) && Sample(8).Equals(center),
                "Transparent icon keeps the background when the tree has keyboard focus");
            Selection.activeGameObject = previous;
            Call(picker,"ShowPalette",target,new Vector2(540,120));
            yield return 0.25f;
            var popup = (EditorWindow)picker.GetField("activePalette",Any).GetValue(null);
            Check(popup != null && EditorWindow.focusedWindow == popup, "Icon palette has focus before hover");
            popup.SendEvent(new Event { type = EventType.MouseEnterWindow, mousePosition = new Vector2(25,128) });
            popup.SendEvent(new Event { type = EventType.MouseMove, mousePosition = new Vector2(25,128) });
            yield return 0.4f;
            var hover = Call(picker,"GetRowPreview",target);
            pixels = Capture("icon-preview",window);
            Check((bool)Field(hover,"HasIcon") && Field(hover,"Icon") == null && !Sample(8).Equals(center)
                && EditorGUIUtility.GetIconForObject(target) == asset, "Hovering default previews without editing the assigned icon");
            popup.SendEvent(new Event { type = EventType.MouseMove, alt = true, mousePosition = new Vector2(52,59) });
            yield return 0.35f;
            hover = Call(picker,"GetRowPreview",target);
            Check((bool)Field(hover,"HasColor") && (bool)Field(hover,"ColorRegion") && !(bool)Field(hover,"HasIcon"),
                "Alt-hover switches from icon preview to region preview");
            popup.SendEvent(new Event { type = EventType.MouseLeaveWindow });
            yield return 0.2f;
            hover = Call(picker,"GetRowPreview",target);
            Check(!(bool)Field(hover,"HasIcon") && !(bool)Field(hover,"HasColor")
                && EditorGUIUtility.GetIconForObject(target) == asset, "Leaving the palette clears only the preview");
            popup.SendEvent(new Event { type = EventType.MouseEnterWindow, alt = true, mousePosition = new Vector2(52,59) });
            popup.SendEvent(new Event { type = EventType.MouseMove, alt = true, mousePosition = new Vector2(52,59) });
            yield return 0.35f;
            hover = Call(picker,"GetRowPreview",target);
            Check((bool)Field(hover,"HasColor") && (bool)Field(hover,"ColorRegion") && !(bool)Field(hover,"HasIcon"),
                "Re-entering with Alt previews the color region");
            popup.Close();
            window.Focus();
            yield return 0.25f;
            pixels = Capture("icon-restored",window);
            Check(Sample(8).Equals(center), "Closing the palette restores the assigned icon");
            Call(picker,"ApplyIcon",target,null);
            Check(EditorGUIUtility.GetIconForObject(target) == null, "Restore default icon");
            Undo.PerformUndo();
            Check(EditorGUIUtility.GetIconForObject(target) == asset, "Undo restores project icon");
            Undo.PerformRedo();
            Check(EditorGUIUtility.GetIconForObject(target) == null, "Redo clears project icon");
            Call(picker,"ApplyProjectIcon",target,asset);
            int IconCount() => ((IList)HD("SharedPalette").GetProperty("Icons", Any).GetValue(null)).Count;
            Check(IconCount() == 1 && EditorGUIUtility.GetIconForObject(target) == asset, "Texture picker adds and assigns an icon");
            Undo.PerformUndo();
            Check(IconCount() == 1 && EditorGUIUtility.GetIconForObject(target) == null, "Undo clears the object icon but keeps the shared texture");
            Undo.PerformRedo();
            Check(IconCount() == 1 && EditorGUIUtility.GetIconForObject(target) == asset, "Redo reapplies the icon without duplicating the texture");
            Undo.PerformUndo();
            var colors = Field(personal,"RowColors");
            object[] entry = { target, default(Color), false };
            var swatch = (Color)((IList)HD("SharedPalette").GetProperty("Colors", Any).GetValue(null))[0];
            Call(picker,"ApplyColor",target,swatch,true);
            Check((bool)Call(colors,"TryGetColor",entry) && (bool)entry[2] && swatch.Equals(entry[1]) &&
                EditorGUIUtility.GetIconForObject(target) == null, "Custom color region is independent of the icon");
            var shared = HD("SharedPalette");
            var pd = Type.GetType("VRCLearn.ProjectDecorator.Editor.SharedPalette, VRCLearn.ProjectDecorator.Editor");
            if (pd != null)
            {
                var folders = pd.Assembly.GetType("VRCLearn.ProjectDecorator.Editor.FolderDecorationPopup", true);
                var data = pd.Assembly.GetType("VRCLearn.ProjectDecorator.Editor.ProjectDecoratorData", true)
                    .GetProperty("instance", Any).GetValue(null);
                string folder = AssetDatabase.AssetPathToGUID("Assets/Editor");
                string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));
                Call(folders,"ApplyColorRegion",folder,swatch,true);
                Call(folders,"ApplyIcon",folder,asset);
                Call(pd,"AddIcon",guid);
                Call(shared,"AddIcon",guid);
                var icons = (IList)shared.GetProperty("Icons", Any).GetValue(null);
                Check(icons.Count == 1 && (string)icons[0] == guid,"PD and HD share unique project icons");
                int group = Undo.GetCurrentGroup();
                Call(shared,"RemoveIcon",0);
                Check(Undo.GetCurrentGroup() == group && ((IList)pd.GetProperty("Icons",Any).GetValue(null)).Count == 0,
                    "Removing a shared icon updates both tools without starting an Undo group");
                Call(folders,"RemovePaletteColor",swatch);
                var decoration = Call(data,"GetDecoration",folder);
                Check((bool)Field(decoration,"hasColor") && (bool)Field(decoration,"colorRegion") &&
                    (string)Field(decoration,"icon") == guid && (bool)Call(colors,"TryGetColor",entry) &&
                    (bool)entry[2] && ((IList)shared.GetProperty("Colors",Any).GetValue(null)).Count == 0,
                    "Removing shared entries keeps folder and object decorations");
                Check(Undo.GetCurrentGroup() == group, "Removing a shared color leaves the current Undo group alone");
                Undo.PerformUndo();
                Check(string.IsNullOrEmpty((string)Field(Call(data,"GetDecoration",folder),"icon")) && icons.Count == 0 &&
                    ((IList)shared.GetProperty("Colors",Any).GetValue(null)).Count == 0,
                    "Undo reaches the folder icon without restoring deleted swatches or textures");
                Undo.PerformRedo();
                Check((string)Field(Call(data,"GetDecoration",folder),"icon") == guid && icons.Count == 0 &&
                    ((IList)pd.GetProperty("Colors",Any).GetValue(null)).Count == 0,
                    "Redo reapplies the folder icon without changing the palette");
                Call(picker,"AddPaletteColor",(Color32)swatch);
                Call(folders,"AddPaletteColor",(Color32)swatch);
                Check(((IList)pd.GetProperty("Colors",Any).GetValue(null)).Count == 1 &&
                    swatch.Equals(pd.GetProperty("LastColor",Any).GetValue(null)) &&
                    System.IO.File.Exists("UserSettings/UnityDecorator/UnityDecorator.Palette.json"),
                    "HD and PD share the last color and deduplicate swatches");
                Call(folders,"ApplyColorRegion",folder,null,false);
                Call(folders,"ApplyIcon",folder,null);
            }
            Call(picker,"ApplyColor",target,null,false);
            Check(!(bool)Call(colors,"TryGetColor",entry), "Clear custom color region");
        }

        private static void MissingWarning(MonoScript script)
        {
            const string path = "Assets/DetachedScript.prefab";
            var host = Node("Missing",null,typeof(BoxCollider),typeof(SphereCollider),typeof(ActiveToggleProbe));
            PrefabUtility.SaveAsPrefabAsset(host, path);
            Object.DestroyImmediate(host);
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(script));
            File.WriteAllText(path,File.ReadAllText(path).Replace(guid,Guid.NewGuid().ToString("N")));
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Type strip = HD("ComponentStrip");
            Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(asset) == 1, "Real missing script fixture");
            Check((int)Call(strip,"Collect",asset,options) == 2 && (bool)strip.GetField("missing",Any).GetValue(null) &&
                (int)Call(strip,"Visible",3,1) == 1, "Warning has space beside icon limit and overflow");
            Set(options,"missingScripts",false);
            Check((int)Call(strip,"Collect",asset,options) == 2 && !(bool)strip.GetField("missing",Any).GetValue(null),
                "Missing script warning is optional");
            Set(options,"missingScripts",true);
        }

        private static void SceneFiltering(EditorWindow popup)
        {
            var rows = (IList)Field(popup,"filtered");
            var favorites = (HashSet<string>)Field(popup,"favorites");
            Set(popup,"search","ASSETS/AVAT");
            Call(popup,"SortAndFilter");
            Check(rows.Count == 1 && (bool)Field(rows[0],"Current") && (bool)Field(rows[0],"Loaded"),
                "Scene search matches a folder and file irrespective of case");
            Set(popup,"search","");
            Call(popup,"SortAndFilter");
            string guid = (string)Field(rows[rows.Count - 1],"Guid");
            const string file = "UserSettings/UnityDecorator/HierarchyDecorator.Data.asset";
            bool Saved() => File.ReadAllLines(file).Any(line => line.Trim() == "- " + guid);
            Call(personal,"ToggleSceneBookmark",guid);
            Check(favorites.Contains(guid) && Saved(),
                "Scene star persists in project preferences");
            Check((string)Field(rows[0],"Guid") == guid,"Scene bookmarks come first");
            Call(personal,"ToggleSceneBookmark",guid);
            Check(!favorites.Contains(guid) && !Saved(),
                "Removing a scene star updates the project preferences");
            popup.SendEvent(new Event {type = EventType.KeyDown, keyCode = KeyCode.DownArrow});
            Check((int)Field(popup,"selectedIndex") == 0, "Scene picker keyboard navigation");
        }

        private static void SwipeModes(GameObject a, GameObject b, GameObject parent)
        {
            void Swipe(GameObject start, GameObject end, string depth)
            {
                Set(options,"depth",Enum.Parse(HD("SwipeDepth"),depth));
                Send(EventType.MouseDown,40,Rows[start.GetInstanceID()].center.y);
                Send(EventType.MouseDrag,40,Rows[end.GetInstanceID()].center.y);
                Send(EventType.MouseUp,40,Rows[end.GetInstanceID()].center.y);
            }

            Swipe(a,parent,"Deeper");
            Check(!a.activeSelf && parent.activeSelf, "Deeper rejects ancestors");
            a.SetActive(true);
            Swipe(parent,b,"Shallower");
            Check(!parent.activeSelf && b.activeSelf, "Shallower rejects descendants");
            parent.SetActive(true);
            b.SetActive(false);
            Swipe(a,b,"All");
            Check(!a.activeSelf && !b.activeSelf, "Same-state filter skips a different starting state");
            a.SetActive(true);
            Set(options,"sameState",false);
            Swipe(a,b,"All");
            Check(!a.activeSelf && b.activeSelf, "Mixed-state swipe inverts each visited object");
            a.SetActive(true);
            Set(options,"sameState",true);
        }

        private static GameObject CreateOverriddenInstance(GameObject prefab)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = "= Override";
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
            var shape = instance.GetComponent<BoxCollider>();
            shape.size = new Vector3(2,3,4);
            PrefabUtility.RecordPrefabInstancePropertyModifications(shape);
            Check(PrefabUtility.HasPrefabInstanceAnyOverrides(instance,false), "Fixture has a non-default override");
            return instance;
        }

        private static IEnumerable<float> PrefabChecks(object tree, IMGUIContainer bar, GameObject instance)
        {
            Color32[] Margin(string name)
            {
                var pixels = Capture(name,window);
                var edge = new List<Color32>();
                float scale = EditorGUIUtility.pixelsPerPoint;
                int width = Mathf.RoundToInt(window.position.width * scale);
                Rect bounds = Rows[instance.GetInstanceID()];
                for (int y = Mathf.RoundToInt((bounds.y + 2) * scale); y < Mathf.RoundToInt((bounds.yMax - 2) * scale); ++y)
                    for (int x = Mathf.RoundToInt(32 * scale); x < Mathf.RoundToInt(34 * scale); ++x)
                        edge.Add(pixels[pixels.Length - (y + 1) * width + x]);
                return edge.ToArray();
            }
            Set(options,"active",false);
            Set(options,"headers",false);
            Rows.Remove(instance.GetInstanceID());
            double deadline = EditorApplication.timeSinceStartup + 5;
            while (!Rows.ContainsKey(instance.GetInstanceID()) && EditorApplication.timeSinceStartup < deadline)
            {
                EditorApplication.QueuePlayerLoopUpdate();
                window.Repaint();
                yield return 0.15f;
            }
            Check(Rows.ContainsKey(instance.GetInstanceID()), "Prefab instance has been painted");
            yield return 0.25f;
            Color32[] original = Margin("native-edge");
            Check(original.Any(pixel => pixel.b > pixel.r + 42), "Fixture has native blue prefab override marker");
            Set(options,"active",true);
            Set(options,"headers",true);
            Set(options,"alternate",true);
            window.Repaint();
            yield return 0.4f;
            Check(Margin("decorated-edge").SequenceEqual(original), "Headings, stripes and toggles keep the native override pixels");
            Set(options,"alternate",false);
            Object.DestroyImmediate(instance);
            var stage = PrefabStageUtility.OpenPrefab("Assets/Joint.prefab");
            yield return 0.8f;
            GameObject root = stage.prefabContentsRoot;
            Selection.objects = new Object[] { root };
            Call(tree,"SetExpandedRecursive",root.GetInstanceID(),false);
            window.Focus();
            window.Repaint();
            yield return 0.55f;
            Check(bar.resolvedStyle.display == DisplayStyle.Flex && Mathf.Abs(bar.worldBound.width - 23) < 1,
                "Prefab toolbar offers folding while preserving native controls");
            Click(new Vector2(49,9));
            yield return 0.45f;
            Check(((int[])Call(tree,"GetExpandedIDs")).Contains(root.GetInstanceID()), "Focus branch in Prefab Mode");
            Check(!(bool)HD("HierarchySceneMenu").GetProperty("CanSwitch",Any).GetValue(null),
                "Scene switch is unavailable in Prefab Mode");
            Check(!(bool)Call(HD("ObjectPin"),"Accepts",root), "Prefab stage is not a scene bookmark target");
            var row = Rows[root.GetInstanceID()];
            Click(new Vector2(40,row.center.y));
            yield return 0.25f;
            Check(root.activeSelf && !stage.scene.isDirty, "No object toggle in Prefab Mode");
            var data = Field(personal,"RowColors");
            Call(data,"SetColor",root,(Color)new Color32(103,151,233,255),true);
            var first = root.transform.GetChild(0).gameObject;
            var second = root.transform.GetChild(1).gameObject;
            Check(first.name == second.name, "Duplicate names in stage fixture");
            Call(data,"SetColor",first,Color.red,false);
            Call(data,"SetColor",second,Color.green,false);
            var identities = new[] {root,first,second}.Select(obj => (string)Call(HD("ObjectRowColors"),"Identity",obj)).ToArray();
            Debug.Log("PREFAB_IDS " + string.Join(", ",identities));
            Check(identities.Distinct().Count() == 3,"Every prefab object has its own key");
            Call(personal,"Persist");
            window.Repaint();
            yield return 0.3f;
            Capture("prefab",window);
            Check(!stage.scene.isDirty,"Personal prefab colors do not dirty assets");
            StageUtility.GoToMainStage();
            yield return 0.6f;
            stage = PrefabStageUtility.OpenPrefab("Assets/Joint.prefab");
            yield return 0.6f;
            object[] args = {stage.prefabContentsRoot,default(Color),false};
            Check((bool)Call(data,"TryGetColor",args) && (bool)args[2],"Prefab row colors survive leaving and reopening the stage");
            for(int i=0;i<2;i++)
            {
                args[0]=stage.prefabContentsRoot.transform.GetChild(i).gameObject;
                Check((bool)Call(data,"TryGetColor",args) && (Color)args[1] == (i==0 ? Color.red : Color.green) &&
                    !(bool)args[2],"Duplicate child maintains its tint " + i);
            }
            StageUtility.GoToMainStage();
            window.Focus();
            yield return 0.7f;
        }

        private static IEnumerable<float> ComponentGridChecks(EditorWindow preview, Type provider)
        {
            // Use a wide preview so that the hint above the filters stays on one line.
            var previous = preview.position;
            const int width = 660, firstCategory = 430, row = 19, firstResult = 394, actions = 373;
            preview.position = new Rect(80,80,width,720);
            preview.Repaint();
            yield return 0.4f;
            Capture("components-grid",preview);

            var browser = provider.GetField("Browser",Any).GetValue(null);
            var names = (string[])browser.GetType().GetField("Sections",Any).GetValue(null);
            var results = (IList)Field(browser,"results");
            object Policy() => Field(Field(prefs,"options"),"visibility");
            string Key(int index) => (string)Field(results[index],"key");
            bool? Rule(string key) => (bool?)Call(Policy(),"Rule",key);
            bool Visible(Type type) => (bool)Call(Policy(),"Allows",type);
            void Select(string name) => ClickIn(preview,45,firstCategory + row * Array.IndexOf(names,name));
            Check(((IList)Field(browser,"catalog")).Count > 30,"Editor TypeCache catalog populated");
            string before = EditorJsonUtility.ToJson(prefs);
            Select("Physics");
            yield return 0.25f;
            int physics = Array.IndexOf(names,"Physics");
            Check((int)Field(browser,"section") == physics && results.Count > 3 &&
                results.Cast<object>().All(x => (int)Field(x,"section") == physics) &&
                EditorJsonUtility.ToJson(prefs) == before,"Sidebar filters without editing preferences");

            string left = Key(0), right = Key((results.Count + 1) / 2);
            Type first = (Type)Field(results[0],"type");
            ClickIn(preview,160,firstResult);
            yield return 0.25f;
            Check(Rule(left) == false && !Visible(first) && Rule(right) == null,"Uncheck excludes only the left type");
            var rules = (GenericMenu)Call(browser,"RuleMenu",left,false);
            Check(rules.GetItemCount() == 3,"Context menu offers default, show and exclude");
            Undo.PerformUndo();
            yield return 0.25f;
            Check(Rule(left) == null && Visible(first),"Undo restores inherited component visibility");
            Undo.PerformRedo();
            yield return 0.25f;
            Check(Rule(left) == false && !Visible(first),"Redo restores the exclusion");
            ClickIn(preview,425,firstResult);
            yield return 0.25f;
            Check(Rule(right) == false && Rule(left) == false,"Second column toggles its own type");
            ClickIn(preview,width - 28,firstResult);
            yield return 0.25f;
            Check(Rule(right) == true && Rule(left) == false,"Clicking the end of an overridden row toggles only that type");
            ClickIn(preview,24,389);
            yield return 0.25f;
            Check(!(bool)Field(Policy(),"unity") && (bool)Field(Policy(),"scripts") &&
                !Visible(typeof(Camera)), "Unity default is independent from scripts");
            ClickIn(preview,160,firstResult);
            yield return 0.25f;
            Check(Rule(left) == true && Visible(first),"Check explicitly shows a type with Show All off");
            Capture("components-physics",preview);

            ClickIn(preview,160,actions);
            foreach (char c in "boxcollider")
                preview.SendEvent(new Event {type = EventType.KeyDown,character = c});
            preview.Repaint();
            yield return 0.25f;
            Check(results.Count == 1 && (Type)Field(results[0],"type") == typeof(BoxCollider),
                "Case-insensitive search honors category");
            string hit = Key(0);
            ClickIn(preview,width - 49,actions);
            yield return 0.25f;
            Check(Rule(hit) == false && Rule(right) == true && !Visible(typeof(BoxCollider)),
                "Bulk exclusion affects only the search results");
            ClickIn(preview,width - 119,actions);
            yield return 0.25f;
            Check(Rule(hit) == true && Rule(right) == true && Visible(typeof(BoxCollider)),
                "Bulk show affects only the search results");
            ClickIn(preview,width - 187,actions);
            yield return 0.25f;
            Check(Rule(hit) == null && Rule(right) == true && !Visible(typeof(BoxCollider)),
                "Bulk reset restores only the filtered types to their defaults");
            ClickIn(preview,width - 49,actions);
            yield return 0.25f;
            Select("Excluded");
            yield return 0.25f;
            Check((string)Field(browser,"search") == "" && results.Count == 1 && Key(0) == hit,
                "Excluded lists overrides and clears the previous category search");
            ClickIn(preview,160,firstResult);
            yield return 0.25f;
            Check(results.Count == 0 && Rule(hit) == true,"Checking an exclusion removes it from the list");

            ClickIn(preview,48,661);
            yield return 0.25f;
            var groups = (IList)Field(Policy(),"groups");
            Check(groups.Count == 1 && (int)Field(browser,"section") == names.Length, "New group opens from sidebar");
            var script = AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/Fixtures/ActiveToggleProbe.cs");
            DragAndDrop.PrepareStartDrag();
            DragAndDrop.objectReferences = new Object[] {script,script};
            foreach (var type in new[] {EventType.DragUpdated,EventType.DragPerform})
                preview.SendEvent(new Event {type = type,mousePosition = new Vector2(220,407)});
            yield return 0.25f;
            Check(results.Count == 1 && (Type)Field(results[0],"type") == typeof(ActiveToggleProbe),
                "Drop adds a script to its group once");
            Check(Field(results[0],"icon") is Texture,"Script type has an icon without an instance");
            Capture("components-group",preview);
            string member = Key(0);
            ClickIn(preview,160,firstResult + 52);
            yield return 0.25f;
            Check(Rule(member) == false,"Group membership supports the same visibility rules");
            preview.position = new Rect(80,80,283,760);
            preview.Repaint();
            yield return 0.4f;
            Capture("components-narrow",preview);
            preview.position = new Rect(80,80,width,720);
            preview.Repaint();
            yield return 0.35f;
            ClickIn(preview,48,661);
            yield return 0.25f;
            ClickIn(preview,width - 77,actions);
            yield return 0.25f;
            Check(groups.Count == 2 && (int)Field(browser,"section") == names.Length &&
                ((IList)Field(groups[1],"members")).Contains(member),"Reordering follows the selected group");
            ClickIn(preview,width - 27,actions);
            yield return 0.25f;
            Check(groups.Count == 1 && Rule(member) == false && Rule(hit) == true,
                "Deleting a group preserves independent visibility rules");
            ClickIn(preview,48,firstCategory + names.Length * row);
            yield return 0.25f;
            ClickIn(preview,width / 2 + 31,firstResult + 52);
            yield return 0.25f;
            Check(((IList)Field(groups[0],"members")).Count == 0 && Rule(member) == false,
                "Removing a script from a group keeps its visibility rule");
            Call(prefs,"RestoreDefaults");
            Select("All");
            preview.position = previous;
            preview.Repaint();
            yield return 0.25f;
        }

        private static IEnumerable<float> PanelChecks(EditorWindow preview, Type provider, int page)
        {
            if (page == 0)
            {
                var before = Field(prefs,"options");
                Check((bool)Field(before,"navigation"), "Settings panel starts at defaults");
                ClickIn(preview,450,113);
                yield return 0.3f;
                Check(!(bool)Field(Field(prefs,"options"),"navigation"),"Preferences toggle responds to row click");
                Undo.PerformUndo();
                yield return 0.35f;
                Check((bool)Field(Field(prefs,"options"),"navigation"), "Undo restores edited preferences");
            }
            if (page == 1)
            {
                var positions = (Vector2[])provider.GetField("scroll",Any).GetValue(null);
                positions[1] = new Vector2(0,500);
                preview.Repaint();
                yield return 0.3f;
                Capture("heading-editor",preview);
                positions[1] = Vector2.zero;
            }
            if (page == 2)
                foreach (float delay in ComponentGridChecks(preview,provider))
                    yield return delay;
        }
    }
}
