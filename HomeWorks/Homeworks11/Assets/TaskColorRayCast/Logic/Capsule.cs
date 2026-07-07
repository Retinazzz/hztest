using UnityEngine;

public class Capsule : MonoBehaviour, IRaycastHittable
{
    [SerializeField] private Player _player;

    public void OnRaycastIn()
    {
        _player.ChangeColor();
    }

    public void OnRaycastOut()
    {
        _player.ReturnColor();
    }    
}
