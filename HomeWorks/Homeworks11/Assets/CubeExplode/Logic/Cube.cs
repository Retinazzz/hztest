using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private Roller _roller;
    [SerializeField] private Splitter _splitter;
    [SerializeField] private Exploder _exploder;
    private Cube[] _newCubes;    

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
            _newCubes = _splitter.Split(this);            
            _exploder.Explosion(_newCubes);
        }        
    }    
}
