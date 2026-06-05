using System;
using UnityEngine;

public class Platform : MonoBehaviour, IObstacle
{
    public static event Action OnHit;

    private void OnCollisionEnter(Collision collision)
    {
        OnHit?.Invoke();
    }
}
