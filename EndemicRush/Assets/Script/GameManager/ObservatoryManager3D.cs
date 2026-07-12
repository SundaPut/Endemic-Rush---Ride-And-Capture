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
    public GameObject wadahLahan3D; 
    public Sprite backgroundLahan; 
    public AnimalSpawnData[] hewanDiLahanIni; 
}

public class ObservatoryManager3D : MonoBehaviour
{
    [Header("Pengaturan UI & 3D")]
    [SerializeField] private GameObject lingkungan3DContainer; 
    [SerializeField] private GameObject panelPemilihanLahan; 
    [SerializeField] private GameObject panelTombolKembali; 

    [Header("Sistem Scroll Otomatis & Efek Menu")]
    [SerializeField] private RectTransform titikTengahScroll; 
    [SerializeField] private RectTransform[] kartuLahanUI; 
    [SerializeField] private Image backgroundImage; 
    
    [Tooltip("UI Text untuk menampilkan nama lahan yang sedang dipilih")]
    [SerializeField] private TextMeshProUGUI teksNamaLahanUI; 

    [SerializeField] private float ukuranNormal = 1.0f; 
    [SerializeField] private float ukuranKecil = 0.7f;  
    [SerializeField] private float kecepatanScale = 10f; 

    private int indexLahanTerpilihOtomatis = 0; 

    [Header("Daftar Lahan & Hewannya")]
    [SerializeField] private LahanData[] daftarLahan;

    [Header("Kamera & UI Pop-Up")]
    [SerializeField] private ObservatoryCamera obsCamera;
    [SerializeField] private GameObject popUpPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI factText;
    [SerializeField] private Image fotoProfilUI; 
    
    [Header("Sistem Tombol (Rawat & Lepas)")]
    [SerializeField] private Button tombolRawat;
    [SerializeField] private TextMeshProUGUI teksTombolRawat;
    [SerializeField] private Button tombolLepaskan; 

    private Camera mainCamera;
    private int currentLahanIndex = 0; 
    private AnimalInteractable hewanSedangDilihat; 

    private List<AnimalInteractable> daftarHewanAktif = new List<AnimalInteractable>();
    private float cekBackgroundTimer = 0f;

    void Start()
    {
        mainCamera = Camera.main;
        SpawnSemuaHewanSesuaiLahan();
        BukaMenuPemilihan();
    }

    private void OnEnable()
    {
        BukaMenuPemilihan();
    }

    private void OnDisable()
    {
        if (lingkungan3DContainer != null) lingkungan3DContainer.SetActive(false);
        if (popUpPanel != null) popUpPanel.SetActive(false);
        hewanSedangDilihat = null;
    }

    void Update()
    {
        if (panelPemilihanLahan != null && panelPemilihanLahan.activeSelf && titikTengahScroll != null)
        {
            CariLahanDiTengahLayar();
            JalankanEfekAnimasiScale(); 
        }

        if (lingkungan3DContainer != null && lingkungan3DContainer.activeSelf)
        {
            HandleTouchInteraction();
        }

        UpdateCountdownTimer();

        cekBackgroundTimer += Time.deltaTime;
        if (cekBackgroundTimer >= 1f)
        {
            cekBackgroundTimer = 0f;
            CekStatusHewanBackground();
        }
    }

    private int EvaluasiStatusWaktuHewan(AnimalType tipeHewan)
    {
        string statusKey = "StatusRawat_" + tipeHewan.ToString();
        int status = PlayerPrefs.GetInt(statusKey, 0);

        if (status == 1) 
        {
            string timeKey = "WaktuSelesai_" + tipeHewan.ToString();
            long tempBinaryWaktu = 0;
            if (long.TryParse(PlayerPrefs.GetString(timeKey, "0"), out tempBinaryWaktu))
            {
                System.DateTime waktuSelesai = System.DateTime.FromBinary(tempBinaryWaktu);
                if (System.DateTime.Now >= waktuSelesai)
                {
                    PlayerPrefs.SetInt(statusKey, 2);
                    PlayerPrefs.SetInt("Tamed_Sehat_" + tipeHewan.ToString(), 1);
                    PlayerPrefs.Save();
                    return 2; 
                }
            }
        }
        return status;
    }

