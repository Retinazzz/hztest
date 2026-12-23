using System;
using System.Collections;
using UnityEngine;

public class Cube1212 : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;    

    [Range(0f, 3f)]
    [SerializeField] private float _lifeTimeInSeconds;

    private float _currentLifeTimeInSeconds = 0f;
    private bool _isPlatformHitted = false;

    private Action<OldPlayerCube> _returnToPool;      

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
        _currentLifeTimeInSeconds = _lifeTimeInSeconds;        

        yield return new WaitForSeconds(_currentLifeTimeInSeconds);

        Return();                
    }

    public void SetReturner(Action<OldPlayerCube> action)
    {
        _returnToPool = action;
    }

    private void Return()
    {        
        //_returnToPool();
        StopCoroutine(DyeByTimer());
    }    
}