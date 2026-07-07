using UnityEngine;

public class Sphere : MonoBehaviour, IRaycastHittable
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Player _player;
    private Color _defaultSphereColor = Color.green;
    private Color _selectedSphereColor = Color.red;

    public void OnRaycastIn()
    {
        _renderer.material.color = _selectedSphereColor;
    }

    public void OnRaycastOut()
    {
        _renderer.material.color = _defaultSphereColor;
        _player.ReturnColor();
    }    
}
