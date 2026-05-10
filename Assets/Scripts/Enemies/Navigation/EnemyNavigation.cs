using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyNavigation : MonoBehaviour
{
    private NavMeshAgent _agent;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.updatePosition = false;
        _agent.updateRotation = false;
    }

    public Vector3 GetNextPosition(Vector3 destination)
    {
        if (_agent.destination != destination)
            _agent.SetDestination(destination);

        return _agent.nextPosition;
    }

    private void Update()
    {
        for (int i = 0; i < _agent.path.corners.Length - 1; i++)
            Debug.DrawLine(_agent.path.corners[i], _agent.path.corners[i + 1], Color.red);
    }
}
