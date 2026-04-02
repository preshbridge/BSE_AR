using UnityEngine;

public class ExitApp : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("Game is closing...");

        Application.Quit();
    }
}