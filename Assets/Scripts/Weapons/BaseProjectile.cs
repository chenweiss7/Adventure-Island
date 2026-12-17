using UnityEngine;
using System;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public abstract class BaseProjectile : MonoBehaviour, IPoolable
{
    [Header("Projectile Settings")]
    [SerializeField] protected float _speed  = 6f;
    [SerializeField] protected int   _damage = 1;
    [SerializeField] private bool    _despawnOnHit = true;


    [NonSerialized] private Rigidbody2D    _rb;
    [NonSerialized] private SpriteRenderer _sr;
    protected Rigidbody2D    Rb => _rb ??= GetComponent<Rigidbody2D>();
    protected SpriteRenderer Sr => _sr ??= GetComponent<SpriteRenderer>();


    protected Transform ownerRoot;
    public void SetOwner(Transform owner) => ownerRoot = owner ? owner.root : null;


    private Action<BaseProjectile> _releaseToPool;
    private bool _isInPool;
    private bool _isReleasing;
    private bool _isDespawning;
    private bool _hitThisActivation;


    public virtual void OnSpawn()
    {
        _isInPool = false;
        _isReleasing = false;
        _isDespawning = false;
        _hitThisActivation = false;
        if (_rb) _rb.velocity = Vector2.zero;

    }

    public virtual void OnDespawn()
    {
        if (_isDespawning) return;
        _isDespawning = true;

        if (_rb) _rb.velocity = Vector2.zero;
        _hitThisActivation = false;
        ownerRoot = null;

        _isDespawning = false;
    }


    public virtual void Shoot(Vector2 origin, Vector2 direction, float speed)
    {
        transform.position = origin;
        var dir = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        Rb.velocity = dir * speed;
    }


    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (_hitThisActivation || _isReleasing || _isInPool) return;

        var hitGO = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
        if (IsSelf(hitGO)) return;

        HandleHit(hitGO);
    }


    protected virtual void HandleHit(GameObject hitGO)
    {
        Damage.Deal(_damage, gameObject, hitGO);

        if (_despawnOnHit)
        {
            _hitThisActivation = true;
            ReturnToPool();
        }
    }

    protected bool IsSelf(GameObject target) =>
        ownerRoot && target && target.transform.root == ownerRoot;


    public void SetPool(Action<BaseProjectile> releaseToPool)
    {
        _releaseToPool = releaseToPool;
    }
    public void SetPool<T>(ProjectilePool<T> pool) where T : BaseProjectile
    {
        SetPool(bp => pool.Release((T)bp));
    }


    public void ReturnToPool()
    {
        if (_isInPool || _isReleasing) return;
        _isReleasing = true;

        if (_releaseToPool != null)
            _releaseToPool(this);
        else
            Destroy(gameObject);

        _isInPool = true;
        _isReleasing = false;
    }
}
