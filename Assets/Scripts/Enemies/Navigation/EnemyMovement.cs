using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 4;
    [SerializeField] private float _moveSpeedPerRound = 0.12f;
    [SerializeField, Min(1f)] private float _maxSpeedMultiplier = 2.5f;

    private float _baseMoveSpeed;
    private bool _initialized;
    private NavMeshAgent _agent;

    private void Awake()
    {
        _baseMoveSpeed = _moveSpeed;
    }

    public void Initialize(int round)
    {
        _agent = GetComponent<NavMeshAgent>();
        int effectiveRound = Mathf.Max(1, round);
        float speedMultiplier = 1f + _moveSpeedPerRound * (effectiveRound - 1);
        speedMultiplier = Mathf.Min(speedMultiplier, _maxSpeedMultiplier);
        _moveSpeed = _baseMoveSpeed * speedMultiplier;
        _agent.speed = _moveSpeed;
        _initialized = true;
    }

    public void SetPosition(Vector3 position)
    {
        _agent.Warp(position);
    }

    public void MoveTowards(Vector3 position)
    {
        if (!_initialized)
            return;

        _agent.SetDestination(position);
    }
}
