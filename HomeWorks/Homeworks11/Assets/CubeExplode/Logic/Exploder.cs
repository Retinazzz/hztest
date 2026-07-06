using System;
using UnityEngine;

[Serializable]
public class Exploder
{
    private static float _radiusExplosion = 100f;
    private static float _explosionForce = 400f;

    [SerializeField] private Cube _cube;

    public void Explosion(Cube[] hitCubes)
    {
        foreach (Cube hitted in hitCubes)
        {
            Rigidbody hittedBody = hitted.GetComponent<Rigidbody>();

            if (hittedBody != null)
            {
                hittedBody.AddExplosionForce(_explosionForce, _cube.transform.position, _radiusExplosion);
            }
        }
    }
}
