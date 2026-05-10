using System;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(PlayerController), typeof(WeaponController), typeof(Health))]
public class Player : MonoBehaviour, IEnemyTargetable
{
    public Vector3 Position => transform.position;

    public bool IsValidTarget => !_health.IsDead;

    public Health Health => _health;

    private Health _health;

    [SerializeField] private HUD _hud;

    [SerializeField] private GameObject _model;

    private PlayerController _controller;
    private WeaponController _weapon;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _controller = GetComponent<PlayerController>();
        _weapon = GetComponent<WeaponController>();
    }

    private void Start()
    {
        _health.OnDamaged.AddListener(OnTakeDamage);
        _health.OnDeath.AddListener(OnDeath);
        _health.OnResurrect.AddListener(OnResurrect);
    }

    private void OnResurrect()
    {
        _controller.CanMove = true;
        _weapon.CanShoot = true;

        _model.transform.eulerAngles = new Vector3(0, 0, 0);
    }

    private void OnDeath()
    {
        _controller.CanMove = false;
        _weapon.CanShoot = false;
        _model.transform.eulerAngles = new Vector3(-90, 0, 0);
    }

    private void OnTakeDamage()
    {
        _hud.DamageEffect.ShowDamageFlash();
        _hud.Healthbar.value = (float)_health.CurrentHealth / _health.MaxHealth;
    }
}
