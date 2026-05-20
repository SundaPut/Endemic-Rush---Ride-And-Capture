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
            if (movementScript != null && movementScript.IsGrounded && !movementScript.isDead)
            {
                Vector3 sensorStart = transform.position + Vector3.up * 0.5f;
                if (Physics.Raycast(sensorStart, transform.forward, out RaycastHit hit, autoJumpDistance))
                {
                    if (hit.collider.CompareTag("Obstacle")) movementScript.Jump(jumpMultiplier); 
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
                ObstacleInfo obstacleRoot = hit.collider.GetComponentInParent<ObstacleInfo>();
                if (obstacleRoot != null)
                {
                    foreach (Collider col in obstacleRoot.GetComponentsInChildren<Collider>()) col.enabled = false;
                    Destroy(obstacleRoot.gameObject); 
                }
                else
                {
                    hit.collider.enabled = false;
                    Destroy(hit.gameObject); 
                }
                return; 
            }

            TriggerDeathSequence(); 
        }
        else if (hit.gameObject.CompareTag("Ground") || hit.gameObject.CompareTag("Road"))
        {
            if (mountingScript != null && !mountingScript.IsRiding && !mountingScript.IsBeingThrown) 
            {
                TriggerDeathSequence();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("River"))
        {
            RiverObstacle river = other.GetComponentInParent<RiverObstacle>();
            if (river != null && movementScript != null && !movementScript.isDead)
                movementScript.ApplyTerrainSlowdown(river.slowDownAmount);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("River"))
            if (movementScript != null) movementScript.RemoveTerrainSlowdown();
    }

    private void TriggerDeathSequence()
    {
        if (movementScript != null && movementScript.isDead) return;

        Debug.Log("Player Tertabrak! Terlempar dari tunggangan...");
        
        if (mountingScript != null) mountingScript.ForceDismountOnDeath();
        if (movementScript != null) movementScript.TriggerDeathThrow();

        if (DistanceManager.Instance != null) DistanceManager.Instance.StopScore();

        Invoke("ShowGameOverUI", 2f); 
    }

    private void ShowGameOverUI()
    {
        if (DistanceManager.Instance != null) 
        {
            DistanceManager.Instance.ShowFinalScore();
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; 
    }
}