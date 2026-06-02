using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;    

    private Action<Enemy> _returnToPool;

    public Transform Target { get; private set; }    

    public IEnumerator MoveToTarget()
    {
        while (transform.position != Target.position)
        {
            transform.position = Vector3.MoveTowards(transform.position, Target.position, _speed * Time.deltaTime);
            
            if (transform.position == Target.position)
            {
                Return();
            }

            yield return null;
        }        
    }

    public void SetTarget(Transform target)
    {
        Target = target;
    }

    public void SetReturner(Action<Enemy> action)
    {
        _returnToPool = action;
    }

    public void Return()
    {
        _returnToPool(this);
    }    
}