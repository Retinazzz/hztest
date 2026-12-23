using UnityEngine;

public class OldPlayerCube : MonoBehaviour
{
    private const KeyCode MOVE_RIGHT_KEY = KeyCode.RightArrow;
    private const KeyCode MOVE_LEFT_KEY = KeyCode.LeftArrow;

    [SerializeField] private Transform _playerTransform;
    [SerializeField] private float _stepAmount = 2f;
    [SerializeField] private Renderer _renderer;
    [SerializeField] private bool _isNextColorBlue = true;       

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (Input.GetKeyDown(MOVE_RIGHT_KEY))
        {
            _playerTransform.position += new Vector3(_stepAmount, 0, 0);
        }

        if (Input.GetKeyDown(MOVE_LEFT_KEY))
        {
            _playerTransform.position -= new Vector3(_stepAmount, 0, 0);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.TryGetComponent<IObstacle>(out _))
        {
            SwitchColor();
        }        
    }

    private void SwitchColor()
    {
        if (_isNextColorBlue)
        {
            _renderer.material.color = Color.blue;            
        }
        else
        {
            _renderer.material.color = Color.red;
        }

        _isNextColorBlue = !_isNextColorBlue;  
    }
}
