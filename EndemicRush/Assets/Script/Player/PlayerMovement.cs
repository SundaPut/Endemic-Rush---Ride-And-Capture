using UnityEngine;

[RequireComponent(typeof(UnityEngine.CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speed & Camera")]
    [SerializeField] private float baseSpeed = 10f;
    [SerializeField] private float maxSpeed = 25f;
    [SerializeField] private float distanceToSpeedUp = 100f;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float minFOV = 60f;
    [SerializeField] private float maxFOV = 75f;

    [Header("Movement Settings")]
    [SerializeField] private float laneDistance = 2.5f;
    [SerializeField] private float laneChangeSpeed = 15f;
    [SerializeField] private float jumpForce = 8f;
    
    [Header("Animation")]
    [SerializeField] private Animator playerAnimator; 

    private UnityEngine.CharacterController controller;
    private PlayerMounting playerMounting; 
    private RuntimeAnimatorController defaultAnimatorController;
    private int currentLane = 1, maxLanes = 3;
    private Vector3 verticalVelocity;
    private float shiftedZ = 0f;
    private float currentForwardSpeed;
    private float activeSpeedBonus = 0f;
    private float terrainSlowdown = 0f;
    private float sickPenalty = 0f;

    public bool IsGrounded 
    {
        get 
        {
            // 1. Jarak standar dari tengah badan ke telapak kaki
            float checkDistance = (controller.height / 2f) + 0.3f;
            
            // 2. PERBAIKAN: Jika sedang menunggangi hewan, panjangkan lasernya!
            if (playerMounting != null && playerMounting.IsRiding)
            {
                // Tambah 1 meter (atau sesuaikan dengan tinggi hewan tertinggi di gamemu)
                // agar lasernya tetap sampai ke dasar sungai.
                checkDistance += 1.0f; 
            }

            // 3. Tembakkan laser ke bawah
            // QueryTriggerInteraction.Ignore memastikan laser tembus pandang terhadap air (Trigger)
            // sehingga HANYA akan mendeteksi benda solid seperti aspal atau dasar sungai.
            bool raycastHit = Physics.Raycast(transform.position, Vector3.down, checkDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            // 4. (Opsional tapi sangat membantu) Menggambar garis merah di tab Scene Unity
            // Silakan buka tab Scene saat nge-play untuk melihat lasernya secara langsung!
            Debug.DrawRay(transform.position, Vector3.down * checkDistance, Color.red);

            return controller.isGrounded || raycastHit;
        }
    }
    
    public bool isDead = false; 
    public float CurrentVerticalVelocity => verticalVelocity.y; 

    // --- SISTEM BOOLEAN AIR ---
    [HideInInspector] public bool isInRiver = false; 

    void Awake()
    {
        controller = GetComponent<UnityEngine.CharacterController>();
        playerMounting = GetComponent<PlayerMounting>(); 
        if (mainCamera == null) mainCamera = Camera.main;
        if (playerAnimator != null) defaultAnimatorController = playerAnimator.runtimeAnimatorController;
        
        // Pastikan tidak nyangkut di air saat game baru bernapas
        isInRiver = false; 
        isDead = false;
    }

    void Start() 
    { 
        ResetPosition(); 
    }

    private void OnEnable()
    {
        TouchInputHandler.OnSwipeLeft += MoveLeft;
        TouchInputHandler.OnSwipeRight += MoveRight;
        TouchInputHandler.OnSwipeUp += Jump;
    }

    private void OnDisable()
    {
        TouchInputHandler.OnSwipeLeft -= MoveLeft;
        TouchInputHandler.OnSwipeRight -= MoveRight;
        TouchInputHandler.OnSwipeUp -= Jump;
    }

    void Update()
    {
        if (!isDead)
        {
            HandleSpeedAndCamera();
        }
        else
        {
            float drag = IsGrounded ? 5f : 0.5f;
            currentForwardSpeed = Mathf.Lerp(currentForwardSpeed, 0f, Time.deltaTime * drag);
        }

        MovePlayer();
        UpdateAnimation(); 
    }

    private void HandleSpeedAndCamera()
    {
        float calculatedSpeed = baseSpeed + ((transform.position.z + shiftedZ) / distanceToSpeedUp);
        float finalSlowdown = terrainSlowdown;

        if (terrainSlowdown > 0 && playerMounting != null && playerMounting.CurrentAnimalType == AnimalType.Tapir)
            finalSlowdown = -5f; 

        currentForwardSpeed = Mathf.Max(5f, Mathf.Min(calculatedSpeed, maxSpeed) + activeSpeedBonus - finalSlowdown - sickPenalty);
        
        if (mainCamera != null) 
        {
            float speedRatio = (currentForwardSpeed - baseSpeed) / (maxSpeed + activeSpeedBonus - baseSpeed);
            mainCamera.fieldOfView = Mathf.Lerp(minFOV, maxFOV, Mathf.Clamp01(speedRatio));
        }
    }

    private void MovePlayer()
    {
        float targetX = GetLaneTargetX();
        float moveX;

        if (Time.timeSinceLevelLoad < 0.1f)
        {
            controller.enabled = false;
            transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
            controller.enabled = true;
            moveX = 0f;
        }
        else
        {
            moveX = (Mathf.Lerp(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime) - transform.position.x) / Time.deltaTime;
        }
        
        if (controller.isGrounded && verticalVelocity.y < 0)
        {
            verticalVelocity.y = -0.1f; 
        }
        else
        {
            verticalVelocity.y += (-20f * Time.deltaTime);
        }

        controller.Move(new Vector3(moveX, verticalVelocity.y, currentForwardSpeed) * Time.deltaTime);
    }

    private void UpdateAnimation()
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsGrounded", IsGrounded);
            playerAnimator.SetFloat("YVelocity", verticalVelocity.y);
            playerAnimator.SetBool("IsDead", isDead); 

            if (playerMounting != null) 
            {
                playerAnimator.SetBool("IsRiding", playerMounting.IsRiding);
                playerMounting.SyncAnimalAnimation(IsGrounded, verticalVelocity.y);
            }
        }
    }

    public void SwapAnimator(AnimatorOverrideController newOverride)
    {
        if (playerAnimator == null) return;

        if (newOverride != null)
        {
            playerAnimator.runtimeAnimatorController = newOverride; 
        }
        else
        {
            playerAnimator.runtimeAnimatorController = defaultAnimatorController;
        }
    }

    public void TriggerDeathThrow()
    {
        isDead = true;
        verticalVelocity.y = jumpForce * 1.5f; 
    }

    public void TriggerDeathOnGround()
    {
        isDead = true;
    }

    private float GetLaneTargetX() { return (currentLane - (maxLanes - 1) / 2.0f) * laneDistance; }
    
    private void ResetPosition() 
    { 
        controller.enabled = false; 
        currentLane = maxLanes / 2;
        transform.position = new Vector3(GetLaneTargetX(), transform.position.y, transform.position.z); 
        
        // Pastikan saat restart tidak nyangkut memori air
        isInRiver = false; 

        controller.enabled = true; 
    }

    public void AddShiftedDistance(float amount) => shiftedZ += amount;
    private void MoveLeft() { if (!isDead && Time.timeSinceLevelLoad > 0.5f) currentLane = Mathf.Max(0, currentLane - 1); }
    private void MoveRight() { if (!isDead && Time.timeSinceLevelLoad > 0.5f) currentLane = Mathf.Min(maxLanes - 1, currentLane + 1); }
    
    // --- UPDATE FUNGSI LOMPAT ---
    // 1. Lompat Swipe Manual (Dibatalkan jika di air)
    public void Jump() 
    { 
        if (!isDead && IsGrounded && !isInRiver && Time.timeSinceLevelLoad > 0.5f) 
            verticalVelocity.y = jumpForce; 
    }
    
    // 2. Lompat Paksa dari Sistem (Pasti melempar meskipun sedang naik hewan)
    public void Jump(float forceMultiplier) 
    { 
        if (!isDead) 
            verticalVelocity.y = jumpForce * forceMultiplier; 
    }

    public void UpdateLaneSystem(int newMaxLanes) { if (maxLanes == newMaxLanes) return; currentLane += (newMaxLanes - maxLanes) / 2; maxLanes = newMaxLanes; currentLane = Mathf.Clamp(currentLane, 0, maxLanes - 1); }
    public void AddSpeedBonus(float bonus) { activeSpeedBonus = bonus; }
    public void RemoveSpeedBonus() { activeSpeedBonus = 0f; }
    public void ApplyTerrainSlowdown(float amount) { terrainSlowdown = amount; }
    public void RemoveTerrainSlowdown() { terrainSlowdown = 0f; }
    public void ApplySickPenalty(float penalty) { sickPenalty = penalty; }
    public void RemoveSickPenalty() { sickPenalty = 0f; }
}