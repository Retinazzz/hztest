using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class PoolObject
{
    private readonly Queue<Enemy> _objects = new ();
    [SerializeField] private Enemy _prefab;

    public Enemy Get()
    {        
        if (_objects.Count == 0)
        {
            Enemy obj = Create();
            Put(obj);
        }
        
        Enemy gotObj = _objects.Dequeue();
        gotObj.gameObject.SetActive(true);
        return gotObj;
    }

    public void Put(Enemy obj)
    {        
        obj.gameObject.SetActive(false);
        _objects.Enqueue(obj);
    }

    private Enemy Create()
    {
        return GameObject.Instantiate(_prefab);
    }
}