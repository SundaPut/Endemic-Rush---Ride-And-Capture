using UnityEngine;

[CreateAssetMenu(fileName = "NewAchievement", menuName = "Endemic Rush/Achievement Data")]
public class AchievementData : ScriptableObject
{
    [Header("Identitas Pencapaian")]
    public string achievementID; 
    public string judul;
    public Sprite iconPencapaian;
    [TextArea(2, 3)]
    public string deskripsi;

    [Header("Syarat Koleksi Hewan")]
    [Tooltip("Kosongkan jika ini bukan pencapaian mengumpulkan hewan.")]
    public AnimalType[] hewanYangDibutuhkan;
}