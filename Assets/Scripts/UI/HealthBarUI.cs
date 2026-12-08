using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    private ZombieHealth zombieHealth;

    private void Awake()
    {
        zombieHealth = GetComponentInParent<ZombieHealth>();
    }

    void Start()
    {
        UpdateHealthBar();
    }

    void Update()
    {
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        float healthPercentage = zombieHealth.currentHealth / zombieHealth.maxHealth;

        healthFill.fillAmount = Mathf.Clamp01(healthPercentage);
    }
}
