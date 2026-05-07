using UnityEngine;

public enum AnimalType { Sapi, Komodo, Orangutan, Kasuari, Badak, Tapir }

public class AnimalMount : MonoBehaviour
{
    [Header("Identitas Hewan")]
    public AnimalType animalType = AnimalType.Sapi;

    [Header("Saat Dinaiki Player (Riding)")]
    public float rideHeightOffset = 1.0f;
    public float ridingGroundOffset = 0.5f;

    [Header("Saat Muncul di Jalan (Spawning)")]
    public float spawnHeightOffset = 1.0f;

    [Header("Mekanik Khusus (Sesuai Tabel)")]
    [Tooltip("Khusus Komodo: Waktu maksimal menunggangi (detik). Isi 0 jika permanen.")]
    public float maxRideDuration = 0f; 
    [Tooltip("Khusus Komodo: Pengganda skor saat dinaiki.")]
    public float scoreMultiplierBonus = 1f; 
    [Tooltip("Khusus Kasuari: Tambahan kecepatan lari.")]
    public float speedBonus = 0f; 
}