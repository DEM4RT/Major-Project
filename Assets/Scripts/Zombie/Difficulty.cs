using UnityEngine;

public class Difficulty : MonoBehaviour
{
    private StatsManager statsManager;
    private ZombieAI zombieAI;
    private EyeColour eyeColour;

    // Current zombie difficulty
    private int currentDifficulty = 0;

    // Store the zombies original stats
    private float startingDamage;
    private float startingSpeed;

    private void Start()
    {
        // Get the zombieAI script
        zombieAI = GetComponent<ZombieAI>();
        
        // Get the eye colour script
        eyeColour = GetComponent<EyeColour>();

        // Find the stats manager
        statsManager = FindAnyObjectByType<StatsManager>();

        // Store the starting attack damage and speed
        startingDamage = zombieAI.attackDamage;
        startingSpeed = zombieAI.agent.speed;

        // Add the zombie to the list
        statsManager.AddZombie(this);
    }

    public void SetDifficulty(int difficulty)
    {
        // Dont change stats if difficulty hasnt changed
        if (currentDifficulty == difficulty)
        {
            return;
        }

        // Update the zombies current difficulty
        currentDifficulty = difficulty;

        switch (difficulty)
        {
            case 1:
                // Set starting attack damage 
                zombieAI.attackDamage = startingDamage;
                
                // Set starting movement speed
                zombieAI.agent.speed = startingSpeed;
                
                // Set the eye colour to green
                eyeColour.SetColour(1);
                break;
            case 2:
                // Increase attack damage
                zombieAI.attackDamage += 5;

                // Increase the movement speed
                zombieAI.agent.speed += 1;

                // Set the eye material to ornage
                eyeColour.SetColour(2);
                break;
            case 3:
                // Increase attack damage
                zombieAI.attackDamage += 5;

                // Increase the movement speed
                zombieAI.agent.speed += 1;

                // Set the eye material to red
                eyeColour.SetColour(3);
                break;
        }
    }

    // Called when the zombie gameobject is destroyed
    private void OnDestroy()
    {
        // Remove this zombie from the list
        statsManager.RemoveZombie(this);
    }
}
