using UnityEngine;
using UnityEngine.Pool;

// A light bolt shot by the Watcher: flies straight, kills the hero, breaks on walls.
// Bolts come from the Watcher's pool: instead of Destroy the bolt goes back to the pool.
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    public LayerMask wallLayer;
    public ObjectPool<Projectile> pool;   // set by the Watcher

    float timeLeft;

    // Called by the Watcher every time it takes a bolt from the pool (speed and lifetime come from WatcherStats)
    public void Launch(Vector2 position, Vector2 direction, float speed, float lifeTime)
    {
        transform.position = position;
        gameObject.SetActive(true);
        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
        timeLeft = lifeTime;
    }

    // Flew too long without hitting anything: back to the pool
    void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) Return();
    }

    // Hit the hero: he dies. Hit a wall (Ground layer): the bolt disappears.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.Die();
            Return();
        }
        else if ((wallLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            Return();
        }
    }

    // Hide the bolt and give it back (only once, even if it touched two things in one frame)
    void Return()
    {
        if (gameObject.activeSelf) pool.Release(this);
    }
}
