using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using TMPro; 

[System.Serializable]
public struct LevelData
{
    public string namaLevel; 
    public string namaScene; 
    
    [Header("Visual Background")]
    [Tooltip("Gambar latar belakang khusus untuk level ini")]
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
    [Tooltip("Masukkan komponen Image dari Background belakang menu")]
    [SerializeField] private Image backgroundImage;

    [Header("Efek Animasi Scale Kartu")]
    [SerializeField] private float ukuranNormal = 1.0f;
    [SerializeField] private float ukuranKecil = 0.7f;
    [SerializeField] private float kecepatanScale = 10f;
    private int indexLevelTerpilih = 0; 

    void Start()
    {
        UpdateUILevel();
    }

    private void OnEnable()
    {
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
        SceneManager.LoadScene(sceneTujuan);
    }
}