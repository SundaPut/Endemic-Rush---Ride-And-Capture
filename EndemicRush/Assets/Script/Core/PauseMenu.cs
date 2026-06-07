using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Masukkan Panel UI Pause Menu ke sini")]
    [SerializeField] private GameObject pauseMenuUI;
    
    [Tooltip("Masukkan tombol Pause yang ada di pojok layar (opsional, agar bisa disembunyikan saat pause)")]
    [SerializeField] private GameObject pauseButtonUI;

    public static bool GameIsPaused = false;

    void Start()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(true);
        GameIsPaused = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(true);

        Time.timeScale = 1f;
        GameIsPaused = false;

        FMOD.Studio.Bus gameplayBus = FMODUnity.RuntimeManager.GetBus("bus:/SFX/Game_Paused_Bus");
        gameplayBus.setPaused(false);
    }

    public void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(false);

        Time.timeScale = 0f;
        GameIsPaused = true;

        FMOD.Studio.Bus gameplayBus = FMODUnity.RuntimeManager.GetBus("bus:/SFX/Game_Paused_Bus");
        gameplayBus.setPaused(true);
    }

    public void LoadMenu(string menuSceneName)
    {
        Time.timeScale = 1f;
        GameIsPaused = false;

        FMODUnity.RuntimeManager.PauseAllEvents(false);

        SceneManager.LoadScene(menuSceneName);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}