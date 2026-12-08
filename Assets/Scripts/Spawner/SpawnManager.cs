using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    private StatsManager stats;

    [Header("Zombie Types")]
    [SerializeField] private GameObject[] zombiePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRate = 5;
    [SerializeField] private int zombiesPerWave = 5;
    [SerializeField] private int zombiesPerWaveIncrease = 2;
    [SerializeField] private float roundDelay = 5;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Player")]
    [SerializeField] private Transform player;

    private int currentWave = 0;
    private int zombiesAlive = 0;
    private float roundTimer;
    private float spawnTimer;
    private bool isSpawning = false;

    private void Awake()
    {
        // Find the stat manager gameobject
        stats = FindAnyObjectByType<StatsManager>();
    }

    private void Update()
    {
        // Check if there are any zombies alive
        if (isSpawning)
        {
            return;
        }

        roundTimer += Time.deltaTime;

        if (roundTimer >= roundDelay)
        {
            roundTimer = 0;
            StartNextWave();
        }
    }

    private void StartNextWave()
    {
        currentWave++;

        isSpawning = true;
        roundTimer = 0;

        int zombieCount = zombiesPerWave + (currentWave - 1) * zombiesPerWaveIncrease;

        for (int i = 0; i < zombieCount; i++)
        {
            SpawnZombies();
        }
    }

    private void SpawnZombies()
    {
        // Select a random prefab
        GameObject selectedZombie = zombiePrefab[Random.Range(0, zombiePrefab.Length)];
        
        // Select a random spawn point
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Spawn zombie
        GameObject zombie = Instantiate(selectedZombie, spawnPoint.position, spawnPoint.rotation);

        // Increment the number of zombies alive
        zombiesAlive++;

        // Call the zombie spawned method
        stats.ZombiesSpawned();

        // Assign the player as the target
        ZombieAI zombieAI = zombie.GetComponent<ZombieAI>();
        zombieAI.SetPlayer(player);
    }

    public void ZombiesKilled()
    {
        zombiesAlive--;

        if (zombiesAlive <= 0)
        {
            zombiesAlive = 0;
            isSpawning = false;
        }
    }
}