using UnityEngine;
using VContainer;
using VContainer.Unity;

[DisallowMultipleComponent]
public sealed class RewardFactory : MonoBehaviour
{
    public static RewardFactory Instance { get; private set; }

    [System.Serializable]
    public struct WeightedPrefab
    {
        public GameObject prefab;
        [Range(0f, 1f)] public float weight;
    }

    [Header("Global Reward Table")]
    [SerializeField] private WeightedPrefab[] rewards;

    private IObjectResolver _resolver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    [Inject]
    public void Construct(IObjectResolver resolver) => _resolver = resolver;

    public void SpawnRandomReward(Vector3 position)
    {
        GameObject prefab = SelectRandomReward();
        if (prefab == null) return;

        RewardSpawnRequest request = new RewardSpawnRequest.Builder()
            .WithPrefab(prefab)
            .AtPosition(position)
            .WithRotation(Quaternion.identity)
            .Build();

        Spawn(request);
    }

    public GameObject Spawn(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return null;

        RewardSpawnRequest request = new RewardSpawnRequest.Builder()
            .WithPrefab(prefab)
            .AtPosition(position)
            .Build();

        return Spawn(request);
    }

    public GameObject Spawn(RewardSpawnRequest request) =>
        _resolver.Instantiate(request.Prefab, request.Position, request.Rotation);

    private GameObject SelectRandomReward()
    {
        if (rewards.Length == 0)
        {
            return null;
        }


        float totalWeight = 0f;
        foreach (var reward in rewards)
        {
            totalWeight += reward.weight;
        }

        if (totalWeight <= 0f)
        {
            return null;
        }


        float randomValue = Random.Range(0f, totalWeight);


        float accumulatedWeight = 0f;
        foreach (var reward in rewards)
        {
            accumulatedWeight += reward.weight;
            if (randomValue <= accumulatedWeight)
                return reward.prefab;
        }

        return null;
    }
}
