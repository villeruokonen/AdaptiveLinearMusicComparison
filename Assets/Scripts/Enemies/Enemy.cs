using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(EnemyTargeting))]
[RequireComponent(typeof(EnemyNavigation))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(MeleeAttack))]
public class Enemy : MonoBehaviour
{
    public UnityEvent OnDeath { get; } = new();

    public int CombatIntensityWeight => _combatIntensityWeight;

    [SerializeField] private GameObject _corpse;

    private IEnemyTargetable _currentTarget;
    private Vector3 _lastTargetPosition;
    private bool _hasLastTargetPosition;
    private int _combatIntensityWeight = 1;

    private EnemyTargeting _targeting;
    private EnemyNavigation _navigation;
    private EnemyMovement _movement;
    private MeleeAttack _attack;
    private Health _health;

    public void InitializeForRound(int round, int combatIntensityWeight)
    {
        _currentTarget = null;
        _hasLastTargetPosition = false;
        _combatIntensityWeight = combatIntensityWeight;

        if (!_health)
        {
            _health = GetComponent<Health>();
            _health.OnDeath.AddListener(OnHealthDeath);
        }

        if (!_movement)
            _movement = GetComponent<EnemyMovement>();

        if (!_navigation)
            _navigation = GetComponent<EnemyNavigation>();

        if (!_targeting)
            _targeting = GetComponent<EnemyTargeting>();

        if (!_attack)
            _attack = GetComponent<MeleeAttack>();

        _attack.CanAttack = true;

        _health.Initialize(round);
        _movement.Initialize(round);
        _attack.Initialize(round);
    }

    public void SetPosition(Vector3 position)
    {
        _movement.SetPosition(position);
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
        if (!_health.IsDead)
        {
            if (_targeting.TryGetTarget(out var target))
            {
                Vector3 targetNextPosition = GetPredictedTargetPosition(target);
                _movement.MoveTowards(targetNextPosition);
            }
            else
            {
                _currentTarget = null;
                _hasLastTargetPosition = false;
            }
        }
    }

    public void ResetEnemy()
    {
        _health.ResetHealth();
        _attack.CanAttack = true;
    }

    private Vector3 GetPredictedTargetPosition(IEnemyTargetable target)
    {
        Vector3 targetPosition = target.Position;

        if (!ReferenceEquals(_currentTarget, target))
        {
            _currentTarget = target;
            _lastTargetPosition = targetPosition;
            _hasLastTargetPosition = true;
            return targetPosition;
        }

        if (!_hasLastTargetPosition)
        {
            _lastTargetPosition = targetPosition;
            _hasLastTargetPosition = true;
            return targetPosition;
        }

        Vector3 targetVelocity = (targetPosition - _lastTargetPosition) / Mathf.Max(Time.deltaTime, Mathf.Epsilon);
        _lastTargetPosition = targetPosition;

        return targetPosition + targetVelocity * Time.deltaTime;
    }
}
