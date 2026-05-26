using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class PoolObject
{
    private readonly List<Enemy> _objects = new();
    [SerializeField] private Enemy _prefab;

    public Enemy Get()
    {
        var obj = _objects.FirstOrDefault(x => !x.isActiveAndEnabled);

        if (obj == null)
        {
            obj = Create();
            Put(obj);
        }
        
        obj.gameObject.SetActive(true);
        return obj;
    }

    public void Put(Enemy obj)
    {        
        obj.gameObject.SetActive(false);
        _objects.Add(obj);
    }

    private Enemy Create()
    {
        return GameObject.Instantiate(_prefab);
    }
}