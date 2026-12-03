using UnityEngine;

// The exit: opens when every orb is collected, then the hero can walk in.
public class ExitDoor : MonoBehaviour
{
    // The pause that lets the win sound play before the next scene loads comes from GameRules
    public GameRules rules;
    public AudioClip openSound;
    public AudioClip winSound;
    public ParticleSystem lightFx;      // burst of light when the door opens and when the hero walks in

    Animator animator;
    bool isOpen;
    bool won;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Open the door once, when no orbs are left (Animator: Closed -> Open)
    void Update()
    {
        if (!isOpen && GameManager.Instance.orbsLeft == 0)
        {
            isOpen = true;
            animator.SetBool("Open", true);
            AudioManager.Instance.PlaySfx(openSound);
            Juice.Instance.Spawn(lightFx, transform.position);
        }
    }

    // The hero stands in the doorway of an open door: he goes inside, the win sound plays,
    // and the next level loads a moment later
    void OnTriggerStay2D(Collider2D other)
    {
        if (isOpen && !won && other.CompareTag("Player") && !GameManager.Instance.isDead)
        {
            won = true;
            other.gameObject.SetActive(false);
            AudioManager.Instance.PlaySfx(winSound);
            Juice.Instance.Spawn(lightFx, transform.position);
            // Save moment: the level is done (opens the next one, keeps the best time)
            SaveManager.Instance.LevelCompleted(GameSession.levelIndex + 1, Time.timeSinceLevelLoad);
            Invoke(nameof(LoadNextScene), rules.winDelay);
        }
    }

    // Between levels: an interstitial ad (if 3 minutes passed since the last one), then the next level
    void LoadNextScene()
    {
        Ads.Instance.ShowInterstitial();
        LevelLoader.Instance.LoadNextLevel();
    }
}
