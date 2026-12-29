<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="assets/icon.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<strong>简体中文</strong>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/banners/zh-CN.svg" width="100%" alt="HierarchyDecorator 为 Unity 层级窗口添加书签、分支配色和组件图标"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="assets/buttons/zh-CN/vpm.svg" alt="通过 VPM 安装"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="assets/buttons/zh-CN/download.svg" alt="下载 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-CN/upm.svg" alt="通过 Git 安装"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/HierarchyDecorator?label=version&amp;color=156b54" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; 仅限编辑器 &nbsp; · &nbsp; <a href="guide.zh-CN.md#installation">安装</a> &nbsp; · &nbsp; <a href="guide.zh-CN.md">使用指南</a>
</p>

## 主要功能

### 对象书签

把对象拖到顶部工具栏即可添加书签。点击书签会选中并高亮对象，即使上级分支已折叠也能直接定位。拖动书签可调整顺序，点击鼠标中键可移除书签。开启 **「显示收藏名称」** 后，图标旁会显示对象名。

<p align="center"><img src="assets/demos/bookmark.svg" alt="将对象拖到书签栏，再点击书签选中对象"></p>

### 行颜色与对象图标

**按住 Alt 点击对象行**，或直接点击对象图标，即可打开调色板。将鼠标悬停在色块上预览效果。**点击色块**只为当前行上色，**按住 Alt 点击色块**则会同时为所有下级对象上色。

行颜色保存在个人设置中。在同一调色板中选择对象图标则会直接修改 Unity 对象。

<p align="center"><img src="assets/demos/zh-CN/color.svg" alt="单行上色与整个分支上色的效果对比"></p>

### 组件开关与浮动检查器

对于带有启用复选框的组件，**点击组件图标**即可切换启用状态。**按住 Alt 点击图标**可打开浮动检查器，保持当前选择。点击图钉可固定窗口，右键点击单个组件图标可打开 Unity 上下文菜单。

<p align="center"><img src="assets/demos/zh-CN/inspect.svg" alt="在层级窗口旁打开组件检查器，原本选中的对象保持不变"></p>

<a id="install-via-git"></a>

## 通过 Git 安装

通过 Git 或 UnityPackage 安装时，默认使用 Unity 原图标。需要额外图标时，再安装 [EditorIcons](https://github.com/VRCLearn/EditorIcons) 和 VRCIcons 等图标库。

在 Unity 中选择 **Window → Package Manager → + → Add package from git URL**，粘贴下方地址并点击 **Add**。

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

## 编辑器工具开发者

通过[层级按钮接入指南（英文）](hierarchy-providers.md)了解如何让 HierarchyDecorator 为你的控件分配空间。无需添加包依赖或程序集引用。

## UnityDecorator 套件

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 许可证

可选 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授权范围见 [NOTICE.md](../NOTICE.md)。
