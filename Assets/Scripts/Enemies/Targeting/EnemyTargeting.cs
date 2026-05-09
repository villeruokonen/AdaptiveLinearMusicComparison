using UnityEngine;

public class EnemyTargeting : MonoBehaviour
{
    private IEnemyTargetable _target;

    private const float SIGHT_RADIUS = 100f;

    private void Update()
    {
        if (_target == null || !_target.IsValidTarget)
        {
            _target = GetBestTarget();
        }
    }

    public bool TryGetTarget(out IEnemyTargetable target)
    {
        target = _target;
        return target != null;
    }

    IEnemyTargetable GetBestTarget()
    {
        Vector3 origin = transform.position;
        float radius = SIGHT_RADIUS;

        Collider[] cols = Physics.OverlapSphere(origin, radius);

        IEnemyTargetable bestTarget = null;
        float lastDistance = float.MaxValue;
        foreach (var col in cols)
        {
            if (!col.TryGetComponent<IEnemyTargetable>(out var target))
                continue;
            
            if (!target.IsValidTarget)
                continue;

            float distance = Vector3.Distance(target.Position, origin);

            if (distance > lastDistance)
                continue;
            
            bestTarget = target;
            lastDistance = distance;
        }

        return bestTarget;
    }
}
