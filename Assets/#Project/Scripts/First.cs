using UnityEngine;

public class First : MonoBehaviour
{

    [HideInInspector] public int a = 5;
    private int b = 10;

    internal int c = 255;

    public HP hp;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log($"A vaut {a}");
    }

    void Update()
    {
        hp.currentHP -= 1;
        hp.Heal(10);
    }


}
