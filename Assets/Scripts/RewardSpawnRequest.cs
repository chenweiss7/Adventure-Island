using System;
using UnityEngine;

public sealed class RewardSpawnRequest
{
    public GameObject Prefab { get; }
    public Vector3 Position { get; }
    public Quaternion Rotation { get; }

    private RewardSpawnRequest(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        Prefab = prefab;
        Position = position;
        Rotation = rotation;
    }

    public sealed class Builder
    {
        private GameObject prefab;
        private Vector3 position;
        private Quaternion rotation = Quaternion.identity;

        public Builder WithPrefab(GameObject value)
        {
            prefab = value;
            return this;
        }

        public Builder AtPosition(Vector3 value)
        {
            position = value;
            return this;
        }

        public Builder WithRotation(Quaternion value)
        {
            rotation = value;
            return this;
        }

        public RewardSpawnRequest Build()
        {
            if (prefab == null)
                throw new InvalidOperationException("A reward prefab is required.");

            return new RewardSpawnRequest(prefab, position, rotation);
        }
    }
}
