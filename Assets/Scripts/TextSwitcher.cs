using UnityEngine;
using UnityEngine.SceneManagement;

public class TextSwitcher : MonoBehaviour
{
    [Header("Main UI Panels")]
    public GameObject specializationPanel;
    public GameObject textPanel;

    [Header("Text Objects")]
    public GameObject arvrText;
    public GameObject mlText;
    public GameObject fullstackText;
    public GameObject lowlevelText;

    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMenuScene";

    void Start()
    {
        ShowSpecializationMenu();
    }

    void HideAllTexts()
    {
        arvrText.SetActive(false);
        mlText.SetActive(false);
        fullstackText.SetActive(false);
        lowlevelText.SetActive(false);
    }

    void ShowSpecializationMenu()
    {
        if (textPanel != null) textPanel.SetActive(false);
        HideAllTexts();
        if (specializationPanel != null) specializationPanel.SetActive(true);
    }

    // ================= SPECIALIZATION BUTTONS =================

    public void ShowARVR()
    {
        OpenTextPanel();
        if (arvrText != null) arvrText.SetActive(true);
    }

    public void ShowML()
    {
        OpenTextPanel();
        if (mlText != null) mlText.SetActive(true);
    }

    public void ShowFullStack()
    {
        OpenTextPanel();
        if (fullstackText != null) fullstackText.SetActive(true);
    }

    public void ShowLowLevel()
    {
        OpenTextPanel();
        if (lowlevelText != null) lowlevelText.SetActive(true);
    }

    // ================= CORE LOGIC =================

    void OpenTextPanel()
    {
        if (specializationPanel != null) specializationPanel.SetActive(false);
        if (textPanel != null) textPanel.SetActive(true);
        HideAllTexts();
    }

    public void CloseTextPanel()
    {
        if (textPanel != null) textPanel.SetActive(false);
        HideAllTexts();
        if (specializationPanel != null) specializationPanel.SetActive(true);
    }

    // ================= NAVIGATION =================

    public void BackToSpecializations()
    {
        ShowSpecializationMenu();
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}