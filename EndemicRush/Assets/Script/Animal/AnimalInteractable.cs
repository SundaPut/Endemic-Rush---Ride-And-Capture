using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AnimalInteractable : MonoBehaviour
{
    [Header("Informasi Hewan")]
    public AnimalType animalType;
    public string namaHewan;
    public Sprite fotoProfil;

    [Header("Sistem Perawatan")]
    [Tooltip("Waktu yang dibutuhkan untuk sembuh (dalam menit)")]
    public float waktuRawatMenit = 15f;

    [TextArea(2, 5)]
    public string kondisiSakit = "Hewan ini terlihat lemas, terluka, dan butuh perawatan segera.";
    
    public ParticleSystem efekSembuh; 

    [Header("Data Edukasi")]
    [TextArea(3, 8)]
    public string faktaEdukasi;

    [Header("Pengaturan Kamera")]
    public float zoomDistance = 5f;
    public Transform focusPoint; 
}