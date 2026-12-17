using UnityEngine;

public class WeaponsHandler : MonoBehaviour, IAttacker
{
    private IWeapon currentWeapon;
    private Transform playerRoot;

    private void Awake()
    {
        playerRoot = transform.root;
    }


    public void Equip(IWeapon weapon)
    {
        if (weapon == null)
        {
            Debug.LogWarning("[WeaponsHandler] Tried to equip null weapon.");
            return;
        }

        if (currentWeapon == weapon)
            return;

        ClearWeapon();
        currentWeapon = weapon;
        currentWeapon.Equip();
        SetWeaponActive(currentWeapon, true);

        if (currentWeapon is AnimatorAttackerBase animatedWeapon)
        {
            var visual = playerRoot.Find("Visual");
            if (visual != null && visual.TryGetComponent<Animator>(out var anim))
                animatedWeapon.SetAnimator(anim);
            else
                Debug.LogWarning("[WeaponsHandler] Visual/Animator not found.");
        }
    }


    public void Attack()
    {
        if (CanAttack())
        {
            currentWeapon.Attack();
        }
    }

    public bool CanAttack() =>
        currentWeapon != null && currentWeapon.CanAttack();


    public void ClearWeapon()
    {
        if (currentWeapon == null) return;

        currentWeapon.UnEquip();
        SetWeaponActive(currentWeapon, false);

        currentWeapon = null;
    }


    private void SetWeaponActive(IWeapon weapon, bool active)
    {
        if (weapon is MonoBehaviour mb && mb != null)
        {
            mb.gameObject.SetActive(active);
        }
    }
}
