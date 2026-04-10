using System;
using System.Collections;
using UnityEngine;

public class GoodSpawner : MonoBehaviour
{
    [SerializeField] private Vector3 _target;
    [SerializeField] private Enemy _enemy;
    [SerializeField] private float _spawnInterval = 3f;    

    private void Start()
    {
        StartCoroutine(Create());
    }

    private IEnumerator Create()
    {
        while (true)
        {            
            Enemy newEnemy = Instantiate(_enemy, transform.position, Quaternion.identity);
            newEnemy.GetTarget(_target);          
            yield return new WaitForSeconds(_spawnInterval);
        }
    }
}
