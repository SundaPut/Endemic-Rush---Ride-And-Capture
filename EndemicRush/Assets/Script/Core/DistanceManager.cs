using TMPro;
using UnityEngine;

public class DistanceManager : MonoBehaviour
{
    public static DistanceManager Instance { get; private set; }

    [Header("References - Player & In Game UI")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private TextMeshProUGUI distanceText; 
    [SerializeField] private TextMeshProUGUI pointsText;   
    [Tooltip("Wadah UI saat bermain (akan disembunyikan saat Game Over)")]
    [SerializeField] private GameObject inGameUIContainer; 

    [Header("References - Game Over UI")]
    [SerializeField] private TextMeshProUGUI gameOverScoreText; 
    [SerializeField] private TextMeshProUGUI gameOverCollectibleText; 

    [Header("Scoring Settings")]
    [Tooltip("Setiap berapa meter pemain mendapatkan poin?")]
    [SerializeField] private float meterPerPoint = 10f;

    private bool isRunning = true;
    private float shiftedDistance = 0f;
    private float lastZPos = 0f;
    private float distanceBucket = 0f;
    private float totalScore = 0f; 
    private float animalPassiveMultiplier = 1f; 
    private float rarityMultiplier = 1f; 
    private int totalCollected = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (playerTransform != null) lastZPos = playerTransform.position.z;
        
        totalCollected = 0;
        if (inGameUIContainer != null) inGameUIContainer.SetActive(true);
        Debug.Log("DistanceManager Start() dieksekusi. Menembak sinyal BGM...");
        AudioEvents.OnStartLevelMusic?.Invoke();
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

                float pointsThisInterval = (1f * rarityMultiplier) * animalPassiveMultiplier;
                totalScore += pointsThisInterval;
            }
        }
        
        lastZPos = playerTransform.position.z;

        float totalRealDistance = playerTransform.position.z + shiftedDistance;
        if (distanceText != null) distanceText.text = Mathf.FloorToInt(totalRealDistance).ToString() + " m";
        if (pointsText != null) pointsText.text = Mathf.FloorToInt(totalScore).ToString() + " Pt";
    }

    public void AddCollectible(int amount)
    {
        totalCollected += amount;
    }

    public void SetScoreBonus(float animalPassive, float rarityMult)
    {
        animalPassiveMultiplier = animalPassive;
        rarityMultiplier = rarityMult;
        Debug.Log($"Bonus Aktif - Rarity: {rarityMult}x | Pasif Hewan: {animalPassive}x");
    }

    public void ResetScoreBonus()
    {
        animalPassiveMultiplier = 1f;
        rarityMultiplier = 1f;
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

    public void ShowFinalScore()
    {
        int finalScoreInt = Mathf.FloorToInt(totalScore);

        int bestScoreLama = PlayerPrefs.GetInt("BestScore", 0);
        if (finalScoreInt > bestScoreLama)
        {
            PlayerPrefs.SetInt("BestScore", finalScoreInt);
        }

        int artefakLama = PlayerPrefs.GetInt("TotalArtifacts", 0);
        PlayerPrefs.SetInt("TotalArtifacts", artefakLama + totalCollected);

        PlayerPrefs.Save();
        Debug.Log($"[SAVE] Data Tersimpan! Best Score Baru/Lama: {finalScoreInt}/{bestScoreLama}. Total Artefak Sekarang: {artefakLama + totalCollected}");

        AudioEvents.OnStopLevelMusic?.Invoke();

        if (gameOverScoreText != null)
        {
            gameOverScoreText.text = finalScoreInt.ToString();
        }

        if (gameOverCollectibleText != null)
        {
            gameOverCollectibleText.text = totalCollected.ToString();
        }

        if (inGameUIContainer != null)
        {
            inGameUIContainer.SetActive(false);
        }
    }
}