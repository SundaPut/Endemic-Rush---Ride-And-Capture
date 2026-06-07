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

    [Header("Reference Arsip (Kategori)")]
    public GameObject scrollHewan;
    public GameObject scrollArtefak;

    [Header("Reference Suaka")]
    public GameObject suakaPanel;

    [Header("Manager Scripts")]
    [Tooltip("Masukkan objek yang memiliki skrip ObservatoryManager3D ke sini")]
    public ObservatoryManager3D obsManager;

    void Start()
    {
        Time.timeScale = 1f;
        OpenGameplayTab();
    }

    private void AmankanObservatory()
    {
        if (obsManager != null) 
        {
            obsManager.BukaMenuPemilihan(); 
        }
    }

    public void OpenObservatoryTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false); 

        AmankanObservatory();
    }

    public void OpenGameplayTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(true);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false);

        AmankanObservatory();
    }

    public void OpenShopTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(true);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false);

        AmankanObservatory(); 
    }

    public void OpenSettingsTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(true);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false);

        AmankanObservatory(); 
    }

    public void OpenCreditsTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(true);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false);

        AmankanObservatory(); 
    }

    public void OpenArsipTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(true);
        if (suakaPanel != null) suakaPanel.SetActive(false);

        AmankanObservatory(); 
        OpenArsipHewan(); 
    }

    public void OpenArsipHewan()
    {
        if (scrollHewan != null) scrollHewan.SetActive(true);
        if (scrollArtefak != null) scrollArtefak.SetActive(false);
    }

    public void OpenArsipArtefak()
    {
        if (scrollHewan != null) scrollHewan.SetActive(false);
        if (scrollArtefak != null) scrollArtefak.SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void MoveScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Debug.Log("Keluar dari Game!");
        Application.Quit();
    }
}