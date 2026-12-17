using UnityEngine;

[RequireComponent(typeof(RideController))]
public class PlayerAttack : MonoBehaviour
{
    private RideController rideController;
    private WeaponsHandler weaponsHandler;

    private void Awake()
    {
        rideController = GetComponent<RideController>();
        weaponsHandler = GetComponentInChildren<WeaponsHandler>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
            TryAttack();
    }

    private void TryAttack()
    {
        IAttacker attacker = rideController?.CurrentAttacker ?? weaponsHandler;

        if (attacker == null) return;

        bool canAttack = attacker.CanAttack();
        if (!canAttack) return;

        attacker.Attack();
    }
}
