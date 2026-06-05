using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem; 

[System.Serializable]
public struct AnimalSpawnData
{
    public AnimalType animalType;
    public GameObject animalModelPrefab; 
    public Transform spawnPoint; 
}

[System.Serializable]
public struct LahanData
{
    public string namaLahan; 
    public Transform cameraPivotLahan; 
    
    [Header("Optimasi Performa")]
    [Tooltip("Masukkan Objek/Wadah 3D dari lahan ini (Misal: Environment_Hutan)")]
    public GameObject wadahLahan3D;
    
    public AnimalSpawnData[] hewanDiLahanIni; 
}

public class ObservatoryManager3D : MonoBehaviour
{
    [Header("Pengaturan UI & 3D")]
    [SerializeField] private GameObject lingkungan3DContainer; 
    [SerializeField] private GameObject panelPemilihanLahan; 
    [SerializeField] private GameObject panelTombolKembali; 

    [Header("Sistem Scroll Otomatis")]
    [SerializeField] private RectTransform titikTengahScroll; 
    [SerializeField] private RectTransform[] kartuLahanUI; 
    private int indexLahanTerpilihOtomatis = 0; 

    [Header("Daftar Lahan & Hewannya")]
    [SerializeField] private LahanData[] daftarLahan;

    [Header("Kamera & UI Pop-Up")]
    [SerializeField] private ObservatoryCamera obsCamera;
    [SerializeField] private GameObject popUpPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI factText;
    
    [Header("Sistem Tombol Rawat")]
    [SerializeField] private Button tombolRawat;
    [SerializeField] private TextMeshProUGUI teksTombolRawat;

    private Camera mainCamera;
    private int currentLahanIndex = 0; 
    private AnimalInteractable hewanSedangDilihat; 

    void Start()
    {
        mainCamera = Camera.main;
        SpawnSemuaHewanSesuaiLahan();
        BukaMenuPemilihan();
    }

    void Update()
    {
        if (panelPemilihanLahan != null && panelPemilihanLahan.activeSelf && titikTengahScroll != null)
        {
            CariLahanDiTengahLayar();
        }

        if (lingkungan3DContainer != null && lingkungan3DContainer.activeSelf)
        {
            HandleTouchInteraction();
        }

        UpdateCountdownTimer();
    }

    private void CariLahanDiTengahLayar()
    {
        float jarakTerdekat = Mathf.Infinity;
        for (int i = 0; i < kartuLahanUI.Length; i++)
        {
            if (kartuLahanUI[i] == null) continue;
            float jarak = Vector3.Distance(titikTengahScroll.position, kartuLahanUI[i].position);
            if (jarak < jarakTerdekat)
            {
                jarakTerdekat = jarak;
                indexLahanTerpilihOtomatis = i; 
            }
        }
    }

    public void MasukLahanTerpilihOtomatis()
    {
        MasukKeLahan(indexLahanTerpilihOtomatis);
    }

    public void BukaMenuPemilihan()
    {
        if (lingkungan3DContainer != null) lingkungan3DContainer.SetActive(false); 
        if (panelPemilihanLahan != null) panelPemilihanLahan.SetActive(true); 
        if (panelTombolKembali != null) panelTombolKembali.SetActive(false); 
        ClosePopUp();
    }

    private void MasukKeLahan(int indexLahan)
    {
        if (indexLahan >= 0 && indexLahan < daftarLahan.Length)
        {
            currentLahanIndex = indexLahan;
            
            if (lingkungan3DContainer != null) lingkungan3DContainer.SetActive(true); 
            if (panelPemilihanLahan != null) panelPemilihanLahan.SetActive(false); 
            if (panelTombolKembali != null) panelTombolKembali.SetActive(true); 

            for (int i = 0; i < daftarLahan.Length; i++)
            {
                if (daftarLahan[i].wadahLahan3D != null)
                {
                    daftarLahan[i].wadahLahan3D.SetActive(i == currentLahanIndex);
                }
            }

            if (obsCamera != null) obsCamera.SnapKeLahan(daftarLahan[currentLahanIndex].cameraPivotLahan);
        }
    }

    private void SpawnSemuaHewanSesuaiLahan()
    {
        foreach (var lahan in daftarLahan)
        {
            foreach (var dataHewan in lahan.hewanDiLahanIni)
            {
                string saveKey = "Tamed_Sakit_" + dataHewan.animalType.ToString();
                if (PlayerPrefs.GetInt(saveKey, 0) == 1)
                {
                    if (dataHewan.animalModelPrefab != null && dataHewan.spawnPoint != null)
                        Instantiate(dataHewan.animalModelPrefab, dataHewan.spawnPoint.position, dataHewan.spawnPoint.rotation, dataHewan.spawnPoint);
                }
            }
        }
    }

