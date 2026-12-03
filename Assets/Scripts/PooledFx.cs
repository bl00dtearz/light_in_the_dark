using UnityEngine;
using UnityEngine.Pool;

// Added by Juice to every pooled particle effect: when the burst is over, it goes back to its pool.
public class PooledFx : MonoBehaviour
{
    public ObjectPool<ParticleSystem> pool;

    // Unity calls this when the particle system stops (Stop Action = Callback)
    void OnParticleSystemStopped()
    {
        pool.Release(GetComponent<ParticleSystem>());
    }
}
