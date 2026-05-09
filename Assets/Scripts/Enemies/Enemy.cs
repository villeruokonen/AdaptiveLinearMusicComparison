using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(EnemyTargeting))]
[RequireComponent(typeof(EnemyNavigation))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(MeleeAttack))]
public class Enemy : NetworkBehaviour
{
    public UnityEvent OnDeath { get; } = new();

    public NetworkTransform NetworkTransform => _networkTransform;

    private EnemyTargeting _targeting;
    private EnemyNavigation _navigation;
    private EnemyMovement _movement;
    private MeleeAttack _attack;
    private NetworkTransform _networkTransform;
    private Health _health;

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
            return;

        _health = GetComponent<Health>();
        _health.OnDeath.AddListener(OnHealthDeath);

        _movement = GetComponent<EnemyMovement>();
        _navigation = GetComponent<EnemyNavigation>();
        _targeting = GetComponent<EnemyTargeting>();
        _attack = GetComponent<MeleeAttack>();
        _attack.CanAttack = true;
        _networkTransform = GetComponent<NetworkTransform>();

        _movement.Initialize();
    }

    private void OnHealthDeath()
    {
        _attack.CanAttack = false;
        OnDeath.Invoke();
    }

    private void Update()
    {
        if (!IsServer)
            return;

        if (!_health.IsDead)
        {
            if (_targeting.TryGetTarget(out var target))
            {
                Vector3 nextPosition = _navigation.GetNextPosition(target.Position);
                _movement.MoveTowards(nextPosition);
            }
        }
    }

    public void ResetEnemy()
    {
        _health.ResetHealth();
        _attack.CanAttack = true;
    }
}
