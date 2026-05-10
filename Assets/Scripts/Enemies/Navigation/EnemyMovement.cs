using System.Linq;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 4;
    [SerializeField] private float _moveSpeedPerRound = 0.12f;

    private float _baseMoveSpeed;

    private bool _initialized;
    private CharacterController _controller;

    private Vector3 _velocity;

    private void Awake()
    {
        _baseMoveSpeed = _moveSpeed;
    }

    public void Initialize(int round)
    {
        _controller = GetComponent<CharacterController>();
        int effectiveRound = Mathf.Max(1, round);
        float speedMultiplier = 1f + _moveSpeedPerRound * (effectiveRound - 1);
        _moveSpeed = _baseMoveSpeed * speedMultiplier;
        _initialized = true;
    }

    public void MoveTowards(Vector3 position)
    {
        if (!_initialized)
        {
            return;
        }

        if (!_controller.enabled)
        {
            return;
        }

        if (_controller.isGrounded)
        {
            _velocity.y = Physics.gravity.y;
        }
        else _velocity.y += Physics.gravity.y * Time.deltaTime;

        // Calculate horizontal movement direction and velocity first
        Vector3 toTarget = position - transform.position;
        Vector3 horizontal = new Vector3(toTarget.x, 0f, toTarget.z);
        Vector3 direction = horizontal.normalized;

        _velocity.x = direction.x * _moveSpeed;
        _velocity.z = direction.z * _moveSpeed;

        // Face the direction of movement (only if we have a meaningful direction)
        if (horizontal.sqrMagnitude > 0.0001f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = target;
        }

        // Apply movement
        _controller.Move(_velocity * Time.deltaTime);
    }
}
