using UnityEngine;

public class Task2_SpawnRandom : MonoBehaviour
{
    public GameObject coinPrefab;
    int count = 10;

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            float randomX = Random.Range(-5f, 5f);
            float randomZ = Random.Range(-5f, 5f);
            
            Instantiate(coinPrefab, new Vector3(randomX, 1f, randomZ), Quaternion.identity);
        }

        Debug.Log("Создано монет: " + count);
    }
}
