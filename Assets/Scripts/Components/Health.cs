using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class Health : NetworkBehaviour, IDamageable
{
    public UnityEvent OnDeath = new();
    public UnityEvent OnResurrect = new();
    public UnityEvent OnDamaged = new();

    public bool IsDead => _deadNV.Value;

    public int MaxHealth => _maxHealth;

    public int CurrentHealth
    {
        get => _healthNV.Value;
        set
        {
            if (IsServer)
            {
                _healthNV.Value = value;
            }
        }
    }

    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private float _healthPerRound = 0.15f;

    [SerializeField] private float _minDamageInterval = 0.5f;

    private int _baseMaxHealth;

    private NetworkVariable<bool> _deadNV = new(false);

    private NetworkVariable<int> _healthNV = new();

    private float _damageIntervalTimer;

    private bool _canTakeDamage = true;

    private void Awake()
    {
        _baseMaxHealth = _maxHealth;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            ResetHealth();
        }

        _deadNV.OnValueChanged += OnIsDeadChanged;
    }

    private void OnIsDeadChanged(bool wasDead, bool isDead)
    {
        if (!wasDead && isDead) 
            OnDeath.Invoke();
        else if (wasDead && !isDead) 
            OnResurrect.Invoke();
    }

    private void Update()
    {
        if (_damageIntervalTimer < _minDamageInterval)
        {
            _damageIntervalTimer += Time.deltaTime;
            _canTakeDamage = false;
            return;
        }
        else _canTakeDamage = true;
    }

    public void Damage(int damageAmount)
    {
        if (!IsServer)
            return;

        if (IsDead)
            return;

        if (!_canTakeDamage)
            return;
        
        _damageIntervalTimer = 0;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damageAmount);

        if (CurrentHealth == 0)
        {
            _deadNV.Value = true;
        }

        OnDamagedRpc();
    }

    public void ResetHealth()
    {
        if (!IsServer)
            return;
        
        CurrentHealth = _maxHealth;
        _deadNV.Value = false;
    }

    [Rpc(SendTo.Everyone)]
    private void OnDamagedRpc()
    {
        OnDamaged.Invoke();
    }

    public void Initialize(int round)
    {
        int effectiveRound = Mathf.Max(1, round);
        float healthMultiplier = 1f + _healthPerRound * (effectiveRound - 1);
        _maxHealth = Mathf.Max(1, Mathf.RoundToInt(_baseMaxHealth * healthMultiplier));
    }
}
