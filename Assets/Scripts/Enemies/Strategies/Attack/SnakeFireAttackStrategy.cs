using UnityEngine;
using VContainer;

public class SnakeFireAttackStrategy : MonoBehaviour, IAttackStrategy
{
    [SerializeField] float fireCooldown = 2f;
    [SerializeField] Vector2 fireDirection = Vector2.left;

    [SerializeField] SnakeFireProjectilePool pool;
    float _nextFireTime;

    [Inject] public void Construct(SnakeFireProjectilePool injected)
    {
        if (injected) pool = injected;
    }

    void Awake()
    {
        if (!pool)
        {

#if UNITY_2021_3_OR_NEWER
            pool = FindFirstObjectByType<SnakeFireProjectilePool>(FindObjectsInactive.Include);
#else
            pool = FindObjectOfType<SnakeFireProjectilePool>(true);
#endif
        }
    }

    public void Attack()
    {
        if (Time.time < _nextFireTime || !pool) return;
        var proj = pool.Get(transform.position, Quaternion.identity);
        if (!proj) return;

        proj.Shoot(transform.position, fireDirection);
        _nextFireTime = Time.time + fireCooldown;
    }
}
