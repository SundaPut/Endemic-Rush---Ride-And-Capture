using UnityEngine;

public enum ObstacleType
{
    BisaDilompati,
    TerlaluTinggi,
    JebakanArea
}

public class ObstacleInfo : MonoBehaviour
{
    [Header("Ukuran Grid")]
    [Tooltip("Berapa lajur yang dihabiskan oleh rintangan ini?")]
    [Range(1, 5)] public int laneWidth = 1;

    [Header("Tingkat Kesulitan")]
    [Tooltip("Apakah rintangan ini ramah untuk tunggangan default?")]
    public ObstacleType tipeRintangan = ObstacleType.BisaDilompati;
}