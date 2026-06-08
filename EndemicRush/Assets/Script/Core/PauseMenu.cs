using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Masukkan Panel UI Pause Menu ke sini")]
    [SerializeField] private GameObject pauseMenuUI;

    [Tooltip("Masukkan tombol Pause yang ada di pojok layar (opsional)")]
    [SerializeField] private GameObject pauseButtonUI;

    public static bool GameIsPaused = false;

    private FMOD.Studio.Bus gameplayBus;

    void Start()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(true);
        GameIsPaused = false;
        Time.timeScale = 1f;

        gameplayBus = FMODUnity.RuntimeManager.GetBus("bus:/SFX/Game_Paused_Bus");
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
}