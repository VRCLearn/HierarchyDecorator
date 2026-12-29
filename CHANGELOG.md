# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.5.0-beta.1] - 2026-12-29

### Added

- Editor tools can register Hierarchy controls without referencing HierarchyDecorator. Each control gets its own space before the tag, layer and component columns.
- The [integration guide](https://github.com/VRCLearn/HierarchyDecorator/blob/2.5.0-beta.1/docs/hierarchy-providers.md) includes a standalone Unity 2022.3 example.

### Beta testing

- Tools must opt in. Independent controls, including the button in FaceEmo 1.7.0, can still overlap.
- Try multiple buttons on the same row, resize the Hierarchy and drag outside a button before releasing. Please include your Unity version and the tool versions when reporting issues.

## [2.4.0] - 2026-12-28

### Added

- Install EditorIcons through VPM for shared icon resolution. Manual installs can omit it and use Unity icons.

### Changed

- Match icon pack rules against each script's assigned icon before applying overrides. The closest matching type wins. Update icon packs to the `VRCLearn.EditorIconRules` contract.

## [2.3.0] - 2026-12-17

### Added

- Move a scene object bookmark to the front of the toolbar from its context menu.

### Changed

- Save shared swatches, custom icons and the last selected color outside Unity’s Undo history. Undo and Redo still apply to colors and icons assigned to objects. When mixing versions, undoing a palette edit recorded by a previous release can still restore the entire palette.
- Clarify personal colors, scene icon edits and per-component window limits in preferences.

### Fixed

- Cancel Alt-drag gestures without opening the palette when the pointer returns to the original object.
- Refresh titles, versions, tabs and shortcut labels when switching editor themes.
- Cancel a bookmark press with Escape even before dragging. Middle-click a bookmark in the overflow list to remove it without affecting its target.
- Keep later row colors and scene bookmarks intact when undoing older edits after an additive scene closes.
- Undo only the affected bookmarks after closing an additive scene, preserving unrelated entries added later.
- Protect the shared palette against corrupt files, external changes and interrupted writes. Keep editing in memory and warn once if it cannot be saved.
- Keep unsaved scene bookmarks in toolbar order and Undo history without writing temporary entries to disk. Saving the scene makes them permanent in place.
- Undo and redo preference changes and resets independently of other edits. Restored preferences are saved to disk.
- Cover the full native label on narrow heading rows without hiding prefab buttons.
- Adding, moving, or removing object bookmarks now has its own Undo step. Undo and Redo keep unrelated colors and icons intact.

## [2.2.0] - 2026-12-16

### Added

- Show localized keyboard shortcut badges in HierarchyDecorator preferences.

### Changed

- Use UnityDecorator to host the shared preferences page when installed.
- Keep the HierarchyDecorator commands in a consistent order near the end of the Tools menu.

## [2.1.0] - 2026-12-16

### Added

- Set the maximum number of open Inspector windows separately for each component type.
- Enable or disable component icon packs independently in Hierarchy preferences.

### Changed

- Show bookmarks as icons by default and display the assigned background colors of bookmarked objects.

### Fixed

- Extend row colors through Unity's foldout column.

## [2.0.1] - 2026-12-15

### Fixed

- Keep Hierarchy decorations visible while renaming an object. The native name field leaves room for the same component icons and details that were visible before editing.
- Open the color and icon palette beside the Hierarchy window, aligned with the selected row.
- Add localized VPM descriptions in Simplified Chinese, Traditional Chinese, Japanese and Korean.

## [2.0.0] - 2026-12-15

**Upgrading from 1.x** — Unity 2022.3 or newer is required. Configure your preferences again after upgrading. HierarchyDecorator leaves your previous settings file untouched.

### Installation and icons

- Install from the [HierarchyDecorator VPM repository](https://vrclearn.github.io/HierarchyDecorator/) to get [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 or later automatically. One repository covers both packages.
- Install via UnityPackage or Unity Package Manager to use HierarchyDecorator on its own. The Hierarchy and component browser use Unity icons unless an installed provider supplies a matching icon.
- Component icon packs can register a provider through assembly metadata. The VRChat and Modular Avatar artwork now lives in VRCIcons.

### Hierarchy and navigation

- Bookmark objects and scenes, switch scenes and open Unity search from the Hierarchy toolbar.
- Apply row colors and custom icons. Configure heading styles with literal prefixes or regular expressions, typography, alternating row colors and scene highlights.
- Choose solid tree lines or dashed ancestor guides. Row colors extend behind labels.
- Show active toggles on hover, drag to toggle multiple objects and Shift-click to limit changes to one object. Focus a branch with one click or fold across scenes with a double-click.
- Choose from four tag and layer layouts, use name-based colors and edit multiple objects together. Recursive layer changes are opt-in.

### Components

- Filter components by category, script group or individual type. Browse two columns of icons and limit bulk changes to search results.
- Hide Transform by default, optionally group instances of the same component type and keep separate warnings for missing scripts.
- Toggle components, use native context menus and edit components in floating inspectors.

### Preferences and licensing

- Open **Tools → UnityDecorator → HierarchyDecorator** for settings, language and reset controls. The shared UnityDecorator page includes installed versions and manual update checks.
- Store preferences separately from bookmarks and decorations in `UserSettings/UnityDecorator/`. Share language, custom swatches, recent colors and custom icons with compatible tools. Removing a swatch preserves applied colors.
- Choose MIT or Apache-2.0 for this release.

## Earlier versions

See the [release notes for published versions](https://github.com/VRCLearn/HierarchyDecorator/releases).

[Unreleased]: https://github.com/VRCLearn/HierarchyDecorator/compare/2.3.0...HEAD
[2.3.0]: https://github.com/VRCLearn/HierarchyDecorator/compare/2.2.0...2.3.0
[2.2.0]: https://github.com/VRCLearn/HierarchyDecorator/compare/2.1.0...2.2.0
[2.1.0]: https://github.com/VRCLearn/HierarchyDecorator/compare/2.0.1...2.1.0
[2.0.1]: https://github.com/VRCLearn/HierarchyDecorator/compare/2.0.0...2.0.1
[2.0.0]: https://github.com/VRCLearn/HierarchyDecorator/releases/tag/2.0.0
