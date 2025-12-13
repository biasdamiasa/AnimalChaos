using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Setup Musuh")]
    public GameObject[] enemyPrefabs;
    public float spawnRangeX = 7.5f;
    public float spawnPosZ = 20f;
    public float spawnPosY = 6f;

    [Header("Pengaturan Waktu Awal")]
    public float minInterval = 2.0f;
    public float maxInterval = 4.0f;

    [Header("Difficulty Curve Settings")]
    public float difficultyStepTime = 5f;
    public float reductionValue = 0.2f;
    public float hardLimit = 0.6f;
    public float enemySpeedMultiplier = 0.5f;

    private bool isGameActive = true;
    private float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Enemy.speed = 5f;
        StartCoroutine(SpawnRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameActive)
        {
            UpdateDifficulty();
        }
    }

    void UpdateDifficulty()
    {
        timer += Time.deltaTime;

        if(timer >= difficultyStepTime)
        {
            IncreaseDifficulty();
            timer = 0;
        }
    }

    void IncreaseDifficulty()
    {
        if (minInterval <= hardLimit) return;

        minInterval -= reductionValue;
        maxInterval -= reductionValue;

        if (minInterval < hardLimit) minInterval = hardLimit;
        if (maxInterval < hardLimit) maxInterval = hardLimit;

        Enemy.speed += enemySpeedMultiplier;

        Debug.Log("LEVEL UP! Interval spawn sekarang: " + minInterval + "s - " + maxInterval + "s" + "dengan speed " + Enemy.speed);
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(2f);

        while (isGameActive)
        {
            SpawnEnemy();

            float currentWaitTime = Random.Range(minInterval, maxInterval);

            yield return new WaitForSeconds(currentWaitTime);
        }
    }

    public void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);

        Vector3 spawnPos = new Vector3(randomX, spawnPosY, spawnPosZ);

        Instantiate(enemyPrefabs[randomIndex], spawnPos, enemyPrefabs[randomIndex].transform.rotation);
    }

    public void StopSpawning()
    {
        isGameActive = false;
    }
}
