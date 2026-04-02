using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenu;
    public GameObject infoPanel;

    [Header("Scene Names")]
    public string arLearningSceneName = "ARLearningScene";
    public string mainMenuSceneName = "MainMenuScene"; // ✅ added

    // Called by Play button
    public void StartGame()
    {
        SceneManager.LoadScene(arLearningSceneName);
    }

    // Called by Info button
    public void ShowInfo()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(true);
        }

        if (mainMenu != null)
        {
            mainMenu.SetActive(false);
        }
    }

    // Called by Back button inside Info panel (just UI back)
    public void HideInfo()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }

        if (mainMenu != null)
        {
            mainMenu.SetActive(true);
        }
    }

    // ✅ NEW: Back to Main Menu Scene (use this if needed)
    public void BackToMainMenuScene()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Optional: Exit button
    public void ExitApp()
    {
        Application.Quit();
    }
}