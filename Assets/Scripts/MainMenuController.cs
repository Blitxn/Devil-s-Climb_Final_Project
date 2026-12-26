
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public GameObject menuUI;
    public GameObject howToPlayPanel;

    void Start()
    {
        Time.timeScale = 0f;

        menuUI.SetActive(true);
        howToPlayPanel.SetActive(false);
    }

    public void PlayGame()
    {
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
        howToPlayPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        howToPlayPanel.SetActive(false);
    }
}
