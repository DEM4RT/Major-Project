using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class StatsManager : MonoBehaviour
{
    // Reference the Players health script
    [SerializeField] private PlayerHealth playerHealth;

    // Reference to the spawn manager script
    [SerializeField] private SpawnManager spawnManager;

    [Header("Health")]
    public float playersCurrentHealth;
    public float lowestHealthReached;
    public float healingUsage;

    [Header("Combat")]
    public float damageTaken;
    public float damageDealt;
    public float totalShots;
    public float shotsHit;
    public float shotsMissed;
    public float accuracy;
    public float reloadCount;
    public float killsPerMinute;
    public float timePlayed = 0;

    [Header("Zombies")]
    public float zombiesRemaining;
    public float zombiesSpawned;
    public float zombiesKilled;
    public float zombieHits;

    // Current games difficulty
    private int currentDifficulty = 1;

    // List of all active zombies
    private List<Difficulty> zombies = new List<Difficulty>();

    public void Start()
    {
        // On start, lowest health reached is equivalent to the current health
        lowestHealthReached = playerHealth.currentHealth;
    }
    public void Update()
    {
        // Players current Health
        playersCurrentHealth = playerHealth.currentHealth;

        // Track lowest health reached
        if (playersCurrentHealth < lowestHealthReached)
        {
            lowestHealthReached = playersCurrentHealth;
        }

        // Track shots missed
        shotsMissed = totalShots - shotsHit;

        // Calculate shot accuraccy
        if (totalShots > 0)
        {
            accuracy = shotsHit / totalShots * 100;
        }

        // Calculate how many zombies are still remaining
        zombiesRemaining = spawnManager.zombiesAlive;

        // Adds time to the total time played
        timePlayed += Time.deltaTime;
        
        // Update kills per minute
        KPM();

        // Check if the difficulty can increase
        CheckDifficulty();
    }

    public void HealingUsage()
    {
        // Increase amount of times the player has healed
        healingUsage++;
    }

    public void ShotHit()
    {
        // Increase shots hit
        shotsHit++;
    }

    public void TotalShots()
    {
        // Increase total amount of shots
        totalShots++;
    }

    public void DamageDealt(float amount)
    {
        // Increase amount of damage has been dealt
        damageDealt += amount;
    }

    public void DamageTaken(float damage)
    {
        // Increase amount of damage has been taken from
        damageTaken += damage;
    }

    public void ReloadCount()
    {
        // Increase amount of times the player has reloaded
        reloadCount++;
    }

    public void ZombiesSpawned()
    {
        // Increase amount of zombies spawned
        zombiesSpawned++;
    }

    public void TotalZombiesKilled()
    {
        // Increase the total number of zombies killed
        zombiesKilled++;
    }

    public void ZombieHits()
    {
        // Increase the amount of times a zombie has hit the player
        zombieHits++;
    }

    // Kills Per Minute
    public void KPM()
    {
        // Kills per minute = Total kills / Time played
        if (timePlayed > 0)
        {
            killsPerMinute = zombiesKilled / (timePlayed / 60);
        }

    }

    #region Difficulty chnages

    private void CheckDifficulty()
    {
        int newDifficulty;

        // Change the difficulty based on the players kills per minute
        if (killsPerMinute <= 2)
        {
            newDifficulty = 1;
        }
        else if (killsPerMinute <= 4)
        {
            newDifficulty = 2;
        }
        else
        {
            newDifficulty = 3;
        }

        // Only update if the difficulty has changed
        if (newDifficulty != currentDifficulty)
        {
            UpdateZombieDifficulty(newDifficulty);
        }
    }

    // Update the difficulty of all the active zombies
    public void UpdateZombieDifficulty(int newDifficulty)
    {
        // Update the current game difficulty
        currentDifficulty = newDifficulty;

        // Update all existing zombies
        foreach (Difficulty zombie in zombies)
        {
            if (zombie != null)
            {
                zombie.SetDifficulty(currentDifficulty);
            }
        }
    }

    // Register newly spawned zombies
    public void AddZombie(Difficulty zombie)
    {
        if (!zombies.Contains(zombie))
        {
            zombies.Add(zombie);

            // Apply the games current difficulty to new zombie
            zombie.SetDifficulty(currentDifficulty);
        }
    }

    public void RemoveZombie(Difficulty zombie)
    {
        zombies.Remove(zombie);
    }

    #endregion
}