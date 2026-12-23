using UnityEngine;

public class Capsule : MonoBehaviour, IRaycastHittable
{
    [SerializeField] private Renderer _playerRenderer;
    
    private Color _defaultPlayerColor = Color.cyan;

    public void OnRaycastIn()
    {
        _playerRenderer.material.color = Random.ColorHSV();
    }

    public void OnRaycastOut()
    {
        _playerRenderer.material.color = _defaultPlayerColor;
    }    
}
