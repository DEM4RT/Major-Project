using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    
    // If true its players health bar. If false its zombies health bar 
    [SerializeField] private bool isPlayer = false;

    private ZombieHealth zombieHealth;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        // Check if its the players healthbar
        if (isPlayer)
        {
            // Find Player health component
            playerHealth = FindAnyObjectByType<PlayerHealth>();
        }
        else
        {
            // Find the zombie health component
            zombieHealth = GetComponentInParent<ZombieHealth>();

        }
    }

    void Start()
    {
        // Update on start of the game
        UpdateHealthBar();
    }

    void Update()
    {
        // Continuously update health bar
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {

        // Store the percentage of remaing health
        float healthPercentage;

        // Check if its the players healthbar
        if (isPlayer)
        {
            // Calculate the players remaing health as a percentage
            healthPercentage = playerHealth.currentHealth / playerHealth.maxHealth;
        }
        else
        {
            // Calculate the zombies remaing health as a percentage
            healthPercentage = zombieHealth.currentHealth / zombieHealth.maxHealth;
        }

        // Set the health bar to fill amount. Clamp01 makes sure the value stays between 0 and 1
        healthFill.fillAmount = Mathf.Clamp01(healthPercentage);
    }
}
