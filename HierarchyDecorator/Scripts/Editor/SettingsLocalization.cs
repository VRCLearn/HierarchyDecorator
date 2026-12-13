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
        private const string PreferenceKey = "com.vrclearn.hierarchydecorator.language";
        private static readonly string[] LanguageCodes = { "auto", "en", "ja", "ko", "zh-Hant", "zh-Hans" };
        internal static readonly string[] LanguageNames = { "Auto", "English", "日本語", "한국어", "繁體中文", "简体中文" };

        private static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
        {
            { "A active · F focus · D default parent · Shift+D clear · E expand · Shift+E isolate · Ctrl/Cmd+Shift+E collapse all", new[] { "A 有効化切替 · F 注視 · D 既定の親 · Shift+D 解除 · E 展開 · Shift+E 単独展開 · Ctrl/Cmd+Shift+E すべて折りたたむ", "A 활성화 · F 초점 · D 기본 부모 · Shift+D 해제 · E 펼치기 · Shift+E 단독 펼치기 · Ctrl/Cmd+Shift+E 모두 접기", "A 啟用 · F 聚焦 · D 預設父物件 · Shift+D 清除 · E 展開 · Shift+E 單獨展開 · Ctrl/Cmd+Shift+E 全部收合", "A 切换启用 · F 聚焦 · D 默认父对象 · Shift+D 清除 · E 展开 · Shift+E 单独展开 · Ctrl/Cmd+Shift+E 全部折叠" } },
            { "Active State", new[] { "有効状態", "활성 상태", "啟用狀態", "启用状态" } },
            { "Active Toggles", new[] { "有効化スイッチ", "활성 토글", "啟用開關", "启用开关" } },
            { "Add Color…", new[] { "色を追加…", "색 추가…", "新增色彩…", "添加颜色…" } },
            { "All", new[] { "すべて", "모두", "全部", "全部" } },
            { "Alt-click a row for styles. Hold Alt when choosing a color to include children.", new[] { "Alt クリックで装飾し、Alt を押しながら色を選ぶと子にも適用します。", "Alt 클릭으로 꾸미고 색상 선택 시 Alt를 누르면 자식까지 적용됩니다.", "Alt 點擊開啟樣式，選色時按住 Alt 套用至子物件。", "Alt 单击行打开装饰面板，选色时按住 Alt 可为整个分支着色。" } },
            { "Alt-click to inspect. Right-click to hide a type. Zero means no limit.", new[] { "Alt クリックで確認、右クリックで種類を非表示。0 は無制限。", "Alt 클릭으로 검사하고 오른쪽 클릭으로 유형을 숨깁니다. 0은 제한 없음입니다.", "Alt 點擊檢視，右鍵隱藏類型。0 表示無限制。", "Alt 单击检查组件，右键隐藏类型。0 表示不限制数量。" } },
            { "Alternating Rows", new[] { "行の交互背景", "행 배경 번갈아 표시", "交錯列背景", "交替行背景" } },
            { "Ancestor Lines", new[] { "上位階層の線", "상위 계층 선", "上層引導線", "上层引导线" } },
            { "Apply Layer to Children", new[] { "子にもレイヤーを適用", "자식에 레이어 적용", "套用圖層至子物件", "将层应用到子对象" } },
            { "Bookmark Scene", new[] { "シーンをブックマーク", "씬 즐겨찾기", "收藏場景", "收藏场景" } },
            { "Cancel", new[] { "キャンセル", "취소", "取消", "取消" } },
            { "Choose Project Icon…", new[] { "プロジェクトのアイコンを選択…", "프로젝트 아이콘 선택…", "選擇專案圖示…", "选择项目图标…" } },
            { "Clear Color", new[] { "色をクリア", "색상 지우기", "清除色彩", "清除颜色" } },
            { "Click to Toggle", new[] { "クリックで切替", "클릭으로 전환", "點擊切換狀態", "单击切换启用状态" } },
            { "Collapse Button", new[] { "折りたたみボタン", "접기 버튼", "收合按鈕", "折叠按钮" } },
            { "Collapse all. Shift-click to isolate the selected branch.", new[] { "すべて折りたたむ。Shift クリックで選択した枝のみ展開。", "모두 접기. Shift 클릭으로 선택한 가지 펼치기.", "全部收合。Shift 點擊單獨展開選取分支。", "全部折叠。Shift 单击可单独展开选中分支。" } },
            { "Coloring the hierarchy region", new[] { "範囲に色を付ける", "계층 영역에 색 지정", "為階層區域著色", "为层级区域着色" } },
            { "Colors and Icons", new[] { "色とアイコン", "색상 및 아이콘", "顏色與圖示", "颜色与图标" } },
            { "Component Icons", new[] { "コンポーネントアイコン", "컴포넌트 아이콘", "元件圖示", "组件图标" } },
            { "Components", new[] { "コンポーネント", "컴포넌트", "元件", "组件" } },
            { "Current", new[] { "現在", "현재", "目前", "当前" } },
            { "Dashed", new[] { "破線", "파선", "虛線", "虚线" } },
            { "Decorate Object", new[] { "オブジェクトの装飾", "오브젝트 꾸미기", "裝飾物件", "装饰对象" } },
            { "Default Icon", new[] { "既定のアイコン", "기본 아이콘", "預設圖示", "默认图标" } },
            { "Delete", new[] { "削除", "삭제", "刪除", "删除" } },
            { "Delete Object", new[] { "オブジェクトを削除", "오브젝트 삭제", "刪除物件", "删除对象" } },
            { "Direct Branches", new[] { "親子の接続線", "부모와 자식 연결선", "父子連線", "父子连线" } },
            { "Divider", new[] { "区切り", "구분선", "分隔線", "分隔线" } },
            { "Dotted", new[] { "点線", "점선", "點線", "点线" } },
            { "Drag objects onto the toolbar. Click a scene name to switch scenes.", new[] { "オブジェクトをツールバーにドラッグして登録。シーン名をクリックして切り替えます。", "오브젝트를 도구 모음에 끌어 놓고 씬 이름을 클릭해 전환하세요.", "拖曳物件至工具列收藏。點擊場景名稱切換場景。", "拖动对象到工具栏即可收藏。单击场景名称切换场景。" } },
            { "Drop objects here", new[] { "ここにドロップ", "여기에 놓기", "拖入物件", "拖入对象即可收藏" } },
            { "Export Palette", new[] { "パレットを書き出す", "팔레트 내보내기", "匯出調色盤", "导出调色板" } },
            { "Folder", new[] { "フォルダー", "폴더", "資料夾", "文件夹" } },
            { "Folder Icon", new[] { "フォルダーアイコン", "폴더 아이콘", "資料夾圖示", "文件夹图标" } },
            { "General", new[] { "一般", "일반", "一般", "常规" } },
            { "GitHub Repository", new[] { "GitHub リポジトリ", "GitHub 저장소", "GitHub 儲存庫", "GitHub 仓库" } },
            { "Heading Color", new[] { "見出しの色", "제목 색상", "標題顏色", "标题颜色" } },
            { "Heading Prefix", new[] { "接頭辞で見出しを表示", "제목 접두사 사용", "以字首辨識標題", "按前缀识别标题" } },
            { "Hidden Types", new[] { "非表示の種類", "숨긴 유형", "已隱藏類型", "隐藏的类型" } },
            { "Hide Component Type", new[] { "この種類を非表示", "컴포넌트 유형 숨기기", "隱藏元件類型", "隐藏此组件类型" } },
            { "Hierarchy", new[] { "ヒエラルキー", "계층 구조", "階層", "层级" } },
            { "Hierarchy Lines", new[] { "階層線", "계층 구조 선", "階層連接線", "层级连接线" } },
            { "Hold Alt to color the region", new[] { "Alt を押して範囲に色を付ける", "Alt 키로 영역에 색 지정", "按住 Alt 為階層區域著色", "按住 Alt 为层级区域着色" } },
            { "Horizontal Lines", new[] { "横線を表示", "가로선 표시", "顯示橫線", "显示横线" } },
            { "Hover Shortcuts", new[] { "カーソル下のショートカット", "마우스 오버 단축키", "懸停快捷鍵", "悬停快捷键" } },
            { "Icon Limit", new[] { "アイコン上限", "아이콘 제한", "圖示數量上限", "图标数量上限" } },
            { "Import Palette", new[] { "パレットを読み込む", "팔레트 가져오기", "匯入調色盤", "导入调色板" } },
            { "Invalid palette", new[] { "無効なパレット", "유효하지 않은 팔레트", "調色盤格式錯誤", "调色板格式无效" } },
            { "Layers", new[] { "レイヤー", "레이어", "圖層", "层" } },
            { "Line Color", new[] { "線の色", "선 색상", "線條顏色", "线条颜色" } },
            { "Loaded", new[] { "読み込み済み", "로드됨", "已載入", "已加载" } },
            { "Match Initial State", new[] { "同じ初期状態のみ", "초기 상태가 같을 때만", "僅限相同初始狀態", "仅限相同初始状态" } },
            { "Mesh", new[] { "メッシュ", "메시", "網格", "网格" } },
            { "Minimal Mode", new[] { "最小表示", "최소 모드", "精簡模式", "精简模式" } },
            { "Minimal mode shows details on hovered or selected rows.", new[] { "最小表示ではホバー中または選択中の行に詳細を表示します。", "최소 모드에서는 마우스를 올리거나 선택한 행의 세부 정보만 표시합니다.", "精簡模式僅在懸停或選取時顯示詳細資訊。", "精简模式仅在悬停或选中时显示组件、标签和层。" } },
            { "Missing Script", new[] { "スクリプトなし", "누락된 스크립트", "遺失腳本", "缺失脚本" } },
            { "Missing Script Warning", new[] { "スクリプト欠落警告", "스크립트 누락 경고", "遺失腳本警告", "缺失脚本提示" } },
            { "Navigation", new[] { "ナビゲーション", "탐색", "導覽", "导航" } },
            { "No matching objects", new[] { "該当するオブジェクトなし", "일치하는 오브젝트 없음", "沒有相符物件", "没有匹配的对象" } },
            { "No scenes found", new[] { "シーンが見つかりません", "씬을 찾을 수 없습니다", "找不到場景", "未找到场景" } },
            { "Object", new[] { "通常", "일반", "一般", "普通" } },
            { "Object Bookmarks", new[] { "オブジェクトのブックマーク", "오브젝트 북마크", "物件收藏", "对象收藏" } },
            { "Object Decorations", new[] { "オブジェクトの装飾", "오브젝트 꾸미기", "物件裝飾", "对象装饰" } },
            { "Object Details", new[] { "オブジェクトの詳細", "오브젝트 세부 정보", "物件詳細資料", "对象详情" } },
            { "Object Icon", new[] { "オブジェクトアイコン", "오브젝트 아이콘", "物件圖示", "对象图标" } },
            { "Object unavailable", new[] { "シーンが閉じているかオブジェクトがありません", "씬이 닫혔거나 오브젝트가 없습니다", "場景未開啟或物件不存在", "场景未打开或对象不存在" } },
            { "Palette", new[] { "パレット", "팔레트", "調色盤", "调色板" } },
            { "Prefix", new[] { "接頭辞", "접두사", "前綴", "前缀" } },
            { "Remove", new[] { "削除", "제거", "移除", "移除" } },
            { "Remove Bookmark", new[] { "ブックマークを削除", "북마크 삭제", "移除書籤", "取消收藏" } },
            { "Remove Scene Bookmark", new[] { "シーンのブックマークを解除", "씬 즐겨찾기 해제", "取消收藏場景", "取消收藏场景" } },
            { "Remove from Palette", new[] { "パレットから削除", "팔레트에서 제거", "從面板移除", "从面板移除" } },
            { "Remove this color and clear all row and region colors that use it in this project?", new[] { "この色を削除し、このプロジェクトで使用されているすべての行と範囲の色をクリアしますか？", "이 색을 제거하고 프로젝트에서 이 색을 쓰는 모든 행 및 영역 색을 지울까요?", "要移除此色彩，並清除專案中所有使用它的列與區域著色嗎？", "要移除此颜色，并清除项目中所有使用它的行色和区域着色吗？" } },
            { "Restore", new[] { "元に戻す", "복원", "恢復", "恢复" } },
            { "Restore Default Settings", new[] { "既定の設定に戻す", "기본 설정 복원", "恢復預設設定", "恢复默认设置" } },
            { "Restore the default Hierarchy settings?", new[] { "ヒエラルキーの設定を初期値に戻しますか？", "계층 설정을 기본값으로 복원할까요?", "恢復預設階層設定？", "恢复默认层级设置？" } },
            { "Reveal Object", new[] { "オブジェクトを表示", "오브젝트 표시", "定位物件", "定位对象" } },
            { "Row Color", new[] { "行の色", "행 색상", "列色彩", "行颜色" } },
            { "Row Style", new[] { "行のスタイル", "행 스타일", "列樣式", "行样式" } },
            { "Same Depth", new[] { "同じ階層", "같은 깊이", "同層", "同层" } },
            { "Same or Deeper", new[] { "同じか深い階層", "같거나 더 깊게", "同層或更深", "同层或更深" } },
            { "Same or Shallower", new[] { "同じか浅い階層", "같거나 더 얕게", "同層或更淺", "同层或更浅" } },
            { "Scene Selector", new[] { "シーン選択", "씬 선택기", "場景選擇器", "场景选择器" } },
            { "Search Hierarchy", new[] { "ヒエラルキーを検索", "계층 검색", "搜尋階層", "搜索层级" } },
            { "Selection Only", new[] { "選択中のみ", "선택 항목만", "僅限選取項目", "仅限选中对象" } },
            { "Settings", new[] { "設定", "설정", "設定", "设置" } },
            { "Shortcuts", new[] { "ショートカット", "단축키", "快捷鍵", "快捷键" } },
            { "Show", new[] { "表示", "표시", "顯示", "显示" } },
            { "Show Component Icons", new[] { "コンポーネントアイコンを表示", "컴포넌트 아이콘 표시", "顯示元件圖示", "显示组件图标" } },
            { "Show Transform", new[] { "Transform を表示", "Transform 표시", "顯示 Transform", "显示 Transform" } },
            { "Solid", new[] { "実線", "실선", "實線", "实线" } },
            { "Stack by Type", new[] { "種類別にまとめる", "유형별로 묶기", "依類型堆疊", "按类型堆叠" } },
            { "Star", new[] { "星", "별", "星形", "五角星" } },
            { "Swipe Depth", new[] { "ドラッグ対象の階層", "드래그 깊이", "拖曳層級", "拖动层级" } },
            { "Swipe to Toggle", new[] { "ドラッグで切替", "드래그로 전환", "拖曳切換", "拖动批量切换" } },
            { "Tags", new[] { "タグ", "태그", "標籤", "标签" } },
            { "Toggle Component", new[] { "コンポーネントを切替", "컴포넌트 전환", "切換元件", "切换组件" } },
            { "Use Dots", new[] { "ドットで表示", "점으로 표시", "使用圓點", "使用圆点" } },
            { "Visual", new[] { "外観", "모양", "外觀", "外观" } },
            { "X to Delete with Confirmation", new[] { "X で確認後に削除", "X로 확인 후 삭제", "X 確認後刪除", "按 X 确认后删除" } },
        };

        private static readonly Dictionary<string, GUIContent> Contents = new Dictionary<string, GUIContent>();
        private static readonly Dictionary<string, GUIContent[]> EnumContents = new Dictionary<string, GUIContent[]>();
        private static SettingsLanguage language = SettingsLanguage.Auto;
        private static SettingsLanguage automaticLanguage = SettingsLanguage.English;

        static SettingsLocalization()
        {
            // DockArea can deserialize GUIContent owners before Unity permits native
            // preference and system-language queries. Static lookups stay managed-only.
            EditorApplication.delayCall += InitializeLanguage;
        }

        private static void InitializeLanguage()
        {
            automaticLanguage = AutomaticLanguage();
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

                language = value;
                EditorPrefs.SetString(PreferenceKey, LanguageCodes[(int)value]);

                RefreshContents();
                UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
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
