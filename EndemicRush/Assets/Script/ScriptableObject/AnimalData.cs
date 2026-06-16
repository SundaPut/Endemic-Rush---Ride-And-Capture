using UnityEngine;

[CreateAssetMenu(fileName = "NewAnimalData", menuName = "Arsip/Animal Data")]
public class AnimalData : ScriptableObject
{
    [Header("Data Detail Hewan")]
    public AnimalType animalType;
    public string namaHewan;
    public Sprite fotoHewan;
    public string statusKelangkaan;
    public string statusEnglish;
    
    [TextArea(4, 10)]
    public string deskripsiHewan;
}