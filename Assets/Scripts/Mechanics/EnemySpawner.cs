using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    [Header("Spawn Points")]
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;


    [Header("Enemy Prefabs")]
    public GameObject meleePrefab;
    public GameObject pistolPrefab;
    public GameObject tommyGunPrefab;

    [Header("Spawn Settings")]
    public float initialSpawnInterval = 2f;
    public float minimumSpawnInterval = 0.6f;
    public float spawnAcceleration = 0.2f;

    private float currentSpawnInterval;
    private float spawnTimer;


    [Header("Enemy Unlock Times")]
    public float pistolUnlockTime = 20f;
    public float tommyGunUnlockTime = 40f;


    private float survivalTime = 0f;
    private bool isSpawning = true;

    // Start is called before the first frame update
    void Start()
    {
        currentSpawnInterval = initialSpawnInterval;
    }

    // Update is called once per frame
    void Update()
    {


        if (!isSpawning) return;

        //Update survival timer
        survivalTime += Time.deltaTime;
        GameManager.Instance.UpdateSurvivalTime(survivalTime);

        //Spawn logic
        spawnTimer += Time.deltaTime;
        if(spawnTimer >= currentSpawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0f;

            //increase Difficulty over time
            currentSpawnInterval = Mathf.Max(minimumSpawnInterval, currentSpawnInterval - spawnAcceleration);
        }

    }



    void SpawnEnemy()
    {
        //Choose left or Right
        Transform spawnPoint = Random.value < 0.5 ? leftSpawnPoint : rightSpawnPoint;


        //Choose enemy type based on survival time;
        GameObject enemyToSpawn = meleePrefab;



        if(survivalTime >= tommyGunUnlockTime)
        {
            // All enemies unlocked
            float roll = Random.value;
            if (roll < 0.6f) enemyToSpawn = meleePrefab;
            else if (roll < 0.85f) enemyToSpawn = pistolPrefab;
            else enemyToSpawn = tommyGunPrefab;
        }
        else if (survivalTime >= pistolUnlockTime)
        {
            //melee and pistol
            enemyToSpawn = Random.value < 0.7 ? meleePrefab : pistolPrefab;
        }
        else
        {
            //melee only
            enemyToSpawn = meleePrefab;
        }


        Instantiate(enemyToSpawn, spawnPoint.position, Quaternion.identity);

    }


    public void StopSpawning()
    {
        isSpawning = false;
    }
}
