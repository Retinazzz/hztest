using UnityEngine;

public class Cube : MonoBehaviour
{
    private const int DEFAULT_CHANCE_TO_SPLIT = 100;        
    
    private bool _isSplitAllowed = true;

    public int ChanceToSplit = 100;

    private void OnMouseDown()
    {
        Roll();
    }

    private void Roll()
    {
        if (Random.Range(0, DEFAULT_CHANCE_TO_SPLIT) <= ChanceToSplit)
        {
            Splitter.Split(this);
        }

        Destroy(gameObject);
    }    
}
