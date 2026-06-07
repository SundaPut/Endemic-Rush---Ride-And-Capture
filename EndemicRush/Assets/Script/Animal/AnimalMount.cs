using UnityEngine;

public enum AnimalType { Sapi, Komodo, Orangutan, Badak, Kasuari, Tapir }
public enum AnimalRarity { Umum, Langka, SangatLangka, Legendaris }
public enum AnimalStatus { Sehat, Sakit } 
public enum AnimalTemperament { Santai, Pemarah } 

public class AnimalMount : MonoBehaviour
{
    [Header("Identitas Hewan")]
    public AnimalType animalType = AnimalType.Sapi;
    
    [Header("Animation Override (Kaset Animasi)")]
    [Tooltip("Masukkan Animator Override Controller khusus hewan ini")]
    public AnimatorOverrideController overrideController;

    [Header("Rarity Settings")]
    public AnimalRarity rarity = AnimalRarity.Umum;

    [Header("Status Kesehatan")]
    public AnimalStatus statusKesehatan = AnimalStatus.Sehat;
    public float sickSpeedPenalty = 5f; 

    [Header("Sifat & Perilaku")]
    public AnimalTemperament sifatHewan = AnimalTemperament.Santai;

    [Header("Movement & Offset")]
    public float rideHeightOffset = 1.0f;
    public float ridingGroundOffset = 0.5f;
    public float spawnHeightOffset = 0f;

    [Header("Bonus Settings")]
    public float speedBonus = 5f;
    public float scoreMultiplierBonus = 1.5f;
    public float maxRideDuration = 10f;

    [Header("Animation")]
    public Animator animalAnimator;

    private AnimalAudio animalAudio;

    private void Start()
    {
        animalAudio = GetComponent<AnimalAudio>();
        if (animalAudio != null)
        {
            animalAudio.InitializeAudio(animalType);
        }
    }

    public void SyncMovementAnimation(bool isGrounded, float yVel)
    {
        if (animalAnimator != null)
        {
            animalAnimator.SetBool("IsGrounded", isGrounded);
            animalAnimator.SetFloat("YVelocity", yVel);
        }
    }

    public void SetAngryState(bool isAngry)
    {
        if (animalAnimator != null)
        {
            animalAnimator.SetBool("IsAngry", isAngry);
        }
    }

    public void TriggerThrowAndDie()
    {
        if (animalAnimator != null)
        {
            animalAnimator.SetTrigger("Throw");
            animalAnimator.SetBool("IsDead", true);
        }
    }
}