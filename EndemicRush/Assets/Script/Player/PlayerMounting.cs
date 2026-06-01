using UnityEngine;

[RequireComponent(typeof(UnityEngine.CharacterController))]
public class PlayerMounting : MonoBehaviour
{
    [Header("Mounting Settings")]
    [SerializeField] private GameObject defaultAnimalPrefab;
    [SerializeField] private float mountRange = 3f, mountRadius = 1.5f;
    [SerializeField] private Transform playerVisualModel;
    [SerializeField] private float deathVisualYOffset = 0.5f; 

    [Header("UI Status Hewan")]
    [SerializeField] private GameObject sickWarningUI;

    private UnityEngine.CharacterController controller;
    private Transform currentAnimal;
    private AnimalMount currentMountScript;
    private float originalHeight, currentMountOffset, currentAnimalGroundOffset, originalCenterY;
    private Vector3 originalCenter;

    private PlayerMovement playerMovement;
    private DistanceManager distanceManager;

    public bool IsRiding { get; private set; }
    public AnimalType CurrentAnimalType { get; private set; } 

    private float rideTimer = 0f, maxRideTime = 0f;

    public bool IsBeingThrown { get; private set; } 
    private Transform incomingSapi;
    private float throwAirTime = 0f;

    void Awake()
    {
        controller = GetComponent<UnityEngine.CharacterController>();
        playerMovement = GetComponent<PlayerMovement>();
        distanceManager = FindFirstObjectByType<DistanceManager>();
    }

    void Start()
    {
        originalHeight = controller.height;
        originalCenter = controller.center;
        
        if (sickWarningUI != null) sickWarningUI.SetActive(false);
        if (defaultAnimalPrefab != null) SpawnAndMountDefault();
    }

    void OnEnable()
    {
        TouchInputHandler.OnSwipeDown += TryMount;
        TouchInputHandler.OnDoubleTap += DismountAnimal;
    }

    void OnDisable()
    {
        TouchInputHandler.OnSwipeDown -= TryMount;
        TouchInputHandler.OnDoubleTap -= DismountAnimal;
    }

    void Update()
    {
        UpdateMountVisuals();

        if (IsRiding && maxRideTime > 0)
        {
            rideTimer -= Time.deltaTime;

            if (rideTimer <= 3.0f && currentMountScript != null && currentMountScript.sifatHewan == AnimalTemperament.Pemarah)
            {
                currentMountScript.SetAngryState(true);
            }

            if (rideTimer <= 0) 
            {
                AnimalRampage();
            }
        }

        if (IsBeingThrown)
        {
            throwAirTime -= Time.deltaTime;
            if (incomingSapi != null)
            {
                Vector3 targetGroundPos = new Vector3(transform.position.x, 0, transform.position.z);
                incomingSapi.position = Vector3.Lerp(incomingSapi.position, targetGroundPos, 8f * Time.deltaTime);
                incomingSapi.rotation = transform.rotation;
            }

            if (throwAirTime <= 0f && playerMovement.IsGrounded)
            {
                IsBeingThrown = false;
                if (incomingSapi != null) { MountAnimal(incomingSapi); incomingSapi = null; }
            }
        }
    }

    private void UpdateMountVisuals()
    {
        if (!IsRiding || currentAnimal == null) return;
        currentAnimal.position = new Vector3(transform.position.x, transform.position.y + controller.center.y - (controller.height / 2f) - controller.skinWidth + currentAnimalGroundOffset, transform.position.z);
        currentAnimal.rotation = transform.rotation;
    }

    public void SyncAnimalAnimation(bool isGrounded, float yVel)
    {
        if (IsRiding && currentMountScript != null)
        {
            currentMountScript.SyncMovementAnimation(isGrounded, yVel);
        }
    }

    private void AnimalRampage()
    {
        if (!IsRiding) return;
        
        if (playerMovement != null) playerMovement.RemoveSickPenalty();
        HideSickWarning();

        if (distanceManager != null) distanceManager.ResetScoreBonus();
        if (playerMovement != null) playerMovement.RemoveSpeedBonus();

        if (currentMountScript != null)
        {
            currentMountScript.TriggerThrowAndDie();
        }
        if (currentAnimal != null) 
        {
            currentAnimal.SetParent(null);
            Destroy(currentAnimal.gameObject, 3f);
        }

        if (playerVisualModel != null) playerVisualModel.localPosition = Vector3.zero;
        controller.height = originalHeight;
        controller.center = originalCenter;
        if (playerMovement != null) playerMovement.SwapAnimator(null);
        IsRiding = false; currentAnimal = null; currentMountScript = null; CurrentAnimalType = AnimalType.Sapi; 

        if (playerMovement != null) playerMovement.Jump(1.5f);

        Vector3 sapiSpawnPos = new Vector3(transform.position.x, 0, transform.position.z - 15f);
        GameObject newSapi = Instantiate(defaultAnimalPrefab, sapiSpawnPos, transform.rotation);
        foreach (var col in newSapi.GetComponentsInChildren<Collider>()) col.enabled = false;
        if (newSapi.TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.linearVelocity = Vector3.zero; }

        newSapi.transform.SetParent(this.transform);
        incomingSapi = newSapi.transform;
        IsBeingThrown = true; throwAirTime = 0.5f; 
    }

