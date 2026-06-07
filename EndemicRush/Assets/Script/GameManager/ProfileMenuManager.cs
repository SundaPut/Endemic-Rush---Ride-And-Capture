using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProfileMenuManager : MonoBehaviour
{
    [Header("UI Teks Pencapaian")]
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI totalArtifactText;

    [Header("UI Pengaturan Audio (Slider)")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("UI Pengaturan Audio (Tombol & Icon)")]
    [SerializeField] private Image musicButtonIcon; 
    [SerializeField] private Sprite musicOnSprite;  
    [SerializeField] private Sprite musicOffSprite; 

    [SerializeField] private Image sfxButtonIcon;   
    [SerializeField] private Sprite sfxOnSprite;    
    [SerializeField] private Sprite sfxOffSprite;   

    [Header("Panel Utama")]
    [SerializeField] private GameObject profilePanel;

    private float lastMusicVolume = 100f;
    private float lastSFXVolume = 100f;
    
    private bool isInitializing = false;

    private void OnEnable()
    {
        LoadProfileData();
    }

    public void LoadProfileData()
    {
        isInitializing = true;
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (bestScoreText != null) bestScoreText.text = "Best Score: " + bestScore;

        int totalArtifacts = PlayerPrefs.GetInt("TotalArtifacts", 0);
        if (totalArtifactText != null) totalArtifactText.text = "Total Artefak: " + totalArtifacts;

        float currentMusic = PlayerPrefs.GetFloat("MusicVolume", 100f);
        float currentSFX = PlayerPrefs.GetFloat("SFXVolume", 100f);

        lastMusicVolume = PlayerPrefs.GetFloat("LastMusicVolume", 100f);
        lastSFXVolume = PlayerPrefs.GetFloat("LastSFXVolume", 100f);

        if (musicSlider != null) 
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 100f;
            musicSlider.value = currentMusic;
        }

        if (sfxSlider != null) 
        {
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 100f;
            sfxSlider.value = currentSFX;
        }

        UpdateMusicUI(currentMusic);
        UpdateSFXUI(currentSFX);

        isInitializing = false;
    }

    public void UbahVolumeMusic(float volume)
    {
        if (isInitializing) return;
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
        
        UpdateMusicUI(volume);
    }

    public void UbahVolumeSFX(float volume)
    {
        if (isInitializing) return;

        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
        
        UpdateSFXUI(volume);
    }

    private void UpdateMusicUI(float volume)
    {
        if (musicButtonIcon != null)
        {
            musicButtonIcon.sprite = (volume <= 0.1f) ? musicOffSprite : musicOnSprite;
        }
    }

    private void UpdateSFXUI(float volume)
    {
        if (sfxButtonIcon != null)
        {
            sfxButtonIcon.sprite = (volume <= 0.1f) ? sfxOffSprite : sfxOnSprite;
        }
    }

    public void ToggleMusic()
    {
        if (musicSlider.value > 0.1f)
        {
            lastMusicVolume = musicSlider.value;
            PlayerPrefs.SetFloat("LastMusicVolume", lastMusicVolume);
            PlayerPrefs.Save();
            
            musicSlider.value = 0f; 
        }
        else
        {
            float restoreVol = (lastMusicVolume > 0.1f) ? lastMusicVolume : 100f;
            musicSlider.value = restoreVol;
        }
    }

    public void ToggleSFX()
    {
        if (sfxSlider.value > 0.1f)
        {
            lastSFXVolume = sfxSlider.value;
            PlayerPrefs.SetFloat("LastSFXVolume", lastSFXVolume);
            PlayerPrefs.Save();
            
            sfxSlider.value = 0f;
        }
        else
        {
            float restoreVol = (lastSFXVolume > 0.1f) ? lastSFXVolume : 100f;
            sfxSlider.value = restoreVol;
        }
    }

    public void TutupProfile()
    {
        if (profilePanel != null) profilePanel.SetActive(false);
    }
    
    public void BukaProfile()
    {
        if (profilePanel != null) profilePanel.SetActive(true);
    }
}