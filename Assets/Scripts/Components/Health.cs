using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IDamageable
{
    public UnityEvent OnDeath = new();
    public UnityEvent OnResurrect = new();
    public UnityEvent OnDamaged = new();

    public bool IsDead => _isDead;

    public int MaxHealth => _maxHealth;

    public int CurrentHealth
    {
        get => _health;
        set => _health = value;
    }

    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private float _healthPerRound = 0.15f;

    [SerializeField] private float _minDamageInterval = 0.5f;

    private int _baseMaxHealth;

    private float _damageIntervalTimer;

    private bool _canTakeDamage = true;

    private bool _isDead;

    private int _health;

    private void Awake()
    {
        _baseMaxHealth = _maxHealth;
    }

    public void Start()
    {
        ResetHealth();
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
        if (IsDead)
            return;

        if (!_canTakeDamage)
            return;

        _damageIntervalTimer = 0;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damageAmount);

        if (CurrentHealth == 0)
        {
            _isDead = true;
            OnDeath.Invoke();
        }

        OnDamaged.Invoke();
    }

    public void ResetHealth()
    {
        CurrentHealth = _maxHealth;
        _isDead = false;
        OnResurrect.Invoke();
    }

    public void Initialize(int round)
    {
        int effectiveRound = Mathf.Max(1, round);
        float healthMultiplier = 1f + _healthPerRound * (effectiveRound - 1);
        _maxHealth = Mathf.Max(1, Mathf.RoundToInt(_baseMaxHealth * healthMultiplier));
    }
}
