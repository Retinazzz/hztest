using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private float _stepAmount = 2f;
    [SerializeField] private Renderer _renderer;
    [SerializeField] private bool _isNextColorBlue = true;
    private Color _blue = Color.blue;
    private Color _red = Color.red;    

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            _playerTransform.position += new Vector3(_stepAmount, 0, 0);
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            _playerTransform.position -= new Vector3(_stepAmount, 0, 0);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        SwitchColor();
    }

    private void SwitchColor()
    {
        if (_isNextColorBlue)
        {
            _renderer.material.color = _blue;            
        }
        else
        {
            _renderer.material.color = _red;
        }

        _isNextColorBlue = !_isNextColorBlue;  
    }
}
