using TMPro;
using UnityEngine;

public class DistanceManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private TextMeshProUGUI distanceText; 
    [SerializeField] private TextMeshProUGUI pointsText;

    [Header("Distance Settings")]
    [SerializeField] private float distanceMultiplier = 1f;

    [Header("Scoring Settings")]
    [Tooltip("Setiap berapa meter pemain mendapatkan poin?")]
    [SerializeField] private float meterPerPoint = 10f;

    private bool isRunning = true;
    private float shiftedDistance = 0f;
    private float bonusMultiplier = 1f;

    private float distanceBucket = 0f;
    private int totalScore = 0; 
    private float lastZPos = 0f;

    void Start()
    {
        if (playerTransform != null)
        {
            lastZPos = playerTransform.position.z;
        }
    }

    void Update()
    {
        if (!isRunning || playerTransform == null) return;

        float distanceMoved = playerTransform.position.z - lastZPos;
        
        if (distanceMoved > 0)
        {
            distanceBucket += distanceMoved;

            while (distanceBucket >= meterPerPoint)
            {
                distanceBucket -= meterPerPoint;

                int pointsToAdd = Mathf.RoundToInt(1f * bonusMultiplier);
                totalScore += pointsToAdd;
            }
        }
        
        lastZPos = playerTransform.position.z;

        float totalRealDistance = playerTransform.position.z + shiftedDistance;
        int visualDistance = Mathf.FloorToInt(totalRealDistance * distanceMultiplier);
        
        if (distanceText != null)
        {
            distanceText.text = visualDistance.ToString() + " m";
        }

        if (pointsText != null)
        {
            pointsText.text = "Score: " + totalScore.ToString();
        }
    }

    public void AddShiftedDistance(float amount)
    {
        shiftedDistance += amount;
        
        lastZPos -= amount; 
    }

    public void StopScore()
    {
        isRunning = false;
    }

    public void SetScoreMultiplier(float multiplier)
    {
        bonusMultiplier = multiplier;
        Debug.Log("Skor Multiplier Aktif: x" + multiplier);
    }

    public void ResetScoreMultiplier()
    {
        bonusMultiplier = 1f;
        Debug.Log("Skor Multiplier Reset");
    }
}