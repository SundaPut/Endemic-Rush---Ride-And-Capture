using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Masukkan Panel UI Pause Menu ke sini")]
    [SerializeField] private GameObject pauseMenuUI;

    [Tooltip("Masukkan tombol Pause yang ada di pojok layar")]
    [SerializeField] private GameObject pauseButtonUI;

    public static bool GameIsPaused = false;

    // CACHE FMOD BUS UNTUK MENCEGAH ALOKASI MEMORI SAAT PAUSE
    private FMOD.Studio.Bus gameplayBus;

    void Start()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(true);
        GameIsPaused = false;
        Time.timeScale = 1f;

        // Ambil dan simpan referensi ke dalam memori di awal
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

        // Eksekusi langsung dari cache
        gameplayBus.setPaused(false);
    }

    public void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        if (pauseButtonUI != null) pauseButtonUI.SetActive(false);

        // [HACK RESOLUSI ANDROID]
        // Menggunakan pseudo-pause. Angka ini cukup kecil untuk menghentikan fisika dan logika gameplay, 
        // tetapi mencegah engine grafis Android melempar error pembagian dengan nol (NaN).
        Time.timeScale = 0.00001f;
        GameIsPaused = true;

        // Eksekusi langsung dari cache
        gameplayBus.setPaused(true);
    }

    public void LoadMenu(string menuSceneName)
    {
        Time.timeScale = 1f;
        GameIsPaused = false;

        gameplayBus.setPaused(false);

        SceneManager.LoadScene(menuSceneName);
    }
}