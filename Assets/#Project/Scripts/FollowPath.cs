using UnityEditor.Rendering;
using UnityEditor.Search;
using UnityEngine;

public class FollowPath : MonoBehaviour
{

    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float travelTime;

    private float startTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = startPoint.position;
        startTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        float t = (Time.time - startTime) / travelTime;
        transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);
    }
}









