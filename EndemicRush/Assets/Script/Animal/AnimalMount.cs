using UnityEngine;

public enum AnimalType { Sapi, Komodo, Orangutan, Badak, Kasuari, Tapir }
public enum AnimalRarity { Umum, Langka, SangatLangka, Legendaris }

public class AnimalMount : MonoBehaviour
{
    [Header("Identitas Hewan")]
    public AnimalType animalType = AnimalType.Sapi;
    
    [Header("Rarity Settings")]
    public AnimalRarity rarity = AnimalRarity.Umum;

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

    public void SyncMovementAnimation(bool isGrounded, float yVel)
    {
        if (animalAnimator != null)
        {
            animalAnimator.SetBool("IsGrounded", isGrounded);
            animalAnimator.SetFloat("YVelocity", yVel);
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