<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="docs/assets/icon.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <strong>English</strong>&nbsp;·&nbsp;<a href="docs/README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="docs/README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="docs/README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="docs/README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="docs/assets/banners/en-US.svg" width="100%" alt="HierarchyDecorator — bookmarks, colored branches and component icons for the Unity Hierarchy"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="docs/assets/buttons/en-US/vpm.svg" alt="Install with VPM"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="docs/assets/buttons/en-US/download.svg" alt="Download .unitypackage"></a>
  <a href="#install-via-git"><img src="docs/assets/buttons/en-US/upm.svg" alt="Install via Git"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/HierarchyDecorator?label=version&amp;color=156b54" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; Editor only &nbsp; · &nbsp; <a href="docs/guide.en-US.md#installation">Installation</a> &nbsp; · &nbsp; <a href="docs/guide.en-US.md">Getting started</a>
</p>

## Features

### Object bookmarks

Drag an object to the top bar to bookmark it. Click the bookmark to select and highlight the object, even inside a collapsed branch. Drag bookmarks to reorder them, or middle-click to remove one. **Show Bookmark Names** adds labels beside the icons.

<p align="center"><img src="docs/assets/demos/bookmark.svg" alt="An object is dragged to the bookmark bar and selected from its bookmark."></p>

### Row colors and object icons

**Alt-click a row** or click its object icon to open the palette. Hover over a color to preview it. **Click** to color one row, or **Alt-click** to include all its descendants.

Row colors are personal. Choosing an object icon in the same palette changes the Unity object itself.

<p align="center"><img src="docs/assets/demos/en-US/color.svg" alt="A single colored row compared with a colored branch including its children."></p>

### Component controls and floating inspectors

**Click a component icon** to toggle a component that has an enable checkbox. **Alt-click** to open its inspector without changing the current selection. Pin the window to keep it open, or right-click a single component icon for Unity’s context menu.

<p align="center"><img src="docs/assets/demos/en-US/inspect.svg" alt="A floating component inspector opens beside the Hierarchy without changing the selection."></p>

## Install via Git

Git and UnityPackage installs use Unity icons by default. To enable icon packs, install [EditorIcons](https://github.com/VRCLearn/EditorIcons) and a pack such as VRCIcons.

In Unity, choose **Window → Package Manager → + → Add package from git URL**, paste the URL below and select **Add**.

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

## For editor tool authors

[Share Hierarchy row space](docs/hierarchy-providers.md) with HierarchyDecorator without adding a package or assembly dependency.

## UnityDecorator Suite

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md) (`MIT OR Apache-2.0`). See [NOTICE.md](NOTICE.md) for the scope of the grant.
