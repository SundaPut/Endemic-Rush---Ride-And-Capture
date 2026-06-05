using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProfileMenuManager : MonoBehaviour
{
    [Header("UI Teks Pencapaian")]
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI totalArtifactText;

    [Header("UI Pengaturan Audio")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Panel Utama")]
    [SerializeField] private GameObject profilePanel;

    private void OnEnable()
    {
        LoadProfileData();
    }

    public void LoadProfileData()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (bestScoreText != null) bestScoreText.text = " " + bestScore;

        int totalArtifacts = PlayerPrefs.GetInt("TotalArtifacts", 0);
        if (totalArtifactText != null) totalArtifactText.text = " " + totalArtifacts;

        if (musicSlider != null) musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        if (sfxSlider != null) sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    public void UbahVolumeMusic(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
        
    }

    public void UbahVolumeSFX(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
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