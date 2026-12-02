using UnityEngine;
using System.Linq;

public class Task6_SpawnFallDestroy : MonoBehaviour
{
    public GameObject coinPrefab;
    int spawnedCount = 8;
    float timer = 0f;
    GameObject[] spawnedObjects;

    void Start()
    {
        spawnedObjects = new GameObject[spawnedCount];
        for (int i = 0; i < spawnedCount; i++)
        {
            spawnedObjects[i] = Instantiate(coinPrefab, new Vector3(Random.Range(-4f, 4f), 6f, Random.Range(-4f, 4f)), Quaternion.identity);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            timer = 0f;
            Debug.Log("Объектов на сцене: " + spawnedObjects.Count(obj => obj != null));
        }
    }
}