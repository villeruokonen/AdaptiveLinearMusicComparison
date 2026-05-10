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

    [SerializeField] private GameObject _corpse;

    private EnemyTargeting _targeting;
    private EnemyNavigation _navigation;
    private EnemyMovement _movement;
    private MeleeAttack _attack;
    private NetworkTransform _networkTransform;
    private Health _health;

    public void InitializeForRound(int round)
    {
        if (!_health)
        {
            _health = GetComponent<Health>();
            _health.OnDeath.AddListener(OnHealthDeath);
        }

        if (!IsServer)
            return;

        if (!_movement)
            _movement = GetComponent<EnemyMovement>();

        if (!_navigation)
            _navigation = GetComponent<EnemyNavigation>();

        if (!_targeting)
            _targeting = GetComponent<EnemyTargeting>();

        if (!_attack)
            _attack = GetComponent<MeleeAttack>();

        _attack.CanAttack = true;

        if (!_networkTransform)
            _networkTransform = GetComponent<NetworkTransform>();

        _health.Initialize(round);
        _movement.Initialize(round);
        _attack.Initialize(round);
    }

    private void OnHealthDeath()
    {
        _attack.CanAttack = false;
        OnDeath.Invoke();

        var corpseInstance = Instantiate(_corpse, transform.position, transform.rotation);
        if (corpseInstance.TryGetComponent<Rigidbody>(out var rb))
        {
            float speed = Random.Range(2f, 5f);
            rb.angularVelocity = Random.insideUnitSphere * speed;
        }

        Destroy(corpseInstance, 3);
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
