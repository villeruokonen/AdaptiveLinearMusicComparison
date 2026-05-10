using System;
using UnityEngine;
using UnityEngine.Events;

public class MeleeAttack : MonoBehaviour
{
    public bool CanAttack { get; set; }

    public UnityEvent OnAttack = new();

    [SerializeField] private float _attackRate = 0.66f;
    [SerializeField] private float _attackRateReductionPerRound = 0.08f;
    [SerializeField] private float _minimumAttackRate = 0.2f;
    [SerializeField] private int _damage = 10;
    [SerializeField] private int _damagePerRound = 2;

    [SerializeField] private float _attackRange = 1;

    [SerializeField] private LayerMask _layerMask;

    private float _baseAttackRate;
    private int _baseDamage;

    private float _attackTimer;

    private void Awake()
    {
        _baseAttackRate = _attackRate;
        _baseDamage = _damage;
    }

    private void Update()
    {
        if (!CanAttack)
            return;
        
        _attackTimer += Time.deltaTime;

        if (_attackTimer < _attackRate)
            return;
        
        _attackTimer = 0;

        var colsInRange = Physics.OverlapSphere(transform.position, _attackRange / 2, _layerMask);

        if (colsInRange.Length == 0)
            return;
        
        IDamageable target = null;
        float closestDistance = float.MaxValue;
        foreach (var col in colsInRange)
        {
            if (!col.TryGetComponent<IDamageable>(out var damageable))
                continue;

            float distance = Vector3.Distance(col.transform.position, transform.position);
            if (distance > closestDistance)
                continue;
            
            target = damageable;
            closestDistance = distance;
        }

        if (target != null)
        {
            target.Damage(_damage);
            OnAttack.Invoke();
        }
    }

    public void Initialize(int round)
    {
        int effectiveRound = Mathf.Max(1, round);
        float attackMultiplier = 1f + _attackRateReductionPerRound * (effectiveRound - 1);
        _attackRate = Mathf.Max(_minimumAttackRate, _baseAttackRate / attackMultiplier);
        _damage = _baseDamage + _damagePerRound * (effectiveRound - 1);
    }
}
