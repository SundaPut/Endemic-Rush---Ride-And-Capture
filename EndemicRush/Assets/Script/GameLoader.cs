using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoader : MonoBehaviour
{
    [Header("Pengaturan Debug")]
    public bool resetDataUntukTesting = false;

    void Start()
    {
        if (resetDataUntukTesting)
        {
            PlayerPrefs.DeleteKey("HasWatchedTutorial");
            PlayerPrefs.Save();
            Debug.Log("[DEBUG] Data riwayat tontonan tutorial berhasil direset!");
        }

        if (PlayerPrefs.GetInt("HasWatchedTutorial", 0) == 0)
        {
            SceneManager.LoadScene("TutorialScene");
        }
        else
        {
            SceneManager.LoadScene("MainMenuScene");
        }
    }
}