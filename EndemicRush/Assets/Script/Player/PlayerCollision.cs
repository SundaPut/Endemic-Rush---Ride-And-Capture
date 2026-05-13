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
                Destroy(hit.gameObject); 
                return; 
            }

            GameOver(); 
        }
        else if (hit.gameObject.CompareTag("Ground") || hit.gameObject.CompareTag("Road"))
        {
            if (mountingScript != null && !mountingScript.IsRiding && !mountingScript.IsBeingThrown) 
            {
                GameOver();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("River"))
        {
            RiverObstacle river = other.GetComponentInParent<RiverObstacle>();
            if (river != null && movementScript != null)
            {
                movementScript.ApplyTerrainSlowdown(river.slowDownAmount);
            }
            else if (river == null)
            {
                Debug.LogWarning("Objek air tersentuh, tapi tidak menemukan skrip RiverObstacle di objek ini maupun induknya!");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("River"))
        {
            if (movementScript != null)
            {
                movementScript.RemoveTerrainSlowdown();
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