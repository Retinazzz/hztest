using System;
using UnityEngine;

[Serializable]
public class Roller
{
    private int _chanceToSplit = 100;
    private bool _isSplitAllowed = true;

    public bool Roll()
    {        
        if (UnityEngine.Random.Range(0, 100) <= _chanceToSplit)
        {
           _isSplitAllowed = true;           
        }
        else
        {
            _isSplitAllowed = false;
        }

        _chanceToSplit /= 2;
        return _isSplitAllowed;
    }
}
