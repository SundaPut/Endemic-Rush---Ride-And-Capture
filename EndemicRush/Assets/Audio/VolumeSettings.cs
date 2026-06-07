using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private string vcaPath; // Contoh: "vca:/VCA_Music"
    private VCA vcaController;
    private Slider volumeSlider;

    void Start()
    {
        volumeSlider = GetComponent<Slider>();
        vcaController = RuntimeManager.GetVCA(vcaPath);

        // Ambil volume terakhir yang tersimpan
        float savedVolume = PlayerPrefs.GetFloat(vcaPath, 1.0f);
        volumeSlider.value = savedVolume;
        vcaController.setVolume(savedVolume);

        // Pasang listener
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float volume)
    {
        vcaController.setVolume(volume);
        PlayerPrefs.SetFloat(vcaPath, volume);
    }
}
