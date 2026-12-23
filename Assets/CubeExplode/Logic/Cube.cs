using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private Roller _roller;
    [SerializeField] private Splitter _splitter;
    [SerializeField] private Exploder _exploder;

    public Rigidbody Rb { get; private set; }

    private void Awake()
    {
        Rb = GetComponent<Rigidbody>();
    }
    
    private void OnMouseDown()
    {
        TrySplit();        
        Destroy(gameObject);
    }

    private void TrySplit()
    {
        if (_roller.Roll() == true)
        {
            _roller.DecreaseChance();
            Cube[] newCubes = _splitter.Split(this);            
            _exploder.Explosion(newCubes, this);
        }        
    }    
}
