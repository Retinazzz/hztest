using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Cube : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _timeToLive = 2f;

    private int _collisionEntersCount = 0;

    private Action<Cube> _returnToPool;

    private void OnCollisionEnter(Collision collision)
    {        
        if (collision.gameObject.TryGetComponent<IObstacle>(out _) && (_collisionEntersCount < 1))
        {
            _collisionEntersCount++;
            SwitchColor();            
            StartCoroutine(DyeByTimer());
        }
    }

    private void SwitchColor()
    {       
        _renderer.material.color = Color.red;        
    }

    private IEnumerator DyeByTimer()
    {
        _timeToLive += Random.Range(0f, 3f);        

        yield return new WaitForSeconds(_timeToLive);

        Return();                
    }

    public void SetReturner(Action<Cube> action)
    {
        _returnToPool = action;
    }

    public void Return()
    {        
        _returnToPool(this);
        StopCoroutine(DyeByTimer());
    }
}