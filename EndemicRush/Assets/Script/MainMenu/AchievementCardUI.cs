using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementCardUI : MonoBehaviour
{
    [Header("Referensi Komponen UI")]
    public Image backgroundCard; 
    public Image iconImage;      
    public TextMeshProUGUI judulText;
    
    [Header("Referensi Progres")]
    public Slider progressSlider;
    public TextMeshProUGUI progressText;

    [Header("Tombol Equip (Pakai)")]
    public Button equipButton;
    public TextMeshProUGUI equipButtonText;

    [Header("Pengaturan Warna (Filter)")]
    public Color warnaTerkunci = new Color(0.6f, 0.6f, 0.6f, 1f); 
    public Color warnaTerbuka = Color.white; 

    private string myAchievementID;

    public void SetupCard(AchievementData data, int currentProgress, bool isUnlocked, bool isEquipped)
    {
        myAchievementID = data.achievementID;

        if (judulText != null) judulText.text = data.judul;
        if (iconImage != null && data.iconPencapaian != null) iconImage.sprite = data.iconPencapaian;

        int totalDibutuhkan = (data.hewanYangDibutuhkan != null && data.hewanYangDibutuhkan.Length > 0) ? data.hewanYangDibutuhkan.Length : 1;
        currentProgress = Mathf.Clamp(currentProgress, 0, totalDibutuhkan);

        if (progressSlider != null)
        {
            progressSlider.maxValue = totalDibutuhkan;
            progressSlider.value = currentProgress;
        }
        if (progressText != null) 
        {
            progressText.text = $"{currentProgress}/{totalDibutuhkan}";
        }

        if (isUnlocked)
        {
            if (backgroundCard != null) backgroundCard.color = warnaTerbuka;
            if (iconImage != null) iconImage.color = warnaTerbuka;

            if (equipButton != null)
            {
                equipButton.gameObject.SetActive(true); 
                equipButton.onClick.RemoveAllListeners();
                equipButton.onClick.AddListener(OnEquipClicked);

                if (isEquipped)
                {
                    if (equipButtonText != null) equipButtonText.text = "Dipakai";
                    equipButton.interactable = false;
                }
                else
                {
                    if (equipButtonText != null) equipButtonText.text = "Pakai";
                    equipButton.interactable = true;
                }
            }
        }
        else
        {
            if (backgroundCard != null) backgroundCard.color = warnaTerkunci;
            if (iconImage != null) iconImage.color = warnaTerkunci;
            
            if (equipButton != null) 
            {
                equipButton.gameObject.SetActive(true); 
                equipButton.interactable = false; 
                
                if (equipButtonText != null) equipButtonText.text = "Terkunci";
            }
        }
    }

    public void OnEquipClicked()
    {
        if (AchievementManager.Instance == null)
        {
            AchievementManager.Instance = Object.FindFirstObjectByType<AchievementManager>();
        }

        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.EquipTitle(myAchievementID);
        }
    }
}