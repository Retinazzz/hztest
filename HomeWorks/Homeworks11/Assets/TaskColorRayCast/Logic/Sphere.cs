using UnityEngine;

public class Sphere : MonoBehaviour, IRaycastHittable
{
    [SerializeField] private Renderer _renderer;

    private Color _defaultColor = Color.white;

    public void OnRaycastIn()
    {
        _renderer.material.color = Random.ColorHSV();
    }

    public void OnRaycastOut()
    {
        _renderer.material.color = _defaultColor;        
    }    
}
