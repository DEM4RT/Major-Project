using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Menumanager : MonoBehaviour
{
    [Header("Menu panels")]
    public GameObject mainMenu;
    public GameObject pauseMenu;
    public GameObject HUD;

    // Track if the game is currently paused
    private bool isPaused = false;

    public void Start()
    {
        // Show and hide menu panels
        mainMenu.SetActive(true);
        pauseMenu.SetActive(false);
        HUD.SetActive(false);

        // Stop the game from running when menu is open
        Time.timeScale = 0;

        // Unlock the cursor and make it visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Update()
    {
        // Check if the escape key has been pressed
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Only allow the pause menu to open if the main menu is closed
            if (!mainMenu.activeSelf)
            {
                // Toggle between paused and unpaused
                TogglePause();
            }
        }
    }

    public void PlayGame()
    {
        // Hide mainmenu and show HUD
        mainMenu.SetActive(false);
        HUD.SetActive(true);
        // Allow the game to run
        Time.timeScale = 1;

        // Hide the cursor and lock it to the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TogglePause()
    {
        // Switch between paused and unpaused
        isPaused = !isPaused;

        // Show or hide the pause menu based on it state
        pauseMenu.SetActive(isPaused);
        
        if (isPaused)
        {
            // Stop the game when paused
            Time.timeScale = 0;

            // Unlock and show the cursor
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Allow the game to run
            Time.timeScale = 1;

            // Hide the cursor and lock it to the screen
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void ResumeGame()
    {
        // Set the pause state to false
        isPaused = false;
        // Hide the pause menu
        pauseMenu.SetActive(false);

        // Unlock and show the cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Allow the game to continue
        Time.timeScale = 1;
    }

    public void ReturnToMainMenu()
    {
        // Reset the time scale
        Time.timeScale = 1;

        // Unlock the cursor and make it visable
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Reload the scene
        SceneManager.LoadScene("MainScene");
    }

    public void QuitGame()
    {
        // Close the game completely
        Application.Quit();
    }
}
