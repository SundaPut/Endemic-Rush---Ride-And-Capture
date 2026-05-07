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
    private float shiftedDistance = 0f;

    // --- VARIABEL BARU UNTUK KOMODO ---
    private float bonusMultiplier = 1f;

    void Update()
    {
        if (!isRunning || playerTransform == null) return;

        // Hitung Total Jarak Absolut: Posisi Z Player saat ini + Total jarak yang sudah ditarik mundur
        float totalRealDistance = playerTransform.position.z + shiftedDistance;

        // Terapkan bonus multiplier dari hewan
        int distance = Mathf.FloorToInt(totalRealDistance * scoreMultiplier * bonusMultiplier);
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

    // --- FUNGSI BARU UNTUK MOUNTING SISTEM ---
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