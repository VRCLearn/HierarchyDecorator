<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.hierarchydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <strong>繁體中文</strong>
</p>

<h1 align="center"><img src="assets/demos/zh-TW/hierarchy.svg" width="100%" alt="HierarchyDecorator 為 Unity 階層視窗新增收藏、分支配色和元件圖示"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="assets/buttons/zh-TW/vpm.svg" alt="透過 VPM 安裝"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="assets/buttons/zh-TW/download.svg" alt="下載 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-TW/upm.svg" alt="透過 Git 安裝"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 僅限編輯器 &nbsp; · &nbsp; <a href="#installation">安裝</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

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

<a id="installation" name="installation"></a>

## 安裝

需要 **Unity 2022.3 或更高版本**。每個專案只安裝一份，外掛程式僅在編輯器中執行。

<a id="install-via-git" name="install-via-git"></a>

### 透過 Git 安裝

在 Package Manager 中選擇 **Add package from git URL**，輸入下方網址。要固定版本，請在網址末尾加上 `#` 和[發行標籤](https://github.com/VRCLearn/HierarchyDecorator/releases)。

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

如果已有本機原始碼，請選擇 **Add package from disk**，然後選擇 `Packages/com.vrclearn.hierarchydecorator/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [新增 VPM 套件庫](https://vrclearn.github.io/HierarchyDecorator/)，然後在專案中安裝 **HierarchyDecorator**。VPM 會同時安裝 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 或更高版本。

<details>
<summary><strong>手動新增 VPM 套件庫</strong></summary>

將以下網址貼到套件管理員中。

```text
https://vrclearn.github.io/HierarchyDecorator/index.json
```

</details>

<details>
<summary><strong>直接下載 UnityPackage</strong></summary>

從[最新發行版](https://github.com/VRCLearn/HierarchyDecorator/releases/latest)下載 `.unitypackage` 並匯入 Unity。檔案位於 `Assets/VRCLearn/HierarchyDecorator`。

</details>

**UPM 和 UnityPackage** 均不會安裝 VPM 相依套件。不必安裝其他 Decorator 外掛程式或 VRCIcons 也能使用本工具。

<a id="usage" name="usage"></a>

## 使用指南

開啟 **Tools → UnityDecorator → HierarchyDecorator → Settings**，或在 Preferences 中選擇 **UnityDecorator → HierarchyDecorator**。

**自訂檢視。** 列色彩和收藏儲存在個人設定中。修改 Unity 物件圖示、啟用狀態、元件、標籤或圖層會直接更改物件，可用 Unity 的復原功能還原。

<details>
<summary><strong>導航 · 收藏、搜尋、收合與場景切換</strong></summary>

- **把場景物件拖到頂欄**即可新增收藏。可以一次拖入多個物件，也可以拖曳收藏排序。點選收藏即可選取物件並以醒目方式顯示，右鍵選單提供「移至最前」等操作，中鍵移除收藏。新增、排序和移除都支援復原與重做。移除收藏不會刪除物件。
- **視窗太窄？** 開啟 **»** 篩選收藏。已關閉場景中的物件仍在清單中，重新開啟場景即可使用。未命名場景中的收藏會保留位置，首次儲存場景時才寫入磁碟。直接關閉未儲存的場景會丟棄臨時收藏。
- **點選放大鏡**使用階層視窗原生搜尋，按 Esc 返回工具欄。原生建立按鈕仍在左側。
- **點選收合按鈕**可保留選取物件、直接子物件及展開的上級路徑，收合同一場景的其他分支。Prefab模式也支援此操作。**按兩下**只顯示所有已載入場景的根物件。
- **點選場景名**可搜尋專案中的場景，給常用場景加星即可置頂。選擇已載入的場景會將其啟用。選擇新場景會替換原場景，若有未儲存的修改會先提示。其他已開啟的場景保持載入。

</details>

<details>
<summary><strong>整理 · 顏色、圖示、標題與樹形引導線</strong></summary>

**點選物件圖示**或**按住 Alt 點選物件列**開啟調色盤。將滑鼠移到色票上預覽，點選套用，選色時按住 Alt 可包含所有後代物件。巢狀區域各自保留縮排色帶。

點選 **+** 新增顏色或選擇專案貼圖。在 **「外觀 → 調色盤」** 中匯出或匯入自訂色票。色票記錄顏色值和貼圖 GUID，目標專案需已有 GUID 相同的對應貼圖。

#### 自動標題

給物件名稱加上前綴和一個空格。規則只改變顯示的文字，保留原始物件名稱。

| 範例 | 預設外觀 |
| --- | --- |
| `= Environment` | 置中標題 |
| `- Lighting` | 左對齊副標題 |
| `+ Audio` | 置中強調標題 |

在 **「外觀 → 標題樣式」** 中拖曳規則調整順序，編輯或停用規則，並設定是否在樣式列顯示標籤、圖層和元件圖示。按順序套用第一條符合的規則。可使用固定前置字元並指定是否必須跟空格，也可使用從名稱開頭比對的規則運算式。例如 `\[(.+?)\] (.+)` 會合併顯示兩個擷取群組。無效運算式會跳過。可設定字型、字級、對齊方式、大小寫及明暗主題的前景色與背景色。分隔線規則保留原生標籤。

**「外觀」** 還可設定兩種主題的交錯列背景、場景醒目提示及其粗細，並開啟僅在停留或選取時顯示詳細資料的精簡模式。在 **「一般 → 階層」** 中可統一線條顏色並選擇是否顯示水平連接線。預設僅上層引導線為虛線，關閉「上層引導線使用虛線」即可全部改為實線。

</details>

<details>
<summary><strong>就地編輯 · 元件、標籤、圖層與快速鍵</strong></summary>

- **啟用狀態**　點選左側核取方塊或圓點。開啟「一般 → 啟用狀態 → 僅懸停時顯示」後，游標移到物件列或左側邊距時才顯示控制項。按住 Shift 點選已選物件可將新狀態套用到全部選取物件，包括螢幕外的物件。按住 Shift 點選選取範圍外的物件只修改該物件。預設拖曳只修改與起始列狀態相同的列，多選時僅在選取範圍內生效。「一般」提供四種深度模式，兩項限制可分別開關。Prefab模式下隱藏啟用控制項。
- **標籤和圖層**　在「一般」中可分別開啟，設定水平或垂直排列順序、隱藏 Untagged，並選擇預設色、純色或按名稱配色。多選時點選標籤會修改整個選取範圍，否則只修改點選的物件。圖層預設同時套用到直接子物件，也可設為僅修改目標或包含全部後代。
- **元件操作**　點選圖示切換帶啟用核取方塊的元件。按住 Alt 點選可在浮動檢查器中編輯，保持目前選擇。若圖示已合併，從選單選擇具體元件。點選圖釘或拖曳標題欄可固定視窗。預設每個元件最多可從階層視窗開啟三個檢查器。在「元件圖示」中關閉「啟用圖示補充包」，即可在階層視窗、元件篩選器和浮動視窗中恢復 Unity 原生圖示。圖示補充包預設開啟，與 InspectorDecorator 獨立。可調整「每個元件的視窗上限」，或關閉「允許同一元件開啟多個視窗」以重複使用同一視窗。右鍵點選單一元件開啟 Unity 快顯選單，按住 Shift 點選右鍵可隱藏該類型。
- **顯示**　「元件」預設開啟「隱藏 Transform」，關閉後會顯示 Transform 和 RectTransform 圖示。其他元件預設逐個顯示。開啟「合併相同元件」可合併同一 GameObject 上的同類型元件。不同類型即使圖示相同也會分開顯示。合併圖示以第一個可切換元件為準，一次切換所有可操作成員。圖示數量上限在合併後計算，0 表示不限。停留在 **+N** 上查看名稱，點選查看詳細資料。指令碼缺失會單獨提示。
- **元件篩選**　在「元件」左側分別設定 Unity 元件和指令碼的預設規則。選擇分類，或新增群組並從專案視窗拖入指令碼。搜尋只篩選目前清單。「全部重設」「全部顯示」「全部排除」僅影響符合的類型。
- **按類型設定**　勾選類型可顯示，取消勾選可排除，即使分類預設值改變也保留該規則。右鍵點選類型並選擇「預設」可恢復跟隨分類。「已排除」列出所有明確排除的類型。
- **懸停快速鍵**預設關閉。在「一般」中開啟後，將焦點切到階層視窗，再把滑鼠指向物件。

| 按鍵 | 操作 |
| --- | --- |
| A | 切換啟用狀態 |
| F | 在場景檢視中聚焦物件 |
| D / Shift+D | 設定或清除預設父物件 |
| E / Shift+E | 展開或收合分支，或只保留目前分支展開 |
| Ctrl/Cmd+Shift+E | 收合全部分支 |
| X | 刪除前要求確認，需單獨開啟 |

</details>

<details>
<summary><strong>可選元件圖示補充包 · 安裝與提供者 API</strong></summary>

HierarchyDecorator 預設使用 Unity 元件圖示。安裝適用的圖示補充包後，階層視窗和元件瀏覽器都會使用其中的圖示。Unity 載入編輯器組件時會自動發現圖示補充包。

製作圖示補充包時，在編輯器程式碼中加入以下組件特性，並將 `Example.Icons` 替換為同一組件內提供者類別的完整名稱。

```csharp
[assembly: System.Reflection.AssemblyMetadata("UnityDecorator.ComponentIconProvider", "Example.Icons")]
```

在該類別中實作 `public static UnityEngine.Texture2D Get(System.Type type)`。對支援的類型傳回圖示，其餘傳回 `null`。HierarchyDecorator 按組件全名的序號順序檢查，採用首個非空圖示。若都未提供，則繼續使用 Unity 圖示。圖示補充包不必引用 HierarchyDecorator。

</details>

<details>
<summary><strong>偏好設定與資料 · 語言、重設、共用調色盤和儲存</strong></summary>

顯示選項和元件篩選規則儲存在 `UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset`。檔案不存在時使用預設值。可在 Preferences 中調整這些設定。

可自動偵測語言，或選擇英文、日文、韓文、繁體中文、簡體中文。點選 GitHub 旁的復原按鈕並確認後，會重設顯示、輸入、樣式和篩選規則，保留個人列色彩、收藏和調色盤項目。

HierarchyDecorator、ProjectDecorator 和 AnimationDecorator 透過 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 共用自訂色票和上次選擇的顏色。HierarchyDecorator 與 ProjectDecorator 還共用自訂貼圖的 GUID。各外掛程式均可獨立使用。右鍵點選自訂色票或圖示可將其從調色盤移除，已套用的顏色和圖示保持不變。調色盤修改和上次選擇的顏色立即儲存，不計入 Unity 復原紀錄。復原與重做作用於物件上設定的顏色或圖示。

> **混用不同版本**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0 和 AnimationDecorator 1.0.0 會把整個調色盤記入復原紀錄。復原舊版本的操作可能連同新版工具後來新增的色票或圖示一起移除。建議先更新所有共用調色盤的工具，再編輯調色盤。

列色彩、物件收藏和場景收藏儲存在 `UserSettings/UnityDecorator/HierarchyDecorator.Data.asset`。復原偏好設定不會修改此檔案。場景收藏依賴場景 GUID，遷移專案時請保留 UnityDecorator 資料夾及場景中繼資料。**更改 Unity 物件圖示、啟用狀態、元件、標籤或圖層會修改物件本身。** 可使用 Unity 復原操作。外掛程式不新增執行階段組件。

編輯器擴充功能可透過實作 `VRCLearn.HierarchyDecorator.Editor.IHierarchySettingsPage` 新增偏好設定索引標籤。實作類別必須是帶公用無參數建構函式的具體類別，並提供標題、排序值和 IMGUI 繪製方法。擴充功能頁排在三個內建索引標籤之後。

</details>

## UnityDecorator 套件

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 授權條款

可選 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授權範圍見 [NOTICE.md](../NOTICE.md)。
