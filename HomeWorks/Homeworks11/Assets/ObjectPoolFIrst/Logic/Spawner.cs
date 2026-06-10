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
            InitEnemy(newEnemy);

            yield return new WaitForSeconds(_spawnInterval);
        }        
    }

    private void InitEnemy(Enemy enemy)
    {
        enemy.transform.position = _spawnerPos.position;
        enemy.SetTarget(_target);
        enemy.SetReturner(_enemyPool.Put);
        enemy.StartCoroutine(enemy.MoveToTarget());
    }

    public Transform SetStartingPosition()
    {
        return _spawnerPos;
    }
}
