using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public float spawnInterval = 1.5f;
    public float xSpawnLimit = 7.5f;
    public bool isSpawning = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, enemyPrefabs.Length);

        float randomX = Random.Range(-xSpawnLimit, xSpawnLimit);

        Vector2 spawnPos = new Vector2(randomX, 5);

        Instantiate(enemyPrefabs[randomIndex], spawnPos, Quaternion.identity);
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }
}