    private void HandleTouchInteraction()
    {
        bool isTapped = false;
        Vector2 screenPosition = Vector2.zero;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            isTapped = true;
            screenPosition = Mouse.current.position.ReadValue();
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            isTapped = true;
            screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
        }

        if (isTapped)
        {
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;

            Ray ray = mainCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                AnimalInteractable interactable = hit.collider.GetComponent<AnimalInteractable>();
                if (interactable != null)
                {
                    Transform targetFocus = interactable.focusPoint != null ? interactable.focusPoint : interactable.transform;
                    if (obsCamera != null) obsCamera.FokusKeHewan(targetFocus, interactable.zoomDistance);
                    
                    BukaPopUpHewan(interactable);
                }
            }
        }
    }

    private void BukaPopUpHewan(AnimalInteractable hewan)
    {
        if (popUpPanel == null) return;
        hewanSedangDilihat = hewan; 

        string statusKey = "StatusRawat_" + hewan.animalType.ToString();
        int status = PlayerPrefs.GetInt(statusKey, 0); 

        titleText.text = "Fauna Diselamatkan: " + hewan.namaHewan;

        if (status == 2) 
        {
            factText.text = hewan.faktaEdukasi;
            if (tombolRawat != null) tombolRawat.gameObject.SetActive(false);
        }
        else if (status == 1) 
        {
            factText.text = "Hewan ini sedang dalam tahap pemulihan di Observatory...";
            if (tombolRawat != null) 
            {
                tombolRawat.gameObject.SetActive(true);
                tombolRawat.interactable = false;
            }
        }
        else 
        {
            factText.text = hewan.kondisiSakit;
            if (tombolRawat != null) 
            {
                tombolRawat.gameObject.SetActive(true);
                tombolRawat.interactable = true;
                tombolRawat.onClick.RemoveAllListeners();
                tombolRawat.onClick.AddListener(() => MulaiRawatHewan(hewan));
            }
            if (teksTombolRawat != null) teksTombolRawat.text = "Rawat (" + hewan.waktuRawatMenit + " Menit)";
        }

        popUpPanel.SetActive(true);
    }

    public void MulaiRawatHewan(AnimalInteractable hewan)
    {
        string statusKey = "StatusRawat_" + hewan.animalType.ToString();
        string timeKey = "WaktuSelesai_" + hewan.animalType.ToString();

        PlayerPrefs.SetInt(statusKey, 1);
        System.DateTime waktuSelesai = System.DateTime.Now.AddMinutes(hewan.waktuRawatMenit);
        PlayerPrefs.SetString(timeKey, waktuSelesai.ToBinary().ToString());
        PlayerPrefs.Save();

        BukaPopUpHewan(hewan);
    }

    private void UpdateCountdownTimer()
    {
        if (popUpPanel != null && popUpPanel.activeSelf && hewanSedangDilihat != null)
        {
            string statusKey = "StatusRawat_" + hewanSedangDilihat.animalType.ToString();
            
            if (PlayerPrefs.GetInt(statusKey, 0) == 1)
            {
                string timeKey = "WaktuSelesai_" + hewanSedangDilihat.animalType.ToString();
                
                long tempBinaryWaktu = 0;
                if (long.TryParse(PlayerPrefs.GetString(timeKey, "0"), out tempBinaryWaktu))
                {
                    System.DateTime waktuSelesai = System.DateTime.FromBinary(tempBinaryWaktu);
                    System.TimeSpan sisaWaktu = waktuSelesai - System.DateTime.Now;

                    if (sisaWaktu.TotalSeconds <= 0)
                    {
                        PlayerPrefs.SetInt(statusKey, 2); 
                        PlayerPrefs.SetInt("Tamed_Sehat_" + hewanSedangDilihat.animalType.ToString(), 1); 
                        PlayerPrefs.Save();

                        if (hewanSedangDilihat.efekSembuh != null) hewanSedangDilihat.efekSembuh.Play();
                        BukaPopUpHewan(hewanSedangDilihat); 
                    }
                    else
                    {
                        if (teksTombolRawat != null)
                        {
                            teksTombolRawat.text = string.Format("{0:D2}:{1:D2}:{2:D2}", sisaWaktu.Hours, sisaWaktu.Minutes, sisaWaktu.Seconds);
                        }
                    }
                }
            }
        }
    }

    public void ClosePopUp()
    {
        if (popUpPanel != null) popUpPanel.SetActive(false);
        hewanSedangDilihat = null; 

        if (currentLahanIndex >= 0 && currentLahanIndex < daftarLahan.Length)
        {
            if (obsCamera != null) obsCamera.PindahKeLahan(daftarLahan[currentLahanIndex].cameraPivotLahan);
        }
    }
}