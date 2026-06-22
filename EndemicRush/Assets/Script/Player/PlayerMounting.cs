using UnityEngine;
using UnityEngine.UI; 
using TMPro; 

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
    
    [Header("Taming Settings & UI")]
    [SerializeField] private float requiredTamingTime = 3.0f; 
    [SerializeField] private GameObject tamingProgressPanel; 
    [SerializeField] private Image tamingProgressBar; 
    [SerializeField] private TextMeshProUGUI tamingTimerText; 
    
    [Header("Warna Slider Taming")]
    [SerializeField] private Color warnaSehat = new Color(0.2f, 0.8f, 0.2f, 1f);
    [SerializeField] private Color warnaSakit = new Color(0.9f, 0.2f, 0.2f, 1f);

    private bool isTamingInProgress = false;
    private float currentTamingTimer = 0f;

    private UnityEngine.CharacterController controller;
    private Transform currentAnimal;
    private AnimalMount currentMountScript;
    private float originalHeight, currentMountOffset, currentAnimalGroundOffset, originalCenterY;
    private Vector3 originalCenter;

    private PlayerMovement playerMovement;
    private DistanceManager distanceManager;
    private bool angrySoundTriggered = false;

    private float currentMountDuration = 0f;
    private bool isFluteActive = false;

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
        if (tamingProgressPanel != null) tamingProgressPanel.SetActive(false); 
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
        
        if (IsRiding && isTamingInProgress)
        {
            currentTamingTimer += Time.deltaTime;
            float timeLeft = requiredTamingTime - currentTamingTimer;

            if (tamingTimerText != null) 
                tamingTimerText.text = Mathf.Clamp(timeLeft, 0, requiredTamingTime).ToString("F1") + "s"; 

            if (tamingProgressBar != null) 
                tamingProgressBar.fillAmount = currentTamingTimer / requiredTamingTime;
            
            if (currentTamingTimer >= requiredTamingTime)
            {
                isTamingInProgress = false; 
                
                if (tamingProgressPanel != null) tamingProgressPanel.SetActive(false);

                if (currentMountScript != null && TamingManager.Instance != null)
                {
                    bool isSick = currentMountScript.statusKesehatan == AnimalStatus.Sakit;
                    TamingManager.Instance.TryTameAnimal(currentMountScript.animalType, isSick);
                }

                if (currentAnimal != null)
                {
                    FloatingIcon icon = currentAnimal.GetComponentInChildren<FloatingIcon>();
                    if (icon != null) 
                    {
                        icon.gameObject.SetActive(false); 
                    }
                }
            }
        }

        if (IsRiding && maxRideTime > 0)
        {
            rideTimer -= Time.deltaTime;

            if (rideTimer <= 3.0f && currentMountScript != null && currentMountScript.sifatHewan == AnimalTemperament.Pemarah && !angrySoundTriggered)
            {
                currentMountScript.SetAngryState(true);

                AnimalAudio mountAudio = currentAnimal.GetComponent<AnimalAudio>();
                if (mountAudio != null) mountAudio.StartAngrySFX();

                angrySoundTriggered = true;
            }

            if (angrySoundTriggered)
            {
                AnimalAudio mountAudio = currentAnimal.GetComponent<AnimalAudio>();
                if (mountAudio != null && !mountAudio.IsAngrySoundPlaying())
                {
                    AnimalRampage();
                }
            }
            else if (rideTimer <= 0)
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
                    MountAnimal(incomingSapi, true); 
                    incomingSapi = null;
                }
            }
        }

        if (IsRiding)
        {
            currentMountDuration += Time.deltaTime;

            if (currentMountDuration >= 5.0f && !isFluteActive)
            {
                isFluteActive = true;
                AudioEvents.OnMusicLayerChanged?.Invoke("Flute_Vol", 1f);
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

            AnimalAudio mountAudio = currentAnimal.GetComponent<AnimalAudio>();
            if (mountAudio != null)
            {
                mountAudio.PauseWalkSFX(!isGrounded);
            }
        }
    }

    private void AnimalRampage()
    {
        if (!IsRiding) return;
        BatalkanTaming();

        if (playerMovement != null) playerMovement.RemoveSickPenalty();
        HideSickWarning();

        if (distanceManager != null) distanceManager.ResetScoreBonus();
        if (playerMovement != null) playerMovement.RemoveSpeedBonus();

        if (currentMountScript != null) currentMountScript.TriggerThrowAndDie();
        
        if (currentAnimal != null) 
        {
            AnimalAudio mountAudio = currentAnimal.GetComponent<AnimalAudio>();
            if (mountAudio != null)
            {
                mountAudio.StopAngrySFX();
                mountAudio.StopWalkSFX();
            }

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

        currentMountDuration = 0f;
        if (isFluteActive)
        {
            isFluteActive = false;
            AudioEvents.OnMusicLayerChanged?.Invoke("Flute_Vol", 0f);
        }

        AudioEvents.OnMusicLayerChanged?.Invoke("Percussion_Vol", 0f);
    }

    private void TryMount()
    {
        if (playerMovement != null && playerMovement.isDead) return; 
        if (IsBeingThrown) return;
        if (IsRiding) return;        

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

    private void MountAnimal(Transform animal, bool isFromThrow = false)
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

        angrySoundTriggered = false;

        if (currentMountScript != null && currentMountScript.animalType != AnimalType.Sapi)
        {
            bool isSick = currentMountScript.statusKesehatan == AnimalStatus.Sakit;

            bool sudahPernahDitaming = false;
            if (TamingManager.Instance != null)
            {
                sudahPernahDitaming = TamingManager.Instance.IsAnimalTamed(currentMountScript.animalType, isSick);
            }

            if (sudahPernahDitaming)
            {
                isTamingInProgress = false;
                if (tamingProgressPanel != null) tamingProgressPanel.SetActive(false);
            }
            else
            {
                isTamingInProgress = true;
                currentTamingTimer = 0f;
                
                if (tamingProgressPanel != null) 
                {
                    tamingProgressPanel.SetActive(true);
                    if (tamingProgressBar != null)
                    {
                        tamingProgressBar.color = isSick ? warnaSakit : warnaSehat;
                        tamingProgressBar.fillAmount = 0f;
                    }
                }
            }
            FloatingIcon icon = currentAnimal.GetComponentInChildren<FloatingIcon>();
            if (icon != null) 
            {
                icon.gameObject.SetActive(false);
            }
        }
        else
        {
            isTamingInProgress = false;
            if (tamingProgressPanel != null) tamingProgressPanel.SetActive(false);

            bool isSick = (currentMountScript != null) && currentMountScript.statusKesehatan == AnimalStatus.Sakit;
            string statusString = isSick ? "Sakit" : "Sehat";
            string saveKey = "Tamed_" + statusString + "_Sapi";

            if (PlayerPrefs.GetInt(saveKey, 0) == 0)
            {
                PlayerPrefs.SetInt(saveKey, 1);
                PlayerPrefs.Save();
                Debug.Log("[TAMING] Sapi kesayangan berhasil di-unlock ke Arsip secara diam-diam!");
            }
        }

        foreach (var col in currentAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        if (currentAnimal.TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.linearVelocity = Vector3.zero; }

        if (currentMountScript != null)
        {
            currentMountOffset = currentMountScript.rideHeightOffset;
            currentAnimalGroundOffset = currentMountScript.ridingGroundOffset;
            CurrentAnimalType = currentMountScript.animalType;

            AnimalAudio mountAudio = currentAnimal.GetComponent<AnimalAudio>();

            if (mountAudio != null)
            {
                if (!isFromThrow) mountAudio.PlayNormalSFX();

                bool isHeavy = (CurrentAnimalType == AnimalType.Badak || CurrentAnimalType == AnimalType.Komodo);
                mountAudio.StartWalkSFX(isHeavy);
            }

            if (CurrentAnimalType == AnimalType.Badak)
            {
                AudioEvents.OnMusicLayerChanged?.Invoke("Percussion_Vol", 1f);
            }
            else
            {
                AudioEvents.OnMusicLayerChanged?.Invoke("Percussion_Vol", 0f);
            }

            if (playerMovement != null) playerMovement.SwapAnimator(currentMountScript.overrideController);

            maxRideTime = currentMountScript.sifatHewan == AnimalTemperament.Santai ? 0 : currentMountScript.maxRideDuration;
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

        currentMountDuration = 0f;
        if (isFluteActive)
        {
            isFluteActive = false;
            AudioEvents.OnMusicLayerChanged?.Invoke("Flute_Vol", 0f);
        }
    }

    private void HideSickWarning()
    {
        if (sickWarningUI != null) sickWarningUI.SetActive(false);
    }

    private void DismountAnimal()
    {
        if (IsBeingThrown || !IsRiding) return; 
        BatalkanTaming();

        if (currentAnimal != null)
        {
            AnimalAudio mountAudio = currentAnimal.GetComponent<AnimalAudio>();
            if (mountAudio != null)
            {
                mountAudio.StopAngrySFX();
                mountAudio.StopWalkSFX();
            }

            Destroy(currentAnimal.gameObject, 2f);
        }

        if (playerVisualModel != null) playerVisualModel.localPosition = Vector3.zero;

        controller.height = originalHeight; controller.center = originalCenter;
        if (playerMovement != null) playerMovement.SwapAnimator(null);
        IsRiding = false; currentAnimal = null; currentMountScript = null; CurrentAnimalType = AnimalType.Sapi; 

        if (playerMovement != null) playerMovement.RemoveSickPenalty();
        HideSickWarning();

        if (distanceManager != null) distanceManager.ResetScoreBonus();
        if (playerMovement != null) playerMovement.RemoveSpeedBonus();
        if (playerMovement != null) playerMovement.Jump();

        currentMountDuration = 0f;
        if (isFluteActive)
        {
            isFluteActive = false;
            AudioEvents.OnMusicLayerChanged?.Invoke("Flute_Vol", 0f);
        }

        AudioEvents.OnMusicLayerChanged?.Invoke("Percussion_Vol", 0f);
    }

    public void ForceDismountOnDeath()
    {
        if (!IsRiding) return;
        BatalkanTaming();

        if (currentAnimal != null)
        {
            if (currentMountScript != null) currentMountScript.TriggerThrowAndDie();

            AnimalAudio mountAudio = currentAnimal.GetComponent<AnimalAudio>();
            if (mountAudio != null)
            {
                mountAudio.StopAngrySFX();
                mountAudio.StopWalkSFX();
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
            playerVisualModel.localPosition = new Vector3(0, deathVisualYOffset, 0);

        controller.height = originalHeight;
        controller.center = originalCenter;

        currentMountDuration = 0f;
        if (isFluteActive)
        {
            isFluteActive = false;
            AudioEvents.OnMusicLayerChanged?.Invoke("Flute_Vol", 0f);
        }
        AudioEvents.OnMusicLayerChanged?.Invoke("Percussion_Vol", 0f);
    }

    private void BatalkanTaming()
    {
        isTamingInProgress = false;
        if (tamingProgressPanel != null) tamingProgressPanel.SetActive(false);
    }

    private void SpawnAndMountDefault()
    {
        GameObject newAnimal = Instantiate(defaultAnimalPrefab, transform.position, transform.rotation);
        foreach (var col in newAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        MountAnimal(newAnimal.transform);
    }

    public bool IsCurrentAnimal(Transform checkTransform) => IsRiding && currentAnimal != null && (checkTransform == currentAnimal || checkTransform.IsChildOf(currentAnimal));
}