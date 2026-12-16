using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public GameObject playButton;
    public GameObject quitButton;

    void Start()
    {
        // Freeze the game when it starts
        Time.timeScale = 0f;

        // Show the Play button
        playButton.SetActive(true);
        quitButton.SetActive(true);
    }

    public void PlayGame()
    {
        // Hide the Play button
        playButton.SetActive(false);
        quitButton.SetActive(false);

        // Allow the game to run
        Time.timeScale = 1f;

        Debug.Log("Game Started!");
    }
    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }
}
