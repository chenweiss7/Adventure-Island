public interface IObstacle
{
    int ContactDamage { get; }
    int RidingDamage { get; }
    ObstacleType Type { get; }
    void DestroyObstacle();
}
