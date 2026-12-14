using UnityEngine;
using UnityEngine.UI;

public class DifficultyDisplay : MonoBehaviour
{
    private Image difficultyImage;

    void Awake()
    {
        // Get the Image component
        difficultyImage = GetComponent<Image>();
    }

    public void SetDifficultyColour(int difficulty)
    {
        // Determine the difficulty colour
        switch (difficulty)
        {
            case 1:
                // Green
                difficultyImage.color = Color.green;
                break;

            case 2:
                // Orange
                difficultyImage.color = Color.orange;
                break;

            case 3:
                // Red
                difficultyImage.color = Color.red;
                break;
        }
    }
}