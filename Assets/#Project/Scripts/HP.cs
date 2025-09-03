using UnityEngine;

public class HP : MonoBehaviour
{

    [SerializeField] private int maxHP = 10;
    [HideInInspector] public int currentHP;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetHP();
    }

    void ResetHP()
    {
        currentHP = maxHP;
    }

    public void Heal(int amount)
    {
        currentHP = Mathf.Min(currentHP + amount, maxHP);
    }

    public void LevelUp()
    {
        maxHP += 5;
        ResetHP();
    }


}
