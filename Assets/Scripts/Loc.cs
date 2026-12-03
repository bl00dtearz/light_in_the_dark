using UnityEngine.Localization.Settings;

// Texts that code builds (HUD, level buttons, EFFECTS label) come from the "UI" string table
// in the current language (en / ru / kk). Fixed texts use a Localize String Event component instead.
public static class Loc
{
    public static string Get(string key)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString("UI", key);
    }
}
