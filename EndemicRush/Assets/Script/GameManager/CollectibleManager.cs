using UnityEngine;
using TMPro;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager Instance;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI ingameCountText; 
    [SerializeField] private TextMeshProUGUI gameOverCountText; 

    private int totalCollected = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddItem(int amount)
    {
        totalCollected += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (ingameCountText != null) ingameCountText.text = totalCollected.ToString();
    }

    public void ShowFinalScore()
    {
        if (gameOverCountText != null)
        {
            gameOverCountText.text = "Items: " + totalCollected.ToString();
        }
    }
}