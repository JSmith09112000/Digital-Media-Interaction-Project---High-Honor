using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;
    public GameObject controlsPanel;
    public GameObject levelSelectPanel;

    [Header("Audio")]
    public Slider volumeSlider;

    private void Start()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        levelSelectPanel.SetActive(false);

        // Load saved volume
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);

        AudioListener.volume = savedVolume;

        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
        }
    }

    // Start the game
    public void StartGame()
    {
        SceneManager.LoadScene("Level1");// Load scene of game (Current Scene of game is TestGameScene)
    }

    public void Level2()
    {
        SceneManager.LoadScene("Level2");// Load scene of game Level 2
    }

    public void Level3()
    {
        SceneManager.LoadScene("Level3");// Load scene of game Level 3
    }

    // Open options
    public void OpenOptions()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    // Return to main menu
    public void BackToMenu()
    {
        optionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        controlsPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
    }

    //Go to the controls screen
    public void ViewControls()
    {
        mainMenuPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void ViewLevels()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }

    // Adjust volume
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;

        PlayerPrefs.SetFloat("Volume", volume);
    }

    // Here because the win screen repurposes this script as a placeholder script
    public void ReturnToMainMenu()
    {
        // Prevent the next scene from being paused
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    // Quit the game
    public void QuitGame()
    {
        Debug.Log("Quitting Game");

        Application.Quit();
    }
}