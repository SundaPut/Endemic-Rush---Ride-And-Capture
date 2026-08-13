using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Reference Panel Menu")]
    public GameObject observatoryPanel;
    public GameObject gameplayPanel;
    public GameObject shopPanel;
    public GameObject SettingsPanel;
    public GameObject CreditsPanel;
    public GameObject ArsipPanel;
    public GameObject achievementPanel;
    public GameObject exitPopupPanel;
    public GameObject tutorialPanel;

    [Header("Reference Arsip")]
    public GameObject scrollHewan;
    public Button btnArsipHewan;
    public GameObject scrollArtefak;
    public Button btnArsipArtefak;
    public GameObject scrollBuilding;
    public Button btnArsipBuilding;

    [Header("Reference Suaka")]
    public GameObject suakaPanel;

    [Header("Manager Scripts")]
    public ObservatoryManager3D obsManager;
    public ArsipManager arsipManagerScript;

    [Header("Navbar Buttons")]
    public Button btnPlay;
    public Button btnObservatory; 
    public Button btnArsip;

    void Start()
    {
        Time.timeScale = 1f;
        AudioEvents.OnStartLevelMusic?.Invoke();
        OpenGameplayTab();
        if (exitPopupPanel != null) exitPopupPanel.SetActive(false);
        if (AchievementManager.Instance != null) AchievementManager.Instance.UpdateProfileDropdown();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (exitPopupPanel != null && exitPopupPanel.activeSelf)
            {
                CloseExitPopup();
            }
            else
            {
                ShowExitPopup();
            }
        }
    }

    private void SetNavbarActiveState(Button activeBtn)
    {
        if (btnPlay != null) btnPlay.interactable = true;
        if (btnObservatory != null) btnObservatory.interactable = true;
        if (btnArsip != null) btnArsip.interactable = true;

        if (activeBtn != null) activeBtn.interactable = false;
    }

    private void SetArsipSubMenuActiveState(Button activeBtn)
    {
        if (btnArsipHewan != null) btnArsipHewan.interactable = true;
        if (btnArsipArtefak != null) btnArsipArtefak.interactable = true;
        if (btnArsipBuilding != null) btnArsipBuilding.interactable = true; 

        if (activeBtn != null) activeBtn.interactable = false;
    }

    public void ShowExitPopup()
    {
        if (exitPopupPanel != null) 
        {
            exitPopupPanel.SetActive(true);
        }
    }

    public void CloseExitPopup()
    {
        if (exitPopupPanel != null) 
        {
            exitPopupPanel.SetActive(false);
        }

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    private void AmankanObservatory()
    {
        if (obsManager != null) 
        {
            obsManager.BukaMenuPemilihan(); 
        }

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);

    }

    public void OpenObservatoryTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (obsManager != null) obsManager.BukaMenuPemilihan();
        if (achievementPanel != null) achievementPanel.SetActive(false);
        
        SetNavbarActiveState(btnObservatory);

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
        if (suakaPanel != null) suakaPanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (achievementPanel != null) achievementPanel.SetActive(false);

        SetNavbarActiveState(btnPlay);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    public void OpenAchievementTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (achievementPanel != null) achievementPanel.SetActive(true);

        if (AchievementManager.Instance != null) 
        {
            AchievementManager.Instance.RefreshAchievementUI();
        }

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);

        SetNavbarActiveState(null);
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
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (achievementPanel != null) achievementPanel.SetActive(false);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);

        SetNavbarActiveState(null);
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
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (achievementPanel != null) achievementPanel.SetActive(false);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);

        SetNavbarActiveState(null);
    }

    public void OpenArsipTab()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(true);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (achievementPanel != null) achievementPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false);
        AmankanObservatory(); 
        OpenArsipHewan(); 
        SetNavbarActiveState(btnArsip);
        SetArsipSubMenuActiveState(btnArsipHewan);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);
    }

    public void OpenTutorial()
    {
        if (observatoryPanel != null) observatoryPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (ArsipPanel != null) ArsipPanel.SetActive(false);
        if (suakaPanel != null) suakaPanel.SetActive(false);
        if (achievementPanel != null) achievementPanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(true);

        AudioEvents.OnMusicLayerChanged?.Invoke("kecapimenu", 0f);
        AudioEvents.OnMusicLayerChanged?.Invoke("sulingmenu", 1f);

        SetNavbarActiveState(null);
    }

    public void CloseTutorial()
    {
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        OpenGameplayTab();
    }
    
    public void CLoseAchievementTab()
    {
        if (achievementPanel != null) achievementPanel.SetActive(false);
        OpenSettingsTab();
    }

    public void OpenArsipHewan()
    {
        if (arsipManagerScript != null) arsipManagerScript.TutupDetail();

        if (scrollHewan != null) scrollHewan.SetActive(true);
        if (scrollArtefak != null) scrollArtefak.SetActive(false);
        if (scrollBuilding != null) scrollBuilding.SetActive(false);

        SetNavbarActiveState(btnArsipHewan);
        SetArsipSubMenuActiveState(btnArsipHewan);
    }

    public void OpenArsipArtefak()
    {
        if (arsipManagerScript != null) arsipManagerScript.TutupDetail();

        if (scrollHewan != null) scrollHewan.SetActive(false);
        if (scrollArtefak != null) scrollArtefak.SetActive(true);
        if (scrollBuilding != null) scrollBuilding.SetActive(false);

        SetArsipSubMenuActiveState(btnArsipArtefak);
    }

    public void OpenArsipBuilding()
    {
        if (arsipManagerScript != null) arsipManagerScript.TutupDetail();

        if (scrollHewan != null) scrollHewan.SetActive(false);
        if (scrollArtefak != null) scrollArtefak.SetActive(false);
        if (scrollBuilding != null) scrollBuilding.SetActive(true);

        SetArsipSubMenuActiveState(btnArsipBuilding);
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
        Debug.Log("Keluar dari Game...");

        Time.timeScale = 1f;
        AudioEvents.OnStopLevelMusic?.Invoke();

        #if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        
        currentActivity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
            currentActivity.Call("finishAndRemoveTask");
        }));
                
        #else
        Application.Quit();
        #endif
    }
}