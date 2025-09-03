using UnityEngine;

public class StaticExample : MonoBehaviour
{
    public static string staticVar;
    public string normalVar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Awake()
    {
        staticVar = normalVar;
    }

    public static void PrintStaticVar()
    {
        Debug.Log(staticVar);
    }


}
