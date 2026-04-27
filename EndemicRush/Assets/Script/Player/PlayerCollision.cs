using UnityEngine;

[RequireComponent(typeof(PlayerMounting))]
public class PlayerCollision : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject gameOverPanel;
    
    private PlayerMounting mountingScript;

    void Awake()
    {
        // Pakai Awake agar referensi sudah siap sebelum tabrakan pertama terjadi
        mountingScript = GetComponent<PlayerMounting>();
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // 1. Abaikan benturan dengan hewan yang sedang kita tunggangi
        if (mountingScript != null && mountingScript.IsCurrentAnimal(hit.transform))
        {
            return;
        }

        // 2. Tabrakan mematikan dengan Rintangan
        if (hit.gameObject.CompareTag("Obstacle")) 
        {
            GameOver();
        }
        // 3. Jatuh ke Jalan (Hanya mati jika TIDAK sedang menunggangi hewan)
        else if (hit.gameObject.CompareTag("Ground") || hit.gameObject.CompareTag("Road"))
        {
            if (mountingScript != null && !mountingScript.IsRiding) 
            {
                Debug.Log("Pemain jatuh ke jalan tanpa hewan!");
                GameOver();
            }
        }
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER!");
        
        // Hentikan pergerakan pemain
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;
        
        // Hentikan penambahan skor
        DistanceManager scoreMgr = FindFirstObjectByType<DistanceManager>();
        if (scoreMgr != null) scoreMgr.StopScore();
        
        // Tampilkan panel UI
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}