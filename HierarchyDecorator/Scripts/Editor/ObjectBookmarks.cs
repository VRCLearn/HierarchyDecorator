using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal sealed class ObjectBookmarks
    {
        private const float OverflowWidth = 24f;
        private const float MaxWidth = 160f;
        private readonly Action<string> open;
        private readonly List<Entry> entries = new List<Entry>();
        private bool dirty = true;
        private GUIStyle label;
        private Vector2 pressedAt;
        private string pressed;
        private int pressedControl;
        private readonly GUIContent iconTooltip = new GUIContent();
        private bool reordering;
        private int dragGap = -1;

        private sealed class Entry
        {
            internal string key;
            internal GameObject target;
            internal GUIContent name;
            internal Texture icon;
            internal float width;

        }

        internal ObjectBookmarks(Action<string> reveal) => open = reveal;
        internal void Invalidate() => dirty = true;
        internal void ClearDrop() => dragGap = -1;

        private static IEnumerable<GameObject> Objects(Object[] assets)
        {
            foreach (Object asset in assets)
            {
                GameObject obj = asset is Component component ? component.gameObject : asset as GameObject;
                if (ObjectPin.Accepts(obj))
                    yield return obj;
            }
        }

        internal static void Reveal(string key)
        {
            foreach (ObjectPin pin in HierarchyDecoratorData.instance.Pins)
            {
                if (pin.key != key)
                    continue;
                GameObject obj = pin.Resolve();
                if (obj == null)
                    return;
                Selection.activeGameObject = obj;
                EditorGUIUtility.PingObject(obj);
                return;
            }
        }

        private void Refresh()
        {
            if (!dirty)
                return;
            dirty = false;
            label = new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Clip,
                padding = new RectOffset()
            };
            entries.Clear();
            foreach (var pin in HierarchyDecoratorData.instance.Pins)
            {
                GameObject obj = pin.Resolve();
                var name = new GUIContent(obj == null ? pin.label : obj.name, pin.Location(obj));
                if (obj == null)
                    name.tooltip += "\n" + SettingsLocalization.Text("Object unavailable");
                entries.Add(new Entry
                {
                    key = pin.key, name = name, target = obj,
                    icon = obj == null ? EditorGUIUtility.IconContent("console.warnicon.sml").image :
                        EditorGUIUtility.GetIconForObject(obj) ?? EditorGUIUtility.ObjectContent(obj, typeof(GameObject)).image,
                    width = HierarchyPreferences.instance.options.showBookmarkNames ? Mathf.Min(MaxWidth, Mathf.Ceil(label.CalcSize(name).x) + 32f) : 22f
                });
            }
        }

        internal void Draw(Rect area, string current)
        {
            Refresh();
            int count = 0;
            float width = 0;
            foreach (Entry entry in entries)
            {
                float reserved = count + 1 < entries.Count ? OverflowWidth : 0;
                if (width + entry.width + reserved > area.width)
                    break;
                width += entry.width;
                count++;
            }

            if (count < entries.Count && area.width >= OverflowWidth)
            {
                area.xMax -= OverflowWidth;
                var more = new Rect(area.xMax, area.y, OverflowWidth, area.height);
                if (HierarchyToolbar.Button(more, SettingsLocalization.Content("»", "Object Bookmarks")))
                {
                    Vector2 anchor = GUIUtility.GUIToScreenPoint(new Vector2(more.xMax, more.yMax));
                    HierarchyActions.NextUpdate(() => Overflow.Open(this, current, anchor));
                }
            }

            Event evt = Event.current;
            float start = area.xMax - width;
            float x = start;
            int gap = 0;
            for (int i = 0; i < count; i++)
            {
                Entry entry = entries[i];
                var rect = new Rect(x, area.y, entry.width, area.height);
                if (evt.mousePosition.x > rect.center.x)
                    gap = i + 1;
                DrawEntry(entry, rect, current);
                HandleEntry(entry, rect);
                x += entry.width;
            }
            if (pressed != null)
            {
                // A pressed entry can move into overflow before the pointer is released.
                bool captured = GUIUtility.hotControl == pressedControl;
                dragGap = reordering && area.Contains(evt.mousePosition) ? gap : -1;
                if (!captured || evt.rawType == EventType.MouseUp || evt.type == EventType.Ignore ||
                    (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape))
                {
                    if (captured && evt.type == EventType.MouseUp && evt.button == 0 && dragGap >= 0)
                        HierarchyDecoratorData.instance.MoveBookmark(pressed, gap);
                    if (captured) GUIUtility.hotControl = 0;
                    pressed = null;
                    reordering = false;
                    dragGap = -1;
                    if (captured && evt.type != EventType.Ignore && evt.type != EventType.Used)
                        evt.Use();
                }
                if (evt.rawType == EventType.MouseDrag)
                    HandleUtility.Repaint();
            }
            else
                HandleDrop(area, gap);
            if (evt.type == EventType.Repaint && dragGap >= 0)
            {
                float marker = start;
                for (int i = 0; i < Mathf.Min(count, dragGap); i++)
                    marker += entries[i].width;
                EditorGUI.DrawRect(new Rect(marker - 1, area.y + 2, 2, area.height - 4), new Color(0.3f, 0.65f, 1f));
            }
        }

        private void DrawEntry(Entry entry, Rect rect, string current)
        {
            if (Event.current.type != EventType.Repaint)
                return;
            bool active = entry.key == current;
            if (Background(entry.target) is Color background)
                EditorGUI.DrawRect(rect, background);
            if (active || rect.Contains(Event.current.mousePosition))
                HierarchyToolbar.Highlight(rect, active);
            var icon = new Rect(rect.x + (rect.width == 22f ? 3 : 6), rect.center.y - 8, 16, 16);
            if (entry.icon != null)
                GUI.DrawTexture(icon, entry.icon, ScaleMode.ScaleToFit);
            if (rect.width == 22f)
            {
                iconTooltip.tooltip = entry.name.tooltip;
                GUI.Label(rect, iconTooltip, GUIStyle.none);
                return;
            }
            rect.xMin += 26;
            rect.xMax -= 5;
            GUI.Label(rect, entry.name, label);
        }

        internal static Color? Background(GameObject target)
        {
            if (!target || !HierarchyPreferences.instance.options.decorations) return null;
            var colors = HierarchyDecoratorData.instance.RowColors;
            if (!colors.HasMarks) return null;
            bool dark = EditorGUIUtility.isProSkin;
            for (var node = target.transform; node; node = node.parent)
            {
                bool inherited = node.gameObject != target;
                if (!colors.TryGetColor(node.gameObject, out Color color, out bool subtree) || (inherited && !subtree))
                    continue;
                color.a = inherited ? (dark ? 0.24f : 0.16f) : (dark ? 0.56f : 0.40f);
                return color;
            }
            return null;
        }

        private void ShowEntryMenu(Entry entry, Rect rect)
        {
            var menu = new GenericMenu();
            if (entry.target != null)
            {
                menu.AddItem(SettingsLocalization.Content("Reveal Object"), false, () => open(entry.key));
                if (HierarchyPreferences.instance.options.decorations && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    Vector2 anchor = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.yMax));
                    menu.AddItem(SettingsLocalization.Content("Decorate Object"), false, () => GameObjectIconWindow.ShowPalette(entry.target, anchor));
                }
                menu.AddSeparator(string.Empty);
            }
            menu.AddItem(SettingsLocalization.Content("Move to Front"), false, () => HierarchyDecoratorData.instance.MoveBookmark(entry.key, 0));
            menu.AddItem(SettingsLocalization.Content("Remove Bookmark"), false, () => HierarchyDecoratorData.instance.RemoveBookmark(entry.key));
            menu.ShowAsContext();
        }

        private void HandleEntry(Entry entry, Rect rect)
        {
            Event evt = Event.current;
            int id = GUIUtility.GetControlID(entry.key.GetHashCode(), FocusType.Passive, rect);
            bool inside = rect.Contains(evt.mousePosition);
            if (evt.type == EventType.ContextClick && inside)
            {
                ShowEntryMenu(entry, rect);
                evt.Use();
            }
            else if (evt.type == EventType.MouseDown && inside && evt.button == 2)
            {
                HierarchyDecoratorData.instance.RemoveBookmark(entry.key);
                evt.Use();
            }
            else if (evt.type == EventType.MouseDown && inside && evt.button == 0)
            {
                pressedControl = id;
                GUIUtility.hotControl = id;
                pressed = entry.key;
                pressedAt = evt.mousePosition;
                evt.Use();
            }
            else if (GUIUtility.hotControl == id && pressed == entry.key)
            {
                if (evt.type == EventType.MouseDrag && (evt.mousePosition - pressedAt).sqrMagnitude > 16)
                {
                    reordering = true;
                    evt.Use();
                }
                else if (!reordering && evt.type == EventType.MouseUp && evt.button == 0)
                {
                    GUIUtility.hotControl = 0;
                    pressed = null;
                    if (inside && entry.target != null)
                        open(entry.key);
                    evt.Use();
                }
            }
        }

        private void HandleDrop(Rect area, int gap)
        {
            Event evt = Event.current;
            if (evt.type == EventType.DragExited || evt.type == EventType.MouseLeaveWindow)
                dragGap = -1;
            if (evt.type != EventType.DragUpdated && evt.type != EventType.DragPerform)
                return;
            dragGap = -1;
            if (!area.Contains(evt.mousePosition))
                return;
            var settings = HierarchyDecoratorData.instance;
            var targets = new List<GameObject>();
            foreach (var obj in Objects(DragAndDrop.objectReferences))
                if (!settings.Contains(ObjectRowColors.Identity(obj)))
                    targets.Add(obj);
            if (targets.Count == 0)
                DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;
            else
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Link;
                if (evt.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();
                    settings.InsertBookmarks(targets, gap);
                }
                else
                {
                    dragGap = gap;
                    HandleUtility.Repaint();
                }
            }
            evt.Use();
        }

        private sealed class Overflow : EditorWindow
        {
            private ObjectBookmarks owner;
            private string current;
            private SearchField search;
            private readonly List<Entry> visible = new List<Entry>();
            private string filter = string.Empty;
            private Vector2 scroll;

            internal static void Open(ObjectBookmarks owner, string current, Vector2 anchor)
            {
                var popup = CreateInstance<Overflow>();
                popup.hideFlags = HideFlags.DontSave;
                popup.search = new SearchField();
                popup.owner = owner;
                popup.current = current;
                popup.wantsMouseMove = true;
                var size = new Vector2(280, Mathf.Min(320, 32 + owner.entries.Count * 22));
                popup.minSize = popup.maxSize = size;
                anchor.x -= size.x;
                popup.position = GameObjectIconWindow.FitPopupToDesktop(anchor, size);
                popup.ShowPopup();
                popup.Focus();
                popup.search.SetFocus();
            }

            private void OnLostFocus()
            {
                HierarchyActions.NextUpdate(() =>
                {
                    if (this != null && focusedWindow != this)
                        Close();
                });
            }

            private void FinishSearch()
            {
                GUIUtility.keyboardControl = 0;
                EditorGUIUtility.editingTextField = false;
                Close();
            }

            private void OnGUI()
            {
                if (owner == null || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape))
                {
                    FinishSearch();
                    return;
                }
                if (Event.current.type == EventType.MouseMove)
                    Repaint();
                Rect rect = new Rect(Vector2.zero, position.size);
                owner.Refresh();
                string next = search.OnGUI(new Rect(6, 5, rect.width - 12, 18), filter);
                if (filter != next)
                {
                    filter = next;
                    scroll = Vector2.zero;
                }
                Rect viewport = new Rect(2, 27, rect.width - 4, rect.height - 29);
                visible.Clear();
                foreach (Entry entry in owner.entries)
                    if (entry.name.text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        entry.name.tooltip.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                        visible.Add(entry);
                if (visible.Count == 0)
                {
                    GUI.Label(viewport, SettingsLocalization.Text("No matching objects"), EditorStyles.centeredGreyMiniLabel);
                    return;
                }
                var content = new Rect(0, 0, viewport.width - 16, visible.Count * 22);
                Event evt = Event.current;
                bool remove = evt.type == EventType.MouseDown && evt.button == 2 && viewport.Contains(evt.mousePosition);
                scroll = GUI.BeginScrollView(viewport, scroll, content);
                for (int i = 0; i < visible.Count; i++)
                {
                    Entry entry = visible[i];
                    Rect row = new Rect(0, i * 22, content.width - 22, 22);
                    owner.DrawEntry(entry, row, current);
                    bool middleClick = remove && row.Contains(evt.mousePosition);
                    if (middleClick) evt.Use();
                    if (GUI.Button(row, GUIContent.none, GUIStyle.none) && entry.target != null)
                    {
                        GUI.EndScrollView();
                        FinishSearch();
                        owner.open(entry.key);
                        return;
                    }
                    if (middleClick || HierarchyToolbar.Button(new Rect(row.xMax, row.y, 22, 22), SettingsLocalization.Content("×", "Remove Bookmark")))
                    {
                        HierarchyDecoratorData.instance.RemoveBookmark(entry.key);
                        Repaint();
                    }
                }
                GUI.EndScrollView();
            }
        }
    }
}
