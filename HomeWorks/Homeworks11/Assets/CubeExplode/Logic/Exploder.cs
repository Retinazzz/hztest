using System;
using UnityEngine;

[Serializable]
public class Exploder
{
    private static float _radiusExplosion = 100f;
    private static float _explosionForce = 400f;    

    public void Explosion(Cube[] hitCubes, Cube cube)
    {
        foreach (Cube hitted in hitCubes)
        {
            Rigidbody hittedBody = hitted.GetComponent<Rigidbody>();

            if (hittedBody != null)
            {
                hittedBody.AddExplosionForce(_explosionForce, cube.transform.position, _radiusExplosion);
            }
        }
    }
}