    private void CekStatusHewanBackground()
    {
        for (int i = daftarHewanAktif.Count - 1; i >= 0; i--)
        {
            AnimalInteractable hewan = daftarHewanAktif[i];
            
            if (hewan == null)
            {
                daftarHewanAktif.RemoveAt(i);
                continue;
            }

            if (hewanSedangDilihat == hewan && popUpPanel != null && popUpPanel.activeSelf)
                continue;

            int status = EvaluasiStatusWaktuHewan(hewan.animalType);
            if (status == 2)
            {
                FloatingIcon icon = hewan.GetComponentInChildren<FloatingIcon>(true);
                if (icon != null) icon.SetSehat();
            }
        }
    }

    private void CariLahanDiTengahLayar()
    {
        float jarakTerdekat = Mathf.Infinity;
        int indexTerdekat = indexLahanTerpilihOtomatis;

        for (int i = 0; i < kartuLahanUI.Length; i++)
        {
            if (kartuLahanUI[i] == null) continue;
            float jarak = Vector3.Distance(titikTengahScroll.position, kartuLahanUI[i].position);
            if (jarak < jarakTerdekat)
            {
                jarakTerdekat = jarak;
                indexTerdekat = i; 
            }
        }

        if (indexLahanTerpilihOtomatis != indexTerdekat)
        {
            indexLahanTerpilihOtomatis = indexTerdekat;
            UpdateUIBackground(); 
        }
    }

    private void JalankanEfekAnimasiScale()
    {
        for (int i = 0; i < kartuLahanUI.Length; i++)
        {
            if (kartuLahanUI[i] == null) continue;
            float targetScale = (i == indexLahanTerpilihOtomatis) ? ukuranNormal : ukuranKecil;
            kartuLahanUI[i].localScale = Vector3.Lerp(kartuLahanUI[i].localScale, new Vector3(targetScale, targetScale, 1f), Time.deltaTime * kecepatanScale);
        }
    }

    private void UpdateUIBackground()
    {
        if (indexLahanTerpilihOtomatis >= 0 && indexLahanTerpilihOtomatis < daftarLahan.Length)
        {
            if (backgroundImage != null)
            {
                Sprite targetBg = daftarLahan[indexLahanTerpilihOtomatis].backgroundLahan;
                if (targetBg != null) backgroundImage.sprite = targetBg;
            }

            if (teksNamaLahanUI != null)
            {
                teksNamaLahanUI.text = daftarLahan[indexLahanTerpilihOtomatis].namaLahan;
            }
        }
    }

    public void MasukLahanTerpilihOtomatis() { MasukKeLahan(indexLahanTerpilihOtomatis); }

