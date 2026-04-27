using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TwoDesperados.Core;
using TwoDesperados.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Data")]
    public GameDataSO gameData;

    [Header("Panels")]
    public GameObject themeSelectionPanel;
    public GameObject statsPanel;
    public GameObject settingsPanel;
    public GameObject exitButton;

    [Header("Theme Toggles")]
    public Toggle theme1;
    public Toggle theme2;
    public Toggle theme3;

    private void Start()
    {
        GameDataPersistence.Load(gameData);
        SetInitialToggleState();
    }

    private void SetInitialToggleState()
    {
        if (theme1 != null) theme1.isOn = gameData.selectedThemeIndex == 0;
        if (theme2 != null) theme2.isOn = gameData.selectedThemeIndex == 1;
        if (theme3 != null) theme3.isOn = gameData.selectedThemeIndex == 2;
    }

    public void StartGame()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        
        if (theme1 != null && theme1.isOn) gameData.selectedThemeIndex = 0;
        else if (theme2 != null && theme2.isOn) gameData.selectedThemeIndex = 1;
        else if (theme3 != null && theme3.isOn) gameData.selectedThemeIndex = 2;

        GameDataPersistence.Save(gameData);
        SceneManager.LoadScene(SceneNames.Game);
    }

    public void OpenThemeSelection()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
            AudioManager.Instance.PlayPopup();
        }
        themeSelectionPanel.SetActive(true);
    }

    public void OpenStats()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
            AudioManager.Instance.PlayPopup();
        }
        statsPanel.GetComponent<StatsManager>().UpdateUI(gameData);
        statsPanel.SetActive(true);
    }

    public void OpenSettings()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
            AudioManager.Instance.PlayPopup();
        }
        settingsPanel.SetActive(true);
    }

    public void ClosePanel(GameObject panel)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        panel.SetActive(false);
    }

    public void QuitGame()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
