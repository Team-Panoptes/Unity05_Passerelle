using UnityEngine;

public class RotatoPotatoi : MonoBehaviour
{

    public Transform potato;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //potato = FindAnyObjectByType<BoxCollider>().transform;
    }

    // Update is called once per frame
    void Update()
    {
        potato.Rotate(0, 360 * Time.deltaTime, 0);
    }
}
