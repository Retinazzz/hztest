using UnityEngine;

public class Collector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("TriggerEntered");
        if (collision.TryGetComponent(out ICollectable collectable))
        {
            collectable.OnCollect();
        }
    }
}
