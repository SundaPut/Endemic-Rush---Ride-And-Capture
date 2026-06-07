using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Reference Panel Menu")]
    public GameObject observatoryPanel;
    public GameObject gameplayPanel;
    public GameObject shopPanel;
    public GameObject SettingsPanel;
    public GameObject CreditsPanel;
    public GameObject ArsipPanel;

    void Start()
    {
        Time.timeScale = 1f;
        AudioEvents.OnStartLevelMusic?.Invoke();
        OpenGameplayTab();
    }

    public void OpenObservatoryTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 1f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 0f);
    }

    public void OpenGameplayTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(true);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    public void OpenShopTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(true);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    public void OpenSettingsTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(true);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    public void OpenCreditsTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(true);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    public void OpenArsipTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(true);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    public void StartGame()
    {
        AudioEvents.OnStopLevelMusic?.Invoke();
        SceneManager.LoadScene("GameScene");
    }

    public void MoveScene(string sceneName)
    {
        AudioEvents.OnStopLevelMusic?.Invoke();
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Debug.Log("Keluar dari Game!");
        Application.Quit();
    }
}