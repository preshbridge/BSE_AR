using UnityEngine;

public class TapHandler : MonoBehaviour
{
    public GameObject infoPanel;

    void OnMouseDown()
    {
        infoPanel.SetActive(true);
    }
}