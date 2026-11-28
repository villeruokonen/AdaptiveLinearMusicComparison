using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyNavigation : MonoBehaviour
{
    private NavMeshAgent _agent;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.updatePosition = true;
        _agent.updateRotation = true;
    }

#if UNITY_EDITOR
    private void Update()
    {
        for (int i = 0; i < _agent.path.corners.Length - 1; i++)
            Debug.DrawLine(_agent.path.corners[i], _agent.path.corners[i + 1], Color.red);
    }
#endif
}
