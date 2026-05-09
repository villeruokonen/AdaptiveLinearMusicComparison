using Unity.Netcode;
using UnityEngine;

public class HeldWeapon : NetworkBehaviour
{
    [SerializeField] private Transform _shotOrigin;
    [SerializeField] private WeaponModel _model;

    [SerializeField] private LayerMask _layerMask;

    [SerializeField] private float _sphereCastRadius = 0.05f;
    [SerializeField] private int _minDamage = 10;
    [SerializeField] private int _maxDamage = 15;

    private Vector3 _lastOrigin;
    private Vector3? _lastHit;

    public void Shoot()
    {
        if (IsServer)
        {
            Ray ray = new(_shotOrigin.position, _shotOrigin.forward);
            _lastOrigin = _shotOrigin.position;
            if (Physics.SphereCast(ray, radius: _sphereCastRadius, maxDistance: 200, hitInfo: out var hit, layerMask: _layerMask))
            {
                if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.Damage(Random.Range(_minDamage, _maxDamage));
                    _lastHit = hit.point;
                }
                else _lastHit = null;
            }
        }

        _model.PlayShotEffects();
    }

    private void OnDrawGizmos()
    {
        if (_lastHit.HasValue)
        {
            Gizmos.DrawLine(_lastOrigin, _lastHit.Value);
        }
    }
}
