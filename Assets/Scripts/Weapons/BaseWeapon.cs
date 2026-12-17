using UnityEngine;

public abstract class BaseWeapon : AnimatorAttackerBase, IWeapon
{
    [Header("Weapon Settings")]
    [SerializeField] protected float shootCooldown = 0.5f;

    private float _lastShootTime;
    private bool _isEquipped;

    public virtual void Equip() => _isEquipped = true;

    public virtual void UnEquip() => _isEquipped = false;

    public bool IsEquipped() => _isEquipped;

    public override bool CanAttack() => Time.time >= _lastShootTime + shootCooldown;

    public override void Attack()
    {
        if (!_isEquipped || !CanAttack())
            return;

        _lastShootTime = Time.time;
        base.Attack();
    }

    protected override void OnAttack() => Fire();

    protected abstract void Fire();
}
