using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public struct LevelData
{
    public string namaLevel; 
    public string namaScene;
}

public class LevelSelectionManager : MonoBehaviour
{
    [Header("Sistem Sensor Scroll")]
    [Tooltip("Titik tengah dari area Scroll Rect di layar")]
    [SerializeField] private RectTransform titikTengahScroll; 
    [Tooltip("Masukkan gambar kotak level yang ada di dalam Scroll Rect")]
    [SerializeField] private RectTransform[] kartuLevelUI; 

    [Header("Data Level")]
    [SerializeField] private LevelData[] daftarLevel;

    [Header("UI Tambahan (Opsional)")]
    [Tooltip("Teks untuk menampilkan nama level yang sedang di tengah")]
    [SerializeField] private TextMeshProUGUI teksJudulLevel;

    private int indexLevelTerpilih = 0; 

    void Update()
    {
        if (titikTengahScroll != null && kartuLevelUI.Length > 0)
        {
            CariLevelDiTengahLayar();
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

    private void UpdateUILevel()
    {
        if (teksJudulLevel != null && indexLevelTerpilih < daftarLevel.Length)
        {
            teksJudulLevel.text = daftarLevel[indexLevelTerpilih].namaLevel;
        }
    }

    public void MainkanLevelTerpilih()
    {
        if (indexLevelTerpilih >= daftarLevel.Length)
        {
            Debug.LogError("Data level belum diisi di Inspector!");
            return;
        }

        string sceneTujuan = daftarLevel[indexLevelTerpilih].namaScene;
        Debug.Log("Memuat Scene: " + sceneTujuan);
        
        SceneManager.LoadScene(sceneTujuan);
    }
}