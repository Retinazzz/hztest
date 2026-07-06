using System;
using UnityEngine;

[Serializable]
public class Roller
{
    [SerializeField] private int _chanceToSplit = 100;    

    public bool Roll()
    {        
        return UnityEngine.Random.Range(0, 100) <= _chanceToSplit;
    }

    public void DecreaseChance()
    {
        _chanceToSplit /= 2;
    }
}
