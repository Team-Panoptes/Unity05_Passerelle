using System.Collections;
using UnityEditor.Rendering;
using UnityEditor.Search;
using UnityEngine;

public class FollowPath : MonoBehaviour
{

    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float travelTime;

    private float startTime;
    private Coroutine coroutine;
    private bool coroutineRunning;

    IEnumerator MoveBetweenPoints()
    {
        coroutineRunning = true;
        startTime = Time.time;
        transform.position = startPoint.position;
        float t;

        while (Time.time - startTime < travelTime)
        {
            t = (Time.time - startTime) / travelTime;
            transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);
            yield return true;
        }

        transform.position = endPoint.position;
        coroutineRunning = false;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // transform.position = startPoint.position;
        // startTime = Time.time;

        coroutine = StartCoroutine(MoveBetweenPoints());

    }

    // Update is called once per frame
    void Update()
    {
        // float t = (Time.time - startTime) / travelTime;
        // transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);

        // if (transform.position == endPoint.position)
        // {
        //     Transform tmp = endPoint;
        //     endPoint = startPoint;
        //     startPoint = tmp;
        //     startTime = Time.time;
        // }

        if (!coroutineRunning)
        {
            Transform tmp = endPoint;
            endPoint = startPoint;
            startPoint = tmp;
            coroutine = StartCoroutine(MoveBetweenPoints());
        }

    }
}









