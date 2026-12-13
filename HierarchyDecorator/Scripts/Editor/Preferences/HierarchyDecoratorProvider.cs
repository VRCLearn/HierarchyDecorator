using System.IO;
using UnityEditor;

namespace HierarchyDecorator.Editor
{
    // Register the Settings for the HiearchyDecorator
    public static class HierarchyDecoratorProvider
    {
        private const string MenuRoot = "Tools/UnityDecorator/HierarchyDecorator/";
        private const string LanguageMenu = MenuRoot + "Language/";
        private const string AutoMenu = LanguageMenu + "Auto";
        private const string EnglishMenu = LanguageMenu + "English";
        private const string JapaneseMenu = LanguageMenu + "日本語";
        private const string KoreanMenu = LanguageMenu + "한국어";
        private const string TraditionalChineseMenu = LanguageMenu + "繁體中文";
        private const string SimplifiedChineseMenu = LanguageMenu + "简体中文";
        private const string RestoreDefaultsMenu = MenuRoot + "Restore Default Settings…";

        private static string Path => Constants.Paths.SETTINGS_PATH;

        public static SettingsProvider[] tabs =
        {
            new SettingsPreferences (Path, SettingsScope.User),
        };

        [MenuItem (MenuRoot + "Settings")]
        private static void OpenSettings()
        {
            SettingsService.OpenUserPreferences (Path);
        }

        [MenuItem (RestoreDefaultsMenu)]
        internal static void RestoreDefaults()
        {
            if (EditorUtility.DisplayDialog(SettingsLocalization.Text("Restore Default Settings"),
                SettingsLocalization.Text("Restore the default Hierarchy settings?"),
                SettingsLocalization.Text("Restore"), SettingsLocalization.Text("Cancel")))
            {
                HierarchyDecorator.RestoreDefaults();
            }
        }

        [MenuItem (RestoreDefaultsMenu, true)]
        private static bool ValidateRestoreDefaults() => !UpstreamMigration.IsRunning;

        [MenuItem (AutoMenu)]
        private static void SelectAuto() => SelectLanguage (SettingsLanguage.Auto);

        [MenuItem (EnglishMenu)]
        private static void SelectEnglish() => SelectLanguage (SettingsLanguage.English);

        [MenuItem (JapaneseMenu)]
        private static void SelectJapanese() => SelectLanguage (SettingsLanguage.Japanese);

        [MenuItem (KoreanMenu)]
        private static void SelectKorean() => SelectLanguage (SettingsLanguage.Korean);

        [MenuItem (TraditionalChineseMenu)]
        private static void SelectTraditionalChinese() => SelectLanguage (SettingsLanguage.TraditionalChinese);

        [MenuItem (SimplifiedChineseMenu)]
        private static void SelectSimplifiedChinese() => SelectLanguage (SettingsLanguage.SimplifiedChinese);

        [MenuItem (AutoMenu, true)]
        private static bool ValidateAuto() => ValidateLanguage (AutoMenu, SettingsLanguage.Auto);

        [MenuItem (EnglishMenu, true)]
        private static bool ValidateEnglish() => ValidateLanguage (EnglishMenu, SettingsLanguage.English);

        [MenuItem (JapaneseMenu, true)]
        private static bool ValidateJapanese() => ValidateLanguage (JapaneseMenu, SettingsLanguage.Japanese);

        [MenuItem (KoreanMenu, true)]
        private static bool ValidateKorean() => ValidateLanguage (KoreanMenu, SettingsLanguage.Korean);

        [MenuItem (TraditionalChineseMenu, true)]
        private static bool ValidateTraditionalChinese() => ValidateLanguage (TraditionalChineseMenu, SettingsLanguage.TraditionalChinese);

        [MenuItem (SimplifiedChineseMenu, true)]
        private static bool ValidateSimplifiedChinese() => ValidateLanguage (SimplifiedChineseMenu, SettingsLanguage.SimplifiedChinese);

        private static void SelectLanguage(SettingsLanguage language)
        {
            SettingsLocalization.Language = language;
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews ();
        }

        private static bool ValidateLanguage(string menuPath, SettingsLanguage language)
        {
            Menu.SetChecked (menuPath, SettingsLocalization.Language == language);
            return true;
        }

        [SettingsProviderGroup]
        public static SettingsProvider[] Load()
        {
            return tabs;
        }
    }

}
