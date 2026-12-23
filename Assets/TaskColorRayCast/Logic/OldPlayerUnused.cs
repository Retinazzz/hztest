using UnityEngine;

public class OldPlayerUnused : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _moveSpeed = 5f;    
    
    private Color _defaultColor = Color.cyan;    
    private int _rayLength = 20;
    private IRaycastHittable _cachedTarget = null;

    private void Start()
    {
        _renderer.material.color = _defaultColor;
    }

    private void Update()
    {       
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        transform.position += Vector3.right * horizontalInput * _moveSpeed * Time.deltaTime;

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

    private void CastRay()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        IRaycastHittable newTarget = null;

        if (Physics.Raycast(ray, out RaycastHit hit, _rayLength))
            hit.collider.TryGetComponent(out newTarget);

        if (_cachedTarget != newTarget)
        {
            _cachedTarget?.OnRaycastOut();
            _cachedTarget = newTarget;
            _cachedTarget?.OnRaycastIn();
        }

        Debug.DrawRay(ray.origin, ray.direction * _rayLength, Color.yellow);
    }

}
