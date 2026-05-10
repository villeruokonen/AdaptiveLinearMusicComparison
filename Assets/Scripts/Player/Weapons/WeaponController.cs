using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    public bool CanShoot { get; set; }

    [SerializeField] private HeldWeapon _heldWeapon;

    [SerializeField] private float _fireRate = 0.2f;

    private bool _firing;

    private WeaponInput _input;

    public void Start()
    {
        Initialize();
    }

    public void OnDestroy()
    {
        _input?.Dispose();
    }

    private void Initialize()
    {
        _input = new WeaponInput();
        _input.Enable();

        _input.Shooting.Fire.performed += OnFirePerformed;
        _input.Shooting.Fire.canceled += OnFireCanceled;

        CanShoot = true;
    }

    private void OnFirePerformed(InputAction.CallbackContext context)
    {
        if (!CanShoot)
            return;

        if (context.performed && !_firing)
        {
            _firing = true;
            StartFiring();
        }
    }

    private void OnFireCanceled(InputAction.CallbackContext context)
    {
        StopFiring();
    }

    private void StartFiring()
    {
        StartCoroutine(FiringRoutine());
    }

    private void StopFiring()
    {
        _firing = false;
    }

    private IEnumerator FiringRoutine()
    {
        while (_firing && CanShoot)
        {
            FireHeldWeapon();

            yield return new WaitForSeconds(_fireRate);
        }
    }

    private void FireHeldWeapon()
    {
        _heldWeapon.Shoot();
    }
}
