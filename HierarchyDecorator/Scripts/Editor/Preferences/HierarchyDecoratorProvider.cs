using System.IO;
using UnityEditor;

namespace HierarchyDecorator.Editor
{
    // Register the Settings for the HiearchyDecorator
    public static class HierarchyDecoratorProvider
    {
        // Unity can derive the parent priority from any child. Keep each plugin in its own range.
        // UnityDecorator: Hierarchy 10-29, Inspector 30-49, Project 50-69, Animation 70-89.
        private const int MenuPriority = 10;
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

        [MenuItem (MenuRoot + "Settings", false, MenuPriority)]
        private static void OpenSettings()
        {
            SettingsService.OpenUserPreferences (Path);
        }

        [MenuItem (RestoreDefaultsMenu, false, MenuPriority + 18)]
        internal static void RestoreDefaults()
        {
            if (EditorUtility.DisplayDialog(SettingsLocalization.Text("Restore Default Settings"),
                SettingsLocalization.Text("Restore the default Hierarchy settings?"),
                SettingsLocalization.Text("Restore"), SettingsLocalization.Text("Cancel")))
            {
                HierarchyDecorator.RestoreDefaults();
            }
        }

        [MenuItem (RestoreDefaultsMenu, true, MenuPriority + 18)]
        private static bool ValidateRestoreDefaults() => !UpstreamMigration.IsRunning;

        [MenuItem (AutoMenu, false, MenuPriority + 1)]
        private static void SelectAuto() => SelectLanguage (SettingsLanguage.Auto);

        [MenuItem (EnglishMenu, false, MenuPriority + 2)]
        private static void SelectEnglish() => SelectLanguage (SettingsLanguage.English);

        [MenuItem (JapaneseMenu, false, MenuPriority + 3)]
        private static void SelectJapanese() => SelectLanguage (SettingsLanguage.Japanese);

        [MenuItem (KoreanMenu, false, MenuPriority + 4)]
        private static void SelectKorean() => SelectLanguage (SettingsLanguage.Korean);

        [MenuItem (TraditionalChineseMenu, false, MenuPriority + 5)]
        private static void SelectTraditionalChinese() => SelectLanguage (SettingsLanguage.TraditionalChinese);

        [MenuItem (SimplifiedChineseMenu, false, MenuPriority + 6)]
        private static void SelectSimplifiedChinese() => SelectLanguage (SettingsLanguage.SimplifiedChinese);

        [MenuItem (AutoMenu, true, MenuPriority + 1)]
        private static bool ValidateAuto() => ValidateLanguage (AutoMenu, SettingsLanguage.Auto);

        [MenuItem (EnglishMenu, true, MenuPriority + 2)]
        private static bool ValidateEnglish() => ValidateLanguage (EnglishMenu, SettingsLanguage.English);

        [MenuItem (JapaneseMenu, true, MenuPriority + 3)]
        private static bool ValidateJapanese() => ValidateLanguage (JapaneseMenu, SettingsLanguage.Japanese);

        [MenuItem (KoreanMenu, true, MenuPriority + 4)]
        private static bool ValidateKorean() => ValidateLanguage (KoreanMenu, SettingsLanguage.Korean);

        [MenuItem (TraditionalChineseMenu, true, MenuPriority + 5)]
        private static bool ValidateTraditionalChinese() => ValidateLanguage (TraditionalChineseMenu, SettingsLanguage.TraditionalChinese);

        [MenuItem (SimplifiedChineseMenu, true, MenuPriority + 6)]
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
