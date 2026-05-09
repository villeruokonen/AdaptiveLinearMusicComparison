using UnityEngine;

public interface IEnemyTargetable
{
    Vector3 Position { get; }
    bool IsValidTarget { get; }
}
