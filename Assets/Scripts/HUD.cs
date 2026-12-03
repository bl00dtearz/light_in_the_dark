using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the heart (one life), the level, the orbs, the score and the time on the screen.
public class HUD : MonoBehaviour
{
    // UI objects, set in the Inspector
    public TMP_Text scoreText;
    public Image heartImage;
    public Sprite heartFull;
    public Sprite heartEmpty;

    // Words in the current language, read once
    string levelWord, orbsWord, scoreWord;

    void Start()
    {
        levelWord = Loc.Get("level") + " " + (GameSession.levelIndex + 1);
        orbsWord = Loc.Get("orbs");
        scoreWord = Loc.Get("score");
    }

    // Copy the values from the GameManager every frame
    void Update()
    {
        GameManager gm = GameManager.Instance;
        int collected = gm.totalOrbs - gm.orbsLeft;
        scoreText.text = levelWord + "   " + orbsWord + " " + collected + "/" + gm.totalOrbs
                       + "   " + scoreWord + " " + gm.score + "   " + GameSession.FormatTime(Time.timeSinceLevelLoad);
        heartImage.sprite = gm.isDead ? heartEmpty : heartFull;
    }
}
