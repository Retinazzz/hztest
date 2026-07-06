using System;
using UnityEngine;

[Serializable]
public class Splitter
{
    private static int _minAmountToSpawn = 2;
    private static int _maxAmountToSpawn = 6;    

    public Cube[] Split(Cube cube)
    {
        int spawnAmount = UnityEngine.Random.Range(_minAmountToSpawn, _maxAmountToSpawn);
        Cube[] hitCubes = new Cube[spawnAmount];
        cube.transform.localScale /= 2;

        for (int i = 0; i < spawnAmount; i++)
        {
            Cube newCube = UnityEngine.Object.Instantiate(cube);                        
            hitCubes[i] = newCube;
        }

        return hitCubes;
    }
}
