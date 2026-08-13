using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement; 

public class TutorialManager : MonoBehaviour
{
    [Header("Referensi UI Utama")]
    [Tooltip("Wadah utama panel tutorial")]
    public GameObject panelTutorialUtama;
    
    [Tooltip("Masukkan Slide 1, Slide 2, dst ke dalam array ini")]
    public GameObject[] daftarSlide;

    [Header("Referensi Tombol Navigasi")]
    public GameObject tombolKiri;
    public GameObject tombolKanan;
    public GameObject tombolMulai;

    [Header("Pengaturan Animasi Slide")]
    public float durasiAnimasi = 0.3f;
    public float jarakGeserLayar = 1500f;

    [Header("Pengaturan Debug")]
    public bool resetTutorialUntukTesting = false;

    private int indeksSlideSaatIni = 0;
    private bool sedangAnimasi = false;
    private FMOD.Studio.Bus gameplayBus;

    void Start()
    {
        gameplayBus = FMODUnity.RuntimeManager.GetBus("bus:/SFX/Game_Paused_Bus");

        if (resetTutorialUntukTesting)
        {
            PlayerPrefs.DeleteKey("SudahLihatTutorialCarousel");
        }

        string namaSceneSekarang = SceneManager.GetActiveScene().name;

        if (namaSceneSekarang == "MainMenu") 
        {
            panelTutorialUtama.SetActive(false); 
        }
        else 
        {
            if (PlayerPrefs.GetInt("SudahLihatTutorialCarousel", 0) == 0)
            {
                InisialisasiTutorial();
            }
            else
            {
                panelTutorialUtama.SetActive(false);
                Time.timeScale = 1f; 
            }
        }
    }

    public void BukaTutorialManual()
    {
        InisialisasiTutorial();
    }

    void InisialisasiTutorial()
    {
        panelTutorialUtama.SetActive(true);
        indeksSlideSaatIni = 0;
        sedangAnimasi = false;

        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            gameplayBus.setPaused(true);
            Time.timeScale = 0f; 
        }

        for (int i = 0; i < daftarSlide.Length; i++)
        {
            RectTransform rect = daftarSlide[i].GetComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            daftarSlide[i].SetActive(i == 0); 
        }

        PerbaruiVisibilitasTombol();
    }

    public void GeserKanan()
    {
        if (sedangAnimasi || indeksSlideSaatIni >= daftarSlide.Length - 1) return;

        int indeksLama = indeksSlideSaatIni;
        indeksSlideSaatIni++;
        StartCoroutine(AnimasiGeser(indeksLama, indeksSlideSaatIni, -1f, 1f));
    }

    public void GeserKiri()
    {
        if (sedangAnimasi || indeksSlideSaatIni <= 0) return;

        int indeksLama = indeksSlideSaatIni;
        indeksSlideSaatIni--;
        StartCoroutine(AnimasiGeser(indeksLama, indeksSlideSaatIni, 1f, -1f));
    }

    private IEnumerator AnimasiGeser(int indeksKeluar, int indeksMasuk, float arahKeluar, float arahMasuk)
    {
        sedangAnimasi = true;
        PerbaruiVisibilitasTombol();

        RectTransform rectKeluar = daftarSlide[indeksKeluar].GetComponent<RectTransform>();
        RectTransform rectMasuk = daftarSlide[indeksMasuk].GetComponent<RectTransform>();

        Vector2 posisiTengah = Vector2.zero;
        Vector2 posisiKeluar = new Vector2(jarakGeserLayar * arahKeluar, 0f);
        Vector2 posisiMasukAwal = new Vector2(jarakGeserLayar * arahMasuk, 0f);

        rectMasuk.anchoredPosition = posisiMasukAwal;
        daftarSlide[indeksMasuk].SetActive(true);

        float waktuBerjalan = 0f;

        while (waktuBerjalan < durasiAnimasi)
        {
            waktuBerjalan += Time.unscaledDeltaTime; 
            float t = Mathf.Clamp01(waktuBerjalan / durasiAnimasi);
            float smoothT = t * t * (3f - 2f * t);

            rectKeluar.anchoredPosition = Vector2.Lerp(posisiTengah, posisiKeluar, smoothT);
            rectMasuk.anchoredPosition = Vector2.Lerp(posisiMasukAwal, posisiTengah, smoothT);

            yield return null;
        }

        rectKeluar.anchoredPosition = posisiKeluar;
        rectMasuk.anchoredPosition = posisiTengah;

        daftarSlide[indeksKeluar].SetActive(false);
        sedangAnimasi = false;
    }

    void PerbaruiVisibilitasTombol()
    {
        tombolKiri.SetActive(indeksSlideSaatIni > 0);

        if (indeksSlideSaatIni == daftarSlide.Length - 1)
        {
            tombolKanan.SetActive(false);
            tombolMulai.SetActive(true);
        }
        else
        {
            tombolKanan.SetActive(true);
            tombolMulai.SetActive(false);
        }
    }

    public void TutupTutorial()
    {
        PlayerPrefs.SetInt("SudahLihatTutorialCarousel", 1);
        PlayerPrefs.Save();

        panelTutorialUtama.SetActive(false);
        
        string namaSceneSekarang = SceneManager.GetActiveScene().name;
        
        if (namaSceneSekarang == "MainMenu")
        {
            MainMenu menuScript = FindFirstObjectByType<MainMenu>();
            if (menuScript != null)
            {
                menuScript.CloseTutorial();
            }
        }
        else
        {
            gameplayBus.setPaused(false);
            Time.timeScale = 1f; 
        }
    }
}