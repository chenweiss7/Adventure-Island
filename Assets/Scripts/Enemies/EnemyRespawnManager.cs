using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public sealed class EnemyRespawnManager : MonoBehaviour
{
    private static EnemyRespawnManager instance;
    public static EnemyRespawnManager Instance => instance == null ? null : instance;

    [SerializeField] private float defaultRespawnDelay = 10f;
    private readonly HashSet<EnemyBase> registeredEnemies = new HashSet<EnemyBase>();

    private void Awake()
    {


        if (instance != null && instance != this &&
            instance.gameObject.scene == gameObject.scene)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void Start()
    {

        EnemyBase[] enemies = FindObjectsOfType<EnemyBase>(true);
        foreach (EnemyBase enemy in enemies)
            Register(enemy);
    }

    public void Register(EnemyBase enemy)
    {
        if (enemy == null || !registeredEnemies.Add(enemy)) return;
        enemy.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        foreach (EnemyBase enemy in registeredEnemies)
        {
            if (enemy != null)
                enemy.OnDeath -= HandleDeath;
        }

        registeredEnemies.Clear();

        if (instance == this)
            instance = null;
    }

    private void HandleDeath(EnemyBase enemy, Vector3 pos, Quaternion rot)
    {
        StartCoroutine(RespawnAfterDelay(enemy, pos, rot, defaultRespawnDelay));
    }

private IEnumerator RespawnAfterDelay(EnemyBase enemy, Vector3 pos, Quaternion rot, float delay)
{
    yield return new WaitForSeconds(delay);

    if (enemy == null) yield break;

    enemy.transform.SetPositionAndRotation(pos, rot);
    enemy.PrepareForRespawn();
    enemy.gameObject.SetActive(true);
}

    public void RequestRespawn(EnemyBase enemy, Vector3 pos, Quaternion rot)
{
    StartCoroutine(RespawnAfterDelay(enemy, pos, rot, defaultRespawnDelay));
}

}
