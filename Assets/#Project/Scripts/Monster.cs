using UnityEngine;

public class Monster : MonoBehaviour
{

    public MonsterData data;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Random.Range(0, 2) == 0)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        data.hp *= 2;
        data.speed += 10;
    }

}
