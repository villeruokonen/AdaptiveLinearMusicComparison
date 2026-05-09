using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : NetworkBehaviour
{
    public bool CanMove { get; set; }

    [SerializeField] private float _speed = 5;

    private PlayerAiming _aiming;
    private PlayerMovement _movement;

    private CharacterController _controller;

    private Vector3 _lastMovement;

    private ControlInput _input;

    private Vector3 _velocity;

    private Quaternion _targetRotation;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            return;
        }

        Initialize();
    }

    public override void OnDestroy()
    {
        _input?.Dispose();
    }

    private void Initialize()
    {
        var input = new ControlInput();
        input.Enable();

        _aiming = new PlayerAiming(input);
        _movement = new PlayerMovement(input);
    }

    private void Update()
    {
        if (!IsOwner)
        {
            return;
        }

        Vector3 desiredMovement = _movement.GetMovement();

        if (CanMove && desiredMovement.sqrMagnitude > 0.01f)
        {
            _lastMovement = Vector3.Lerp(_lastMovement, desiredMovement.normalized * _speed, Time.deltaTime * 15);
        }
        else
        {
            _lastMovement = Vector3.Lerp(_lastMovement, Vector3.zero, Time.deltaTime * 15);
        }

        if (CanMove)
        {
            Vector3 aimDirection = _aiming.GetAimDirection();
            _targetRotation = Quaternion.LookRotation(aimDirection);
        }

        if (_controller.isGrounded)
        {
            _velocity.y = Physics.gravity.y;
        }
        else _velocity.y += Physics.gravity.y * Time.deltaTime;

        _velocity.x = _lastMovement.x;
        _velocity.z = _lastMovement.z;

        _controller.Move(_velocity * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, Time.deltaTime * 50f);
    }
}
