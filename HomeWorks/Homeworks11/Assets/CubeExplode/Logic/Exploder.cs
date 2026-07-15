using System;
using UnityEngine;

[Serializable]
public class Exploder
{
    private float _radiusExplosion = 200f;
    private float _explosionForce = 700f;    

    public void Explosion(Cube[] hitCubes, Cube cube)
    {
        foreach (Cube hitted in hitCubes)
        {
            if (hitted.Rb != null)
            {
                hitted.Rb.AddExplosionForce(_explosionForce, cube.transform.position, _radiusExplosion);
            }
        }
    }
}