    public void BukaMenuPemilihan()
    {
        if (lingkungan3DContainer != null) lingkungan3DContainer.SetActive(false); 
        if (panelPemilihanLahan != null) panelPemilihanLahan.SetActive(true); 
        if (panelTombolKembali != null) panelTombolKembali.SetActive(false); 
        UpdateUIBackground(); 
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
                if (daftarLahan[i].wadahLahan3D != null) daftarLahan[i].wadahLahan3D.SetActive(i == currentLahanIndex);
            }
            if (obsCamera != null) obsCamera.SnapKeLahan(daftarLahan[currentLahanIndex].cameraPivotLahan);
        }
    }

    private void SpawnSemuaHewanSesuaiLahan()
    {
        daftarHewanAktif.Clear(); 

        foreach (var lahan in daftarLahan)
        {
            foreach (var dataHewan in lahan.hewanDiLahanIni)
            {
                string saveKey = "Tamed_Sakit_" + dataHewan.animalType.ToString();
                
                if (PlayerPrefs.GetInt(saveKey, 0) == 1)
                {
                    if (dataHewan.animalModelPrefab != null && dataHewan.spawnPoint != null)
                    {
                        GameObject spawnObj = Instantiate(dataHewan.animalModelPrefab, dataHewan.spawnPoint.position, dataHewan.spawnPoint.rotation, dataHewan.spawnPoint);
                        
                        AnimalInteractable ai = spawnObj.GetComponentInChildren<AnimalInteractable>();
                        if (ai != null) 
                        {
                            daftarHewanAktif.Add(ai);
                        }
                        else
                        {
                            Debug.LogWarning("Skrip AnimalInteractable tidak ditemukan pada hewan: " + dataHewan.animalType);
                        }

                        int status = EvaluasiStatusWaktuHewan(dataHewan.animalType);
                        FloatingIcon icon = spawnObj.GetComponentInChildren<FloatingIcon>(true);
                        
                        if (icon != null)
                        {
                            if (status == 2) icon.SetSehat();
                            else icon.SetSakit();
                        }
                    }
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
                AnimalInteractable interactable = hit.collider.GetComponentInParent<AnimalInteractable>();
                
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

        if (fotoProfilUI != null)
        {
            fotoProfilUI.gameObject.SetActive(hewan.fotoProfil != null);
            if (hewan.fotoProfil != null) fotoProfilUI.sprite = hewan.fotoProfil;
        }

        int status = EvaluasiStatusWaktuHewan(hewan.animalType); 
        titleText.text = " " + hewan.namaHewan;

        if (status == 2) 
        {
            FloatingIcon icon = hewan.GetComponentInChildren<FloatingIcon>(true);
            if (icon != null) icon.SetSehat();

            factText.text = hewan.faktaEdukasi;
            if (tombolRawat != null) tombolRawat.gameObject.SetActive(false);
            if (teksTombolRawat != null) teksTombolRawat.gameObject.SetActive(false);

            if (tombolLepaskan != null) 
            {
                tombolLepaskan.gameObject.SetActive(true);
                tombolLepaskan.onClick.RemoveAllListeners();
                tombolLepaskan.onClick.AddListener(() => LepasHewan(hewan));
            }
        }
        else if (status == 1) 
        {
            factText.text = "Hewan ini sedang dalam tahap pemulihan....";
            if (tombolLepaskan != null) tombolLepaskan.gameObject.SetActive(false);
            if (teksTombolRawat != null) teksTombolRawat.gameObject.SetActive(true);

            if (tombolRawat != null) 
            {
                tombolRawat.gameObject.SetActive(true);
                tombolRawat.interactable = false;
            }
        }
        else 
        {
            factText.text = hewan.kondisiSakit;
            if (tombolLepaskan != null) tombolLepaskan.gameObject.SetActive(false);
            if (tombolRawat != null) 
            {
                tombolRawat.gameObject.SetActive(true);
                tombolRawat.interactable = true;
                tombolRawat.onClick.RemoveAllListeners();
                tombolRawat.onClick.AddListener(() => MulaiRawatHewan(hewan));
            }

            if (teksTombolRawat != null) 
            {
                teksTombolRawat.gameObject.SetActive(true);
                teksTombolRawat.text = "(" + hewan.waktuRawatMenit + " Menit)";
            }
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

    public void LepasHewan(AnimalInteractable hewan)
    {
        PlayerPrefs.SetInt("Tamed_Sakit_" + hewan.animalType.ToString(), 0);
        PlayerPrefs.SetInt("StatusRawat_" + hewan.animalType.ToString(), 0);
        PlayerPrefs.Save();

        AudioEvents.OnPlayOneShotSFX?.Invoke("event:/SFX/UI_tamed");

        Destroy(hewan.gameObject);
        ClosePopUp();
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
                        
                        FloatingIcon icon = hewanSedangDilihat.GetComponentInChildren<FloatingIcon>(true);
                        if (icon != null) icon.SetSehat();

                        BukaPopUpHewan(hewanSedangDilihat); 
                    }
                    else
                    {
                        if (teksTombolRawat != null) teksTombolRawat.text = string.Format("{0:D2}:{1:D2}:{2:D2}", sisaWaktu.Hours, sisaWaktu.Minutes, sisaWaktu.Seconds);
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