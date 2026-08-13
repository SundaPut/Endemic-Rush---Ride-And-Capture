using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class AchievementSlot
{
    public AchievementData dataAsset;
    public UnityEvent onClaimReward;

    public bool IsUnlocked() => PlayerPrefs.GetInt(dataAsset.achievementID + "_Unlocked", 0) == 1;
    public bool IsClaimed() => PlayerPrefs.GetInt(dataAsset.achievementID + "_Claimed", 0) == 1;
}

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance;

    [Header("Daftar Achievement Slot")]
    public List<AchievementSlot> achievementList = new List<AchievementSlot>();

    [Header("UI Pop-Up Selebrasi")]
    public GameObject popupPanel;
    public TextMeshProUGUI popupTitleText;
    public TextMeshProUGUI popupDescText;

    [Header("Pengaturan UI Scroll List (Menu)")]
    public Transform contentContainer; 
    public GameObject cardPrefab;      

    [Header("Profile Panel (Tempat Gelar)")]
    [Tooltip("Masukkan TextMeshPro tempat gelar akan dipajang di atas karakter profile")]
    public TMP_Dropdown profileTitleDropdown; 
    private List<string> availableTitleIDs = new List<string>();

    void Start()
    {
        if (popupPanel != null) popupPanel.SetActive(false);

        if (profileTitleDropdown != null)
        {
            profileTitleDropdown.onValueChanged.AddListener(OnDropdownTitleChanged);
        }

        UpdateProfileDropdown(); 
        CekPencapaianKoleksi();
    }

    public void EquipTitle(string id)
    {
        PlayerPrefs.SetString("Equipped_Title_ID", id);
        PlayerPrefs.Save();
        
        RefreshAchievementUI(); 
        UpdateProfileDropdown();;   
    }

    public void UpdateProfileDropdown()
    {
        if (profileTitleDropdown == null) return;

        // Matikan pendengar sementara agar tidak terjadi looping saat merakit data
        profileTitleDropdown.onValueChanged.RemoveListener(OnDropdownTitleChanged);

        profileTitleDropdown.ClearOptions();
        availableTitleIDs.Clear();

        List<string> options = new List<string>();
        int currentIndex = 0;
        int equippedIndex = 0;
        
        string equippedID = PlayerPrefs.GetString("Equipped_Title_ID", "");

        // 1. Masukkan gelar Default (Selalu terbuka)
        options.Add("None");
        availableTitleIDs.Add(""); // ID kosong untuk default
        
        if (string.IsNullOrEmpty(equippedID)) 
        {
            equippedIndex = currentIndex;
        }
        currentIndex++;

        // 2. Masukkan gelar dari pencapaian yang sudah TERBUKA saja
        foreach (AchievementSlot slot in achievementList)
        {
            if (slot.dataAsset != null && slot.IsUnlocked())
            {
                options.Add(slot.dataAsset.judul);
                availableTitleIDs.Add(slot.dataAsset.achievementID);
                
                if (slot.dataAsset.achievementID == equippedID)
                {
                    equippedIndex = currentIndex;
                }
                currentIndex++;
            }
        }

        // 3. Masukkan opsi ke Dropdown dan atur tampilannya
        profileTitleDropdown.AddOptions(options);
        profileTitleDropdown.value = equippedIndex;
        profileTitleDropdown.RefreshShownValue();

        // Nyalakan kembali pendengar
        profileTitleDropdown.onValueChanged.AddListener(OnDropdownTitleChanged);
    }

    private void OnDropdownTitleChanged(int index)
    {
        // Fungsi ini dipanggil otomatis saat pemain memilih item di dropdown
        if (index >= 0 && index < availableTitleIDs.Count)
        {
            string selectedID = availableTitleIDs[index];
            EquipTitle(selectedID); 
        }
    }

    public void RefreshAchievementUI()
    {
        if (contentContainer == null || cardPrefab == null) return;

        string equippedID = PlayerPrefs.GetString("Equipped_Title_ID", "");

        if (contentContainer.childCount != achievementList.Count)
        {
            foreach (Transform child in contentContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (AchievementSlot slot in achievementList)
            {
                if (slot.dataAsset == null) continue;

                GameObject newCard = Instantiate(cardPrefab, contentContainer);
                AchievementCardUI cardUI = newCard.GetComponent<AchievementCardUI>();
                
                if (cardUI != null)
                {
                    int progres = HitungProgressPemain(slot.dataAsset);
                    bool isEquipped = (slot.dataAsset.achievementID == equippedID); 
                    cardUI.SetupCard(slot.dataAsset, progres, slot.IsUnlocked(), isEquipped);
                }
            }
        }
        else
        {
            for (int i = 0; i < achievementList.Count; i++)
            {
                AchievementSlot slot = achievementList[i];
                if (slot.dataAsset == null) continue;

                AchievementCardUI cardUI = contentContainer.GetChild(i).GetComponent<AchievementCardUI>();
                if (cardUI != null)
                {
                    int progres = HitungProgressPemain(slot.dataAsset);
                    bool isEquipped = (slot.dataAsset.achievementID == equippedID); 
                    cardUI.SetupCard(slot.dataAsset, progres, slot.IsUnlocked(), isEquipped);
                }
            }
        }
    }

    private int HitungProgressPemain(AchievementData ach)
    {
        if (ach.hewanYangDibutuhkan == null || ach.hewanYangDibutuhkan.Length == 0) return 0;

        int jumlahTerkumpul = 0;
        foreach (AnimalType jenis in ach.hewanYangDibutuhkan)
        {
            if (PlayerPrefs.GetInt("Tamed_Sehat_" + jenis.ToString(), 0) == 1 || PlayerPrefs.GetInt("Tamed_Sakit_" + jenis.ToString(), 0) == 1) 
                jumlahTerkumpul++;
        }
        return jumlahTerkumpul;
    }

    public void UnlockAchievement(string id)
    {
        AchievementSlot slot = achievementList.Find(a => a.dataAsset.achievementID == id);
        if (slot != null && !slot.IsUnlocked())
        {
            PlayerPrefs.SetInt(slot.dataAsset.achievementID + "_Unlocked", 1);
            PlayerPrefs.Save();
            Debug.Log("🎉 Achievement Terbuka: " + slot.dataAsset.judul);
            TampilkanPopUp(slot.dataAsset.judul, slot.dataAsset.deskripsi);
        }
    }

    public void CekPencapaianKoleksi()
    {
        foreach (AchievementSlot slot in achievementList)
        {
            AchievementData ach = slot.dataAsset;
            if (ach == null || slot.IsUnlocked() || ach.hewanYangDibutuhkan == null || ach.hewanYangDibutuhkan.Length == 0) continue;

            if (HitungProgressPemain(ach) >= ach.hewanYangDibutuhkan.Length)
            {
                UnlockAchievement(ach.achievementID);
            }
        }
    }

    private void TampilkanPopUp(string judul, string deskripsi)
    {
        if (popupPanel != null)
        {
            if (popupTitleText != null) popupTitleText.text = "PENCAPAIAN BARU";
            if (popupDescText != null) popupDescText.text = deskripsi;
            popupPanel.SetActive(true);
        }
    }

    public void TutupPopUpPanel()
    {
        if (popupPanel != null) popupPanel.SetActive(false);
        Time.timeScale = 1f; 
    }

    // ==========================================
    // ALAT DEBUGGING
    // ==========================================
    [ContextMenu("Reset Semua Data & Refresh UI")]
    public void ResetSemuaDataAchievement()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("SEMUA DATA TELAH DIHAPUS & UI DI-REFRESH");
        
        UpdateProfileDropdown();
        RefreshAchievementUI();
    }
}