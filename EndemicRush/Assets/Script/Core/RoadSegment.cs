using UnityEngine;

public class RoadSegment : MonoBehaviour
{
    [Header("Identitas Jalan")]
    [Tooltip("Panjang fisik jalan ini dalam hitungan meter")]
    public float roadLength = 60f; 
    [Tooltip("Jumlah lajur di aspal ini (Misal: 3 atau 5)")]
    public int laneCount = 3;
}