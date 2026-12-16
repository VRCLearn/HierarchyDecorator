// Copyright (c) 2026 VRCLearn.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal enum SettingsLanguage
    {
        Auto,
        English,
        Japanese,
        Korean,
        TraditionalChinese,
        SimplifiedChinese
    }

    [InitializeOnLoad]
    internal static class SettingsLocalization
    {
        private const string PreferenceKey = "com.vrclearn.unitydecorator.language";
        private const string LanguageListeners = PreferenceKey + ".listeners";
        private static readonly string[] LanguageCodes = { "auto", "en-US", "ja-JP", "ko-KR", "zh-TW", "zh-CN" };
        internal static readonly string[] LanguageNames = { "Auto", "English", "日本語", "한국어", "繁體中文", "简体中文" };

        private static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
        {
            { "Accent", new[] { "強調", "강조", "重點", "强调" } },
            { "Active State", new[] { "有効状態", "활성 상태", "啟用狀態", "启用状态" } },
            { "Active Toggles", new[] { "有効化スイッチ", "활성 토글", "啟用開關", "启用开关" } },
            { "Add Color…", new[] { "色を追加…", "색 추가…", "新增色彩…", "添加颜色…" } },
            { "Add Group", new[] { "グループ追加", "그룹 추가", "新增群組", "添加分组" } },
            { "Alignment", new[] { "配置", "정렬", "對齊", "对齐" } },
            { "All", new[] { "すべて", "모두", "全部", "全部" } },
            { "Alt-click a row. Colors are personal. Hold Alt to include children. Icons change the object itself.", new[] { "行を Alt＋クリック。色は個人設定です。Alt を押しながら色を選ぶと子も含めます。アイコンはオブジェクト自体に設定されます。", "행을 Alt+클릭하세요. 색상은 개인 설정이며 Alt를 누른 채 선택하면 자식도 포함됩니다. 아이콘은 오브젝트 자체에 적용됩니다.", "按住 Alt 點選列。顏色是個人設定，選色時按住 Alt 可包含子物件。圖示會直接修改物件。", "按住 Alt 点击行。颜色属于个人设置，选色时按住 Alt 可包含子对象。图标会直接修改对象。" } },
            { "Alternating Rows", new[] { "行の交互背景", "행 배경 번갈아 표시", "交錯列背景", "交替行背景" } },
            { "Dashed Ancestor Lines", new[] { "上位階層の線を破線にする", "상위 계층 선을 파선으로 표시", "上層引導線使用虛線", "上层引导线使用虚线" } },
            { "Animation", new[] { "アニメーション", "애니메이션", "動畫", "动画" } },
            { "Apply Layer to Children", new[] { "子にもレイヤーを適用", "자식에 레이어 적용", "套用圖層至子物件", "将层应用到子对象" } },
            { "Audio", new[] { "オーディオ", "오디오", "音訊", "音频" } },
            { "Automatic Headings", new[] { "見出しの自動適用", "제목 자동 적용", "自動套用標題", "自动套用标题" } },
            { "Background", new[] { "背景", "배경", "背景", "背景" } },
            { "Bold", new[] { "太字", "굵게", "粗體", "粗体" } },
            { "Bold Italic", new[] { "太字斜体", "굵은 기울임", "粗斜體", "粗斜体" } },
            { "Bookmark Scene", new[] { "シーンをブックマーク", "씬 즐겨찾기", "收藏場景", "收藏场景" } },
            { "Bottom Center", new[] { "中央下", "가운데 아래", "下方置中", "底部居中" } },
            { "Bottom Left", new[] { "左下", "왼쪽 아래", "左下", "左下" } },
            { "Bottom Right", new[] { "右下", "오른쪽 아래", "右下", "右下" } },
            { "Brightness", new[] { "明度", "밝기", "亮度", "亮度" } },
            { "By Name", new[] { "名前ごと", "이름별", "依名稱配色", "按名称配色" } },
            { "Cancel", new[] { "キャンセル", "취소", "取消", "取消" } },
            { "Check the regular expression.", new[] { "正規表現を確認してください。", "정규식을 확인하세요.", "請檢查正規表示式。", "请检查正则表达式。" } },
            { "Choose Project Icon…", new[] { "プロジェクトのアイコンを選択…", "프로젝트 아이콘 선택…", "選擇專案圖示…", "选择项目图标…" } },
            { "Clear Color", new[] { "色をクリア", "색상 지우기", "清除色彩", "清除颜色" } },
            { "Enable Icon Packs", new[] { "アイコンパックを有効にする", "아이콘 팩 활성화", "啟用圖示補充包", "启用图标补充包" } },
            { "Allow Multiple Windows per Component", new[] { "同じコンポーネントの複数ウィンドウを許可", "같은 컴포넌트에 여러 창 허용", "允許同一元件開啟多個視窗", "允许同一组件打开多个窗口" } },
            { "Windows per Component", new[] { "コンポーネントごとの上限", "컴포넌트당 최대 창 수", "每個元件的視窗上限", "每个组件的窗口上限" } },
            { "Each tool counts windows separately for each component instance. At the limit, an existing window gets focus.", new[] { "各ツールがコンポーネントのインスタンスごとにウィンドウ数を数えます。上限に達すると既存のウィンドウにフォーカスします。", "각 도구는 컴포넌트 인스턴스별로 창 수를 따로 계산합니다. 한도에 도달하면 기존 창에 포커스합니다.", "每個工具分別計算各元件實例的視窗數。達到上限時會切換至已開啟的視窗。", "每个工具分别统计同一组件实例的窗口数。达到上限时会切换到已打开的窗口。" } },
            { "Click to Toggle", new[] { "クリックで切替", "클릭으로 전환", "點擊切換狀態", "单击切换启用状态" } },
            { "Click to focus the selected branch. Double-click to collapse all.", new[] { "クリックで選択した枝を表示。ダブルクリックですべて折りたたみます。", "클릭하면 선택한 가지를 펼치고 두 번 클릭하면 모두 접습니다.", "按一下聚焦選取的分支，按兩下全部收合。", "单击聚焦所选分支，双击全部折叠。" } },
            { "Close", new[] { "閉じる", "닫기", "關閉", "关闭" } },
            { "Collapse Button", new[] { "折りたたみボタン", "접기 버튼", "收合按鈕", "折叠按钮" } },
            { "Coloring the hierarchy region", new[] { "範囲に色を付ける", "계층 영역에 색 지정", "為階層區域著色", "为层级区域着色" } },
            { "Colors and Icons", new[] { "色とアイコン", "색상 및 아이콘", "顏色與圖示", "颜色与图标" } },
            { "Check to show, uncheck to exclude. Right-click for all rules.", new[] { "チェックで表示、オフで除外。右クリックでルールを選べます。", "체크하면 표시하고 해제하면 제외합니다. 우클릭으로 규칙을 선택합니다.", "勾選以顯示，取消勾選以排除。按右鍵選擇規則。", "勾选显示，取消勾选排除。右键可选择规则。" } },
            { "Component Filters", new[] { "コンポーネントの絞り込み", "컴포넌트 필터", "元件篩選", "组件筛选" } },
            { "Component Icons", new[] { "コンポーネントアイコン", "컴포넌트 아이콘", "元件圖示", "组件图标" } },
            { "Component Icons on Headings", new[] { "見出しにコンポーネントを表示", "제목에 컴포넌트 아이콘 표시", "標題顯示元件圖示", "标题行显示组件图标" } },
            { "Components", new[] { "コンポーネント", "컴포넌트", "元件", "组件" } },
            { "Current", new[] { "現在", "현재", "目前", "当前" } },
            { "Dark Background", new[] { "ダークの背景色", "어두운 테마 배경", "深色主題背景", "深色主题背景" } },
            { "Dark Even Rows", new[] { "ダークの偶数行", "어두운 테마 짝수 행", "深色主題偶數列", "深色主题偶数行" } },
            { "Dark Odd Rows", new[] { "ダークの奇数行", "어두운 테마 홀수 행", "深色主題奇數列", "深色主题奇数行" } },
            { "Dark Text", new[] { "ダークの文字色", "어두운 테마 글자", "深色主題文字", "深色主题文字" } },
            { "Decorate Object", new[] { "オブジェクトの装飾", "오브젝트 꾸미기", "裝飾物件", "装饰对象" } },
            { "Default", new[] { "既定", "기본값", "預設", "默认" } },
            { "Default Icon", new[] { "既定のアイコン", "기본 아이콘", "預設圖示", "默认图标" } },
            { "Delete", new[] { "削除", "삭제", "刪除", "删除" } },
            { "Delete Group", new[] { "グループを削除", "그룹 삭제", "刪除群組", "删除分组" } },
            { "Delete Object", new[] { "オブジェクトを削除", "오브젝트 삭제", "刪除物件", "删除对象" } },
            { "Divider Only", new[] { "区切り線のみ", "구분선만", "只顯示分隔線", "仅显示分隔线" } },
            { "Drag objects to bookmark them. Drag to reorder, middle-click to remove. Click a scene name to switch scenes.", new[] { "オブジェクトをドラッグしてブックマークに追加。ドラッグで並べ替え、中クリックで削除。シーン名をクリックして切り替えます。", "오브젝트를 드래그해 즐겨찾기에 추가하세요. 드래그로 순서를 바꾸고 가운데 클릭으로 제거합니다. 씬 이름을 클릭해 전환합니다.", "拖入物件即可收藏。拖曳排序，按中鍵移除。點選場景名稱即可切換場景。", "拖入对象即可收藏。拖动排序，中键取消收藏。点击场景名可切换场景。" } },
            { "Drag to reorder. The first matching style wins.", new[] { "ドラッグで並び替えます。最初に一致したスタイルが適用されます。", "드래그하여 정렬합니다. 처음 일치한 스타일을 적용합니다.", "拖曳調整順序，優先套用第一個符合的樣式。", "拖动调整顺序，优先使用第一条匹配的样式。" } },
            { "Drop objects here", new[] { "ここにドロップ", "여기에 놓기", "拖入物件", "拖入对象即可收藏" } },
            { "Drop scripts here", new[] { "スクリプトをここにドロップ", "여기에 스크립트 놓기", "將指令碼拖曳至此", "将脚本拖到这里" } },
            { "Enter a prefix or expression.", new[] { "接頭辞または式を入力してください。", "접두사나 표현식을 입력하세요.", "請輸入前綴或運算式。", "请输入前缀或表达式。" } },
            { "Exclude", new[] { "除外", "제외", "排除", "排除" } },
            { "Exclude All", new[] { "すべて除外", "모두 제외", "全部排除", "全部排除" } },
            { "Excluded", new[] { "除外済み", "제외됨", "已排除", "已排除" } },
            { "Exclusions override Show All. With Show All off, only types set to Show appear.", new[] { "除外設定が優先されます。すべて表示をオフにすると「表示」の型だけが表示されます。", "제외가 우선합니다. 모두 표시를 끄면 표시로 설정한 유형만 보입니다.", "排除優先。關閉全部顯示時，只顯示設為「顯示」的類型。", "排除规则优先。关闭全部显示时，只显示设为“显示”的类型。" } },
            { "Export Palette", new[] { "パレットを書き出す", "팔레트 내보내기", "匯出調色盤", "导出调色板" } },
            { "Expression", new[] { "式", "표현식", "運算式", "表达式" } },
            { "Folder Icon", new[] { "フォルダーアイコン", "폴더 아이콘", "資料夾圖示", "文件夹图标" } },
            { "Font", new[] { "フォント", "글꼴", "字型", "字体" } },
            { "Font Size", new[] { "フォントサイズ", "글꼴 크기", "字型大小", "字号" } },
            { "Font Style", new[] { "フォントスタイル", "글꼴 스타일", "字型樣式", "字形" } },
            { "General", new[] { "一般", "일반", "一般", "常规" } },
            { "Alt + Click", new[] { "Alt + クリック", "Alt + 클릭", "Alt + 按一下", "Alt + 单击" } },
            { "Expand or Collapse", new[] { "展開／折りたたみ", "펼치기 또는 접기", "展開或收合", "展开或折叠" } },
            { "Isolate Branch", new[] { "対象の枝のみ展開", "선택한 분기만 펼치기", "單獨展開分支", "单独展开分支" } },
            { "Collapse All Branches", new[] { "すべて折りたたむ", "모두 접기", "全部收合", "全部折叠" } },
            { "Toggle Active State", new[] { "アクティブ状態を切り替え", "활성 상태 전환", "切換啟用狀態", "切换启用状态" } },
            { "Focus Object", new[] { "オブジェクトにフォーカス", "오브젝트에 초점 맞추기", "聚焦物件", "聚焦对象" } },
            { "Set Default Parent", new[] { "既定の親を設定", "기본 부모 설정", "設定預設父物件", "设置默认父对象" } },
            { "Clear Default Parent", new[] { "既定の親を解除", "기본 부모 해제", "清除預設父物件", "清除默认父对象" } },
            { "Delete with Confirmation", new[] { "確認後に削除", "확인 후 삭제", "確認後刪除", "确认后删除" } },
            { "Language", new[] { "言語", "언어", "語言", "语言" } },
            { "Restore Defaults", new[] { "既定に戻す", "기본값 복원", "恢復預設", "恢复默认" } },
            { "No settings to reset", new[] { "リセットできる設定はありません", "초기화할 설정이 없습니다", "沒有可重設的設定", "暂无可重置的设置" } },
            { "Check for Updates", new[] { "更新を確認", "업데이트 확인", "檢查更新", "检查更新" } },
            { "Checking…", new[] { "確認中…", "확인 중…", "檢查中…", "检查中…" } },
            { "Open Release", new[] { "リリースを開く", "릴리스 열기", "開啟發行頁", "打开发布页" } },
            { "No public release", new[] { "公開版なし", "공개 버전 없음", "無公開版本", "无公开版本" } },
            { "Access limited", new[] { "アクセス制限", "접근 제한", "存取受限", "访问受限" } },
            { "Check failed", new[] { "確認失敗", "확인 실패", "檢查失敗", "检查失败" } },
            { "Unknown version", new[] { "バージョン不明", "버전 알 수 없음", "版本未知", "版本未知" } },
            { "Local is newer", new[] { "ローカル版が新しい", "로컬 버전이 최신", "本機版本較新", "本地版本较新" } },
            { "Up to date", new[] { "最新版です", "최신 버전", "已是最新版", "已是最新版" } },
            { "Installed Tools", new[] { "インストール済みツール", "설치된 도구", "已安裝的工具", "已安装的工具" } },
            { "GitHub Repository", new[] { "GitHub リポジトリ", "GitHub 저장소", "GitHub 儲存庫", "GitHub 仓库" } },
            { "VRCLearn on GitHub", new[] { "GitHub の VRCLearn", "GitHub의 VRCLearn", "VRCLearn 的 GitHub 組織", "VRCLearn 的 GitHub 组织" } },
            { "Heading", new[] { "見出し", "제목", "標題", "标题" } },
            { "Heading Styles", new[] { "見出しスタイル", "제목 스타일", "標題樣式", "标题样式" } },
            { "Hide Component Type", new[] { "この種類を非表示", "컴포넌트 유형 숨기기", "隱藏元件類型", "隐藏此组件类型" } },
            { "Hide Untagged", new[] { "Untagged を非表示", "Untagged 숨기기", "隱藏 Untagged", "隐藏 Untagged" } },
            { "Hierarchy", new[] { "ヒエラルキー", "계층 구조", "階層", "层级" } },
            { "Hierarchy Lines", new[] { "階層線", "계층 구조 선", "階層連接線", "层级连接线" } },
            { "Highlight Color", new[] { "強調色", "강조 색상", "醒目顏色", "高亮颜色" } },
            { "Hold Alt to color the region", new[] { "Alt を押して範囲に色を付ける", "Alt 키로 영역에 색 지정", "按住 Alt 為階層區域著色", "按住 Alt 为层级区域着色" } },
            { "Horizontal Lines", new[] { "横線を表示", "가로선 표시", "顯示橫線", "显示横线" } },
            { "Hover Shortcuts", new[] { "カーソル下のショートカット", "마우스 오버 단축키", "懸停快捷鍵", "悬停快捷键" } },
            { "Hue", new[] { "色相", "색조", "色相", "色相" } },
            { "Icon Limit", new[] { "アイコン上限", "아이콘 제한", "圖示數量上限", "图标数量上限" } },
            { "Import Palette", new[] { "パレットを読み込む", "팔레트 가져오기", "匯入調色盤", "导入调色板" } },
            { "Include All Descendants", new[] { "孫以下も含める", "모든 하위 오브젝트 포함", "包含所有後代物件", "包括所有后代对象" } },
            { "Invalid palette", new[] { "無効なパレット", "유효하지 않은 팔레트", "調色盤格式錯誤", "调色板格式无效" } },
            { "Italic", new[] { "斜体", "기울임", "斜體", "斜体" } },
            { "Layer Above", new[] { "レイヤーを上に", "레이어 위쪽", "圖層在上", "层在上" } },
            { "Layer Color", new[] { "レイヤーの色", "레이어 색상", "圖層顏色", "层颜色" } },
            { "Layer Left", new[] { "レイヤーを左に", "레이어 왼쪽", "圖層在左", "层在左" } },
            { "Layers", new[] { "レイヤー", "레이어", "圖層", "层" } },
            { "Layers on Headings", new[] { "見出しにレイヤーを表示", "제목에 레이어 표시", "標題顯示圖層", "标题行显示层" } },
            { "Layout", new[] { "配置", "배치", "排列方式", "排列方式" } },
            { "Letter Case", new[] { "英字の表記", "대소문자", "大小寫", "大小写" } },
            { "Light Background", new[] { "ライトの背景色", "밝은 테마 배경", "淺色主題背景", "浅色主题背景" } },
            { "Light Even Rows", new[] { "ライトの偶数行", "밝은 테마 짝수 행", "淺色主題偶數列", "浅色主题偶数行" } },
            { "Light Odd Rows", new[] { "ライトの奇数行", "밝은 테마 홀수 행", "淺色主題奇數列", "浅色主题奇数行" } },
            { "Light Text", new[] { "ライトの文字色", "밝은 테마 글자", "淺色主題文字", "浅色主题文字" } },
            { "Line Color", new[] { "線の色", "선 색상", "線條顏色", "线条颜色" } },
            { "Loaded", new[] { "読み込み済み", "로드됨", "已載入", "已加载" } },
            { "Lowercase", new[] { "小文字", "소문자", "小寫", "小写" } },
            { "Match Initial State", new[] { "同じ初期状態のみ", "초기 상태가 같을 때만", "僅限相同初始狀態", "仅限相同初始状态" } },
            { "Match from the start. Captured groups form the displayed text.", new[] { "先頭から照合し、キャプチャしたグループをつなげて表示します。", "처음부터 일치하는지 확인하고 캡처한 그룹을 이어서 표시합니다.", "從開頭比對，串接擷取群組作為顯示文字。", "从名称开头匹配，按顺序拼接捕获组作为标题。" } },
            { "Matching timed out. Edit the expression to try again.", new[] { "照合がタイムアウトしました。式を編集して再試行してください。", "일치 확인 시간이 초과되었습니다. 식을 수정해 다시 시도하세요.", "比對逾時，請修改運算式後再試。", "匹配超时，请修改表达式后重试。" } },
            { "Mesh", new[] { "メッシュ", "메시", "網格", "网格" } },
            { "Middle Center", new[] { "中央", "가운데", "置中", "居中" } },
            { "Middle Left", new[] { "左中央", "왼쪽 가운데", "靠左置中", "左侧居中" } },
            { "Middle Right", new[] { "右中央", "오른쪽 가운데", "靠右置中", "右侧居中" } },
            { "Minimal Mode", new[] { "最小表示", "최소 모드", "精簡模式", "精简模式" } },
            { "Minimal mode shows details on hovered or selected rows.", new[] { "最小表示ではホバー中または選択中の行に詳細を表示します。", "최소 모드에서는 마우스를 올리거나 선택한 행의 세부 정보만 표시합니다.", "精簡模式僅在懸停或選取時顯示詳細資訊。", "精简模式仅在悬停或选中时显示组件、标签和层。" } },
            { "Missing Script", new[] { "スクリプトなし", "누락된 스크립트", "遺失腳本", "缺失脚本" } },
            { "Missing Script Warning", new[] { "スクリプト欠落警告", "스크립트 누락 경고", "遺失腳本警告", "缺失脚本提示" } },
            { "Move Down", new[] { "下に移動", "아래로 이동", "向下移動", "下移" } },
            { "Move Up", new[] { "上に移動", "위로 이동", "向上移動", "上移" } },
            { "Show Bookmark Names", new[] { "ブックマーク名を表示", "즐겨찾기 이름 표시", "顯示收藏名稱", "显示收藏名称" } },
            { "Navigation", new[] { "ナビゲーション", "탐색", "導覽", "导航" } },
            { "Network", new[] { "ネットワーク", "네트워크", "網路", "网络" } },
            { "New Style", new[] { "新規スタイル", "새 스타일", "新增樣式", "新样式" } },
            { "No components", new[] { "該当なし", "컴포넌트 없음", "沒有元件", "没有匹配的组件" } },
            { "No matching objects", new[] { "該当するオブジェクトなし", "일치하는 오브젝트 없음", "沒有相符物件", "没有匹配的对象" } },
            { "No scenes found", new[] { "シーンが見つかりません", "씬을 찾을 수 없습니다", "找不到場景", "未找到场景" } },
            { "Normal", new[] { "標準", "보통", "一般", "常规" } },
            { "Object Bookmarks", new[] { "オブジェクトのブックマーク", "오브젝트 북마크", "物件收藏", "对象收藏" } },
            { "Object Decorations", new[] { "オブジェクトの装飾", "오브젝트 꾸미기", "物件裝飾", "对象装饰" } },
            { "Object Details", new[] { "オブジェクトの詳細", "오브젝트 세부 정보", "物件詳細資料", "对象详情" } },
            { "Object Icon", new[] { "オブジェクトアイコン", "오브젝트 아이콘", "物件圖示", "对象图标" } },
            { "Object unavailable", new[] { "シーンが閉じているかオブジェクトがありません", "씬이 닫혔거나 오브젝트가 없습니다", "場景未開啟或物件不存在", "场景未打开或对象不存在" } },
            { "Original", new[] { "そのまま", "원래대로", "維持原樣", "保持原样" } },
            { "Palette", new[] { "パレット", "팔레트", "調色盤", "调色板" } },
            { "Physics", new[] { "物理", "물리", "物理", "物理" } },
            { "Pin", new[] { "固定", "고정", "釘選", "固定" } },
            { "Prefix", new[] { "接頭辞", "접두사", "前綴", "前缀" } },
            { "Regular Expression", new[] { "正規表現", "정규식", "正規表示式", "正则表达式" } },
            { "Remove", new[] { "削除", "제거", "移除", "移除" } },
            { "Add Bookmark", new[] { "ブックマークを追加", "즐겨찾기 추가", "新增收藏", "添加收藏" } },
            { "Move Bookmark", new[] { "ブックマークを移動", "즐겨찾기 이동", "移動收藏", "移动收藏" } },
            { "Move to Front", new[] { "先頭に移動", "맨 앞으로 이동", "移至最前", "移到最前" } },
            { "Remove Bookmark", new[] { "ブックマークから削除", "즐겨찾기에서 제거", "移除收藏", "取消收藏" } },
            { "Remove Scene Bookmark", new[] { "シーンのブックマークを解除", "씬 즐겨찾기 해제", "取消收藏場景", "取消收藏场景" } },
            { "Remove from Group", new[] { "グループから削除", "그룹에서 제거", "從群組移除", "从分组移除" } },
            { "Remove from Palette", new[] { "パレットから削除", "팔레트에서 제거", "從面板移除", "从面板移除" } },
            { "Remove this swatch from the shared palette? Existing colors will be kept.", new[] { "共有パレットからこの色を削除しますか？適用済みの色は保持されます。", "공유 팔레트에서 이 색상을 제거할까요? 적용된 색상은 유지됩니다.", "要從共用調色盤移除此色塊嗎？已套用的顏色會保留。", "要从共享调色板移除此色块吗？已应用的颜色会保留。" } },
            { "Require Space After Prefix", new[] { "接頭辞の後に空白が必要", "접두사 뒤에 공백 필요", "前綴後需要空格", "前缀后需要空格" } },
            { "Reset All", new[] { "すべて既定", "모두 초기화", "全部重設", "全部重置" } },
            { "Restore", new[] { "元に戻す", "복원", "恢復", "恢复" } },
            { "Restore Default Settings", new[] { "既定の設定に戻す", "기본 설정 복원", "恢復預設設定", "恢复默认设置" } },
            { "Restore the default settings for {0}? Your data, language and other tools’ settings will be kept.", new[] { "{0} の設定を既定に戻しますか？データ、言語、他のツールの設定は保持されます。", "{0} 설정을 기본값으로 복원할까요? 데이터, 언어 및 다른 도구의 설정은 유지됩니다.", "要恢復 {0} 的預設設定嗎？將保留個人資料、語言和其他工具的設定。", "要恢复 {0} 的默认设置吗？将保留个人数据、语言和其他工具的设置。" } },
            { "Reveal Object", new[] { "オブジェクトを表示", "오브젝트 표시", "定位物件", "定位对象" } },
            { "Row Color", new[] { "行の色", "행 색상", "列色彩", "行颜色" } },
            { "Same Depth", new[] { "同じ階層", "같은 깊이", "同層", "同层" } },
            { "Same or Deeper", new[] { "同じか深い階層", "같거나 더 깊게", "同層或更深", "同层或更深" } },
            { "Same or Shallower", new[] { "同じか浅い階層", "같거나 더 얕게", "同層或更淺", "同层或更浅" } },
            { "Saturation", new[] { "彩度", "채도", "飽和度", "饱和度" } },
            { "Scene Highlight", new[] { "シーンの強調表示", "씬 강조", "醒目顯示場景", "场景高亮" } },
            { "Scene Selector", new[] { "シーン選択", "씬 선택기", "場景選擇器", "场景选择器" } },
            { "Scripts", new[] { "スクリプト", "스크립트", "指令碼", "脚本" } },
            { "Search Hierarchy", new[] { "ヒエラルキーを検索", "계층 검색", "搜尋階層", "搜索层级" } },
            { "Selection Only", new[] { "選択中のみ", "선택 항목만", "僅限選取項目", "仅限选中对象" } },
            { "Settings", new[] { "設定", "설정", "設定", "设置" } },
            { "Shift-click a selected object to toggle the selection. Selection Only limits swipes when multiple objects are selected.", new[] { "選択中のオブジェクトを Shift クリックすると一括で切り替えます。選択範囲の制限は複数選択時のみ有効です。", "선택한 오브젝트를 Shift 클릭하면 선택 항목을 함께 전환합니다. 여러 항목을 선택한 경우에만 스와이프를 선택 영역으로 제한합니다.", "按住 Shift 點擊已選取的物件可一起切換。僅在多選時限制滑動範圍。", "按住 Shift 单击已选对象可批量切换。仅在多选时限制拖动范围。" } },
            { "Shortcuts", new[] { "ショートカット", "단축키", "快捷鍵", "快捷键" } },
            { "Show", new[] { "表示", "표시", "顯示", "显示" } },
            { "Show All", new[] { "すべて表示", "모두 표시", "全部顯示", "全部显示" } },
            { "Show All Scripts", new[] { "すべてのスクリプトを表示", "모든 스크립트 표시", "顯示所有指令碼", "显示所有脚本" } },
            { "Show All Unity Components", new[] { "すべての Unity コンポーネント", "모든 Unity 컴포넌트 표시", "顯示所有 Unity 元件", "显示所有 Unity 组件" } },
            { "Show Component Icons", new[] { "コンポーネントアイコンを表示", "컴포넌트 아이콘 표시", "顯示元件圖示", "显示组件图标" } },
            { "Hide Transform", new[] { "Transform を非表示", "Transform 숨기기", "隱藏 Transform", "隐藏 Transform" } },
            { "Solid Color", new[] { "単色", "단색", "單色", "固定颜色" } },
            { "Merge Same Components", new[] { "同じ型のコンポーネントをまとめる", "같은 유형의 컴포넌트 묶기", "合併相同元件", "合并相同组件" } },
            { "Star", new[] { "星", "별", "星形", "五角星" } },
            { "Style Name", new[] { "スタイル名", "스타일 이름", "樣式名稱", "样式名称" } },
            { "Subheading", new[] { "小見出し", "부제목", "副標題", "副标题" } },
            { "Swipe Depth", new[] { "ドラッグ対象の階層", "드래그 깊이", "拖曳層級", "拖动层级" } },
            { "Swipe to Toggle", new[] { "ドラッグで切替", "드래그로 전환", "拖曳切換", "拖动批量切换" } },
            { "Switch Scene", new[] { "シーンを切り替え", "씬 전환", "切換場景", "切换场景" } },
            { "Tag Above", new[] { "タグを上に", "태그 위쪽", "標籤在上", "标签在上" } },
            { "Tag Color", new[] { "タグの色", "태그 색상", "標籤顏色", "标签颜色" } },
            { "Tag Left", new[] { "タグを左に", "태그 왼쪽", "標籤在左", "标签在左" } },
            { "Tags", new[] { "タグ", "태그", "標籤", "标签" } },
            { "Tags on Headings", new[] { "見出しにタグを表示", "제목에 태그 표시", "標題顯示標籤", "标题行显示标签" } },
            { "Thickness", new[] { "太さ", "두께", "粗細", "粗细" } },
            { "Toggle Component", new[] { "コンポーネントの有効と無効を切り替え", "컴포넌트 켜기 및 끄기", "切換元件啟用狀態", "切换组件启用状态" } },
            { "Top Center", new[] { "中央上", "가운데 위", "上方置中", "顶部居中" } },
            { "Top Left", new[] { "左上", "왼쪽 위", "左上", "左上" } },
            { "Top Right", new[] { "右上", "오른쪽 위", "右上", "右上" } },
            { "Unpin", new[] { "固定解除", "고정 해제", "取消釘選", "取消固定" } },
            { "Untitled", new[] { "無題", "제목 없음", "未命名", "未命名" } },
            { "Uppercase", new[] { "大文字", "대문자", "大寫", "大写" } },
            { "Show Only on Hover", new[] { "ホバー時のみ表示", "마우스를 올릴 때만 표시", "僅懸停時顯示", "仅悬停时显示" } },
            { "Use Dots", new[] { "ドットで表示", "점으로 표시", "使用圓點", "使用圆点" } },
            { "Use a capture group for the heading text.", new[] { "見出しの文字をキャプチャグループで指定してください。", "제목 텍스트에 캡처 그룹을 사용하세요.", "請使用擷取群組指定標題文字。", "请用捕获组指定标题文字。" } },
            { "Visual", new[] { "外観", "모양", "外觀", "外观" } },
            { "Zero means unlimited. Alt-click to inspect, right-click for the component menu, Shift-right-click to hide a type.", new[] { "0 で無制限。Alt クリックで詳細、右クリックでメニュー、Shift 右クリックで種類を非表示にします。", "0은 제한 없음입니다. Alt 클릭으로 검사하고 오른쪽 클릭으로 메뉴를 열며 Shift 오른쪽 클릭으로 유형을 숨깁니다.", "0 表示不限數量。Alt 點擊檢視，右鍵開啟元件選單，Shift 右鍵隱藏類型。", "填 0 不限数量。Alt 单击检查组件，右键打开组件菜单，Shift 右键隐藏类型。" } },
        };

        private static readonly Dictionary<string, GUIContent> Contents = new Dictionary<string, GUIContent>();
        private static readonly Dictionary<string, GUIContent[]> EnumContents = new Dictionary<string, GUIContent[]>();
        private static SettingsLanguage language = SettingsLanguage.Auto;
        private static SettingsLanguage automaticLanguage = SettingsLanguage.English;

        static SettingsLocalization()
        {
            // DockArea can deserialize GUIContent owners before Unity permits native
            // preference and system-language queries. Static lookups stay managed-only.
            EditorApplication.update += InitializeLanguage;
        }

        private static void InitializeLanguage()
        {
            EditorApplication.update -= InitializeLanguage;
            automaticLanguage = AutomaticLanguage();
            // Share changes inside this editor without requiring another Decorator assembly.
            var domain = AppDomain.CurrentDomain;
            var listeners = domain.GetData(LanguageListeners) as Action;
            domain.SetData(LanguageListeners, listeners + ApplyLanguage);
            ApplyLanguage();
        }

        private static void ApplyLanguage()
        {
            language = LoadLanguage();
            // Auto may still be Auto while its resolved language changed from the
            // safe English fallback. Refresh existing GUIContent references as well.
            RefreshContents();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }

        private static void RefreshContents()
        {
            foreach (KeyValuePair<string, GUIContent> entry in Contents)
            {
                int separator = entry.Key.IndexOf('\0');
                entry.Value.text = Text(entry.Key.Substring(0, separator));
                entry.Value.tooltip = Text(entry.Key.Substring(separator + 1));
            }
            LanguageChanged?.Invoke();
        }

        internal static event Action LanguageChanged;

        private static SettingsLanguage LoadLanguage()
        {
            int index = Array.IndexOf(LanguageCodes, EditorPrefs.GetString(PreferenceKey, "auto"));
            return index < 0 ? SettingsLanguage.English : (SettingsLanguage)index;
        }

        private static SettingsLanguage AutomaticLanguage()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Japanese:
                    return SettingsLanguage.Japanese;
                case SystemLanguage.Korean:
                    return SettingsLanguage.Korean;
                case SystemLanguage.ChineseTraditional:
                    return SettingsLanguage.TraditionalChinese;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                    return SettingsLanguage.SimplifiedChinese;
                default:
                    return SettingsLanguage.English;
            }
        }

        internal static SettingsLanguage Language
        {
            get => language;
            set
            {
                if ((int)value < 0 || (int)value >= LanguageCodes.Length || language == value)
                    return;

                EditorPrefs.SetString(PreferenceKey, LanguageCodes[(int)value]);
                (AppDomain.CurrentDomain.GetData(LanguageListeners) as Action)?.Invoke();
            }
        }

        internal static string Text(string source)
        {
            SettingsLanguage resolvedLanguage = language == SettingsLanguage.Auto ? automaticLanguage : language;
            if (string.IsNullOrEmpty(source) || resolvedLanguage == SettingsLanguage.English)
                return source;

            return Translations.TryGetValue(source, out string[] translations) ? translations[(int)resolvedLanguage - (int)SettingsLanguage.Japanese] : source;
        }

        internal static GUIContent Content(string text, string tooltip = null)
        {
            string key = text + "\0" + tooltip;
            if (!Contents.TryGetValue(key, out GUIContent content))
            {
                content = new GUIContent(Text(text), Text(tooltip));
                Contents.Add(key, content);
            }
            return content;
        }

        internal static GUIContent Icon(string icon, string tooltip)
        {
            GUIContent content = Content(string.Empty, tooltip);
            content.image = EditorGUIUtility.IconContent(icon).image;
            return content;
        }

        internal static GUIContent[] EnumLabels(string[] names)
        {
            string key = string.Join("\0", names);
            if (!EnumContents.TryGetValue(key, out GUIContent[] labels))
            {
                labels = new GUIContent[names.Length];
                for (int i = 0; i < names.Length; i++)
                    labels[i] = Content(names[i]);
                EnumContents.Add(key, labels);
            }
            return labels;
        }
    }
}
