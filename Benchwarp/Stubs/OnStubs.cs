namespace On
{
    public static class GameManager
    {
        public delegate void orig_SaveGame_Action1(global::GameManager self, System.Action<bool> callback);
        public delegate void hook_SaveGame_Action1(orig_SaveGame_Action1 orig, global::GameManager self, System.Action<bool> callback);

        public delegate void orig_ContinueGame(global::GameManager self);
        public delegate void hook_ContinueGame(orig_ContinueGame orig, global::GameManager self);

        public static event hook_SaveGame_Action1? SaveGame_Action1
        {
            add { }
            remove { }
        }

        public static event hook_ContinueGame? ContinueGame
        {
            add { }
            remove { }
        }
    }
}

namespace On.TeamCherry.Localization
{
    public static class Language
    {
        public delegate bool orig_SwitchLanguage_LanguageCode(global::TeamCherry.Localization.LanguageCode code);
        public delegate bool hook_SwitchLanguage_LanguageCode(orig_SwitchLanguage_LanguageCode orig, global::TeamCherry.Localization.LanguageCode code);

        public static event hook_SwitchLanguage_LanguageCode? SwitchLanguage_LanguageCode
        {
            add { }
            remove { }
        }
    }
}
