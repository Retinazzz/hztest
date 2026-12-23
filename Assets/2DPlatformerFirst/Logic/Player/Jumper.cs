using System;
using UnityEngine;

[Serializable]
public class Jumper
{
    [SerializeField] private Rigidbody2D _playerRB;
    
    private float _jumpForce = 10f;

    public void OnJump()
    {
        _playerRB.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);        
    }   
}
