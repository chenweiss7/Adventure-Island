using UnityEngine;

public class FruitEffect : MonoBehaviour, IResettable
{
    private const int BonusLifeThreshold = 20;

    [SerializeField] private int energyBars = 1;

    private static int totalFruitsCollected;

    public static int TotalFruitsCollected => totalFruitsCollected;

    public static event System.Action<int> OnFruitCountChanged;
    public static event System.Action OnBonusLifeEarned;

    public void Apply(GameObject player)
    {
        if (player.GetComponentInChildren<EnergyController>() is EnergyController energy)
            energy.AddBars(energyBars);

        totalFruitsCollected++;
        OnFruitCountChanged?.Invoke(totalFruitsCollected);

        if (totalFruitsCollected % BonusLifeThreshold == 0)
        {
            OnBonusLifeEarned?.Invoke();
        }
    }
    private void Awake() => GameResetManager.Instance?.Register(this);

    public void ResetState() => ResetFruitCount();

    public static void ResetFruitCount()
    {
        totalFruitsCollected = 0;
        OnFruitCountChanged?.Invoke(totalFruitsCollected);
    }
}
