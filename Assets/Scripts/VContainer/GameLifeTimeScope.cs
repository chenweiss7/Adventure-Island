using UnityEngine;
using VContainer;
using VContainer.Unity;


public sealed class GameLifetimeScope : LifetimeScope
{

    [Header("Projectile Pools")]
    [SerializeField] ProjectileAxePool        axePool;
    [SerializeField] ProjectileFirePool       firePool;
    [SerializeField] ProjectileSparkPool      sparkPool;
    [SerializeField] SnakeFireProjectilePool  snakeFirePool;
    [SerializeField] ProjectileBoomerangPool  boomerangPool;


    [Header("Animal Prefabs")]
    [SerializeField] RedAnimal    redAnimalPrefab;
    [SerializeField] BlueAnimal   blueAnimalPrefab;
    [SerializeField] GreenAnimal  greenAnimalPrefab;

    [Header("Pickup Prefabs")]
    [SerializeField] AnimalPickup redPickupPrefab;
    [SerializeField] AnimalPickup bluePickupPrefab;
    [SerializeField] AnimalPickup greenPickupPrefab;


    public RedAnimal    RedAnimalPrefab   => redAnimalPrefab;
    public BlueAnimal   BlueAnimalPrefab  => blueAnimalPrefab;
    public GreenAnimal  GreenAnimalPrefab => greenAnimalPrefab;

    public AnimalPickup RedPickupPrefab   => redPickupPrefab;
    public AnimalPickup BluePickupPrefab  => bluePickupPrefab;
    public AnimalPickup GreenPickupPrefab => greenPickupPrefab;


    protected override void Configure(IContainerBuilder builder)
    {

        builder.RegisterInstance<IEnergyModel>(new EnergyModel(45f));


        RegisterIfExists(builder, axePool);
        RegisterIfExists(builder, firePool);
        RegisterIfExists(builder, sparkPool);
        RegisterIfExists(builder, snakeFirePool);
        RegisterIfExists(builder, boomerangPool);


        builder.Register<SnakeFireAttackStrategy>(Lifetime.Scoped);


        builder.RegisterComponentInHierarchy<AxeWeapon>();
        builder.RegisterComponentInHierarchy<BoomerangWeapon>();
        builder.RegisterComponentInHierarchy<EnemyController>();
        builder.RegisterComponentInHierarchy<RewardFactory>();
        builder.RegisterComponentInHierarchy<SnakeFireAttackStrategy>();


        RegisterIfExists(builder, GameObject.FindWithTag("Player")?.GetComponent<AxeWeapon>());
    }

    private static void RegisterIfExists<T>(IContainerBuilder builder, T component)
        where T : Component
    {
        if (component != null)
            builder.RegisterComponent(component);
    }
}
