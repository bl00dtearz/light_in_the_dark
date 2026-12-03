using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Buttons of the main menu.
public class MainMenu : MonoBehaviour
{
    // The one scene that builds every level from data
    public string gameScene = "Game";

    // The Settings panel with the volume sliders (hidden at start)
    public GameObject settingsPanel;

    // The level select panel: one button and one label per level (hidden at start)
    public GameObject levelsPanel;
    public Button[] levelButtons;
    public TMP_Text[] levelLabels;

    // Public privacy policy page (GitHub Pages), opened from Settings
    public string privacyUrl = "https://bl00dtearz.github.io/light_in_the_dark/";

    void Start()
    {
        settingsPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }

    // Play button: show the levels. Locked ones can't be pressed; finished ones show the best time.
    public void OpenLevels()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int number = i + 1;
            bool unlocked = SaveManager.Instance.IsUnlocked(number);
            float best = SaveManager.Instance.BestTime(number);

            string title = Loc.Get("level") + " " + number + "\n<size=60%>";

            levelButtons[i].interactable = unlocked;
            if (!unlocked) levelLabels[i].text = title + Loc.Get("locked") + "</size>";
            else if (best > 0f) levelLabels[i].text = title + Loc.Get("best") + " " + GameSession.FormatTime(best) + "</size>";
            else levelLabels[i].text = title + Loc.Get("new") + "</size>";
        }
        levelsPanel.SetActive(true);
    }

    // Back button inside the level select
    public void CloseLevels()
    {
        levelsPanel.SetActive(false);
    }

    // A level button (index 0, 1, 2 is set on each button in the Inspector)
    public void PlayLevel(int index)
    {
        Time.timeScale = 1f;
        GameSession.levelIndex = index;
        SceneManager.LoadScene(gameScene);
    }

    // Settings button
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    // Back button inside the Settings panel. Save moment: the volumes go to save.json.
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        SaveManager.Instance.Save();
    }

    // Language button in Settings: English -> Русский -> Қазақша -> English...
    // Every text with a Localize String Event changes at once; the choice is remembered (Player Prefs).
    public void NextLanguage()
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;
        int next = (locales.IndexOf(LocalizationSettings.SelectedLocale) + 1) % locales.Count;
        LocalizationSettings.SelectedLocale = locales[next];
    }

    // Privacy policy button in Settings
    public void OpenPrivacyPolicy()
    {
        Application.OpenURL(privacyUrl);
    }

    // Quit button (works in a build; in the Editor it only prints a message)
    public void Quit()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
