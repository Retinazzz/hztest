using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Cube : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _defaultTimeToLive = 2f;
    [SerializeField] private float _minAddedSeconds = 0f;
    [SerializeField] private float _maxAddedSeconds = 3f;

    private float _timeToLive = 0f;
    private int _collisionEntersCount = 0;

    private Action<Cube> _returnToPool;

    private void OnEnable()
    {
        Platform.OnHit += PlatformHit;
    }    

    private void OnDisable()
    {
        Platform.OnHit -= PlatformHit;
        _timeToLive = _defaultTimeToLive;
        _collisionEntersCount = 0;
        ResetColor();
    }

    private void PlatformHit()
    {
        if (_collisionEntersCount < 1)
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

    private void ResetColor()
    {
        _renderer.material.color = Color.blue;
    }

    private IEnumerator DyeByTimer()
    {
        _timeToLive = _defaultTimeToLive + Random.Range(_minAddedSeconds, _maxAddedSeconds);        

        yield return new WaitForSeconds(_timeToLive);

        Return();                
    }

    public void SetReturner(Action<Cube> action)
    {
        _returnToPool = action;
    }

    private void Return()
    {        
        _returnToPool(this);
        StopCoroutine(DyeByTimer());
    }    
}