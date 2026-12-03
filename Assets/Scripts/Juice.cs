using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

// Game feel in one place: particle bursts, camera shake, hit stop and the EFFECTS on/off switch.
// Other scripts call Juice.Instance.Spawn / Shake / Freeze, like they call AudioManager.PlaySfx.
public class Juice : MonoBehaviour
{
    public static Juice Instance;

    // Effects on or off (button in the pause menu). Static, so it stays the same in the next level.
    public static bool On = true;

    // Main Camera is a child of CameraRig: CameraFollow moves the rig, the shake moves only the camera
    public Transform cameraTransform;
    public UnityEngine.Rendering.Volume postVolume;
    public TMP_Text switchLabel;

    // One pool per effect prefab: a finished burst is hidden and used again (no Instantiate/Destroy, no garbage)
    readonly Dictionary<ParticleSystem, ObjectPool<ParticleSystem>> pools = new Dictionary<ParticleSystem, ObjectPool<ParticleSystem>>();

    Vector3 cameraHome;
    Coroutine shakeRoutine;
    bool frozen;

    void Awake()
    {
        Instance = this;
        cameraHome = cameraTransform.localPosition;
        ShowState();
    }

    // A one-shot particle effect from the pool. When it finishes, PooledFx puts it back.
    public void Spawn(ParticleSystem prefab, Vector3 position)
    {
        if (!On) return;
        if (!pools.TryGetValue(prefab, out ObjectPool<ParticleSystem> pool))
        {
            pool = new ObjectPool<ParticleSystem>(() => Create(prefab), null, fx => fx.gameObject.SetActive(false));
            pools[prefab] = pool;
        }
        ParticleSystem fx = pool.Get();
        fx.transform.position = position;
        fx.gameObject.SetActive(true);     // Play On Awake starts the burst
    }

    // Only when the pool is empty: a new copy that calls back (Stop Action = Callback) instead of destroying itself
    ParticleSystem Create(ParticleSystem prefab)
    {
        ParticleSystem fx = Instantiate(prefab, transform);
        ParticleSystem.MainModule main = fx.main;
        main.stopAction = ParticleSystemStopAction.Callback;
        fx.gameObject.AddComponent<PooledFx>().pool = pools[prefab];
        fx.gameObject.SetActive(false);    // Spawn moves it first, then turns it on
        return fx;
    }

    // Shake the camera for a short time; the shake gets weaker towards the end
    public void Shake(float time, float strength)
    {
        if (!On) return;
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(ShakeRoutine(time, strength));
    }

    IEnumerator ShakeRoutine(float time, float strength)
    {
        for (float t = 0f; t < time; t += Time.deltaTime)   // scaled time: the shake stops on pause
        {
            float k = 1f - t / time;                          // 1 -> 0
            cameraTransform.localPosition = cameraHome + (Vector3)Random.insideUnitCircle * strength * k * k;
            yield return null;
        }
        cameraTransform.localPosition = cameraHome;
    }

    // Hit stop: freeze the whole game for a moment
    public void Freeze(float seconds)
    {
        if (!On || frozen || Time.timeScale == 0f) return;   // already frozen or paused
        StartCoroutine(FreezeRoutine(seconds));
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);    // real time: WaitForSeconds would never end at timeScale 0
        frozen = false;
        if (!PauseMenu.IsPaused) Time.timeScale = 1f;        // the player pressed pause during the freeze: stay paused
    }

    // Scene change in the middle of a freeze: never leave the game frozen
    void OnDisable()
    {
        if (frozen) Time.timeScale = 1f;
        frozen = false;
    }

    // EFFECTS button in the pause menu
    public void Toggle()
    {
        On = !On;
        ShowState();
    }

    void ShowState()
    {
        postVolume.enabled = On;
        switchLabel.text = Loc.Get(On ? "effects_on" : "effects_off");
    }
}
