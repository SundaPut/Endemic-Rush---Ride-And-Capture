using TMPro;
using UnityEngine;

public class DistanceManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Settings")]
    [SerializeField] private float scoreMultiplier = 1f;

    private bool isRunning = true;

    // --- FITUR BARU: Memori Jarak ---
    private float shiftedDistance = 0f;

    void Update()
    {
        if (!isRunning || playerTransform == null) return;

        // Hitung Total Jarak Absolut: Posisi Z Player saat ini + Total jarak yang sudah ditarik mundur
        float totalRealDistance = playerTransform.position.z + shiftedDistance;

        int distance = Mathf.FloorToInt(totalRealDistance * scoreMultiplier);
        scoreText.text = distance.ToString() + " m";
    }

    // Dipanggil oleh TrackManager saat dunia digeser
    public void AddShiftedDistance(float amount)
    {
        shiftedDistance += amount;
    }

    public void StopScore()
    {
        isRunning = false;
    }
}