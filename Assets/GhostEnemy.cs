using UnityEngine;

[DisallowMultipleComponent]
public sealed class GhostEnemy : EnemyController
{
    public override void TakeDamage(int amount, GameObject dealer)
    {
        bool dealerInv =
            dealer && (dealer.TryGetComponent<IInvincible>(out var inv) && inv.IsInvincible
                    || dealer.GetComponentInParent<IInvincible>()?.IsInvincible == true);

        if (dealerInv)
        {
            ApplyDamage(int.MaxValue);
            return;
        }

        base.TakeDamage(amount, dealer);
    }

    public override void TakeDamage(int amount) => base.TakeDamage(amount);
}
