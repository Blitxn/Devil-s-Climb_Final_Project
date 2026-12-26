using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public GameObject menuUI;
    public GameObject howToPlayPanel;

    void Start()
    {
        Time.timeScale = 0f;

        if (menuUI != null)
            menuUI.SetActive(true);

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    public void PlayGame()
    {
        if (menuUI != null)
            menuUI.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("Game Started!");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }

    public void ShowHowToPlay()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }
}
