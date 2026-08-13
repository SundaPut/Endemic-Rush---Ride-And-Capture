using UnityEngine;
using TMPro; 
using System.Collections.Generic;

[System.Serializable]
public struct AnimalEducationData
{
    public AnimalType animalType;
    public string animalName;
    public string rarityName;
    public Sprite animalPhoto;
    [TextArea(4, 10)] public string educationalFact; 
}

public class TamingManager : MonoBehaviour
{
    public static TamingManager Instance;

    [Header("UI Pop-Up Elements")]
    [SerializeField] private GameObject tamingPanel; 
    [SerializeField] private TextMeshProUGUI titleText; 
    [SerializeField] private TextMeshProUGUI rarityText;
    [SerializeField] private TextMeshProUGUI factsText; 
    [SerializeField] private UnityEngine.UI.Image photoUI;

    [Header("Database Edukasi Hewan")]
    [SerializeField] private List<AnimalEducationData> animalDatabase = new List<AnimalEducationData>();
    private FMOD.Studio.Bus gameplayBus;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (tamingPanel != null) tamingPanel.SetActive(false);

        gameplayBus = FMODUnity.RuntimeManager.GetBus("bus:/SFX/Game_Paused_Bus");
    }

    public void TryTameAnimal(AnimalType type, bool isSick)
    {
        string statusString = isSick ? "Sakit" : "Sehat";
        string saveKey = "Tamed_" + statusString + "_" + type.ToString();

        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            Debug.Log($"[TAMING] {type} ({statusString}) sudah pernah dijinakkan/diselamatkan sebelumnya. Pop-up diabaikan.");
            return;
        }

        PlayerPrefs.SetInt(saveKey, 1);
        PlayerPrefs.Save();

        AnimalEducationData data = animalDatabase.Find(x => x.animalType == type);
        
        if (data.animalName != null)
        {
            string judulPopUp = isSick ? " " + data.animalName : " " + data.animalName;
            ShowTamingPopUp(judulPopUp, data.rarityName, data.educationalFact, data.animalPhoto);
        }
        else
        {
            Debug.LogWarning($"[TAMING] Data edukasi untuk {type} belum diisi di Inspector!");
        }
    }

    private void ShowTamingPopUp(string title, string rarity, string facts, Sprite photo)
    {
        if (tamingPanel == null) return;

        titleText.text = title;
        rarityText.text = rarity;
        factsText.text = facts;

        if (photoUI != null)
        {
            if (photo != null)
            {
                photoUI.sprite = photo;
                photoUI.gameObject.SetActive(true);
            }
            else
            {
                photoUI.gameObject.SetActive(false);
            }
        }

        tamingPanel.SetActive(true);
        Time.timeScale = 0.00001f;
        gameplayBus.setPaused(true);
    }

    public void CloseTamingPopUp()
    {
        if (tamingPanel != null) tamingPanel.SetActive(false);
        Time.timeScale = 1f; 
        gameplayBus.setPaused(false);

        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.CekPencapaianKoleksi();
        }
    }

    public bool IsAnimalTamed(AnimalType type, bool isSick)
    {
        string statusString = isSick ? "Sakit" : "Sehat";
        string saveKey = "Tamed_" + statusString + "_" + type.ToString();
        return PlayerPrefs.GetInt(saveKey, 0) == 1;
    }
    
    
    // ==========================================
    // TOOLS DEBUGGING (KLIK KANAN DI INSPECTOR)
    // ==========================================

    [ContextMenu("Reset Semua Data Hewan")]
    public void ResetSemuaDataHewan()
    {
        foreach (var data in animalDatabase)
        {
            PlayerPrefs.DeleteKey("Tamed_Sehat_" + data.animalType.ToString());
            PlayerPrefs.DeleteKey("Tamed_Sakit_" + data.animalType.ToString());
        }
        PlayerPrefs.Save();
        Debug.Log("🧹 [DEBUG] Semua data Tamed (Sehat/Sakit) berhasil di-RESET!");
    }

    [ContextMenu("Unlock Semua Hewan (Sehat)")]
    public void UnlockSemuaHewanSehat()
    {
        foreach (var data in animalDatabase)
        {
            PlayerPrefs.SetInt("Tamed_Sehat_" + data.animalType.ToString(), 1);
        }
        PlayerPrefs.Save();
        Debug.Log("🔓 [DEBUG] Semua Hewan (Sehat) telah di-UNLOCK!");
    }

    [ContextMenu("Unlock Semua Hewan (Sakit)")]
    public void UnlockSemuaHewanSakit()
    {
        foreach (var data in animalDatabase)
        {
            PlayerPrefs.SetInt("Tamed_Sakit_" + data.animalType.ToString(), 1);
        }
        PlayerPrefs.Save();
        Debug.Log("🔓 [DEBUG] Semua Hewan (Sakit) telah di-UNLOCK!");
    }

    [ContextMenu("Unlock SEMUA Hewan (Sehat & Sakit)")]
    public void UnlockSemuaTotal()
    {
        foreach (var data in animalDatabase)
        {
            PlayerPrefs.SetInt("Tamed_Sehat_" + data.animalType.ToString(), 1);
            PlayerPrefs.SetInt("Tamed_Sakit_" + data.animalType.ToString(), 1);
        }
        PlayerPrefs.Save();
        Debug.Log("⭐ [DEBUG] SEMUA DATA HEWAN (Sehat & Sakit) berhasil di-UNLOCK!");
    }
}