# HierarchyDecorator

Find an object, check a component, or switch scenes without leaving the Unity Hierarchy. HierarchyDecorator is an Editor-only tool by VRCLearn. [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) uses the same control layout and palette in the Project window. Each package works on its own.

## Install

Use Unity **2022.3 or newer**. Install one copy per project.

- For the latest published version, add the [VPM repository](https://vrclearn.github.io/HierarchyDecorator/) to VCC or ALCOMD, or import the UnityPackage from [Releases](https://github.com/VRCLearn/HierarchyDecorator/releases).
- VPM installs VRCIcons 1.0.0 or later with HierarchyDecorator. The UnityPackage and Unity Package Manager installations work independently of icon packs.
- For the development version, use **Package Manager → Add package from git URL** with `https://github.com/VRCLearn/HierarchyDecorator.git#main`.

## Preferences

Display options and component filters are stored in `UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset`. If this file is absent, the editor starts with defaults. Configure your display options and component filters in Preferences.

Open **Tools → UnityDecorator → HierarchyDecorator → Settings** or **UnityDecorator → HierarchyDecorator** in the Preferences window. Select the **UnityDecorator** parent in Preferences to set the shared language, see installed versions, open a tool’s settings or visit VRCLearn on GitHub.

## Navigate

- **Drag a scene object onto the top bar** to bookmark it. Drop several objects together or drag a bookmark to reorder. Click to select and ping. Right-click for actions, or middle-click to remove the bookmark. A bookmark never deletes the object.
- **Narrow window?** Open **»** to filter bookmarks. Objects in closed scenes remain listed. Reopen the scene to make them available again. Save new scenes before closing to give bookmarks persistent identities.
- **Click the magnifier** to use the native Hierarchy search. Press Escape to return to the toolbar. The native Create control stays on the left.
- **Click the fold button** to show the selected object and its direct children, keeping its ancestors open. Other branches in the same scene fold. This also works in Prefab Mode. **Double-click** to show just the roots of all loaded scenes.
- **Click a scene name** to search project scenes. Star frequently used scenes to keep them at the top. Choosing a loaded scene activates it. Choosing a new one replaces the source scene and prompts for any unsaved changes there. Other open scenes stay loaded.

## Organize

**Click the object icon** or **Alt-click its row** for the palette. Hover to preview a color, click to apply, or hold Alt while choosing it to include descendants. Nested regions keep their own indentation bands.

Use **+** to add a color or choose a project texture. Export and import custom swatches in **Visual → Palette**. A palette stores color values and texture GUIDs. The destination project must already contain a referenced texture with the same GUID.

### Automatic headings

Name an object using a prefix and a space. These rules change the displayed label and preserve the object's name.

| Example | Default appearance |
| --- | --- |
| `= Environment` | Centered heading |
| `- Lighting` | Left-aligned subheading |
| `+ Audio` | Centered accent heading |

Under **Visual → Heading Styles**, drag to reorder, edit or disable rules, and decide whether tags, layers and component icons appear on styled rows. The first match wins. Choose a literal prefix with or without a required space, or a regular expression starting at the beginning of the name. For example, `\[(.+?)\] (.+)` displays the two captured groups together. Invalid expressions are skipped. Set the font, size, alignment, case, and foreground and background colors for light and dark themes. Divider rules keep the native label.

**Visual** also controls alternating row colors in both themes, scene highlights and their thickness, and a minimal mode that reveals details on hover or selection. Under **General → Hierarchy**, choose a shared line color and optional horizontal connectors. By default, only ancestor lines are dashed. Clear **Dashed Ancestor Lines** to make all lines solid.

## Edit in place

- **Active state** — Click the checkbox or dot on the left. Enable **General → Active State → Show Only on Hover** to show it only while the pointer is over the object row, including its left margin. Shift-click a selected object to apply its new state to the whole selection, including offscreen objects. Shift-click outside the selection to change only that object. By default, dragging changes rows with the starting state and stays within a multiple selection. **General** offers four depth modes and independent switches for those limits. Active controls stay hidden in Prefab Mode.
- **Tags and layers** — Enable either or both in **General**. Choose the horizontal or vertical order, hide Untagged, and use default, solid or name-based colors. Click a label to change the current selection when multiple objects are selected, or the clicked object otherwise. Layers include direct children by default. Disable that option for just the targets, or explicitly include all descendants.
- **Component controls** — Click an icon to toggle components with an enable checkbox. **Alt-click** to edit in a floating inspector without moving selection. Choose a component from the menu for a stack. Pin the inspector with its pin or drag its title bar. Each component can have up to three Hierarchy windows by default. Under **Component Icons**, turn off **Enable Icon Packs** to restore the original Unity icons in the Hierarchy, component filters and floating windows. Icon packs are enabled by default, independently of InspectorDecorator. To adjust the window limit, change **Windows per Component** or disable **Allow Multiple Windows per Component** to reuse one window. Right-click a single component for Unity’s context menu. **Shift-right-click** to hide a type.
- **Display** — In **Components**, **Hide Transform** is on by default. Clear it to show Transform and RectTransform icons. Other components appear individually by default. Enable **Merge Same Components** to group instances of the same component type on one GameObject. Different types keep separate icons even when they share the same artwork. A stack follows the first toggleable component and changes every eligible member together. Set the icon limit after stacking, with zero for unlimited. Hover over **+N** for names, or click to inspect. Missing scripts have an independent warning.
- **Component filters** — In **Components**, use the left sidebar to set separate defaults for Unity components and scripts. Pick a category or add a group and drag scripts from the Project window. Search narrows the current list. **Reset All**, **Show All** and **Exclude All** affect only the matching types.
- **Per-type rules** — Check a type to show it or uncheck it to exclude it, even when its category default changes. Right-click the type and choose **Default** to follow the category default again. The **Excluded** category collects explicit exclusions.
- **Hover shortcuts** start off. Enable them in General and point at an object in the focused Hierarchy.

| Key | Action |
| --- | --- |
| A | Toggle active state |
| F | Frame the object in Scene view |
| D / Shift+D | Set or clear the default parent |
| E / Shift+E | Toggle or isolate the branch |
| Ctrl/Cmd+Shift+E | Collapse all branches |
| X | Delete with confirmation, when separately enabled |

## Optional component icon packs

HierarchyDecorator uses Unity's component icons by default. Install a compatible icon pack to use its icons in both the Hierarchy and the component browser. HierarchyDecorator discovers packs automatically when Unity loads their editor assemblies.

To create a pack, add this assembly attribute to your editor code and replace `Example.Icons` with the full name of your provider class in the same assembly.

```csharp
[assembly: System.Reflection.AssemblyMetadata("UnityDecorator.ComponentIconProvider", "Example.Icons")]
```

Implement `public static UnityEngine.Texture2D Get(System.Type type)` on that class. Return an icon for supported types and `null` for all others. HierarchyDecorator checks assemblies in ordinal order by full name and uses the first non-null icon. If no provider supplies one, Unity's icon remains in use. Your pack needs no reference to HierarchyDecorator.

## Personal settings and scene edits

Choose automatic language detection, English, Japanese, Korean, Traditional Chinese or Simplified Chinese. The restore button beside GitHub asks for confirmation, then resets display, input, styles and filters. It preserves personal row colors, bookmarks and palette entries.

HierarchyDecorator and ProjectDecorator share custom swatches, the last picker color and project texture GUIDs in `UserSettings/UnityDecorator/UnityDecorator.Palette.json`. Either package works on its own. Right-click a custom swatch or icon to remove it from both palettes. Applied colors and icons stay in place.

Row colors and object and scene bookmarks live in `UserSettings/UnityDecorator/HierarchyDecorator.Data.asset`. Restoring preferences leaves this file untouched. Scene bookmarks use scene GUIDs. Keep the UnityDecorator folder and scene metadata when moving a project. **Changing a Unity object icon, active state, component, tag or layer edits the actual object.** Use Unity Undo to revert changes. The package adds no runtime assembly.

Editor extensions can add preference tabs by implementing `VRCLearn.HierarchyDecorator.Editor.IHierarchySettingsPage` on a concrete class with a public parameterless constructor. Supply a title, sort order and IMGUI drawing method. Extension pages follow the three built-in tabs.

## License

VRCLearn offers HierarchyDecorator under your choice of [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md). See [LICENSE.md](LICENSE.md) for the license declaration and [NOTICE.md](NOTICE.md) for the scope of the grant.
