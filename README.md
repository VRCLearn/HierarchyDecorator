# HierarchyDecorator

<a href="https://github.com/VRCLearn/UnityDecorator"><img src="https://raw.githubusercontent.com/VRCLearn/HierarchyDecorator/main/Packages/com.vrclearn.hierarchydecorator/Documentation~/UnityDecorator.svg" align="right" width="84" height="60" alt="UnityDecorator"></a>

[![Latest release](https://img.shields.io/github/v/release/VRCLearn/HierarchyDecorator?color=5ac4a3)](https://github.com/VRCLearn/HierarchyDecorator/releases/latest)
![Unity 2022.3 or newer](https://img.shields.io/badge/Unity-2022.3%2B-555555)
[![MIT or Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-555555)](LICENSE.md)
[![Install via VPM](https://img.shields.io/badge/VPM-Install-5ac4a3)](https://vrclearn.github.io/HierarchyDecorator/)

Enhance the Unity Hierarchy with component icons, object controls, bookmarks, colors and tree guides.

## Features

- Bookmark scenes and objects, then jump to them from the Hierarchy toolbar.
- Color object rows and organize branches with headings and tree guides.
- Toggle components, edit tags and layers, and open component inspectors in place.

## Requirements

Unity **2022.3 or newer**. HierarchyDecorator runs only in the Unity Editor. Install one copy per project.

## Installation

### VPM

Open the [VPM repository](https://vrclearn.github.io/HierarchyDecorator/), add it to VCC or ALCOMD3, then install **HierarchyDecorator**. To add the repository manually, use `https://vrclearn.github.io/HierarchyDecorator/index.json`.

VPM also installs [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 or later.

### Unity Package Manager

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/HierarchyDecorator/releases) to pin a version.

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.hierarchydecorator/package.json`.

### UnityPackage

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/HierarchyDecorator/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/HierarchyDecorator`.

**UPM and UnityPackage** do not install VPM dependencies. This tool works independently of the other Decorator packages and VRCIcons.

## Getting Started

Open **Tools → UnityDecorator → HierarchyDecorator → Settings** or select **UnityDecorator → HierarchyDecorator** in Preferences.

Drag an object onto the Hierarchy toolbar to bookmark it. Alt-click its row to choose a color.

## Usage

### Navigate

- **Drag a scene object onto the top bar** to bookmark it. Drop several objects together or drag a bookmark to reorder. Click to select and ping. Right-click for **Move to Front** and other actions, or middle-click to remove the bookmark. Undo and Redo cover adding, reordering and removing bookmarks. A bookmark never deletes the object.
- **Narrow window?** Open **»** to filter bookmarks. Objects in closed scenes remain listed. Reopen the scene to make them available again. Bookmarks in an untitled scene stay off disk until the first save, retaining their position. Closing an unsaved scene discards its temporary bookmarks.
- **Click the magnifier** to use the native Hierarchy search. Press Escape to return to the toolbar. The native Create control stays on the left.
- **Click the fold button** to show the selected object and its direct children, keeping its ancestors open. Other branches in the same scene fold. This also works in Prefab Mode. **Double-click** to show just the roots of all loaded scenes.
- **Click a scene name** to search project scenes. Star frequently used scenes to keep them at the top. Choosing a loaded scene activates it. Choosing a new one replaces the source scene and prompts for any unsaved changes there. Other open scenes stay loaded.

### Organize

**Click the object icon** or **Alt-click its row** for the palette. Hover to preview a color, click to apply, or hold Alt while choosing it to include descendants. Nested regions keep their own indentation bands.

Use **+** to add a color or choose a project texture. Export and import custom swatches in **Visual → Palette**. A palette stores color values and texture GUIDs. The destination project must already contain a referenced texture with the same GUID.

#### Automatic headings

Name an object using a prefix and a space. These rules change the displayed label and preserve the object's name.

| Example | Default appearance |
| --- | --- |
| `= Environment` | Centered heading |
| `- Lighting` | Left-aligned subheading |
| `+ Audio` | Centered accent heading |

Under **Visual → Heading Styles**, drag to reorder, edit or disable rules, and decide whether tags, layers and component icons appear on styled rows. The first match wins. Choose a literal prefix with or without a required space, or a regular expression starting at the beginning of the name. For example, `\[(.+?)\] (.+)` displays the two captured groups together. Invalid expressions are skipped. Set the font, size, alignment, case, and foreground and background colors for light and dark themes. Divider rules keep the native label.

**Visual** also controls alternating row colors in both themes, scene highlights and their thickness, and a minimal mode that reveals details on hover or selection. Under **General → Hierarchy**, choose a shared line color and optional horizontal connectors. By default, only ancestor lines are dashed. Clear **Dashed Ancestor Lines** to make all lines solid.

### Edit in place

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

### Optional component icon packs

HierarchyDecorator uses Unity's component icons by default. Install a compatible icon pack to use its icons in both the Hierarchy and the component browser. HierarchyDecorator discovers packs automatically when Unity loads their editor assemblies.

To create a pack, add this assembly attribute to your editor code and replace `Example.Icons` with the full name of your provider class in the same assembly.

```csharp
[assembly: System.Reflection.AssemblyMetadata("UnityDecorator.ComponentIconProvider", "Example.Icons")]
```

Implement `public static UnityEngine.Texture2D Get(System.Type type)` on that class. Return an icon for supported types and `null` for all others. HierarchyDecorator checks assemblies in ordinal order by full name and uses the first non-null icon. If no provider supplies one, Unity's icon remains in use. Your pack needs no reference to HierarchyDecorator.

## Preferences and Data

Display options and component filters are stored in `UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset`. If this file is absent, the editor starts with defaults. Configure your display options and component filters in Preferences.

Choose automatic language detection, English, Japanese, Korean, Traditional Chinese or Simplified Chinese. The restore button beside GitHub asks for confirmation, then resets display, input, styles and filters. It preserves personal row colors, bookmarks and palette entries.

HierarchyDecorator, ProjectDecorator and AnimationDecorator share custom swatches and the last selected color in `UserSettings/UnityDecorator/UnityDecorator.Palette.json`. HierarchyDecorator and ProjectDecorator also share custom texture GUIDs. Each package works independently. Right-click a custom swatch or icon to remove it from the palette. Applied colors and icons stay in place. Palette edits and the last selected color are saved immediately, outside Unity's Undo history. Undo and Redo affect the color or icon assigned to the object.

> **Mixed versions**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0 and AnimationDecorator 1.0.0 record the entire palette in Undo. Undoing one of those older steps can also remove swatches or icons added afterward by an updated tool. For predictable Undo behavior, update all installed tools that share the palette before editing it.

Row colors and object and scene bookmarks live in `UserSettings/UnityDecorator/HierarchyDecorator.Data.asset`. Restoring preferences leaves this file untouched. Scene bookmarks use scene GUIDs. Keep the UnityDecorator folder and scene metadata when moving a project. **Changing a Unity object icon, active state, component, tag or layer edits the actual object.** Use Unity Undo to revert changes. The package adds no runtime assembly.

Editor extensions can add preference tabs by implementing `VRCLearn.HierarchyDecorator.Editor.IHierarchySettingsPage` on a concrete class with a public parameterless constructor. Supply a title, sort order and IMGUI drawing method. Extension pages follow the three built-in tabs.

## UnityDecorator Suite

| Package | Purpose |
| --- | --- |
| [UnityDecorator](https://github.com/VRCLearn/UnityDecorator) | Suite installation, shared preferences and Scene view MSAA |
| [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) | Animator layers, state labels and node colors |
| **[HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator)** | Hierarchy controls, bookmarks and tree guides |
| [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) | Component tools, bookmarks and Play Mode edits |
| [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) | Folder colors, icons and navigation |

[VRCIcons](https://github.com/VRCLearn/VRCIcons) is a companion icon library for VRChat and Modular Avatar.

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md). See [LICENSE.md](LICENSE.md) for the license declaration and [NOTICE.md](NOTICE.md) for the scope of the grant.
