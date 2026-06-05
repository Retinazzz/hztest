using UnityEngine;

public class TargetMove : MonoBehaviour
{
    [SerializeField] private Transform _targetFirst;
    [SerializeField] private Transform _targetSecond;
    [SerializeField] private float _speed = 3f;    

    private Transform _currentTarget;    

    private void Awake()
    {
        _currentTarget = _targetSecond;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _currentTarget.position, _speed * Time.deltaTime);

        if (transform.position == _currentTarget.position)
        {
            SwitchTarget();      
        }
    }

    private void SwitchTarget()
    {
        if (_currentTarget == _targetFirst)
        {
            _currentTarget = _targetSecond;
        }
        else
        {
            _currentTarget = _targetFirst;
        }
    }
}
