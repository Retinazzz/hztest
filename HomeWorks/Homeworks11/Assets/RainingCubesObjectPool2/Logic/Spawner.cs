using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float _minRandomRange = -3f;
    [SerializeField] private float _maxRandomRange = 3f;
    [SerializeField] private Transform _startPoint;
    [SerializeField] private Cube _cube;
    [SerializeField] private int _poolCapacity = 3;
    [SerializeField] private int _poolSize = 10;
    [SerializeField] private float _spawnInterval = 0.5f;

    private ObjectPool<Cube> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Cube>(
        createFunc: () => Instantiate(_cube),
        actionOnGet: (obj) => ActionOnGet(obj),
        actionOnRelease: (obj) => ActionOnRelease(obj),
        actionOnDestroy: (obj) => Destroy(obj),
        defaultCapacity: _poolCapacity,
        maxSize: _poolSize);        
    }

    private void Start()
    {
        StartCoroutine(Spawn());
    }

    private void ActionOnGet(Cube cube)
    {        
        cube.gameObject.SetActive(true);
    }

    private void ActionOnRelease(Cube cube)
    {
        cube.gameObject.SetActive(false);
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            Cube cube = _pool.Get();
            cube.SetReturner(_pool.Release);
            cube.transform.position = _startPoint.position + new Vector3(Random.Range(_minRandomRange, _maxRandomRange), 0, 0);

            yield return new WaitForSeconds(_spawnInterval);
        }        
    }
}
