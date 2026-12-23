using System;
using UnityEngine;

[Serializable]
public class Roller
{
    private const int MIN_RANDOM_RANGE = 0;
    private const int MAX_RANDOM_RANGE = 100;

    [SerializeField] private int _chanceToSplit = 100;    

    public bool Roll()
    {        
        return UnityEngine.Random.Range(MIN_RANDOM_RANGE, MAX_RANDOM_RANGE) <= _chanceToSplit;
    }

    public void DecreaseChance()
    {
        _chanceToSplit /= 2;
    }
}
