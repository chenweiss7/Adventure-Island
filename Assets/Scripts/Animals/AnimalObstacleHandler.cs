using UnityEngine;

[RequireComponent(typeof(AnimalBase))]
public sealed class AnimalObstacleHandler : MonoBehaviour
{
    private AnimalBase animal;
    void Awake() => animal = GetComponent<AnimalBase>();

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.TryGetComponent<EnemyBase>(out var enemy))
        {
            bool riderInvincible = animal.Rider &&
                animal.Rider.GetComponentInChildren<IInvincible>()?.IsInvincible == true;

            if (!riderInvincible)
                animal.Rider?.GetComponent<RideController>()?.DismountCurrentAnimal();

            return;
        }


        if (!other.TryGetComponent<IObstacle>(out var obstacle)) return;

        bool wasMounted = animal.Rider != null;
        bool riderInv = animal.Rider &&
            animal.Rider.GetComponentInChildren<IInvincible>()?.IsInvincible == true;

        if (wasMounted && !riderInv)
            animal.Rider.GetComponent<RideController>()?.DismountCurrentAnimal();


        bool mountedFireCollision = wasMounted && obstacle.Type == ObstacleType.Fire;


        if (obstacle.Type != ObstacleType.Enemy &&
            (mountedFireCollision || animal.CanDestroy(obstacle.Type)))
            obstacle.DestroyObstacle();
    }
}
