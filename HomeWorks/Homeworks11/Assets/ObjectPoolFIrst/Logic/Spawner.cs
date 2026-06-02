using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Transform _target;    
    [SerializeField] private float _spawnInterval = 3f;
    [SerializeField] private Transform _spawnerPos;
    [SerializeField] private PoolObject _enemyPool;
   
    private void Start()
    {
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            Enemy newEnemy = _enemyPool.Get();
            newEnemy.transform.position = _spawnerPos.position;
            newEnemy.SetTarget(_target);
            newEnemy.SetReturner(_enemyPool.Put);
            newEnemy.StartCoroutine(newEnemy.MoveToTarget());

            yield return new WaitForSeconds(_spawnInterval);
        }        
    }

    public Transform SetStartingPosition()
    {
        return _spawnerPos;
    }
}
