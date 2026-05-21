using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManagerFMOD : MonoBehaviour
{
    [Header("FMOD One-Shot Events")]
    public EventReference jumpSFX;
    public EventReference captureSuccessSFX;

    [Header("FMOD Continuous Events (Instances)")]
    public EventReference animalVocalEvent;
    public EventReference bgmEvent;

    // Instance untuk memegang kontrol atas suara yang looping
    private EventInstance animalVocalInstance;
    private EventInstance bgmInstance;

    private void Start()
    {
        // Inisialisasi BGM saat scene dimulai
        bgmInstance = RuntimeManager.CreateInstance(bgmEvent);
        bgmInstance.start();
    }

    private void OnEnable()
    {
        // Listening ke pemancar sinyal
        PlayerMovement.OnPlayerJump += PlayJumpSound;
        // Asumsi kamu membuat event ini saat waktu tunggangan hampir habis
        //PlayerMounting.OnAnimalRampageWarning += UpdateRampageRTPC;
    }

    private void OnDisable()
    {
        // Wajib dicabut untuk mencegah memory leak di Android
        PlayerMovement.OnPlayerJump -= PlayJumpSound;
        //PlayerMounting.OnAnimalRampageWarning -= UpdateRampageRTPC;
    }

    // --- EKSEKUTOR ONE-SHOT ---
    private void PlayJumpSound()
    {
        RuntimeManager.PlayOneShot(jumpSFX);
    }

    // --- EKSEKUTOR RTPC GLOBAL ---
    private void UpdateSpeedRTPC(float currentSpeed)
    {
        // Mengubah parameter kecepatan secara real-time untuk layer footstep/angin
        RuntimeManager.StudioSystem.setParameterByName("PlayerSpeed", currentSpeed);
    }

    // --- EKSEKUTOR INSTANCE & PARAMETER SPESIFIK ---
    private void StartAnimalVocal(AnimalType animal)
    {
        // Hentikan suara hewan sebelumnya jika masih ada yang menyala
        animalVocalInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        animalVocalInstance.release();

        // Buat instance baru untuk hewan yang baru ditunggangi
        animalVocalInstance = RuntimeManager.CreateInstance(animalVocalEvent);

        // Kirim ID hewan ke FMOD (0=Sapi, 1=Komodo, 2=Orangutan, dst)
        animalVocalInstance.setParameterByName("Animal_ID", (int)animal);

        // Reset state rampage ke 0 (Normal)
        animalVocalInstance.setParameterByName("Rampage_State", 0f);

        // Mulai mainkan audio loop (desisan/napas hewan)
        animalVocalInstance.start();
    }

    private void UpdateRampageRTPC(float rampageValue)
    {
        // rampageValue bergerak dari 0 ke 1 saat maxRideTime hampir habis
        // FMOD akan otomatis melakukan crossfade ke suara "Growl"
        animalVocalInstance.setParameterByName("Rampage_State", rampageValue);
    }

    private void StopAnimalVocal()
    {
        // Fade out perlahan saat pemain turun atau mati
        animalVocalInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        animalVocalInstance.release();
    }

    private void OnDestroy()
    {
        // Bersihkan semua instance saat objek hancur (pindah scene / keluar game)
        animalVocalInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        animalVocalInstance.release();
        bgmInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        bgmInstance.release();
    }
}