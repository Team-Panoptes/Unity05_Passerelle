using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Timer : MonoBehaviour
{

    [SerializeField] private float delay;
    float otherTimer;

    void Start()
    {
        otherTimer = Time.time;
        StartCoroutine(TimerCoroutine());
        StartCoroutine(Disco());
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - otherTimer > delay)
        {

        }

        if (delay > 0f)
        {
            delay -= Time.deltaTime;
            if (delay <= 0f)
            {
                ChangeColor(Color.red);
            }
        }
    }

    IEnumerator TimerCoroutine()
    {
        yield return new WaitForSeconds(delay * 2);
        ChangeColor(Color.cyan);
        yield return new WaitForSeconds(2);
        ChangeColor(Color.yellow);
    }

    IEnumerator Disco()
    {
        while (true)
        {
            ChangeColor(Random.ColorHSV());
            yield return true;
        }
    }


    void ChangeColor(Color col)
    {
        Renderer render = GetComponent<Renderer>();
        render.material.color = col;
    }


}
