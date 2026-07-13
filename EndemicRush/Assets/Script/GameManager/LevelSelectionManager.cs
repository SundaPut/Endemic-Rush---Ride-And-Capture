using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using TMPro; 
using System.Collections; 

[System.Serializable]
public struct LevelData
{
    public string namaLevel; 
    public string namaScene; 
    
    [Header("Visual Background")]
    public Sprite backgroundLevel;
}

public class LevelSelectionManager : MonoBehaviour
{
    [Header("Sistem Sensor Scroll")]
    [SerializeField] private RectTransform titikTengahScroll; 
    [SerializeField] private RectTransform[] kartuLevelUI; 

    [Header("Data Level")]
    [SerializeField] private LevelData[] daftarLevel;

    [Header("UI Tambahan & Background")]
    [SerializeField] private TextMeshProUGUI teksJudulLevel;
    [SerializeField] private Image backgroundImage;

    [Header("Efek Animasi Scale Kartu")]
    [SerializeField] private float ukuranNormal = 1.0f;
    [SerializeField] private float ukuranKecil = 0.7f;
    [SerializeField] private float kecepatanScale = 10f;
    private int indexLevelTerpilih = 0; 

    [Header("Loading Screen Settings")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private TextMeshProUGUI loadingTitleText;
    [SerializeField] private TextMeshProUGUI loadingText;
    
    [Header("Loading Background Settings")]
    [SerializeField] private Image loadingBackgroundImage;
    [SerializeField] private Sprite[] kumpulanGambarLoading;
    [SerializeField] private float waktuGantiGambar = 2.0f;

    void Start()
    {
        UpdateUILevel();
        if (loadingPanel != null) loadingPanel.SetActive(false); 
        StartCoroutine(SetupAwalUI());
    }

    private void OnEnable()
    {
        StartCoroutine(SetupAwalUI());
        UpdateUILevel();
    }

    void Update()
    {
        if (titikTengahScroll != null && kartuLevelUI.Length > 0)
        {
            CariLevelDiTengahLayar();
            JalankanEfekAnimasiScale();
        }
    }

    private void CariLevelDiTengahLayar()
    {
        float jarakTerdekat = Mathf.Infinity;
        int indexTerdekat = 0;

        for (int i = 0; i < kartuLevelUI.Length; i++)
        {
            if (kartuLevelUI[i] == null) continue;

            float jarak = Vector3.Distance(titikTengahScroll.position, kartuLevelUI[i].position);
            
            if (jarak < jarakTerdekat)
            {
                jarakTerdekat = jarak;
                indexTerdekat = i; 
            }
        }

        if (indexLevelTerpilih != indexTerdekat)
        {
            indexLevelTerpilih = indexTerdekat;
            UpdateUILevel();
        }
    }

    private void JalankanEfekAnimasiScale()
    {
        for (int i = 0; i < kartuLevelUI.Length; i++)
        {
            if (kartuLevelUI[i] == null) continue;

            float targetScale = (i == indexLevelTerpilih) ? ukuranNormal : ukuranKecil;
            Vector3 targetVector = new Vector3(targetScale, targetScale, 1f);

            kartuLevelUI[i].localScale = Vector3.Lerp(kartuLevelUI[i].localScale, targetVector, Time.deltaTime * kecepatanScale);
        }
    }

    private void UpdateUILevel()
    {
        if (indexLevelTerpilih < daftarLevel.Length)
        {
            if (teksJudulLevel != null) 
            {
                teksJudulLevel.text = daftarLevel[indexLevelTerpilih].namaLevel;
            }

            if (backgroundImage != null && daftarLevel[indexLevelTerpilih].backgroundLevel != null)
            {
                backgroundImage.sprite = daftarLevel[indexLevelTerpilih].backgroundLevel;
            }
        }
    }

    public void MainkanLevelTerpilih()
    {
        if (indexLevelTerpilih >= daftarLevel.Length) return;

        string sceneTujuan = daftarLevel[indexLevelTerpilih].namaScene;
        
        AudioEvents.OnStopLevelMusic?.Invoke(); 
        StartCoroutine(LoadSceneAsync(sceneTujuan));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        if (loadingPanel != null) loadingPanel.SetActive(true);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false; 

        float progressVisual = 0f;
        
        float timerGantiGambar = 0f;
        int indexGambarSekarang = 0;

        float timerAnimasiTitik = 0f;
        int jumlahTitik = 0;

        if (loadingBackgroundImage != null && kumpulanGambarLoading.Length > 0)
        {
            indexGambarSekarang = Random.Range(0, kumpulanGambarLoading.Length);
            loadingBackgroundImage.sprite = kumpulanGambarLoading[indexGambarSekarang];
        }

        while (!operation.isDone)
        {
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);
            progressVisual = Mathf.MoveTowards(progressVisual, targetProgress, Time.deltaTime * 1.5f);

            if (loadingSlider != null) loadingSlider.value = progressVisual;
            if (loadingText != null) loadingText.text = Mathf.RoundToInt(progressVisual * 100f) + "%";

            if (loadingTitleText != null)
            {
                timerAnimasiTitik += Time.deltaTime;
                if (timerAnimasiTitik >= 0.4f)
                {
                    timerAnimasiTitik = 0f;
                    jumlahTitik = (jumlahTitik + 1) % 4;

                    string titik = new string('.', jumlahTitik);
                    loadingTitleText.text = "Loading" + titik;
                }
            }

            if (loadingBackgroundImage != null && kumpulanGambarLoading.Length > 1)
            {
                timerGantiGambar += Time.deltaTime;
                if (timerGantiGambar >= waktuGantiGambar)
                {
                    timerGantiGambar = 0f; 
                    indexGambarSekarang++; 
                    
                    if (indexGambarSekarang >= kumpulanGambarLoading.Length) 
                    {
                        indexGambarSekarang = 0;
                    }

                    loadingBackgroundImage.sprite = kumpulanGambarLoading[indexGambarSekarang];
                }
            }

            if (operation.progress >= 0.9f && progressVisual >= 1f)
            {
                yield return new WaitForSeconds(0.5f);
                operation.allowSceneActivation = true;
            }

            yield return null; 
        }
    }

    private IEnumerator SetupAwalUI()
    {
        yield return new WaitForEndOfFrame(); 

        if (titikTengahScroll != null && kartuLevelUI.Length > 0)
        {
            CariLevelDiTengahLayar();
            
            for (int i = 0; i < kartuLevelUI.Length; i++)
            {
                if (kartuLevelUI[i] == null) continue;
                
                float targetScale = (i == indexLevelTerpilih) ? ukuranNormal : ukuranKecil;
                kartuLevelUI[i].localScale = new Vector3(targetScale, targetScale, 1f);
            }
        }
        UpdateUILevel();
    }
}