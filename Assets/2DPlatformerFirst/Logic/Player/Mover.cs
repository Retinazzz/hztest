using System;
using UnityEngine;

[Serializable]
public class Mover
{
    [SerializeField] private Rigidbody2D _playerRB;
    [SerializeField] private Transform _characterTransform;

    private float _moveSpeed = 5f;

    public float HorizontalInput { get; private set; }

    public void Update() =>
        _characterTransform.localRotation.Set(HorizontalInput, 0, 0, 0);

    public void FixedUpdate()
    {
        Vector2 currentVelocity = _playerRB.linearVelocity;
        currentVelocity.x = HorizontalInput * _moveSpeed;
        _playerRB.linearVelocity = currentVelocity;
    }

    public void OnMoveChanged(float x)
    {
        HorizontalInput = x;
        Debug.Log(HorizontalInput);
    }
}
