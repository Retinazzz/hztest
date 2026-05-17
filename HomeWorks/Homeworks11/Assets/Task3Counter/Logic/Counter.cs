using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    private const KeyCode LEFT_MOUSE_CLICK = KeyCode.Mouse0;

    [SerializeField] private float _timer = 0.5f;

    private int _count = 0;
    private bool _isCounterActive = false;

    private void Update()
    {
        if (Input.GetKeyDown(LEFT_MOUSE_CLICK))
        {
            Debug.Log("LeftMouseClicked!!");
            SwitchCounterActivation();
        }
    }

    private IEnumerator Count()
    {
        while (_isCounterActive == true)
        {
            yield return new WaitForSeconds(_timer);
            
            _count++;
            Debug.Log("Count = " + _count);
        }
    }

    private void SwitchCounterActivation()
    {
        _isCounterActive = !_isCounterActive;
        StartCoroutine(Count());
    }
}
