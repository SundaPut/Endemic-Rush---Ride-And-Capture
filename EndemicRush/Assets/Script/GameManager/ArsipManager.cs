using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct HewanUISlot
{
    public AnimalData data;
    public GameObject lockedPanel;
    public GameObject unlockedPanel;
}

[System.Serializable]
public struct ArtefakUISlot
{
    public ArtefakData data;
    public GameObject lockedPanel; 
    public GameObject unlockedPanel;
}

[System.Serializable]
public struct BuildingUISlot
{
    public BuildingData data;
    public GameObject lockedPanel;
    public GameObject unlockedPanel;
}

public class ArsipManager : MonoBehaviour
{
    [Header("Daftar Hubungan Data & UI")]
    [SerializeField] private HewanUISlot[] arsipHewan;
    [SerializeField] private ArtefakUISlot[] arsipArtefak;
    [SerializeField] private BuildingUISlot[] arsipBuilding;

    [Header("UI Pop-Up Detail")]
    [SerializeField] private GameObject detailPanel;
    [SerializeField] private Image fotoDetail;
    [SerializeField] private TextMeshProUGUI namaDetail;
    [SerializeField] private TextMeshProUGUI kelangkaanDetail;
    [SerializeField] private TextMeshProUGUI deskripsiDetail;
    
    [Header("Terjemahan Status (Baru)")]
    [Tooltip("Masukkan komponen Text UI untuk Status English (Opsional. Jika kosong, akan digabung ke bawah Teks Kelangkaan)")]
    [SerializeField] private TextMeshProUGUI statusEnglishDetail; 

    [Header("Panel Daftar (Untuk Disembunyikan)")]
    [SerializeField] private GameObject scrollPanelHewan;
    [SerializeField] private GameObject scrollPanelArtefak;
    [SerializeField] private GameObject scrollPanelBuilding;

    private bool isHewanActiveBefore;
    private bool isArtefakActiveBefore;
    private bool isBuildingActiveBefore;

    private void OnEnable()
    {
        RefreshArsip();
        if (detailPanel != null) detailPanel.SetActive(false); 

        if (scrollPanelHewan != null && isHewanActiveBefore) scrollPanelHewan.SetActive(true);
        if (scrollPanelArtefak != null && isArtefakActiveBefore) scrollPanelArtefak.SetActive(true);
        if (scrollPanelBuilding != null && isBuildingActiveBefore) scrollPanelBuilding.SetActive(true);
    }

    public void RefreshArsip()
    {
        foreach (HewanUISlot slot in arsipHewan)
        {
            if (slot.data == null) continue;
            string saveKey = "Tamed_Sehat_" + slot.data.animalType.ToString();
            bool isTamed = PlayerPrefs.GetInt(saveKey, 0) == 1;

            if (slot.lockedPanel != null) slot.lockedPanel.SetActive(!isTamed);
            if (slot.unlockedPanel != null) slot.unlockedPanel.SetActive(isTamed);
        }

        foreach (ArtefakUISlot slot in arsipArtefak)
        {
            if (slot.data == null) continue;
            
            if (slot.lockedPanel != null) slot.lockedPanel.SetActive(false);
            if (slot.unlockedPanel != null) slot.unlockedPanel.SetActive(true);
        }

        foreach (BuildingUISlot slot in arsipBuilding)
        {
            if (slot.data == null) continue;

            if (slot.lockedPanel != null) slot.lockedPanel.SetActive(false);
            if (slot.unlockedPanel != null) slot.unlockedPanel.SetActive(true);
        }
    }

    public void BukaDetailHewan(int indexKartu)
    {
        if (indexKartu < 0 || indexKartu >= arsipHewan.Length) return;

        HewanUISlot slot = arsipHewan[indexKartu];
        if (slot.data == null) return;

        string saveKey = "Tamed_Sehat_" + slot.data.animalType.ToString();
        
        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            TampilkanKeUI(slot.data.namaHewan, slot.data.fotoHewan, slot.data.deskripsiHewan, "Status: " + slot.data.statusKelangkaan, slot.data.statusEnglish);
        }
    }

    public void BukaDetailArtefak(int indexKartu)
    {
        if (indexKartu < 0 || indexKartu >= arsipArtefak.Length) return;

        ArtefakUISlot slot = arsipArtefak[indexKartu];
        if (slot.data == null) return;

        TampilkanKeUI(slot.data.namaArtefak, slot.data.fotoArtefak, slot.data.deskripsiArtefak, "Status: " + slot.data.statusKelangkaan, slot.data.statusEnglish);
    }

    public void BukaDetailBuilding(int indexKartu)
    {
        if (indexKartu < 0 || indexKartu >= arsipBuilding.Length) return;

        BuildingUISlot slot = arsipBuilding[indexKartu];
        if (slot.data == null) return;

        TampilkanKeUI(slot.data.namaBuilding, slot.data.fotoBuilding, slot.data.deskripsiBuilding, "Asal: " + slot.data.AsalBuilding, slot.data.statusEnglish);
    }
    
    private void TampilkanKeUI(string nama, Sprite foto, string deskripsi, string infoTambahan, string statusEnglish = "")
    {
        if (namaDetail != null) namaDetail.text = nama;
        if (fotoDetail != null) fotoDetail.sprite = foto;
        if (deskripsiDetail != null) deskripsiDetail.text = deskripsi;
        
        if (statusEnglishDetail != null) 
        {
            if (kelangkaanDetail != null) kelangkaanDetail.text = infoTambahan;
            statusEnglishDetail.text = statusEnglish;
            statusEnglishDetail.gameObject.SetActive(statusEnglish != "");
        }
        else if (kelangkaanDetail != null)
        {
            if (statusEnglish != "") kelangkaanDetail.text = infoTambahan + "\n<i><color=#D3D3D3>" + statusEnglish + "</color></i>";
            else kelangkaanDetail.text = infoTambahan;
            kelangkaanDetail.gameObject.SetActive(infoTambahan != "" || statusEnglish != "");
        }

        if (scrollPanelHewan != null)
        {
            isHewanActiveBefore = scrollPanelHewan.activeSelf;
            if (isHewanActiveBefore) scrollPanelHewan.SetActive(false);
        }

        if (scrollPanelArtefak != null)
        {
            isArtefakActiveBefore = scrollPanelArtefak.activeSelf;
            if (isArtefakActiveBefore) scrollPanelArtefak.SetActive(false);
        }

        if (scrollPanelBuilding != null)
        {
            isBuildingActiveBefore = scrollPanelBuilding.activeSelf;
            if (isBuildingActiveBefore) scrollPanelBuilding.SetActive(false);
        }

        if (detailPanel != null) detailPanel.SetActive(true);
    }

    public void TutupDetail()
    {
        if (detailPanel != null) detailPanel.SetActive(false);
        
        if (scrollPanelHewan != null && isHewanActiveBefore) scrollPanelHewan.SetActive(true);
        if (scrollPanelArtefak != null && isArtefakActiveBefore) scrollPanelArtefak.SetActive(true);
        if (scrollPanelBuilding != null && isBuildingActiveBefore) scrollPanelBuilding.SetActive(true);
    }
}