<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="assets/icon.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<strong>繁體中文</strong>
</p>

<h1 align="center"><img src="assets/banners/zh-TW.svg" width="100%" alt="HierarchyDecorator 為 Unity 階層視窗新增收藏、分支配色和元件圖示"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="assets/buttons/zh-TW/vpm.svg" alt="透過 VPM 安裝"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="assets/buttons/zh-TW/download.svg" alt="下載 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-TW/upm.svg" alt="透過 Git 安裝"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/HierarchyDecorator?label=version&amp;color=156b54" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; 僅限編輯器 &nbsp; · &nbsp; <a href="guide.zh-TW.md#installation">安裝</a> &nbsp; · &nbsp; <a href="guide.zh-TW.md">使用指南</a>
</p>

## 主要功能

### 物件收藏

將物件拖曳到頂端工具列即可加入收藏。點選收藏會選取並醒目顯示物件，即使上層已收合也能直接定位。拖曳可調整順序，按滑鼠中鍵可移除收藏。開啟 **「顯示收藏名稱」** 後，圖示旁會顯示物件名稱。

<p align="center"><img src="assets/demos/bookmark.svg" alt="將物件拖曳到收藏列，再點選收藏以選取物件"></p>

### 列色彩與物件圖示

**按住 Alt 點選物件列**，或直接點選物件圖示，即可開啟調色盤。將滑鼠移到色票上預覽效果。**點選色票**只為該列上色，**按住 Alt 點選色票**則會一併為所有下層物件上色。

列色彩儲存在個人設定中。在同一個調色盤選擇物件圖示，則會直接變更 Unity 物件。

<p align="center"><img src="assets/demos/zh-TW/color.svg" alt="單列上色與整個分支上色的效果比較"></p>

### 元件控制與浮動檢查器

對於有啟用核取方塊的元件，**點選元件圖示**即可啟用或停用。**按住 Alt 點選圖示**可開啟浮動檢查器，保留目前的選取狀態。點選圖釘可固定視窗，右鍵點選單一元件圖示可開啟 Unity 快顯選單。

<p align="center"><img src="assets/demos/zh-TW/inspect.svg" alt="在階層視窗旁開啟元件檢查器，原本選取的物件保持不變"></p>

<a id="install-via-git"></a>

## 透過 Git 安裝

透過 Git 或 UnityPackage 安裝時，預設使用 Unity 原始圖示。需要其他圖示時，再安裝 [EditorIcons](https://github.com/VRCLearn/EditorIcons) 和 VRCIcons 等圖示庫。

在 Unity 中選擇 **Window → Package Manager → + → Add package from git URL**，貼上下方網址並按下 **Add**。

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

## 編輯器工具開發者

參閱[階層按鈕整合指南（英文）](hierarchy-providers.md)，瞭解如何讓 HierarchyDecorator 為你的控制項分配空間。無須新增套件相依性或組件參考。

## UnityDecorator 套件

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 授權條款

可選 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授權範圍見 [NOTICE.md](../NOTICE.md)。
