using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _rotateSpeed = 1f;        
    private Color _defaultColor = Color.cyan;
    private Color _changedColor = Color.black;
    private int _rayLength = 20;
    private IRaycastHittable _cachedTarget = null;

    private void Start()
    {
        _renderer.material.color = _defaultColor;
    }

    private void Update()
    {       
        float horizontalInput = Input.GetAxis("Horizontal");
        
        if (horizontalInput != 0)
        {
            Vector3 move = transform.position * _moveSpeed * Time.deltaTime;
            transform.Translate(move);
        }

        if (horizontalInput > 0)
        {
            transform.eulerAngles = new Vector3(0, 90, 0);            
        }
        else if (horizontalInput < 0)
        {
            transform.eulerAngles = new Vector3(0, 270, 0);            
        }  

        CastRay();
    }

    public void ChangeColor()
    {
        _renderer.material.color = _changedColor;
    }

    public void ReturnColor()
    {
        _renderer.material.color = _defaultColor;
    }

    private void CastRay()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.TryGetComponent(out IRaycastHittable newSelected))
            {
                if (_cachedTarget != newSelected)
                {
                    if (_cachedTarget != null)
                    {
                        _cachedTarget.OnRaycastOut();
                    }

                    _cachedTarget = newSelected;
                    _cachedTarget.OnRaycastIn();
                }
            }
        }

        Debug.DrawRay(ray.origin, ray.direction * _rayLength, Color.yellow);
    }    
}
