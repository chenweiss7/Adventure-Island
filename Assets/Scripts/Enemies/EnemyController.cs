using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyController : EnemyBase
{
    [SerializeField] private MonoBehaviour movementStrategy;
    [SerializeField] private MonoBehaviour attackStrategy;

    private IMovementStrategy _move;
    private IAttackStrategy _attack;

    protected override void Awake()
    {
        base.Awake();

        _move = movementStrategy as IMovementStrategy;
        _attack = attackStrategy as IAttackStrategy;
    }

    private void Update()
    {
        _move?.Move(transform);
        _attack?.Attack();
    }
}
