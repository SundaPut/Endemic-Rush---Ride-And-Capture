using UnityEngine;
using UnityEngine.Audio;

public class AudioSettingsLoader : MonoBehaviour
{
    [Tooltip("Masukkan MainMixer ke sini")]
    public AudioMixer mainMixer;

    void Start()
    {
        if (mainMixer == null) return;

        // Ambil data yang disimpan dari Main Menu
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 100f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 100f);

        // Rumus Desibel Unity
        float musicDb = (musicVol <= 0.1f) ? -80f : Mathf.Log10(musicVol / 100f) * 20f;
        float sfxDb = (sfxVol <= 0.1f) ? -80f : Mathf.Log10(sfxVol / 100f) * 20f;

        // Terapkan ke Mixer
        mainMixer.SetFloat("MusicParam", musicDb);
        mainMixer.SetFloat("SFXParam", sfxDb);
    }
}