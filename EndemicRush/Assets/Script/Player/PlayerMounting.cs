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

    // Properti publik agar bisa dicek oleh PlayerCollision
    public bool IsRiding { get; private set; }

    void Awake()
    {
        controller = GetComponent<UnityEngine.CharacterController>();
    }

    void Start()
    {
        // Simpan postur asli pemain
        originalHeight = controller.height;
        originalCenter = controller.center;

        // PENTING: Munculkan hewan bawaan agar tidak mati instan kena jalan!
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
    }

    private void UpdateMountVisuals()
    {
        if (!IsRiding || currentAnimal == null) return;
        currentAnimal.position = new Vector3(transform.position.x, transform.position.y + controller.center.y - (controller.height / 2f) - controller.skinWidth + currentAnimalGroundOffset, transform.position.z);
        currentAnimal.rotation = transform.rotation;
    }

    private void TryMount()
    {
        if (!IsRiding && Physics.SphereCast(transform.position, mountRadius, Vector3.down, out RaycastHit hit, mountRange))
        {
            if (hit.collider.CompareTag("Animal"))
            {
                MountAnimal(hit.transform);
            }
        }
    }

    private void MountAnimal(Transform animal)
    {
        if (currentAnimal != null && currentAnimal != animal) Destroy(currentAnimal.gameObject);

        IsRiding = true;
        currentAnimal = animal;
        currentAnimal.SetParent(null);

        foreach (var col in currentAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        if (currentAnimal.TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.linearVelocity = Vector3.zero; }

        if (currentAnimal.TryGetComponent(out AnimalMount mountData))
        {
            currentMountOffset = mountData.rideHeightOffset;
            currentAnimalGroundOffset = mountData.ridingGroundOffset;
        }
        else { currentMountOffset = 1.0f; currentAnimalGroundOffset = 0.5f; }

        if (playerVisualModel != null) playerVisualModel.localPosition = new Vector3(0, currentMountOffset, 0);
        
        // Ubah postur Collider agar mencakup hewan
        controller.height = originalHeight + currentMountOffset;
        controller.center = originalCenter + new Vector3(0, currentMountOffset / 2f, 0);
    }

    private void DismountAnimal()
    {
        if (!IsRiding) return;

        if (currentAnimal != null) Destroy(currentAnimal.gameObject, 2f);
        if (playerVisualModel != null) playerVisualModel.localPosition = Vector3.zero;

        // Kembalikan postur asli pemain
        controller.height = originalHeight;
        controller.center = originalCenter;

        IsRiding = false;
        currentAnimal = null;

        // Minta PlayerMovement untuk melompat
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.Jump();
    }

    private void SpawnAndMountDefault()
    {
        GameObject newAnimal = Instantiate(defaultAnimalPrefab, transform.position, transform.rotation);
        foreach (var col in newAnimal.GetComponentsInChildren<Collider>()) col.enabled = false;
        MountAnimal(newAnimal.transform);
    }

    // Fungsi Publik untuk membantu PlayerCollision mendeteksi hewan tunggangan
    public bool IsCurrentAnimal(Transform checkTransform)
    {
        return IsRiding && currentAnimal != null && (checkTransform == currentAnimal || checkTransform.IsChildOf(currentAnimal));
    }
}