using UnityEngine;
using System.Collections;

public class Task4_Spawner : MonoBehaviour
{
    public GameObject bonusPrefab;

    void Start()
    {
        StartCoroutine(SpawnWave());
        StartCoroutine(StopAfter());
    }

    IEnumerator SpawnWave()
    {
        while (true)
        {
            float randomX = Random.Range(-5f, 5f);
            float randomZ = Random.Range(-5f, 5f);
            Instantiate(bonusPrefab, new Vector3(randomX, 1f, randomZ), Quaternion.identity);
            
            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator StopAfter()
    {
        yield return new WaitForSeconds(10f);
        StopAllCoroutines();
        Debug.Log("Спавн бонусов остановлен!");
    }
}
