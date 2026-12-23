using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Mover _mover;
    [SerializeField] private Jumper _jumper;
    private InputService _inputService;

    public Rigidbody Rb { get; private set; }

    private void Awake()
    {
        _inputService = new();
        _inputService.Initialize();
    }

    private void Start()
    {
        _inputService.OnMoveChanged += _mover.OnMoveChanged;
        _inputService.OnJumpPressed += _jumper.OnJump;
    }

    private void Update()
    {
        _mover.Update();
    }

    private void FixedUpdate()
    {
        _mover.FixedUpdate();
    }

    private void OnDestroy()
    {
        if (_inputService is not null)
        {
            _inputService.OnMoveChanged -= _mover.OnMoveChanged;
            _inputService.OnJumpPressed -= _jumper.OnJump;
        }

        _inputService = null;
    }
}