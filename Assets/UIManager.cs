using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject mainPanel;    // Kéo MainMenuPanel vào đây
    public GameObject settingsPanel; // Kéo SettingsPanel vào đây

    public void StartGame()
    {
        Debug.Log("Game Started!");
    }

    public void OpenOptions()
    {
        mainPanel.SetActive(false);    // Ẩn menu chính
        settingsPanel.SetActive(true); // Hiện menu cài đặt
    }

    public void CloseOptions()
    {
        mainPanel.SetActive(true);     // Hiện lại menu chính
        settingsPanel.SetActive(false); // Ẩn menu cài đặt
    }

    public void ExitGame()
    {
        Debug.Log("Exiting...");
        Application.Quit();
    }
}