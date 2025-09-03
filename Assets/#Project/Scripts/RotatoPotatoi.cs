using UnityEngine;

public class RotatoPotatoi : MonoBehaviour
{

    public Transform potato;
    public NormalClass normal = new NormalClass();
    public int test;

    public string[] possibleNames = new string[] { "Sam", "Begüm", "Estelle" };
    public string name; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //potato = FindAnyObjectByType<BoxCollider>().transform;
       
        Debug.Log(normal.text);
        test = 42;
    }

    // Update is called once per frame
    void Update()
    {
        potato.Rotate(0, 360 * Time.deltaTime, 0);
    }
}