    private void TryMount()
    {
        if (IsBeingThrown) return; 
        float currentCheckRange = IsRiding ? mountRange + 3f : mountRange;
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, mountRadius, Vector3.down, currentCheckRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

        foreach (RaycastHit hit in hits)
        {
            AnimalMount foundAnimal = hit.collider.GetComponentInParent<AnimalMount>();
            if (foundAnimal != null && (currentAnimal == null || foundAnimal.transform != currentAnimal))
            {
                MountAnimal(foundAnimal.transform);
                return;
            }
        }
    }

    private void MountAnimal(Transform animal)
    {
        if (IsRiding)
        {
            if (distanceManager != null) distanceManager.ResetScoreBonus();
            if (playerMovement != null) playerMovement.RemoveSpeedBonus();
            if (currentAnimal != null && currentAnimal != animal) Destroy(currentAnimal.gameObject);
        }

        IsRiding = true;
        currentAnimal = animal;
        currentAnimal.SetParent(null); 
        currentMountScript = currentAnimal.GetComponent<AnimalMount>();

        foreach (var col in currentAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        if (currentAnimal.TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.linearVelocity = Vector3.zero; }

        if (currentMountScript != null)
        {
            currentMountOffset = currentMountScript.rideHeightOffset;
            currentAnimalGroundOffset = currentMountScript.ridingGroundOffset;
            CurrentAnimalType = currentMountScript.animalType;
            if (playerMovement != null) playerMovement.SwapAnimator(currentMountScript.overrideController);

            if (currentMountScript.sifatHewan == AnimalTemperament.Santai)
            {
                maxRideTime = 0;
            }
            else
            {
                maxRideTime = currentMountScript.maxRideDuration;
            }
            rideTimer = maxRideTime; 

            float rarityMult = 1.0f;
            switch (currentMountScript.rarity)
            {
                case AnimalRarity.Langka: rarityMult = 1.2f; break;
                case AnimalRarity.SangatLangka: rarityMult = 1.5f; break;
                case AnimalRarity.Legendaris: rarityMult = 2.0f; break;
            }

            if (distanceManager != null) distanceManager.SetScoreBonus(currentMountScript.scoreMultiplierBonus, rarityMult);
            if (playerMovement != null && currentMountScript.speedBonus > 0f) playerMovement.AddSpeedBonus(currentMountScript.speedBonus); 

            if (currentMountScript.statusKesehatan == AnimalStatus.Sakit)
            {
                if (playerMovement != null) playerMovement.ApplySickPenalty(currentMountScript.sickSpeedPenalty);
                
                if (sickWarningUI != null)
                {
                    sickWarningUI.SetActive(true);
                    CancelInvoke("HideSickWarning"); 
                    Invoke("HideSickWarning", 2f); 
                }
            }
            else
            {
                if (playerMovement != null) playerMovement.RemoveSickPenalty();
                HideSickWarning();
            }
        }
        else 
        { 
            currentMountOffset = 1.0f; currentAnimalGroundOffset = 0.5f; CurrentAnimalType = AnimalType.Sapi; maxRideTime = 0;
            if (distanceManager != null) distanceManager.SetScoreBonus(1.0f, 1.0f);
            
            if (playerMovement != null) playerMovement.RemoveSickPenalty();
            HideSickWarning();
        }

        if (playerVisualModel != null) playerVisualModel.localPosition = new Vector3(0, currentMountOffset, 0);
        controller.height = originalHeight + currentMountOffset;
        controller.center = originalCenter + new Vector3(0, currentMountOffset / 2f, 0);
    }

    private void HideSickWarning()
    {
        if (sickWarningUI != null) sickWarningUI.SetActive(false);
    }

    private void DismountAnimal()
    {
        if (IsBeingThrown || !IsRiding) return; 
        if (currentAnimal != null) Destroy(currentAnimal.gameObject, 2f);
        if (playerVisualModel != null) playerVisualModel.localPosition = Vector3.zero;

        controller.height = originalHeight; controller.center = originalCenter;
        if (playerMovement != null) playerMovement.SwapAnimator(null);
        IsRiding = false; currentAnimal = null; currentMountScript = null; CurrentAnimalType = AnimalType.Sapi; 

        if (playerMovement != null) playerMovement.RemoveSickPenalty();
        HideSickWarning();

        if (distanceManager != null) distanceManager.ResetScoreBonus();
        if (playerMovement != null) playerMovement.RemoveSpeedBonus();
        if (playerMovement != null) playerMovement.Jump();
    }

    public void ForceDismountOnDeath()
    {
        if (!IsRiding) return;

        if (currentAnimal != null)
        {
            if (currentMountScript != null)
            {
                currentMountScript.TriggerThrowAndDie();
            }

            currentAnimal.SetParent(null);
            Destroy(currentAnimal.gameObject, 3f);
            currentAnimal = null;
            currentMountScript = null;
        }
        if (playerMovement != null) playerMovement.SwapAnimator(null);
        IsRiding = false;

        if (playerMovement != null) playerMovement.RemoveSickPenalty();
        HideSickWarning();

        if (playerVisualModel != null) 
        {
            playerVisualModel.localPosition = new Vector3(0, deathVisualYOffset, 0);
        }

        controller.height = originalHeight;
        controller.center = originalCenter;
    }

    private void SpawnAndMountDefault()
    {
        GameObject newAnimal = Instantiate(defaultAnimalPrefab, transform.position, transform.rotation);
        foreach (var col in newAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        MountAnimal(newAnimal.transform);
    }

    public bool IsCurrentAnimal(Transform checkTransform) => IsRiding && currentAnimal != null && (checkTransform == currentAnimal || checkTransform.IsChildOf(currentAnimal));
}