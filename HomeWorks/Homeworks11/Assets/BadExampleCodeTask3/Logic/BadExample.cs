using UnityEngine;

public class BadExample : MonoBehaviour
{
    private int _numberOfPlaceInArrayPlaces;
    private Transform _allPlacesPoint;
    private Transform[] _arrayPlaces;
    private float _speed;
    
    private void Start()
    {
        _arrayPlaces = new Transform[_allPlacesPoint.childCount];

        for (int i = 0; i< _allPlacesPoint.childCount; i++)
        {
            _arrayPlaces[i] = _allPlacesPoint.GetChild(i).GetComponent<Transform>();
        }
    }
    
    private void Update()
    {
        var pointByNumberInArray = _arrayPlaces[_numberOfPlaceInArrayPlaces];
        transform.position = Vector3.MoveTowards(transform.position, pointByNumberInArray.position, _speed * Time.deltaTime);
        if (transform.position == pointByNumberInArray.position)
        {
            TakeNextPlace();
        }
    }

    public Vector3 TakeNextPlace()
    {
        _numberOfPlaceInArrayPlaces++;
        if (_numberOfPlaceInArrayPlaces == _arrayPlaces.Length)
        {
            _numberOfPlaceInArrayPlaces = 0;
        }

        var thisPointVector = _arrayPlaces[_numberOfPlaceInArrayPlaces].transform.position;
        transform.forward = thisPointVector - transform.position;
        return thisPointVector;
    }
}