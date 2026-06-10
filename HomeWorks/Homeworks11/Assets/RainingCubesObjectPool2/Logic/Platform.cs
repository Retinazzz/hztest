using UnityEngine;

public class Platform : MonoBehaviour, IObstacle
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Cube cube))
        {
            cube.PlatformHit();
        }        
    }
}
