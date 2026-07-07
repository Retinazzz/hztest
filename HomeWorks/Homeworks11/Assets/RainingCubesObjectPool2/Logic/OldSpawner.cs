using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class OldSpawner1212 : MonoBehaviour
{
    private const float MIN_RANDOM_RANGE = -3f;
    private const float MAX_RANDOM_RANGE = 3f;

    [SerializeField] private Transform _startPoint;
    [SerializeField] private OldPlayerCube _cubePrefab;
    [SerializeField] private int _poolCapacity = 3;
    [SerializeField] private int _poolSize = 10;
    [SerializeField] private float _oldSpawnInterval = 0.5f;

    private ObjectPool<OldPlayerCube> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<OldPlayerCube>(
        createFunc: () => Instantiate(_cubePrefab),
        actionOnGet: (obj) => ActionOnGet(obj),
        actionOnRelease: (obj) => ActionOnRelease(obj),
        actionOnDestroy: (obj) => Destroy(obj),
        defaultCapacity: _poolCapacity,
        maxSize: _poolSize);        
    }

    private void Start()
    {
        StartCoroutine(OldSpawn());
    }

    private void ActionOnGet(OldPlayerCube cube)
    {        
        cube.gameObject.SetActive(true);
    }

    private void ActionOnRelease(OldPlayerCube cube)
    {
        cube.gameObject.SetActive(false);
    }

    private IEnumerator OldSpawn()
    {
        while (true)
        {
            OldPlayerCube cube = _pool.Get();
            //cube.SetReturner(_pool.Release);
            cube.transform.position = _startPoint.position + new Vector3(Random.Range(MIN_RANDOM_RANGE, MAX_RANDOM_RANGE), 0, 0);

            yield return new WaitForSeconds(_oldSpawnInterval);
        }        
    }
}
