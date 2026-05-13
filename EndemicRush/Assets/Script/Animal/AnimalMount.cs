using UnityEngine;

public enum AnimalType { Sapi, Komodo, Orangutan, Kasuari, Badak, Tapir }

public class AnimalMount : MonoBehaviour
{
    [Header("Identitas Hewan")]
    public AnimalType animalType = AnimalType.Sapi;

    [Header("Saat Dinaiki Player (Riding)")]
    public float rideHeightOffset = 1.0f;
    public float ridingGroundOffset = 0.5f;

    [Header("Saat Spawn (Muncul)")]
    public float spawnHeightOffset = 1.0f;

    [Header("Mekanik Khusus")]
    public float maxRideDuration = 0f; 
    public float scoreMultiplierBonus = 1f; 
    public float speedBonus = 0f; 
}