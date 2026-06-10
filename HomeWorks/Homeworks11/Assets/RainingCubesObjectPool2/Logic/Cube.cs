using System;
using System.Collections;
using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _defaultTimeToLive = 2f;

    [Range(0f, 3f)]
    private float _addedSeconds;

    private float _timeToLive = 0f;
    private bool _isPlatformHitted = false;

    private Action<Cube> _returnToPool;      

    private void OnDisable()
    {        
        _timeToLive = _defaultTimeToLive;
        _isPlatformHitted = false;
        ResetColor();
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
        _timeToLive = _defaultTimeToLive + _addedSeconds;        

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

    public void PlatformHit()
    {
        if (_isPlatformHitted == false)
        {
            _isPlatformHitted = true;
            SwitchColor();
            StartCoroutine(DyeByTimer());
        }
    }
}