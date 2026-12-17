using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DamageDealer : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] int  fallbackDamage       = 20;
    [SerializeField] bool destroyAfterHit      = false;

    [Header("Modes")]
    [SerializeField] bool isWeaponOrProjectile = false;
    [SerializeField] bool onlyWhenInvincible   = false;

    [Header("Debug")]
    [SerializeField] bool debug = false;

    void Log(string msg) { if (debug) Debug.Log($"[DamageDealer:{name}|root={transform.root.name}] {msg}", this); }
    void Warn(string msg){ if (debug) Debug.LogWarning($"[DamageDealer:{name}] {msg}", this); }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var target = ResolveTarget(other);
        if (!target || target == gameObject) { Log("Skip: null or self"); return; }


        if (target.TryGetComponent<IObstacle>(out var targetObs))
            Log($"Hit obstacle target={target.name} type={targetObs.Type}");


        var damageable = target.GetComponentInParent<IDamageable>();
        if (damageable == null) { Log($"Skip: no IDamageable on {target.name}"); return; }


        if (onlyWhenInvincible)
        {
            bool inv = IsAnyInvincibleActiveOnSelfHierarchy();
            Log($"onlyWhenInvincible={onlyWhenInvincible} → invActive={inv}");
            if (!inv) return;
        }


        int amount = CalculateDamageAgainst(target);
        Log($"Calculated damage={amount} (isWeaponOrProjectile={isWeaponOrProjectile})");
        if (amount <= 0) { Log("Skip: damage <= 0"); return; }


        if (target.TryGetComponent<IObstacle>(out var obs) && obs.Type == ObstacleType.Fire)
        {
            Warn("Blocked: target is FIRE. No damage dealt.");
            return;
        }


        Log($"Deal → amount={amount} to {target.name}");
        Damage.Deal(amount, gameObject, target);


        if (destroyAfterHit && !TryGetComponent<IObstacle>(out _))
        {
            Log("destroyAfterHit → Destroy(self)");
            Destroy(gameObject);
        }
    }

    private GameObject ResolveTarget(Collider2D hit)
    {

        if (hit.TryGetComponent<AnimalBase>(out var animal) && animal.Rider != null)
        {
            Log($"ResolveTarget: hit animal {hit.name} → rider {animal.Rider.name}");
            return animal.Rider;
        }

        var root = hit.attachedRigidbody ? hit.attachedRigidbody.gameObject : hit.gameObject;


        var dmg = root.GetComponentInParent<IDamageable>();
        if (dmg != null)
        {
            var go = ((Component)dmg).gameObject;
            Log($"ResolveTarget: chose IDamageable parent {go.name}");
            return go;
        }

        Log($"ResolveTarget: chose root {root.name}");
        return root;
    }

    private int CalculateDamageAgainst(GameObject target)
    {

        if (TryGetComponent<IObstacle>(out var selfObs))
        {
            bool isRiding = target.TryGetComponent<RideController>(out var rc) && rc.IsRiding;
            int dmg = isRiding ? selfObs.RidingDamage : selfObs.ContactDamage;
            Log($"CalculateDamage: self is Obstacle({selfObs.Type}) isRiding={isRiding} → {dmg}");
            return dmg;
        }


        if (isWeaponOrProjectile)
        {
            Log($"CalculateDamage: weapon/projectile → {fallbackDamage}");
            return fallbackDamage;
        }

        Log("CalculateDamage: non-weapon body → 0");
        return 0;
    }

    private bool IsAnyInvincibleActiveOnSelfHierarchy()
    {

        if (TryGetComponent<IInvincible>(out var inv) && inv.IsInvincible) return true;


        var kids = GetComponentsInChildren<IInvincible>(true);
        for (int i = 0; i < kids.Length; i++) if (kids[i].IsInvincible) return true;


        var pars = GetComponentsInParent<IInvincible>(true);
        for (int i = 0; i < pars.Length; i++) if (pars[i].IsInvincible) return true;

        return false;
    }
}
