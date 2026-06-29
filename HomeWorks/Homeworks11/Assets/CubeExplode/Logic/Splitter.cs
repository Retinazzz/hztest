using UnityEngine;

public class Splitter
{
    private static int _minAmountToSpawn = 2;
    private static int _maxAmountToSpawn = 6;
    private static float _radiusExplosion = 100f;
    private static float _explosionForce = 400f;   

    public static void Split(Cube cube)
    {
        int spawnAmount = Random.Range(_minAmountToSpawn, _maxAmountToSpawn);
        Cube[] hitCubes = new Cube[spawnAmount];
        
        for (int i = 0; i < spawnAmount; i++)
        {
            Cube newCube = Object.Instantiate(cube);
            newCube.transform.localScale /= 2;
            newCube.ChanceToSplit /= 2;
            hitCubes[i] = newCube;
        }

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
