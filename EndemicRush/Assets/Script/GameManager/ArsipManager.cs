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

public class ArsipManager : MonoBehaviour
{
    [Header("Daftar Hubungan Data & UI")]
    [SerializeField] private HewanUISlot[] arsipHewan;
    [SerializeField] private ArtefakUISlot[] arsipArtefak;

    [Header("UI Pop-Up Detail")]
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
    }

    public void BukaDetailHewan(int indexKartu)
    {
        if (indexKartu < 0 || indexKartu >= arsipHewan.Length) return;

        HewanUISlot slot = arsipHewan[indexKartu];
        if (slot.data == null) return;

        string saveKey = "Tamed_Sehat_" + slot.data.animalType.ToString();
        
        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            TampilkanKeUI(slot.data.namaHewan, slot.data.fotoHewan, slot.data.deskripsiHewan, "Status: " + slot.data.statusKelangkaan);
        }
    }

    public void BukaDetailArtefak(int indexKartu)
    {
        if (indexKartu < 0 || indexKartu >= arsipArtefak.Length) return;

        ArtefakUISlot slot = arsipArtefak[indexKartu];
        if (slot.data == null) return;

        TampilkanKeUI(slot.data.namaArtefak, slot.data.fotoArtefak, slot.data.deskripsiArtefak, "Status: " + slot.data.statusKelangkaan);
    }

    private void TampilkanKeUI(string nama, Sprite foto, string deskripsi, string infoTambahan)
    {
        if (namaDetail != null) namaDetail.text = nama;
        if (fotoDetail != null) fotoDetail.sprite = foto;
        if (deskripsiDetail != null) deskripsiDetail.text = deskripsi;
        
        if (kelangkaanDetail != null) 
        {
            kelangkaanDetail.text = infoTambahan;
            kelangkaanDetail.gameObject.SetActive(infoTambahan != ""); 
        }

        if (detailPanel != null) detailPanel.SetActive(true);
    }

    public void TutupDetail()
    {
        if (detailPanel != null) detailPanel.SetActive(false);
    }
}