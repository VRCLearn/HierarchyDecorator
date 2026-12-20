<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.hierarchydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <strong>日本語</strong> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ja-JP/hierarchy.svg" width="100%" alt="HierarchyDecorator で Unity のヒエラルキーにブックマーク、階層の色分け、コンポーネントアイコンを追加"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="#installation">インストール</a> &nbsp; · &nbsp; <a href="#usage">使い方</a></p>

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

<a id="installation" name="installation"></a>

## インストール

**Unity 2022.3 以降**が必要です。プロジェクトごとに 1 つだけインストールしてください。エディター内でのみ動作します。

<a id="install-via-git" name="install-via-git"></a>

### Git でインストール

Package Manager で **Add package from git URL** を選び、次の URL を入力します。バージョンを固定するには末尾に `#` と[リリースタグ](https://github.com/VRCLearn/HierarchyDecorator/releases)を付けます。

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

ローカルに取得済みの場合は **Add package from disk** を選び、`Packages/com.vrclearn.hierarchydecorator/package.json` を指定します。

### VPM & UnityPackage

**VCC または ALCOMD3 をお使いの場合**は、[VPM リポジトリを追加](https://vrclearn.github.io/HierarchyDecorator/)し、プロジェクトに **HierarchyDecorator** をインストールします。VPM では [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 以降も一緒にインストールされます。

<details>
<summary><strong>VPM リポジトリを手動で追加する</strong></summary>

次の URL をパッケージマネージャーに貼り付けます。

```text
https://vrclearn.github.io/HierarchyDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage を直接ダウンロードする</strong></summary>

[最新リリース](https://github.com/VRCLearn/HierarchyDecorator/releases/latest)から `.unitypackage` をダウンロードし、Unity にインポートします。ファイルは `Assets/VRCLearn/HierarchyDecorator` に配置されます。

</details>

**UPM と UnityPackage** では VPM の依存パッケージはインストールされません。他の Decorator ツールや VRCIcons がなくても単独で使えます。

<a id="usage" name="usage"></a>

## 使い方

**Tools → UnityDecorator → HierarchyDecorator → Settings** を開くか、Preferences で **UnityDecorator → HierarchyDecorator** を選びます。

**自分用の表示設定。** 行の色とブックマークはユーザー設定に保存されます。Unity のオブジェクトアイコン、有効状態、コンポーネント、タグ、レイヤーを変更するとオブジェクト自体が変わります。元に戻すには Unity の Undo を使います。

<details>
<summary><strong>移動 · ブックマーク、検索、折りたたみ、シーンの切り替え</strong></summary>

- **シーンのオブジェクトを上部バーにドラッグ** して登録します。複数をまとめて追加でき、ブックマークをドラッグして並べ替えられます。クリックで選択と強調表示、右クリックで「先頭に移動」などの操作、中クリックで登録解除ができます。追加、並べ替え、解除は Undo と Redo に対応しています。解除してもオブジェクトは削除されません。
- **幅が狭い場合**は **»** からブックマークを絞り込めます。閉じたシーンのオブジェクトも一覧に残り、開き直すと使えます。未保存シーンのブックマークは位置を保ったまま初回保存時にディスクに書き込まれます。保存せずに閉じると一時的な登録は失われます。
- **虫眼鏡をクリック** すると標準のヒエラルキー検索に切り替わります。Esc でバーに戻ります。標準の作成ボタンは左端に残ります。
- **折りたたみボタンをクリック** すると、選択したオブジェクトと直下の子を表示し、親への経路を開いたまま同じシーンの他の枝を閉じます。プレハブモードでも使えます。**ダブルクリック** すると読み込み済みの全シーンのルートだけを表示します。
- **シーン名をクリック** してプロジェクト内のシーンを検索します。星を付けると上部に固定できます。読み込み済みのシーンを選ぶとアクティブになります。新しいシーンを選ぶと元のシーンを置き換え、未保存の変更があれば確認が出ます。他のシーンは開いたままです。

</details>

<details>
<summary><strong>整理 · 色、アイコン、見出し、ガイド線</strong></summary>

**オブジェクトアイコンをクリック** するか、**行を Alt＋クリック** してパレットを開きます。色にカーソルを合わせて確認し、クリックで適用します。Alt キーを押しながら選ぶと子孫も対象になります。入れ子の領域にはそれぞれの深さに色帯が残ります。

**+** で色を追加するか、プロジェクト内のテクスチャを選びます。**「外観 → パレット」** からカスタム色見本を書き出したり読み込んだりできます。パレットには色の値とテクスチャの GUID が保存されます。読み込み先には同じ GUID のテクスチャが必要です。

#### 見出しの自動表示

オブジェクト名の先頭に記号とスペースを入れます。ルールで変わるのは表示だけで、オブジェクト名は保持されます。

| 例 | 既定の表示 |
| --- | --- |
| `= Environment` | 中央揃えの見出し |
| `- Lighting` | 左揃えの小見出し |
| `+ Audio` | 中央揃えの強調見出し |

**「外観 → 見出しスタイル」** でルールをドラッグして並べ替えたり、編集、無効化したりできます。装飾した行にタグ、レイヤー、コンポーネントアイコンを表示するかも選べます。最初に一致したルールが適用されます。固定の接頭辞では直後のスペースを必須にするか選べます。名前の先頭から照合する正規表現も使えます。例えば `\[(.+?)\] (.+)` は 2 つのキャプチャグループを合わせて表示します。無効な式は無視されます。フォント、サイズ、配置、大文字・小文字、ライト・ダーク両テーマの文字色と背景色を設定できます。区切り線では標準のラベルが残ります。

**「外観」** では両テーマの交互の行背景、シーンの強調表示と線の太さ、ホバー時や選択時だけ詳細を表示する簡易モードも設定できます。**「一般 → ヒエラルキー」** で線の共通色と横の接続線の有無を選びます。既定では上位階層の線だけが破線です。「上位階層の線を破線にする」をオフにするとすべて実線になります。

</details>

<details>
<summary><strong>その場で編集 · コンポーネント、タグ、レイヤー、ショートカット</strong></summary>

- **有効状態**　左のチェックボックスまたは丸をクリックします。「一般 → 有効状態 → ホバー時のみ表示」をオンにすると、左余白を含む行にカーソルを合わせたときだけ表示されます。選択中のオブジェクトを Shift＋クリックすると、画面外を含む選択全体に新しい状態を適用します。選択外ならそのオブジェクトだけが変わります。既定ではドラッグ開始時と同じ状態の行だけが対象で、複数選択時は選択範囲内に限ります。「一般」で深さを 4 通りから選び、各制限を個別に切り替えられます。プレハブモードでは操作部は非表示です。
- **タグとレイヤー**　「一般」で個別に有効化できます。縦横の並び順、Untagged の非表示、既定色・単色・名前別の配色を選べます。ラベルをクリックすると、複数選択時は選択全体、それ以外はクリックした対象だけが変わります。レイヤーは既定で直下の子にも適用されます。対象のみ、または子孫すべてにも変更できます。
- **コンポーネント操作**　有効化チェックボックスがある場合はアイコンのクリックで切り替えられます。Alt＋クリックで選択を変えずにフローティングインスペクターを開きます。まとめたアイコンではメニューから対象を選びます。ピンを押すかタイトルバーをドラッグすると固定できます。既定ではヒエラルキーからコンポーネントごとに最大 3 枚開けます。「コンポーネントアイコン」で「アイコンパックを有効にする」をオフにすると、ヒエラルキー、フィルター、フローティングウィンドウで Unity 標準のアイコンに戻ります。この設定は既定でオンで、InspectorDecorator とは独立しています。「コンポーネントごとの上限」を変更するか、「同じコンポーネントの複数ウィンドウを許可」をオフにして 1 枚を再利用できます。単独のアイコンを右クリックすると Unity のメニューが開き、Shift＋右クリックでその型を非表示にできます。
- **表示**　「コンポーネント」では「Transform を非表示」が既定でオンです。オフにすると Transform と RectTransform が表示されます。他のコンポーネントは個別に表示されます。「同じ型のコンポーネントをまとめる」で同一 GameObject 上の同じ型をまとめられます。絵柄が同じでも異なる型は別々に表示されます。まとめた場合、最初の切り替え可能なメンバーを基準に、対象全体の状態を一括で変更します。アイコン数の上限は集約後に適用され、0 なら無制限です。**+N** にカーソルを合わせると名前が表示され、クリックで詳細を確認できます。スクリプトの欠落は別に警告されます。
- **コンポーネントの絞り込み**　「コンポーネント」の左側で Unity コンポーネントとスクリプトの既定値を別々に設定します。カテゴリーを選ぶか、グループを追加してプロジェクトウィンドウからスクリプトをドラッグします。検索は現在の一覧を絞り込みます。「すべて既定」「すべて表示」「すべて除外」は一致した型にのみ適用されます。
- **型ごとのルール**　チェックを入れると表示、外すと除外され、カテゴリーの既定値を変えても保持されます。型を右クリックして「既定」を選ぶとカテゴリーに従います。「除外済み」には明示的に除外した型が並びます。
- **ホバーショートカット** は既定でオフです。「一般」で有効にし、ヒエラルキーにフォーカスを移して対象にカーソルを合わせます。

| キー | 操作 |
| --- | --- |
| A | 有効状態を切り替える |
| F | シーンビューで対象にフォーカスする |
| D / Shift+D | 既定の親を設定／解除する |
| E / Shift+E | 枝を開閉する／その枝だけを開く |
| Ctrl/Cmd+Shift+E | すべての枝を折りたたむ |
| X | 確認後に削除する（別途有効化が必要） |

</details>

<details>
<summary><strong>任意のコンポーネントアイコンパック · 導入とプロバイダー API</strong></summary>

既定では Unity のコンポーネントアイコンを使用します。対応するパックを導入すると、ヒエラルキーとコンポーネントブラウザーの両方で使えます。Unity がエディター用アセンブリを読み込む際に自動で検出されます。

パックを作るには、エディターコードに次のアセンブリ属性を追加し、`Example.Icons` を同じアセンブリ内のプロバイダークラスの完全名に置き換えます。

```csharp
[assembly: System.Reflection.AssemblyMetadata("UnityDecorator.ComponentIconProvider", "Example.Icons")]
```

そのクラスに `public static UnityEngine.Texture2D Get(System.Type type)` を実装します。対応する型にはアイコン、それ以外には `null` を返します。HierarchyDecorator はアセンブリを完全名の序数順に調べ、最初の非 null アイコンを採用します。見つからなければ Unity 標準のアイコンを使います。パックから HierarchyDecorator を参照する必要はありません。

</details>

<details>
<summary><strong>環境設定とデータ · 言語、リセット、共有パレット、保存先</strong></summary>

表示設定とコンポーネントフィルターは `UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset` に保存されます。ファイルがない場合は既定値で起動します。Preferences で変更できます。

自動判定、英語、日本語、韓国語、繁体字中国語、簡体字中国語から選べます。GitHub の横の復元ボタンを押して確認すると、表示、入力、スタイル、フィルターがリセットされます。個人の行の色、ブックマーク、パレットの項目は保持されます。

HierarchyDecorator、ProjectDecorator、AnimationDecorator は `UserSettings/UnityDecorator/UnityDecorator.Palette.json` を通じてカスタム色見本と最後に選んだ色を共有します。HierarchyDecorator と ProjectDecorator はカスタムテクスチャの GUID も共有します。各パッケージは単独でも使えます。追加した色見本やアイコンを右クリックするとパレットから削除できます。適用済みの色やアイコンは残ります。パレットの変更と最後に選んだ色はすぐ保存され、Unity の Undo 履歴には入りません。Undo と Redo の対象はオブジェクトに適用した色やアイコンです。

> **異なるバージョンを併用する場合**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0、AnimationDecorator 1.0.0 はパレット全体を Undo に記録します。古い操作を取り消すと、更新後に追加した色見本やアイコンまで消える場合があります。編集前にパレットを共有するすべてのツールを更新してください。

行の色とオブジェクト・シーンのブックマークは `UserSettings/UnityDecorator/HierarchyDecorator.Data.asset` に保存されます。環境設定を復元してもこのファイルは変わりません。シーンのブックマークにはシーン GUID を使います。プロジェクトの移動時は UnityDecorator フォルダーとシーンのメタデータを残してください。**Unity のオブジェクトアイコン、有効状態、コンポーネント、タグ、レイヤーの変更はオブジェクト自体に反映されます。** Unity の Undo で戻せます。ランタイムアセンブリは追加されません。

エディター拡張から設定タブを追加するには、公開の引数なしコンストラクターを持つ具象クラスに `VRCLearn.HierarchyDecorator.Editor.IHierarchySettingsPage` を実装し、タイトル、表示順、IMGUI 描画メソッドを提供します。拡張ページは標準の 3 タブの後に並びます。

</details>

## UnityDecorator ツールセット

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## ライセンス

[MIT](../LICENSE-MIT.md) または [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）を選べます。許諾範囲は [NOTICE.md](../NOTICE.md) をご覧ください。
