using System.Linq;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 4;

    private bool _initialized;
    private CharacterController _controller;

    private Vector3 _velocity;

    public void Initialize()
    {
        _controller = GetComponent<CharacterController>();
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

        _controller.Move(_velocity * Time.deltaTime);
        
        Vector3 direction = (position - transform.position).normalized;
        _velocity.x = direction.x * _moveSpeed;
        _velocity.z = direction.z * _moveSpeed;
    }
}
