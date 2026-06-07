using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct ArsipSlot
{
    [Header("Pengaturan UI Kartu")]
    [Tooltip("Pilih jenis hewan")]
    public AnimalType animalType;
    
    [Tooltip("Tampilan UI saat hewan BELUM ditaming (Siluet)")]
    public GameObject lockedPanel;   
    
    [Tooltip("Tampilan UI saat hewan SUDAH ditaming (Berwarna)")]
    public GameObject unlockedPanel; 

    [Header("Data Detail Hewan")]
    public string namaHewan;
    public Sprite fotoHewan;
    public string statusKelangkaan;
    
    [TextArea(4, 10)]
    public string deskripsiHewan;
}

public class ArsipManager : MonoBehaviour
{
    [Header("Daftar Kartu Hewan di Arsip")]
    [SerializeField] private ArsipSlot[] arsipSlots;

    [Header("UI Pop-Up Detail Hewan")]
    [SerializeField] private GameObject detailPanel;
    [SerializeField] private Image fotoDetail;
    [SerializeField] private TextMeshProUGUI namaDetail;
    [SerializeField] private TextMeshProUGUI kelangkaanDetail;
    [SerializeField] private TextMeshProUGUI deskripsiDetail;

    private void OnEnable()
    {
        RefreshArsip();
        if (detailPanel != null) detailPanel.SetActive(false); 
    }

    public void RefreshArsip()
    {
        foreach (ArsipSlot slot in arsipSlots)
        {
            string saveKey = "Tamed_Sehat_" + slot.animalType.ToString();
            bool isTamed = PlayerPrefs.GetInt(saveKey, 0) == 1;

            if (slot.lockedPanel != null) slot.lockedPanel.SetActive(!isTamed);
            if (slot.unlockedPanel != null) slot.unlockedPanel.SetActive(isTamed);
        }
    }

    public void BukaDetailHewan(int indexKartu)
    {
        if (indexKartu < 0 || indexKartu >= arsipSlots.Length) return;

        ArsipSlot slot = arsipSlots[indexKartu];
        string saveKey = "Tamed_Sehat_" + slot.animalType.ToString();
        
        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            // Isi data UI Pop-Up dengan data dari slot hewan ini
            if (namaDetail != null) namaDetail.text = slot.namaHewan;
            if (fotoDetail != null) fotoDetail.sprite = slot.fotoHewan;
            if (kelangkaanDetail != null) kelangkaanDetail.text = "Status: " + slot.statusKelangkaan;
            if (deskripsiDetail != null) deskripsiDetail.text = slot.deskripsiHewan;

            // Nyalakan Pop-Up
            if (detailPanel != null) detailPanel.SetActive(true);
        }
        else
        {
            Debug.Log($"[ARSIP] {slot.animalType} belum ditaming, detail tidak bisa dibuka.");
        }
    }

    public void TutupDetailHewan()
    {
        if (detailPanel != null) detailPanel.SetActive(false);
    }
    
    [ContextMenu("Buka Semua Hewan (Cheat)")]
    public void UnlockAllForTesting()
    {
        foreach (ArsipSlot slot in arsipSlots)
        {
            PlayerPrefs.SetInt("Tamed_Sehat_" + slot.animalType.ToString(), 1);
        }
        PlayerPrefs.Save();
        RefreshArsip();
        Debug.Log("[ARSIP] Semua hewan berhasil dibuka untuk testing!");
    }
}