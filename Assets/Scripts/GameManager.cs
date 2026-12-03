using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps the level state: score, orbs and whether the hero is dead.
// A tiny singleton: other scripts reach it through GameManager.Instance.
public class GameManager : MonoBehaviour
{
    // The one GameManager of the current scene
    public static GameManager Instance;

    // Level state that the HUD and the door read
    public int score;
    public int totalOrbs;
    public int orbsLeft;
    public bool isDead;

    // Orb score and restart delay come from a data asset (GameRules)
    public GameRules rules;

    // Sounds: the hit at the moment of death, the "lose" jingle when the level restarts
    public AudioClip deathSound;
    public AudioClip loseSound;

    // Effects at the moment of death: a burst of light, white flash + dissolve on the hero, shake and hit stop
    public ParticleSystem deathFx;
    public SpriteFx hero;
    public float deathShake = 0.2f;
    public float hitStopTime = 0.06f;

    // Death panel: "+1 LIFE (AD)" (rewarded ad) or RESTART. One extra life per try.
    public GameObject deathPanel;
    public PlayerMovement player;
    public float safeTime = 2f;     // after the extra life nothing can kill the hero for 2 s (he blinks)
    public float safeUntil;
    bool revived;

    // Register this object as the singleton before any Start() runs
    void Awake()
    {
        Instance = this;
    }

    // Every orb calls this once in its Start(), so we know how many there are
    public void RegisterOrb()
    {
        totalOrbs++;
        orbsLeft++;
    }

    // Called by an orb when the hero picks it up
    public void AddOrb()
    {
        score += rules.orbScore;
        orbsLeft--;
    }

    // One life: the first death ends the run. After a short delay: the death panel or a restart.
    public void Die()
    {
        if (isDead || Time.time < safeUntil) return;
        isDead = true;
        AudioManager.Instance.PlaySfx(deathSound);
        Juice.Instance.Spawn(deathFx, hero.transform.position);
        Juice.Instance.Shake(0.25f, deathShake);
        Juice.Instance.Freeze(hitStopTime);
        hero.Flash();
        hero.Dissolve();
        // Invoke calls AfterDeath once, restartDelay seconds from now
        Invoke(nameof(AfterDeath), rules.restartDelay);
    }

    // The extra life is already used or no ad is loaded (no internet): restart as before
    void AfterDeath()
    {
        if (revived || !Ads.Instance.RewardedReady) RestartLevel();
        else deathPanel.SetActive(true);
    }

    // "+1 LIFE (AD)" button: the hero comes back only in the reward callback (ad watched to the end)
    public void WatchAdForLife()
    {
        Ads.Instance.ShowRewarded(Revive);
    }

    // Back to the level start; collected orbs, score and time stay
    void Revive()
    {
        revived = true;
        isDead = false;
        safeUntil = Time.time + safeTime;
        deathPanel.SetActive(false);
        player.Revive(LevelLoader.Instance.Current.playerStart);
        hero.Restore();
    }

    // RESTART button, or no extra life: reload the current scene, everything starts again
    public void RestartLevel()
    {
        AudioManager.Instance.PlaySfx(loseSound);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
