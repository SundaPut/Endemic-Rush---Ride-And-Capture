using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialVideoManager : MonoBehaviour
{
    [Header("Video Settings")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("UI References")]
    [SerializeField] private Button skipButton;

    void Start()
    {
        if (videoPlayer == null) videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.loopPointReached += SelesaiNonton;
        
        if (skipButton != null) skipButton.onClick.AddListener(SkipTutorial);

        videoPlayer.Play();
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    void SelesaiNonton(VideoPlayer vp)
    {
        KembaliKeMenu();
    }

    public void SkipTutorial()
    {
        videoPlayer.Stop();
        KembaliKeMenu();
    }

    private void KembaliKeMenu()
    {
        PlayerPrefs.SetInt("SudahNontonTutorial", 1);
        PlayerPrefs.Save();

        Screen.sleepTimeout = SleepTimeout.SystemSetting;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}