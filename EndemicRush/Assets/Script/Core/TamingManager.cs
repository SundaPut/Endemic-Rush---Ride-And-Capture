using UnityEngine;
using TMPro; 
using System.Collections.Generic;

[System.Serializable]
public struct AnimalEducationData
{
    public AnimalType animalType;
    public string animalName;
    [TextArea(4, 10)] public string educationalFact; 
}

public class TamingManager : MonoBehaviour
{
    public static TamingManager Instance;

    [Header("UI Pop-Up Elements")]
    [SerializeField] private GameObject tamingPanel; 
    [SerializeField] private TextMeshProUGUI titleText; 
    [SerializeField] private TextMeshProUGUI factsText; 

    [Header("Database Edukasi Hewan")]
    [SerializeField] private List<AnimalEducationData> animalDatabase = new List<AnimalEducationData>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (tamingPanel != null) tamingPanel.SetActive(false);
    }

    // --- UPDATE: Menerima status isSick ---
    public void TryTameAnimal(AnimalType type, bool isSick)
    {
        // Pisahkan penyimpanan berdasarkan Sehat / Sakit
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
            // Ubah judul pop-up sesuai kondisi hewan
            string judulPopUp = isSick ? " " + data.animalName : " " + data.animalName;
            ShowTamingPopUp(judulPopUp, data.educationalFact);
        }
        else
        {
            Debug.LogWarning($"[TAMING] Data edukasi untuk {type} belum diisi di Inspector!");
        }
    }

    private void ShowTamingPopUp(string title, string facts)
    {
        if (tamingPanel == null) return;

        titleText.text = title;
        factsText.text = facts;

        tamingPanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void CloseTamingPopUp()
    {
        if (tamingPanel != null) tamingPanel.SetActive(false);
        Time.timeScale = 1f; 
    }

    // --- UPDATE: Mengecek status jinak dengan spesifik (Sakit/Sehat) ---
    public bool IsAnimalTamed(AnimalType type, bool isSick)
    {
        string statusString = isSick ? "Sakit" : "Sehat";
        string saveKey = "Tamed_" + statusString + "_" + type.ToString();
        return PlayerPrefs.GetInt(saveKey, 0) == 1;
    }
    
    [ContextMenu("Reset All Tamed Data")]
    public void ResetTamedData()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("[TAMING] Semua data hewan dijinakkan/diselamatkan berhasil di-reset!");
    }
}