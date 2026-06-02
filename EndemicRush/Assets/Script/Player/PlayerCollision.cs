using UnityEngine;

[RequireComponent(typeof(PlayerMounting))]
[RequireComponent(typeof(PlayerMovement))] 
[RequireComponent(typeof(CharacterController))] 
public class PlayerCollision : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Sensor Orangutan")]
    [Tooltip("Jarak pandang Orangutan mendeteksi rintangan (meter)")]
    [SerializeField] private float autoJumpDistance = 4f; 
    [SerializeField] private float jumpMultiplier = 1.5f;

    private PlayerMounting mountingScript;
    private PlayerMovement movementScript;
    private CharacterController characterController; 

    private float groundTimer = 0f;

    void Awake()
    {
        mountingScript = GetComponent<PlayerMounting>();
        movementScript = GetComponent<PlayerMovement>();
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (movementScript != null && movementScript.isDead) return;

        if (movementScript != null && movementScript.IsGrounded && movementScript.CurrentVerticalVelocity <= 0f && Time.timeSinceLevelLoad > 1.0f)
        {
            if (mountingScript != null && !mountingScript.IsRiding && !mountingScript.IsBeingThrown)
            {
                groundTimer += Time.deltaTime;

                if (groundTimer >= 0.15f)
                {
                    Debug.Log("[GAME OVER] Mendarat di aspal tanpa hewan!");
                    TriggerDeathSequence(false);
                    return; 
                }
            }
        }
        else
        {
            groundTimer = 0f; 
        }

        if (mountingScript != null && mountingScript.IsRiding && mountingScript.CurrentAnimalType == AnimalType.Orangutan)
        {
            if (movementScript != null && movementScript.IsGrounded && !movementScript.isDead)
            {
                float bottomY = characterController != null ? characterController.bounds.min.y : transform.position.y;
                Vector3 sensorCenter = new Vector3(transform.position.x, bottomY + 0.75f, transform.position.z) + transform.forward * 1.0f; 
                Vector3 halfBoxSize = new Vector3(0.5f, 0.75f, 0.1f); 

                RaycastHit[] hits = Physics.BoxCastAll(sensorCenter, halfBoxSize, transform.forward, transform.rotation, autoJumpDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

                foreach (RaycastHit hit in hits)
                {
                    if (hit.collider.transform.IsChildOf(transform) || (mountingScript.IsCurrentAnimal(hit.transform))) 
                        continue;

                    bool isObstacle = hit.collider.CompareTag("Obstacle") || 
                                     (hit.collider.transform.parent != null && hit.collider.transform.parent.CompareTag("Obstacle"));

                    if (isObstacle)
                    {
                        Debug.Log($"[SENSOR] Orangutan melihat {hit.collider.name}! Lompat!");
                        movementScript.Jump(jumpMultiplier); 
                        break; 
                    }
                }
            }
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (Time.timeSinceLevelLoad < 1.0f) return;
        if (mountingScript != null && mountingScript.IsCurrentAnimal(hit.transform)) return;

        if (hit.gameObject.CompareTag("Obstacle")) 
        {
            if (hit.gameObject.GetComponent<AnimalMount>() != null || hit.collider.GetComponentInParent<AnimalMount>() != null)
            {
                return; 
            }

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

            hit.collider.enabled = false; 
            TriggerDeathSequence(true); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("River"))
        {
            RiverObstacle river = other.GetComponentInParent<RiverObstacle>();
            if (river != null && movementScript != null && !movementScript.isDead)
            {
                movementScript.ApplyTerrainSlowdown(river.slowDownAmount);
                // SET BOOLEAN KE TRUE SAAT MASUK AIR
                movementScript.isInRiver = true; 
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
                // SET BOOLEAN KE FALSE SAAT KELUAR AIR
                movementScript.isInRiver = false; 
            }
        }
    }

    private void TriggerDeathSequence(bool throwInAir)
    {
        if (movementScript != null && movementScript.isDead) return;

        Debug.Log("Player Game Over!");
        
        if (mountingScript != null) mountingScript.ForceDismountOnDeath();
        
        if (movementScript != null)
        {
            if (throwInAir)
                movementScript.TriggerDeathThrow();
            else
                movementScript.TriggerDeathOnGround();
        }

        if (DistanceManager.Instance != null) DistanceManager.Instance.StopScore();

        Invoke("ShowGameOverUI", 2.5f); 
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

    private void OnDrawGizmos()
    {
        CharacterController cc = GetComponent<CharacterController>();
        float bottomY = cc != null ? cc.bounds.min.y : transform.position.y;
        
        Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.5f);
        
        Vector3 sensorCenter = new Vector3(transform.position.x, bottomY + 0.75f, transform.position.z) + transform.forward * 1.0f;
        Vector3 fullBoxSize = new Vector3(0.5f, 0.75f, 0.1f) * 2f; 
        
        Gizmos.matrix = Matrix4x4.TRS(sensorCenter, transform.rotation, Vector3.one);
        Gizmos.DrawCube(Vector3.forward * (autoJumpDistance / 2f), new Vector3(fullBoxSize.x, fullBoxSize.y, autoJumpDistance));
    }
}