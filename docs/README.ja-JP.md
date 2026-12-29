<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="assets/icon.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<strong>日本語</strong>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/banners/ja-JP.svg" width="100%" alt="HierarchyDecorator で Unity のヒエラルキーにブックマーク、階層の色分け、コンポーネントアイコンを追加"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/HierarchyDecorator?label=version&amp;color=156b54" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="guide.ja-JP.md#installation">インストール</a> &nbsp; · &nbsp; <a href="guide.ja-JP.md">はじめに</a>
</p>

## 主な機能

### オブジェクトのブックマーク

オブジェクトを上部のバーにドラッグして登録します。ブックマークをクリックすると、折りたたんだ階層の中でも対象が選択され、強調表示されます。ドラッグで並べ替え、中クリックで登録を解除できます。**「ブックマーク名を表示」** をオンにすると、アイコンの横に名前が表示されます。

<p align="center"><img src="assets/demos/bookmark.svg" alt="オブジェクトをバーにドラッグして登録し、ブックマークから選択する様子"></p>

### 行の色分けとオブジェクトアイコン

**行を Alt＋クリック** するか、オブジェクトのアイコンをクリックしてパレットを開きます。色にカーソルを合わせるとプレビューできます。**クリック** でその行だけに、**Alt＋クリック** で子孫を含む階層全体に色を付けます。

行の色は個人設定です。同じパレットでオブジェクトアイコンを選ぶと、Unity のオブジェクト自体が変更されます。

<p align="center"><img src="assets/demos/ja-JP/color.svg" alt="1 行だけに色を付けた場合と子孫にも適用した場合の比較"></p>

### コンポーネント操作とフローティングインスペクター

有効化チェックボックスのあるコンポーネントは、**アイコンをクリック** してオンとオフを切り替えられます。**Alt＋クリック** で選択を変えずにインスペクターを開けます。ピンを押すとウィンドウが固定されます。単独のアイコンを右クリックすると Unity のコンテキストメニューが開きます。

<p align="center"><img src="assets/demos/ja-JP/inspect.svg" alt="選択を変えずにヒエラルキーの横に開いたコンポーネントのインスペクター"></p>

<a id="install-via-git"></a>

## Git でインストール

Git または UnityPackage でインストールした場合は Unity 標準のアイコンを使用できます。アイコンパックを使う場合のみ [EditorIcons](https://github.com/VRCLearn/EditorIcons) と VRCIcons などのパックを追加してください。

Unity で **Window → Package Manager → + → Add package from git URL** を選び、次の URL を貼り付けて **Add** を押します。

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

## エディターツールの開発者向け

[Hierarchy ボタンの連携ガイド（英語）](hierarchy-providers.md)では、パッケージの依存関係やアセンブリ参照を追加せずに、コントロールの配置を HierarchyDecorator に任せる方法を紹介しています。

## UnityDecorator ツールセット

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## ライセンス

[MIT](../LICENSE-MIT.md) または [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）を選べます。許諾範囲は [NOTICE.md](../NOTICE.md) をご覧ください。
