using System;
using System.Collections;
using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _lifeTimeInSeconds = 2f;

    [Range(0f, 3f)]
    [SerializeField] private float _addedSeconds;

    private float _currentLifeTimeInSeconds = 0f;
    private bool _isPlatformHitted = false;

    private Action<Cube> _returnToPool;      

    private void OnDisable()
    {        
        _currentLifeTimeInSeconds = _lifeTimeInSeconds;
        _isPlatformHitted = false;
        ResetColor();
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
        _currentLifeTimeInSeconds = _lifeTimeInSeconds + _addedSeconds;        

        yield return new WaitForSeconds(_currentLifeTimeInSeconds);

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