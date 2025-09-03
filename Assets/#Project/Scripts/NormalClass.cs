using System.Globalization;
using UnityEngine;

public class NormalClass
{
    public int number = 3;
    public string text = "Coucou";

    public NormalClass()
    {
        this.number = 10;
    }

    public NormalClass(int number, string text)
    {
        this.number = number;
        this.text = text;
    }

}
