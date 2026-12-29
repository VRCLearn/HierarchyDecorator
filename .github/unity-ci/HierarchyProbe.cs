// Graphical regression suite for marked disposable projects only.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using IndependentProviders;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace HierarchyDecoratorCI
{
    public sealed class PanelPreview : EditorWindow
    {
        internal MethodInfo render;
        private void OnGUI()
        {
            if (render == null)
                return;
            try { render.Invoke(null, null); }
            catch (TargetInvocationException e) when (e.InnerException is ExitGUIException) { throw e.InnerException; }
        }
    }

    public static partial class HierarchyProbe
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public |
            BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;
        private const string Output = "Logs/Series/";
        private static readonly List<string> Checks = new List<string>();
        private static readonly List<string> Errors = new List<string>();
        private static readonly Dictionary<int, Rect> Rows = new Dictionary<int, Rect>();
        private static readonly Type Window = typeof(EditorWindow).Assembly.GetType("UnityEditor.SceneHierarchyWindow", true);
        private static readonly Type Settings = HD("HierarchyPreferences");
        private static EditorWindow window;
        private static object prefs, options, personal;
        private static double next;
        private static IEnumerator steps;
        private static Type HD(string name) => Type.GetType("VRCLearn.HierarchyDecorator.Editor." + name + ", VRCLearn.HierarchyDecorator.Editor", true);
        private static object Call(object owner, string name, params object[] args) =>
            (owner as Type ?? owner.GetType()).GetMethod(name, Any).Invoke(owner is Type ? null : owner, args);
        private static object Field(object owner, string name) => owner.GetType().GetField(name, Any).GetValue(owner);
        private static void Set(object owner, string name, object value) => owner.GetType().GetField(name, Any).SetValue(owner, value);
        private static void Check(bool ok, string name)
        {
            if (!ok)
                throw new InvalidOperationException(name);
            Checks.Add("PASS " + name);
        }

        public static void Run()
        {
            if (!File.Exists("ProjectSettings/HierarchyProbe.enabled") || Application.isBatchMode)
                throw new InvalidOperationException("Graphical Editor and disposable marker required.");
            Directory.CreateDirectory(Output);
            Application.logMessageReceived += OnLog;
            steps = Steps();
            next = EditorApplication.timeSinceStartup + 1.5;
            EditorApplication.update += Tick;
        }

        private static void OnLog(string text, string stack, LogType type)
        {
            if (Errors.Count < 4 && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert))
                Errors.Add(text + "\n" + stack);
        }

        private static void Tick()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.timeSinceStartup < next)
                return;
            try
            {
                if (steps.MoveNext())
                {
                    next = EditorApplication.timeSinceStartup + (float)steps.Current;
                    return;
                }
            }
            catch (Exception e) { Errors.Add(e.ToString()); }
            EditorApplication.update -= Tick;
            EditorApplication.hierarchyWindowItemOnGUI -= Observe;
            Application.logMessageReceived -= OnLog;
            File.WriteAllLines(Output + "results.txt", Checks.Concat(Errors));
            EditorApplication.Exit(Errors.Count > 0 ? 1 : 0);
        }

        private static void Observe(int id, Rect row)
        {
            if (Event.current.type == EventType.Repaint && typeof(EditorWindow).Assembly.GetType("UnityEditor.GUIView")
                .GetProperty("current", Any).GetValue(null) == typeof(EditorWindow).GetField("m_Parent", Any).GetValue(window))
                Rows[id] = new Rect(GUIUtility.GUIToScreenPoint(row.position) - window.position.position, row.size);
        }

        private static GameObject Node(string name, GameObject parent = null, params Type[] components)
        {
            var go = new GameObject(name, components);
            if (parent != null)
                go.transform.SetParent(parent.transform, false);
            return go;
        }

        private static void Click(Vector2 pos, EventModifiers modifiers = EventModifiers.None, int button = 0, int clicks = 1)
        {
            foreach (var t in new[] { EventType.MouseDown, EventType.MouseUp })
                window.SendEvent(new Event { type = t, mousePosition = pos, button = button, modifiers = modifiers, clickCount = clicks });
        }

        private static void Send(EventType type, float x, float y = 9)
        {
            window.SendEvent(new Event { type = type, button = 0, mousePosition = new Vector2(x, y), clickCount = 1 });
        }

        private static IEnumerator Steps()
        {
            personal = HD("HierarchyDecoratorData").GetProperty("instance", Any).GetValue(null);
            prefs = Settings.GetProperty("instance", Any).GetValue(null);
            Call(prefs, "RestoreDefaults");
            options = Field(prefs, "options");
            ((IList)Field(personal, "pins")).Clear();
            ((IList)HD("SharedPalette").GetProperty("Icons", Any).GetValue(null)).Clear();
            ((IList)HD("SharedPalette").GetProperty("Colors", Any).GetValue(null)).Clear();
            Check((bool)Field(options, "lines") && (bool)Field(options, "navigation") && !(bool)Field(options, "shortcuts"), "Defaults");
            Check((bool)Field(options, "dashedAncestors"),
                "Direct branches are solid and ancestor lines are dashed by default");
            Check((bool)Field(options, "swipe") && (bool)Field(options, "selectionOnly") &&
                (bool)Field(options, "sameState") && (bool)Field(options, "childLayers"), "Activation and direct-child defaults");
            Check(!(bool)Field(options, "layers") && !(bool)Field(options, "tags") &&
                !(bool)Field(options, "alternate"), "Quiet default layout");
            Check(!(bool)Field(options, "mergeSameComponents") && (bool)Field(options, "hideTransform") &&
                (int)Field(options, "iconLimit") == 0, "Individual icons are visible except Transform by default");
            var theme = Field(options, "theme");
            string Title(string value) => (string)Field(Call(theme,"Resolve",value),"text");
            var headings = (IList)Field(theme,"headings");
            Check(headings.Count == 3 && Title("= Camera") == "CAMERA" && Title("- Avatar") == "AVATAR" &&
                Title("+ Audio") == "AUDIO" && Title("=NoSpace") == null, "Three heading defaults and required space");
            var extra = Activator.CreateInstance(HD("Heading"),true);
            Set(extra, "regularExpression", true);
            Set(extra, "pattern", @"= (\w+) / (.+)");
            Set(extra, "casing", Enum.Parse(HD("LetterCase"), "Lowercase"));
            headings.Insert(0,extra);
            Call(theme, "Invalidate");
            Check(Title("= Camera / LEFT") == "cameraleft" && Title("= Scene / RIGHT") == "sceneright" &&
                Title("Test = Scene / RIGHT") == null, "Regex precedence, anchoring and per-name captures");
            Set(extra, "pattern", "[");
            Call(theme, "Invalidate");
            Check(Title("= Fallback") == "FALLBACK" && Title("Not styled") == null, "Invalid regex skips only one rule");
            Set(extra, "regularExpression", false);
            Set(extra, "requireSpace", false);
            Set(extra, "pattern", "*");
            Set(extra, "casing", Enum.Parse(HD("LetterCase"), "Original"));
            Call(theme, "Invalidate");
            Check(Title("*Keep Case") == "Keep Case", "Literal prefixes can omit a space and keep case");
            headings.RemoveAt(0);
            Call(theme, "Invalidate");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject avatar = Node("Luna", null, typeof(Animator), typeof(AudioSource));
            var rig = Node("Armature", avatar, typeof(Rigidbody));
            var spine = Node("Spine", rig, typeof(BoxCollider), typeof(BoxCollider));
            var head = Node("Head", spine, typeof(Light));
            var hand = Node("Hand.R", spine);
            var wardrobe = Node("Wardrobe", avatar);
            Node("Jacket", wardrobe, typeof(MeshFilter), typeof(MeshRenderer));
            var accessory = Node("Ribbon", wardrobe, typeof(SphereCollider));
            var fx = Node("Effects", avatar, typeof(ParticleSystem));
            var stage = Node("--- STAGE");
            Node("Camera", stage, typeof(Camera));
            Node("Key Light", stage, typeof(Light));
            Node("Fill Light", stage, typeof(Light));
            Node("= Environment");
            Node("- Lighting");
            var audioHeading = Node("+ Audio");
            var colors = Field(personal, "RowColors");
            Call(colors, "SetColor", rig, (Color)new Color32(103,151,233,255), true);
            Call(colors, "SetColor", wardrobe, (Color)new Color32(130,181,107,255), true);
            Call(colors, "SetColor", fx, (Color)new Color32(173,125,232,255), false);
            var pins = (IList)Field(personal, "pins");
            Check((bool)Call(personal, "InsertBookmarks", new[] { rig, head, wardrobe, rig, null }, 0) && pins.Count == 3, "Multiple bookmarks and deduplication");
            Check(!(bool)Call(personal, "InsertBookmarks", new[] { head }, 0), "Duplicate rejected");
            Check(EditorSceneManager.SaveScene(scene, "Assets/Avatar.unity"), "Save fixture");
            Check(((string)Field(pins[0],"key")).StartsWith("GlobalObjectId_V1-"), "Unsaved pin acquires persistent identity");
            object[] lookup = { rig, default(Color), false };
            Check((bool)Call(colors, "TryGetColor", lookup) && (bool)lookup[2], "Region persists after first save");
            string headKey = (string)Field(pins[1],"key");
            Call(personal, "MoveBookmark", headKey, 3);
            Check((GameObject)Call(pins[2],"Resolve") == head, "Reorder pin");
            Call(personal, "RemoveBookmark", headKey);
            Check(pins.Count == 2, "Remove pin");
            Call(personal, "InsertBookmarks", new[] { head }, 1);
            Check(!(bool)Call(HD("ObjectPin"),"Accepts",AssetDatabase.LoadAssetAtPath<GameObject>("Assets/NoObject.prefab")), "Invalid pin rejected");
            var actions = HD("HierarchyActions");
            var strip = HD("ComponentStrip");
            Check((int)Call(strip, "Collect", spine, options) == 2, "Default hides Transform and shows both colliders");
            Set(options, "hideTransform", false);
            Check((int)Call(strip, "Collect", spine, options) == 3, "Clearing Hide Transform restores the Transform icon");
            var hiddenShape = spine.GetComponent<BoxCollider>();
            hiddenShape.hideFlags = HideFlags.HideInInspector;
            Check((int)Call(strip, "Collect", spine, options) == 3, "Show All also includes Inspector-hidden components");
            hiddenShape.hideFlags = HideFlags.None;
            Check(strip.GetField("ContextMenu", Any).GetValue(null) != null, "Native component menu binding");
            var policy = Field(options, "visibility");
            string colliderId = (string)Call(HD("ComponentPolicy"),"Key",typeof(BoxCollider));
            Call(policy, "Set", colliderId, false);
            Check((int)Call(strip,"Collect",spine,options) == 1, "Exclusion beats Show All");
            Call(policy, "Set", colliderId, null);
            Set(policy, "unity", false);
            Check((int)Call(strip,"Collect",spine,options) == 0, "Manual Unity filter");
            Call(policy, "Set", colliderId, true);
            Check((int)Call(strip,"Collect",spine,options) == 2, "Type inclusion applies to every instance");
            Set(policy, "unity", true);
            Call(policy, "Set", colliderId, null);
            Set(options, "hideTransform", true);
            Set(options, "mergeSameComponents", true);
            Check((int)Call(strip, "Collect", spine, options) == 1, "Merge components of the same type");
            Set(options, "mergeSameComponents", false);
            Check((int)Call(strip, "Collect", spine, options) == 2, "Show component instances separately");
            Set(options, "mergeSameComponents", true);
            Check(!(bool)Call(strip, "Switch", spine.transform, false), "No toggle on Transform");
            var sample = Node("Native inspector eligibility", null,
                typeof(EmptyToggleProbe), typeof(ActiveToggleProbe), typeof(ShadowedEnabledToggleProbe));
            var script = MonoScript.FromMonoBehaviour(sample.GetComponent<ActiveToggleProbe>());
            MissingWarning(script);
            var group = Activator.CreateInstance(HD("ScriptSet"),true);
            Check((bool)Call(group,"Add",script) && !(bool)Call(group,"Add",script) &&
                !(bool)Call(group,"Add",new object[] {null}), "Script group deduplication and validation");
            Set(policy,"scripts",false);
            Call(policy,"Invalidate");
            Check((int)Call(strip,"Collect",sample,options) == 0, "Script filter independent of built-ins");
            string included = (string)((IList)Field(group,"members"))[0];
            Call(policy,"Set",included,true);
            Check((int)Call(strip,"Collect",sample,options) == 1, "Explicit show in custom group");
            Call(policy,"Set",included,null);
            Set(policy,"scripts",true);
            Call(policy,"Invalidate");
            Check((int)Call(strip,"Collect",sample,options) == 3 && (int)Call(strip,"Visible",4,1) == 1 &&
                (int)Call(strip,"Visible",4,0) == 3 && (int)Call(strip,"Visible",2,0) == 1, "Icon limits and overflow reservation");
            var scripts = sample.GetComponents<MonoBehaviour>().Select(MonoScript.FromMonoBehaviour).ToArray();
            var originals = scripts.Select(EditorGUIUtility.GetIconForObject).ToArray();
            try
            {
                foreach (var probeScript in scripts)
                    EditorGUIUtility.SetIconForObject(probeScript, EditorGUIUtility.whiteTexture);
                Check((int)Call(strip,"Collect",sample,options) == 3 &&
                    ((string)Call(strip,"Describe",0,3)).Split('\n').Length == 3,
                    "Different component types sharing one icon stay separate");
            }
            finally
            {
                for (int j = 0; j < scripts.Length; j++)
                    EditorGUIUtility.SetIconForObject(scripts[j], originals[j]);
            }
            Call(strip, "Refresh");
            foreach (var behaviour in sample.GetComponents<MonoBehaviour>())
            {
                bool eligible = EditorUtility.GetObjectEnabled(behaviour) >= 0;
                Check((bool)Call(strip, "Switch", behaviour, false) == eligible && behaviour.enabled != eligible,
                    "Use Inspector eligibility for " + behaviour.GetType().Name);
            }
            Check(Call(HD("ComponentIconProviders"), "Get", typeof(BoxCollider)) == null &&
                Call(HD("ComponentIconProviders"), "Get", typeof(ActiveToggleProbe)) == null,
                "Unrelated types keep their native component icons");
            Object.DestroyImmediate(sample);
            var box = spine.GetComponent<BoxCollider>();
            Undo.IncrementCurrentGroup();
            Check((bool)Call(strip, "Switch", box, false) && !box.enabled, "Collider toggles");
            Undo.FlushUndoRecordObjects();
            Undo.IncrementCurrentGroup();
            Undo.PerformUndo();
            Check(box.enabled, "Component undo");
            Undo.PerformRedo();
            Check(!box.enabled, "Component redo");
            box.enabled = true;
            Selection.objects = new Object[] { hand, accessory };
            Call(actions, "SetActive", hand, false, true);
            Check(!hand.activeSelf && !accessory.activeSelf, "Shift scope");
            Call(actions, "SetActive", hand, true, false);
            Check(hand.activeSelf && !accessory.activeSelf, "Single scope");
            accessory.SetActive(true);
            var details = HD("HierarchyDetails");
            GameObject[] targets = (GameObject[])Call(details,"Targets",rig);
            Check(targets.Length == 2 && targets.Contains(hand) && targets.Contains(accessory), "Multi-select targets held for menu");
            Undo.IncrementCurrentGroup();
            Call(details, "Assign",targets,"Player",-1,true,true);
            Check(hand.tag == "Player" && accessory.tag == "Player" && rig.tag == "Untagged", "Batch tag assignment");
            Undo.FlushUndoRecordObjects();
            Undo.IncrementCurrentGroup();
            Undo.PerformUndo();
            Check(hand.tag == "Untagged" && accessory.tag == "Untagged", "One undo restores both tags");
            Selection.objects = new Object[] { hand };
            targets = (GameObject[])Call(details,"Targets",rig);
            Check(targets.Length == 1 && targets[0] == rig, "Single assignment uses clicked object");
            Call(details,"Assign",targets,null,2,true,false);
            Check(rig.layer == 2 && spine.layer == 2 && hand.layer == 0 && wardrobe.layer == 0, "Only direct children by default");
            Call(details,"Assign",targets,null,2,true,true);
            Check(hand.layer == 2 && wardrobe.layer == 0, "Explicit recursive layers stay inside the branch");
            Call(details,"Assign",targets,null,0,true,true);
            var palette = HD("PaletteExchange");
            var swatches = (IList)HD("SharedPalette").GetProperty("Colors", Any).GetValue(null);
            swatches.Add(new Color(0.75f,0.22f,0.35f));
            string json = (string)Call(palette,"Export");
            swatches.Clear();
            int paletteGroup = Undo.GetCurrentGroup();
            Check((bool)Call(palette,"Import",json) && swatches.Count == 1, "Palette round trip");
            Check(Undo.GetCurrentGroup() == paletteGroup, "Importing swatches does not start an Undo group");
            Check((bool)Call(palette,"Import",json) && swatches.Count == 1, "Palette merge is idempotent");
            Check(!(bool)Call(palette,"Import","{}") && swatches.Count == 1, "Invalid palette leaves data intact");
            var source = Object.Instantiate(spine);
            source.transform.GetChild(0).name = source.transform.GetChild(1).name = "Repeated";
            var prefab = PrefabUtility.SaveAsPrefabAsset(source,"Assets/Joint.prefab");
            Object.DestroyImmediate(source);
            Check(!(bool)Call(HD("ObjectPin"),"Accepts",prefab), "Prefab assets rejected");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var collider = instance.GetComponent<BoxCollider>();
            Check((bool)Call(strip,"Switch",collider,false) && PrefabUtility.GetPropertyModifications(instance)
                .Any(m => m.propertyPath == "m_Enabled" && m.value == "0"), "Prefab component override");
            Call(details, "Assign",new[]{instance},null,2,false,false);
            Call(details, "Assign",new[]{instance},"Player",-1,false,false);
            Check(PrefabUtility.GetPropertyModifications(instance).Any(m => m.propertyPath == "m_Layer" && m.value == "2") &&
                PrefabUtility.GetPropertyModifications(instance).Any(m => m.propertyPath == "m_TagString" && m.value == "Player"),
                "Layer and tag overrides");
            Call(actions,"SetActive",instance,false,false);
            Check(PrefabUtility.GetPropertyModifications(instance).Any(m => m.propertyPath=="m_IsActive" && m.value=="0"), "Prefab active override");
            Object.DestroyImmediate(instance);
            var overridden = CreateOverriddenInstance(prefab);
            EditorSceneManager.SaveScene(scene);
            Selection.objects = new Object[] { head };
            window = (EditorWindow)ScriptableObject.CreateInstance(Window);
            window.ShowUtility();
            window.position = new Rect(70, 80, 430, 420);
            window.Focus();
            EditorApplication.hierarchyWindowItemOnGUI += Observe;
            yield return 1f;
            var tree = Window.GetProperty("sceneHierarchy", Any).GetValue(window);
            foreach (var obj in new[] { avatar, stage })
                Call(tree,"SetExpandedRecursive",obj.GetInstanceID(),true);
            window.Repaint();
            yield return 1f;
            var bar = window.rootVisualElement.Q<IMGUIContainer>("HierarchyDecorator.Navigation");
            Check(bar != null && bar.resolvedStyle.display == DisplayStyle.Flex && bar.worldBound.width > 230, "Object toolbar attached");
            Check(bar.panel.Pick(bar.worldBound.center) == bar, "Toolbar accepts pointer events");
            Check(Rows.ContainsKey(spine.GetInstanceID()),"Nested row visible");
            var filledRows = Capture("hierarchy",window);
            float scale = EditorGUIUtility.pixelsPerPoint;
            int stride = Mathf.RoundToInt(window.position.width * scale);
            foreach (var colored in new[] {rig, spine, head, wardrobe, fx})
            {
                Rect line = Rows[colored.GetInstanceID()];
                // Sample the background above the glyphs and in the empty tail.
                int start = filledRows.Length - (Mathf.FloorToInt((line.y + 1) * scale) + 1) * stride;
                Color32 SampleFill(int offset) => filledRows[start + Mathf.FloorToInt((line.x + offset) * scale)];
                Check(SampleFill(180).r != SampleFill(180).b && SampleFill(22).Equals(SampleFill(180)) &&
                    SampleFill(78).Equals(SampleFill(180)),
                    "Uniform fill behind the name and across the row for " + colored.name);
            }
            Set(options, "dashedAncestors", false);
            window.Repaint();
            yield return 0.35f;
            Capture("solid-guides",window);
            Set(options, "dashedAncestors", true);
            Set(options, "alternate", true);
            Set(options, "tags", true);
            Set(options, "layers", true);
            Set(options, "layout", Enum.Parse(HD("DetailLayout"), "TagTop"));
            Set(options, "hideTransform", false);
            window.Repaint();
            yield return 0.35f;
            Capture("details",window);
            Set(options, "alternate", false);
            Set(options, "tags", false);
            Set(options, "layers", false);
            Set(options, "hideTransform", true);
            window.Repaint();
            yield return 0.25f;
            foreach (float pause in IconChecks(stage.transform.GetChild(0).gameObject))
                yield return pause;
            DragAndDrop.PrepareStartDrag();
            DragAndDrop.objectReferences = new Object[] { prefab, rig, head };
            Send(EventType.DragUpdated, 122);
            Send(EventType.DragPerform, 122);
            Check(pins.Count == 3, "Dropping asset and existing pins changes nothing");
            DragAndDrop.PrepareStartDrag();
            DragAndDrop.objectReferences = new Object[] { fx, fx.transform, prefab };
            Send(EventType.DragUpdated, 100);
            Send(EventType.DragPerform, 100);
            yield return 0.4f;
            Check(pins.Count == 4 && (GameObject)Call(pins[0],"Resolve") == fx,
                "Drop accepts a scene object once at the selected gap");
            Send(EventType.MouseDown, bar.worldBound.xMax - 23f - 3.5f * 22f);
            Send(EventType.MouseDrag, window.position.width - 24);
            Send(EventType.MouseUp, window.position.width - 24);
            yield return 0.4f;
            Check((GameObject)Call(pins[3],"Resolve") == fx, "Drag pin to end of strip");
            Click(new Vector2(bar.worldBound.xMax - 23f - 0.5f * 22f, 9), EventModifiers.None, 2);
            yield return 0.4f;
            Check(pins.Count == 3 && fx != null && Selection.activeGameObject == head, "Middle click removes only the pin");
            Click(new Vector2(87, Rows[avatar.GetInstanceID()].center.y - 16));
            EditorWindow sceneMenu = null;
            double sceneMenuDeadline = EditorApplication.timeSinceStartup + 3;
            while (sceneMenu == null && EditorApplication.timeSinceStartup < sceneMenuDeadline)
            {
                yield return 0.1f;
                sceneMenu = Resources.FindObjectsOfTypeAll(HD("HierarchySceneMenu+ScenePopup")).OfType<EditorWindow>()
                    .FirstOrDefault(w => w.rootVisualElement.panel != null);
            }
            yield return 0.3f;
            Check(sceneMenu != null && Mathf.Abs(sceneMenu.position.x - window.position.x) < window.position.width &&
                Mathf.Abs(sceneMenu.position.y - window.position.y) < 100, "Click scene title opens nearby scene list " + window.position + " -> " + (sceneMenu != null ? sceneMenu.position.ToString() : "missing"));
            Capture("scenes", sceneMenu);
            SceneFiltering(sceneMenu);
            sceneMenu.SendEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Escape });
            yield return 0.25f;
            Check(sceneMenu == null && scene.IsValid(), "Escape closes scene picker without switching");
            window.Focus();
            yield return 0.4f;
            var r = Rows[hand.GetInstanceID()];
            Check(!(bool)Field(options, "activeOnHover"), "Active toggles are always visible by default");
            Set(options, "activeOnHover", true);
            bool Hover(float x, float y) => (bool)Call(HD("HierarchyCanvas"), "HoveringActivationRow", r, new Vector2(x, y));
            Check(Hover(40, r.center.y) && Hover(r.x + 10, r.center.y) && Hover(8, r.center.y) &&
                !Hover(40, r.yMax) && !Hover(40, r.yMin - 1) && !Hover(r.xMax, r.center.y),
                "Activation hover includes checkbox and indentation, excludes adjacent rows");
            Click(new Vector2(40, r.center.y));
            yield return 0.3f;
            Check(!hand.activeSelf && Selection.activeGameObject == head, "Native activation click preserves selection");
            hand.SetActive(true);
            Selection.objects = new Object[] {head, accessory};
            yield return 0.3f;
            Click(new Vector2(40, r.center.y));
            Check(hand.activeSelf, "Multiple selection limits the first swipe row");
            Click(new Vector2(40, r.center.y),EventModifiers.Shift);
            Check(!hand.activeSelf && head.activeSelf && accessory.activeSelf, "Shift outside selection affects just clicked row");
            hand.SetActive(true);
            Click(new Vector2(40, Rows[head.GetInstanceID()].center.y),EventModifiers.Shift);
            Check(!head.activeSelf && !accessory.activeSelf && hand.activeSelf, "Shift affects the whole selection");
            head.SetActive(true);
            accessory.SetActive(true);
            // Keep the first object in the gesture selected and its Transform visible in the Inspector.
            Selection.objects = new Object[] { hand };
            yield return 0.4f;
            Set(options, "swipe", true);
            Set(options, "dot", true);
            Set(options, "depth", Enum.Parse(HD("SwipeDepth"), "Same"));
            var peer = Rows[head.GetInstanceID()];
            var parent = Rows[spine.GetInstanceID()];
            Send(EventType.MouseDown, 40, r.center.y);
            Send(EventType.MouseDrag, 40, peer.center.y);
            Send(EventType.MouseDrag, 40, parent.center.y);
            Send(EventType.MouseDrag, 40, peer.center.y);
            Send(EventType.MouseUp, 40, peer.center.y);
            yield return 0.4f;
            Check(!head.activeSelf && !hand.activeSelf && spine.activeSelf, "Dot swipe respects depth and visits only once");
            Undo.PerformUndo();
            yield return 0.3f;
            Check(head.activeSelf && hand.activeSelf, "Undo restores the whole swipe");
            Check(Selection.activeGameObject == hand, "Swipe and undo preserve the selected starting object");
            SwipeModes(hand, head, spine);
            Selection.objects = new Object[] { head };
            yield return 0.4f;
            Set(options, "swipe", false);
            Set(options, "dot", false);
            Click(new Vector2(40, Rows[hand.GetInstanceID()].center.y));
            Check(!hand.activeSelf && Selection.activeGameObject == head, "Click works with swipe disabled");
            Set(options, "activeOnHover", false);
            hand.SetActive(true);
            r = Rows[spine.GetInstanceID()];
            First.Width = 30;
            First.Target = spine;
            window.Repaint();
            yield return 0.3f;
            Capture("providers", window);
            var a = new Vector2(r.xMax - 17, r.center.y);
            var b = new Vector2(r.xMax - 44, r.center.y);
            Send(EventType.MouseDown, a.x, a.y);
            Send(EventType.MouseDrag, a.x, a.y + r.height);
            Send(EventType.MouseUp, a.x, a.y + r.height);
            Check(First.Clicks == 0 && GUIUtility.hotControl == 0, "Drag outside provider cancels press");
            Click(a);
            Click(b);
            Check(First.Clicks == 1 && Second.Clicks == 1 && First.StandaloneDraws == 0 &&
                spine.GetComponents<BoxCollider>().All(c => c.enabled), "Two independent buttons take distinct slots");
            var shifted = new Vector2(r.xMax - 64, r.center.y);
            Click(shifted);
            Check(spine.GetComponents<BoxCollider>().All(c => !c.enabled), "Component input follows both buttons");
            Click(shifted);
            Set(options, "minimal", true);
            foreach (float width in new[] { 0f, -1f, float.NaN, float.PositiveInfinity, r.width })
            {
                First.Width = width;
                Click(a);
            }
            Check(First.Clicks == 1 && Second.Clicks == 6, "Hidden and invalid widths leave no gap in minimal mode");
            Set(options, "minimal", false);
            First.Target = null;
            Click(new Vector2(r.xMax - 10, r.center.y));
            yield return 0.3f;
            Check(spine.GetComponents<BoxCollider>().All(c => !c.enabled), "Native stacked component click");
            Click(new Vector2(r.xMax - 10, r.center.y));
            yield return 0.3f;
            Check(spine.GetComponents<BoxCollider>().All(c => c.enabled), "Stacked click reads current state");
            float lastPin = bar.worldBound.xMax - 23f - 0.5f * 22f;
            Send(EventType.MouseDown, lastPin);
            window.SendEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Escape });
            Send(EventType.MouseUp, lastPin);
            yield return 0.2f;
            Check(Selection.activeGameObject == head, "Escape cancels a bookmark press before dragging");
            Click(new Vector2(lastPin, 9));
            yield return 0.5f;
            Check(Selection.activeGameObject == wardrobe, "Native click reveals bookmarked object");
            r = Rows[wardrobe.GetInstanceID()];
            var palettePoint = new Vector2(r.x + 38, r.center.y);
            foreach (var type in new[] { EventType.MouseDown, EventType.MouseDrag, EventType.MouseUp })
                window.SendEvent(new Event
                {
                    type = type, button = 0, modifiers = EventModifiers.Alt,
                    mousePosition = palettePoint + (type == EventType.MouseDrag ? new Vector2(12, 0) : Vector2.zero)
                });
            yield return 0.3f;
            Check(!Resources.FindObjectsOfTypeAll(HD("GameObjectIconWindow")).Any(), "Alt-drag returning to the same row does not open the palette");
            Click(palettePoint, EventModifiers.Alt);
            yield return 0.5f;
            var popup = Resources.FindObjectsOfTypeAll(HD("GameObjectIconWindow")).OfType<EditorWindow>().FirstOrDefault();
            Check(popup != null, "Alt-click palette");
            Vector2 expectedPalette = new Vector2(window.position.xMax + 4f, window.position.y + r.yMin);
            Check(Vector2.Distance(popup.position.position, expectedPalette) <= 1.5f, "Palette aligns with Hierarchy edge and target row");
            Capture("palette",popup);
            popup.Close();
            window.Focus();
            yield return 0.4f;
            Click(new Vector2(r.x + 7, r.center.y));
            yield return 0.35f;
            popup = Resources.FindObjectsOfTypeAll(HD("GameObjectIconWindow")).OfType<EditorWindow>().FirstOrDefault();
            Check(popup != null, "Object icon opens palette without modifiers");
            Check(Vector2.Distance(popup.position.position, expectedPalette) <= 1.5f, "Icon and Alt-click use the same anchor");
            popup.Close();
            window.Focus();
            yield return 0.25f;
            r = Rows[rig.GetInstanceID()];
            Click(new Vector2(r.xMax - 10,r.center.y),EventModifiers.Alt);
            EditorWindow inspector = null;
            double timeout = EditorApplication.timeSinceStartup + 4;
            while (inspector == null && EditorApplication.timeSinceStartup < timeout)
            {
                yield return 0.2f;
                inspector = Resources.FindObjectsOfTypeAll(HD("ComponentInspectorWindow")).OfType<EditorWindow>()
                    .FirstOrDefault(w => w.rootVisualElement.panel != null && w.rootVisualElement.childCount > 0);
            }
            yield return 0.35f;
            Check(inspector != null, "Alt-click component inspector");
            Capture("inspector",inspector);
            Check(Selection.activeGameObject == wardrobe, "Inspector preserves selection");
            ClickIn(inspector, inspector.position.width - 35, 12);
            window.Focus();
            yield return 0.35f;
            Check(inspector != null && (bool)Field(inspector,"pinned"), "Pinned inspector survives focus change");
            inspector.Close();
            window.Focus();
            Selection.activeGameObject = rig;
            yield return 0.25f;
            Click(new Vector2(49,9));
            yield return 0.5f;
            var expanded = (int[])Call(tree,"GetExpandedIDs");
            Check(expanded.Contains(avatar.GetInstanceID()) && expanded.Contains(rig.GetInstanceID()) &&
                !expanded.Contains(spine.GetInstanceID()) && !expanded.Contains(wardrobe.GetInstanceID()), "Single click opens only the path and direct children");
            Click(new Vector2(49,9),EventModifiers.None,0,2);
            yield return 0.5f;
            Check(!((int[])Call(tree,"GetExpandedIDs")).Contains(avatar.GetInstanceID()), "Double click collapses branches");
            foreach (var delay in PrefabChecks(tree,bar,overridden))
                yield return delay;
            window.position = new Rect(70,80,136,340);
            window.Repaint();
            yield return 0.6f;
            var narrow = Capture("narrow",window);
            var audioRow = Rows[audioHeading.GetInstanceID()];
            int narrowStride = Mathf.RoundToInt(window.position.width * scale);
            int first = Mathf.CeilToInt(audioRow.xMax * scale);
            int last = narrowStride - Mathf.CeilToInt(scale);
            Check(first < last, "The narrow title fixture includes Unity's reserved column");
            for (int y = Mathf.CeilToInt((audioRow.yMin + 1) * scale);
                 y < Mathf.FloorToInt((audioRow.yMax - 1) * scale); y++)
            {
                int offset = narrow.Length - (y + 1) * narrowStride;
                for (int x = first; x < last; x++)
                    if (!narrow[offset + x].Equals(narrow[offset + first - 1]))
                        throw new InvalidOperationException("Native text leaked past the heading into the reserved column");
            }
            Click(new Vector2(bar.worldBound.xMax - 23f - 12f,9));
            yield return 0.5f;
            var list = Resources.FindObjectsOfTypeAll(HD("ObjectBookmarks+Overflow")).OfType<EditorWindow>().FirstOrDefault();
            Check(list != null, "Overflow opens");
            Capture("overflow",list);
            list.SendEvent(new Event { type = EventType.MouseDown, button = 2, mousePosition = new Vector2(65, 38) });
            yield return 0.2f;
            Check(pins.Count == 2 && rig != null && list != null, "Middle click removes only the bookmark in overflow");
            Undo.PerformUndo();
            yield return 0.2f;
            Check(pins.Count == 3 && (GameObject)Call(pins[0], "Resolve") == rig, "Undo restores the overflow bookmark");
            list.Close();
            window.Focus();
            yield return 0.4f;
            Click(new Vector2(window.position.width - 11,9));
            yield return 0.5f;
            Check(bar.resolvedStyle.display == DisplayStyle.None &&
                (bool)Window.GetProperty("hasSearchFilterFocus",Any).GetValue(window), "Native search revealed");
            window.SendEvent(new Event {type=EventType.KeyDown,keyCode=KeyCode.Escape});
            yield return 0.6f;
            Check(bar.resolvedStyle.display == DisplayStyle.Flex, "Escape restores toolbar");
            const string dataPath = "UserSettings/UnityDecorator/HierarchyDecorator.Data.asset";
            const string palettePath = "UserSettings/UnityDecorator/UnityDecorator.Palette.json";
            string savedPalette = System.IO.File.ReadAllText(palettePath);
            string savedData = System.IO.File.ReadAllText(dataPath);
            Set(options,"navigation",false);
            Set(options,"collapse",false);
            Call(prefs,"Persist");
            yield return 0.4f;
            Check(window.rootVisualElement.Q<IMGUIContainer>("HierarchyDecorator.Navigation") == null, "Toolbar fully detaches");
            Call(prefs,"RestoreDefaults");
            yield return 0.5f;
            Check(System.IO.File.ReadAllText(dataPath) == savedData &&
                System.IO.File.ReadAllText(palettePath) == savedPalette,
                "Restore does not rewrite the personal data file");
            Check(pins.Count == 3 && swatches.Count == 1,"Restore keeps bookmarks and palette");
            window.Close();
            EditorApplication.hierarchyWindowItemOnGUI -= Observe;
            var preview=ScriptableObject.CreateInstance<PanelPreview>();
            preview.ShowUtility();
            preview.position = new Rect(80,80,490,620);
            foreach(string product in new[]{"HierarchyDecorator","ProjectDecorator"})
            {
                Type provider=Type.GetType("VRCLearn."+product+".Editor."+product+"Preferences, VRCLearn."+product+".Editor");
                if(provider==null && product=="ProjectDecorator")continue;
                preview.render=provider.GetMethod("Render", Any);
                object panel=provider.GetField("Panel",Any).GetValue(null);
                for(int i=0;i<((string[])Field(panel,"pages")).Length;i++)
                {
                    Set(panel,"page",i);
                    preview.Repaint();
                    yield return 0.45f;
                    Capture(product+i,preview);
                    if (product == "HierarchyDecorator")
                        foreach (var delay in PanelChecks(preview,provider,i))
                            yield return delay;
                }
                Set(panel,"page",0);
                preview.position = new Rect(80,80,283,620);
                preview.Repaint();
                yield return 0.4f;
                Capture(product+"Narrow",preview);
                preview.position = new Rect(80,80,490,620);
                Check(preview.render != null,product+" settings rendered");
            }
            preview.Close();
            scene=EditorSceneManager.OpenScene("Assets/Avatar.unity");
            var resolved=Call(pins[0],"Resolve") as GameObject;
            Check(resolved!=null && resolved.name=="Armature","Object bookmark reopens after scene reload");
            lookup[0] = Call(pins[2], "Resolve");
            Check((bool)Call(colors, "TryGetColor", lookup) && (bool)lookup[2] &&
                (Color)lookup[1] == (Color)new Color32(130,181,107,255), "Row color and region survive reopen");
            Check(!scene.isDirty,"Personalizations leave fixture clean");
        }


        private static Color32[] Capture(string name, EditorWindow targetWindow)
        {
            float scale = EditorGUIUtility.pixelsPerPoint;
            int width = Mathf.RoundToInt(targetWindow.position.width * scale), height = Mathf.RoundToInt(targetWindow.position.height * scale);
            object view = typeof(EditorWindow).GetField("m_Parent", Any).GetValue(targetWindow);
            var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            RenderTexture previous = RenderTexture.active;
            try
            {
                typeof(EditorWindow).Assembly.GetType("UnityEditor.GUIView", true).GetMethod("GrabPixels", Any).Invoke(view, new object[] {target, new Rect(0, 0, width, height)});
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                Color32[] pixels = texture.GetPixels32(), flipped = new Color32[pixels.Length];
                for (int row = 0; row < height; row++)
                    Array.Copy(pixels, row * width, flipped, (height - row - 1) * width, width);
                texture.SetPixels32(flipped);
                texture.Apply();
                File.WriteAllBytes(Output + name + ".png", texture.EncodeToPNG());
                return flipped;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(texture);
            }
        }
    }
}
