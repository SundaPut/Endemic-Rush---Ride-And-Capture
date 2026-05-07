using UnityEngine;

[RequireComponent(typeof(PlayerMounting))]
[RequireComponent(typeof(PlayerMovement))] 
public class PlayerCollision : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Sensor Orangutan")]
    [SerializeField] private float autoJumpDistance = 4f; 
    [SerializeField] private float jumpMultiplier = 1.5f;

    private PlayerMounting mountingScript;
    private PlayerMovement movementScript;

    void Awake()
    {
        mountingScript = GetComponent<PlayerMounting>();
        movementScript = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (mountingScript != null && mountingScript.CurrentAnimalType == AnimalType.Orangutan)
        {
            if (movementScript != null && movementScript.IsGrounded)
            {
                Vector3 sensorStart = transform.position + Vector3.up * 0.5f;
                if (Physics.Raycast(sensorStart, transform.forward, out RaycastHit hit, autoJumpDistance))
                {
                    if (hit.collider.CompareTag("Obstacle"))
                    {
                        Debug.Log("Sensor Orangutan mendeteksi rintangan! Melompat super.");
                        movementScript.Jump(jumpMultiplier); 
                    }
                }
            }
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (mountingScript != null && mountingScript.IsCurrentAnimal(hit.transform)) return;

        if (hit.gameObject.CompareTag("Obstacle")) 
        {
            if (mountingScript != null && mountingScript.CurrentAnimalType == AnimalType.Badak)
            {
                Debug.Log("Badak menerjang rintangan!");
                Destroy(hit.gameObject); 
                return; 
            }

            GameOver(); 
        }
        else if (hit.gameObject.CompareTag("Ground") || hit.gameObject.CompareTag("Road"))
        {
            // --- FIX UTAMA: Jangan Game Over jika sedang dalam masa dilempar/diselamatkan sapi (!IsBeingThrown) ---
            if (mountingScript != null && !mountingScript.IsRiding && !mountingScript.IsBeingThrown) 
            {
                Debug.Log("Pemain jatuh ke jalan tanpa hewan!");
                GameOver();
            }
        }
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER!");
        
        if (movementScript != null) movementScript.enabled = false;
        
        DistanceManager scoreMgr = FindFirstObjectByType<DistanceManager>();
        if (scoreMgr != null) scoreMgr.StopScore();
        
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}