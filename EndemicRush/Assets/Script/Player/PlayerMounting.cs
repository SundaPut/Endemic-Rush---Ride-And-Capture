using UnityEngine;

[RequireComponent(typeof(UnityEngine.CharacterController))]
public class PlayerMounting : MonoBehaviour
{
    [Header("Mounting Settings")]
    [SerializeField] private GameObject defaultAnimalPrefab;
    [SerializeField] private float mountRange = 3f, mountRadius = 1.5f;
    [SerializeField] private Transform playerVisualModel;

    private UnityEngine.CharacterController controller;
    private Transform currentAnimal;
    private float originalHeight, currentMountOffset, currentAnimalGroundOffset;
    private Vector3 originalCenter;

    private PlayerMovement playerMovement;
    private DistanceManager distanceManager;

    public bool IsRiding { get; private set; }
    public AnimalType CurrentAnimalType { get; private set; } 
    public bool IsBeingThrown { get; private set; } 

    private float rideTimer = 0f;
    private float maxRideTime = 0f;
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
                if (incomingSapi != null)
                {
                    Debug.Log("Selamat! Pemain mendarat di atas Sapi.");
                    MountAnimal(incomingSapi);
                    incomingSapi = null;
                }
            }
        }
    }

    private void UpdateMountVisuals()
    {
        if (!IsRiding || currentAnimal == null) return;
        currentAnimal.position = new Vector3(transform.position.x, transform.position.y + controller.center.y - (controller.height / 2f) - controller.skinWidth + currentAnimalGroundOffset, transform.position.z);
        currentAnimal.rotation = transform.rotation;
    }

    private void AnimalRampage()
    {
        if (!IsRiding) return;

        Debug.Log("Hewan marah! Player dilempar tinggi, memanggil bantuan Sapi...");

        if (distanceManager != null) distanceManager.ResetScoreMultiplier();
        if (playerMovement != null) playerMovement.RemoveSpeedBonus();
        if (currentAnimal != null) Destroy(currentAnimal.gameObject);

        if (playerVisualModel != null) playerVisualModel.localPosition = Vector3.zero;
        controller.height = originalHeight;
        controller.center = originalCenter;
        
        IsRiding = false;
        currentAnimal = null;
        CurrentAnimalType = AnimalType.Sapi; 

        if (playerMovement != null) playerMovement.Jump(1.5f);

        Vector3 sapiSpawnPos = new Vector3(transform.position.x, 0, transform.position.z - 15f);
        GameObject newSapi = Instantiate(defaultAnimalPrefab, sapiSpawnPos, transform.rotation);
        
        foreach (var col in newSapi.GetComponentsInChildren<Collider>()) col.enabled = false;
        if (newSapi.TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.linearVelocity = Vector3.zero; }

        newSapi.transform.SetParent(this.transform);
        incomingSapi = newSapi.transform;

        IsBeingThrown = true;
        throwAirTime = 0.5f; 
    }

    private void TryMount()
    {
        if (IsBeingThrown) return; 

        float currentCheckRange = IsRiding ? mountRange + 3f : mountRange;
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, mountRadius, Vector3.down, currentCheckRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

        foreach (RaycastHit hit in hits)
        {
            AnimalMount foundAnimal = hit.collider.GetComponentInParent<AnimalMount>();
            if (foundAnimal != null)
            {
                if (currentAnimal != null && foundAnimal.transform == currentAnimal) continue;

                MountAnimal(foundAnimal.transform);
                return;
            }
        }
    }

    private void MountAnimal(Transform animal)
    {
        if (IsRiding)
        {
            if (distanceManager != null) distanceManager.ResetScoreMultiplier();
            if (playerMovement != null) playerMovement.RemoveSpeedBonus();
            if (currentAnimal != null && currentAnimal != animal) Destroy(currentAnimal.gameObject);
        }

        IsRiding = true;
        currentAnimal = animal;
        currentAnimal.SetParent(null); 

        foreach (var col in currentAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        if (currentAnimal.TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.linearVelocity = Vector3.zero; }

        if (currentAnimal.TryGetComponent(out AnimalMount mountData))
        {
            currentMountOffset = mountData.rideHeightOffset;
            currentAnimalGroundOffset = mountData.ridingGroundOffset;
            CurrentAnimalType = mountData.animalType;
            maxRideTime = mountData.maxRideDuration;
            rideTimer = maxRideTime; 

            if (distanceManager != null && mountData.scoreMultiplierBonus > 1f) distanceManager.SetScoreMultiplier(mountData.scoreMultiplierBonus); 
            if (playerMovement != null && mountData.speedBonus > 0f) playerMovement.AddSpeedBonus(mountData.speedBonus); 
        }
        else 
        { 
            currentMountOffset = 1.0f; 
            currentAnimalGroundOffset = 0.5f; 
            CurrentAnimalType = AnimalType.Sapi; 
            maxRideTime = 0;
        }

        if (playerVisualModel != null) playerVisualModel.localPosition = new Vector3(0, currentMountOffset, 0);
        controller.height = originalHeight + currentMountOffset;
        controller.center = originalCenter + new Vector3(0, currentMountOffset / 2f, 0);
    }

    private void DismountAnimal()
    {
        if (IsBeingThrown || !IsRiding) return; 

        if (currentAnimal != null) Destroy(currentAnimal.gameObject, 2f);
        if (playerVisualModel != null) playerVisualModel.localPosition = Vector3.zero;

        controller.height = originalHeight;
        controller.center = originalCenter;

        IsRiding = false;
        currentAnimal = null;
        CurrentAnimalType = AnimalType.Sapi; 

        if (distanceManager != null) distanceManager.ResetScoreMultiplier();
        if (playerMovement != null) playerMovement.RemoveSpeedBonus();

        if (playerMovement != null) playerMovement.Jump();
    }

    private void SpawnAndMountDefault()
    {
        GameObject newAnimal = Instantiate(defaultAnimalPrefab, transform.position, transform.rotation);
        foreach (var col in newAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        MountAnimal(newAnimal.transform);
    }

    public bool IsCurrentAnimal(Transform checkTransform)
    {
        return IsRiding && currentAnimal != null && (checkTransform == currentAnimal || checkTransform.IsChildOf(currentAnimal));
    }
}