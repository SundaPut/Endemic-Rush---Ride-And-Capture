using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    [Header("Music Events")]
    [SerializeField] private EventReference gameMusicEvent;
    private EventInstance musicInstance;

    [Header("Ambience Events")]
    [SerializeField] private EventReference levelAmbienceEvent;
    private EventInstance ambienceInstance;

    [Header("VCA Paths (Untuk Sinkronisasi Awal)")]
    [Tooltip("Masukkan VCA Path persis seperti yang kamu isi di VolumeSettings Slider")]
    [SerializeField] private string musicVCAPath = "vca:/Music";
    [SerializeField] private string sfxVCAPath = "vca:/SFX";

    private void Awake()
    {
        musicInstance = RuntimeManager.CreateInstance(gameMusicEvent);
        ambienceInstance = RuntimeManager.CreateInstance(levelAmbienceEvent);
    }

    private void Start()
    {
        ApplyVolumeSettings();
    }

    private void OnEnable()
    {
        // Berlangganan ke Event Bus
        AudioEvents.OnStartLevelMusic += PlayMusic;
        AudioEvents.OnStopLevelMusic += StopMusic;
        AudioEvents.OnMusicLayerChanged += UpdateMusicLayer;
        AudioEvents.OnBiomeChanged += UpdateAmbienceBiome;

        AudioEvents.OnVolumeChanged += ApplyVolumeSettings;
    }

    private void OnDisable()
    {
        // Wajib berhenti berlangganan agar tidak memory leak
        AudioEvents.OnStartLevelMusic -= PlayMusic;
        AudioEvents.OnStopLevelMusic -= StopMusic;
        AudioEvents.OnMusicLayerChanged -= UpdateMusicLayer;
        AudioEvents.OnBiomeChanged -= UpdateAmbienceBiome;

        AudioEvents.OnVolumeChanged -= ApplyVolumeSettings;
    }
    
    private void ApplyVolumeSettings()
    {
        float savedMusicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float savedSFXVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        if (!string.IsNullOrEmpty(musicVCAPath))
            RuntimeManager.GetVCA(musicVCAPath).setVolume(savedMusicVol);
        
        if (!string.IsNullOrEmpty(sfxVCAPath))
            RuntimeManager.GetVCA(sfxVCAPath).setVolume(savedSFXVol);
    }

    private void PlayMusic()
    {
        Debug.Log("AudioManager menerima sinyal. Memutar FMOD Event...");
        // Cek dulu apakah musik sudah berjalan untuk mencegah double-trigger
        musicInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state != PLAYBACK_STATE.PLAYING)
        {
            musicInstance.start();
        }
        ambienceInstance.getPlaybackState(out PLAYBACK_STATE ambState);
        if (ambState != PLAYBACK_STATE.PLAYING) ambienceInstance.start();
    }

    private void StopMusic()
    {
        // ALLOWFADEOUT memastikan AHDSR FMOD dieksekusi sebelum musik benar-benar berhenti
        musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        ambienceInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }

    private void UpdateAmbienceBiome(int biomeIndex)
    {
        // Injeksi nilai bioma langsung ke parameter "Biome_Type" di FMOD
        ambienceInstance.setParameterByName("Biome_Type", biomeIndex);
    }

    private void UpdateMusicLayer(string parameterName, float targetValue)
    {
        // Injeksi nilai parameter langsung ke FMOD
        musicInstance.setParameterByName(parameterName, targetValue);
    }

    private void OnDestroy()
    {
        // Bersihkan memori saat scene berganti atau objek hancur
        StopMusic();
        musicInstance.release();
        ambienceInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        ambienceInstance.release();
    }
}