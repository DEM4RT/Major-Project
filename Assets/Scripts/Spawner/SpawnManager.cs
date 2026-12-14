using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class SpawnManager : MonoBehaviour
{
    [Header("Zombie Types")]
    [SerializeField] private GameObject[] zombiePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private int zombiesPerWave = 5;
    [SerializeField] private int zombiesPerWaveIncrease = 2;
    [SerializeField] private float roundDelay = 5;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Wave Count")]
    [SerializeField] private TextMeshProUGUI waveCount;

    private StatsManager stats;

    private int currentWave = 0;
    public int zombiesAlive = 0;
    private float roundTimer;
    private bool isSpawning = false;

    private void Awake()
    {
        // Find the stat manager script in the scene
        stats = FindAnyObjectByType<StatsManager>();
    }

    private void Update()
    {
        // Check if the wave is currently active
        if (isSpawning)
        {
            // Stop the timer from increaseing if zombies are alive
            return;
        }

        // Increase the round timer
        roundTimer += Time.deltaTime;

        // Check if enogh time has passed to start the next wave
        if (roundTimer >= roundDelay)
        {
            // Reset the round timer
            roundTimer = 0;

            // Start the next wave of zombies
            StartNextWave();

            // Update wave count ui text
            waveCount.text = "Wave: " + currentWave;
        }
    }

    // Handle the waves
    private void StartNextWave()
    {
        // Increase the wave number count
        currentWave++;

        // Set to true so another wave cant spawn
        isSpawning = true;
        // Reset the round timer
        roundTimer = 0;

        // Calculate the number of zombies to spawn based on the current wave
        int zombieCount = zombiesPerWave + (currentWave - 1) * zombiesPerWaveIncrease;

        // Repeate the spawning process for the required number of zombies
        for (int i = 0; i < zombieCount; i++)
        {
            // Spawn a zombie
            SpawnZombies();
        }
    }

    // Handle the spawning of a zombie
    private void SpawnZombies()
    {
        // Select a random zombie prefab to spawn from the array
        GameObject selectedZombie = zombiePrefab[Random.Range(0, zombiePrefab.Length)];
        
        // Select a random spawn point from the array
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Spawn zombie in the scene
        GameObject zombie = Instantiate(selectedZombie, spawnPoint.position, spawnPoint.rotation);

        // Increase the number of zombies alive
        zombiesAlive++;

        // Update the stats to record a zombie has spawned
        stats.ZombiesSpawned();

        // Get the zombieAI script attached to the spawned zombie
        ZombieAI zombieAI = zombie.GetComponent<ZombieAI>();
        // Assign the player as the target
        zombieAI.SetPlayer(player);
    }

    // Call when zombie is killed
    public void ZombiesKilled()
    {
        // Decrease the number of zombies alive
        zombiesAlive--;

        // Check if all zombies in the wave have been killed
        if (zombiesAlive <= 0)
        {
            // Make sure the count doesnt go below 0
            zombiesAlive = 0;
            // Set the spawning to false so the next wave can begin
            isSpawning = false;
        }
    }
}