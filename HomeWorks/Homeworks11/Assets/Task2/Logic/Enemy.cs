using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;   

    public Vector3 Target { get; set; }    

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, Target, _speed * Time.deltaTime);
    }

    public void GetTarget(Vector3 target)
    {
        Target = target;
    }
}
