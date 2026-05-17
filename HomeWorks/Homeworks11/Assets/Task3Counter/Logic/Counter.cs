using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private float _timer = 0.5f;
    private int _count = 0;
    private bool _isCounterActive = false;    

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Debug.Log("LeftMouseClicked!!");
            SwitchCounterActivation();
        }
    }

    private IEnumerator PeriodicCount()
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
        StartCoroutine(PeriodicCount());
    }
}
