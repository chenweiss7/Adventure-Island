using UnityEngine;

[DisallowMultipleComponent]
public sealed class EggDropper : MonoBehaviour, IResettable
{
    [SerializeField] private EggPickup eggPrefab;

    private EnemyBase enemy;

    private void Awake()
    {
        enemy = GetComponent<EnemyBase>();
    }

    private void OnEnemyDeath(EnemyBase _, Vector3 pos, Quaternion rot)
    {
        Instantiate(eggPrefab, pos, rot);
    }

    private void OnEnable()
    {
        if (enemy != null) enemy.OnDeath += OnEnemyDeath;
    }

    private void OnDisable()
    {
        if (enemy != null) enemy.OnDeath -= OnEnemyDeath;
    }

    public void ResetState()
    {
        gameObject.SetActive(true);
    }
}
