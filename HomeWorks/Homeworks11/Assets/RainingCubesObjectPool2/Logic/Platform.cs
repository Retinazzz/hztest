using UnityEngine;

public class Platform : MonoBehaviour, IObstacle
{
    private void OnCollisionEnter(Collision collision)
    {
        Cube cube = collision.gameObject.GetComponent<Cube>();

        if (cube != null)
        {
            cube.PlatformHit();
        }
    }
}
