using UnityEngine;

[System.Serializable]
public struct MonsterData
{
    public string name;
    public int hp;
    public int speed;
}


public class MonsterManager : MonoBehaviour
{

    public MonsterData[] monsterData;

    public GameObject monsterPrefab;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            GameObject newMonster = Instantiate(monsterPrefab);
            newMonster.GetComponent<Monster>().data = monsterData[Random.Range(0, monsterData.Length)];
        }


    }

    // Update is called once per frame
    void Update()
    {

    }
}
