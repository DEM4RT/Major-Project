using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    [Header ("Health Settings")]
    public float maxHealth = 100;
    public float currentHealth;

    private StatsManager stats;
    private ZombieAI zombieAI;
    private Animator animator;


    private void Awake()
    {
        // Find the stat manager gameobject
        stats = FindAnyObjectByType<StatsManager>();
        // Find the zombie AI script
        zombieAI = GetComponent<ZombieAI>();
        // Find the animator component
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        // Set the zombies current health to its max health
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        // Decrease the current health by amount of damage dealt
        currentHealth -= amount;
        
        // Update the stats record to increase the shots hit
        stats.ShotHit();
        // Update the stats to record how much damage was dealt
        stats.DamageDealt(amount);

        // Play the hit animation
        animator.SetTrigger("IsHit");

        // Check if the current health is 0 or less
        if (currentHealth <= 0)
        {
            // Update the amount of zombies killed in the stats
            //stats.TotalZombiesKilled();
            // Call the die method
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Zombie is dead!");

        // Call the die method in ZombieAI script to remove the zombie
        zombieAI.Die();
    }
}
