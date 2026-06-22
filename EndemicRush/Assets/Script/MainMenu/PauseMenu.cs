using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI; 
using System.Collections;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject pauseButtonUI;

    [Header("UI Pengaturan Audio (Slider)")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Pengaturan Audio (Tombol & Icon)")]
    [SerializeField] private Image musicButtonIcon; 
    [SerializeField] private Sprite musicOnSprite;  
    [SerializeField] private Sprite musicOffSprite; 

    [SerializeField] private Image sfxButtonIcon;   
    [SerializeField] private Sprite sfxOnSprite;    
    [SerializeField] private Sprite sfxOffSprite;   

    public static bool GameIsPaused = false;
    private FMOD.Studio.Bus gameplayBus;
    
    private float lastMusicVolume = 1f;
    private float lastSFXVolume = 1f;
    private bool isInitializing = false;

    void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(true);
        GameIsPaused = false;

        gameplayBus = FMODUnity.RuntimeManager.GetBus("bus:/SFX/Game_Paused_Bus");
        isInitializing = true;

        float currentMusic = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float currentSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);

        lastMusicVolume = PlayerPrefs.GetFloat("LastMusicVolume", 1f);
        lastSFXVolume = PlayerPrefs.GetFloat("LastSFXVolume", 1f);

        if (musicSlider != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;
            musicSlider.value = currentMusic;
            musicSlider.onValueChanged.AddListener(UbahVolumeMusic);
        }

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;
            sfxSlider.value = currentSFX;
            sfxSlider.onValueChanged.AddListener(UbahVolumeSFX);
        }

        UpdateMusicUI(currentMusic);
        UpdateSFXUI(currentSFX);

        isInitializing = false;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (GameIsPaused) Resume();
            else Pause();
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(true);

        Time.timeScale = 1f;
        GameIsPaused = false;
        gameplayBus.setPaused(false);
    }

    public void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(false);

        Time.timeScale = 0.00001f;
        GameIsPaused = true;
        gameplayBus.setPaused(true);
    }

    public void LoadMenu(string menuSceneName)
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        gameplayBus.setPaused(false);
        SceneManager.LoadScene(menuSceneName);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        gameplayBus.setPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void UbahVolumeMusic(float volume)
    {
        if (isInitializing) return;
        
        PlayerPrefs.SetFloat("MusicVolume", volume);
        if (volume > 0.05f)
        {
            lastMusicVolume = volume;
            PlayerPrefs.SetFloat("LastMusicVolume", lastMusicVolume);
        }
        PlayerPrefs.Save();
        
        AudioEvents.OnVolumeChanged?.Invoke();
        UpdateMusicUI(volume);
    }

    public void UbahVolumeSFX(float volume)
    {
        if (isInitializing) return;

        PlayerPrefs.SetFloat("SFXVolume", volume);
        if (volume > 0.05f)
        {
            lastSFXVolume = volume;
            PlayerPrefs.SetFloat("LastSFXVolume", lastSFXVolume);
        }
        PlayerPrefs.Save();
        
        AudioEvents.OnVolumeChanged?.Invoke();
        UpdateSFXUI(volume);
    }
    public void ToggleMusic()
    {
        if (musicSlider != null)
        {
            if (musicSlider.value > 0.05f)
            {
                musicSlider.value = 0f; 
            }
            else
            {
                float restoreVol = (lastMusicVolume > 0.05f) ? lastMusicVolume : 1f;
                musicSlider.value = restoreVol;
            }
        }
    }

    public void ToggleSFX()
    {
        if (sfxSlider != null)
        {
            if (sfxSlider.value > 0.05f)
            {
                sfxSlider.value = 0f;
            }
            else
            {
                float restoreVol = (lastSFXVolume > 0.05f) ? lastSFXVolume : 1f;
                sfxSlider.value = restoreVol;
            }
        }
    }

    private void UpdateMusicUI(float volume)
    {
        if (musicButtonIcon != null)
            musicButtonIcon.sprite = (volume <= 0.05f) ? musicOffSprite : musicOnSprite;
    }

    private void UpdateSFXUI(float volume)
    {
        if (sfxButtonIcon != null)
            sfxButtonIcon.sprite = (volume <= 0.05f) ? sfxOffSprite : sfxOnSprite;
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            if (!GameIsPaused) Pause();
        }
        else
        {
            if (GameIsPaused)
            {
                StartCoroutine(PancingKameraRender());
            }
        }
    }

    private IEnumerator PancingKameraRender()
    {
        Time.timeScale = 1f; 
        yield return null; 
        if (GameIsPaused) 
        {
            Time.timeScale = 0.00001f;
        }
    }
}