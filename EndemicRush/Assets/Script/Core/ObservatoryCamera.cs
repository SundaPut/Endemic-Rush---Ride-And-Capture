using UnityEngine;
using UnityEngine.InputSystem;

public class ObservatoryCamera : MonoBehaviour
{
    [Header("Target & Posisi")]
    [SerializeField] private Transform targetPivot; 
    [SerializeField] private float defaultDistance = 15f; 
    
    [Header("Batasan Rotasi & Kecepatan")]
    [SerializeField] private float rotationSpeed = 0.5f;
    [SerializeField] private float yMinLimit = 5f; 
    [SerializeField] private float yMaxLimit = 60f; 
    [SerializeField] private float panSpeed = 5f; 
    [SerializeField] private float zoomSpeed = 5f; 

    private float xRotation = 0.0f;
    private float yRotation = 0.0f;
    private Vector3 currentCenterPoint; 
    private float currentDistance;
    private float targetDistance;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        xRotation = angles.y;
        yRotation = angles.x;

        currentDistance = defaultDistance;
        targetDistance = defaultDistance;

        if (targetPivot != null) currentCenterPoint = targetPivot.position;
    }

    void LateUpdate()
    {
        if (targetPivot == null) return;

        currentCenterPoint = Vector3.Lerp(currentCenterPoint, targetPivot.position, panSpeed * Time.deltaTime);
        currentDistance = Mathf.Lerp(currentDistance, targetDistance, zoomSpeed * Time.deltaTime);

        bool isDragging = false;
        Vector2 deltaInput = Vector2.zero;

        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            isDragging = true;
            deltaInput = Mouse.current.delta.ReadValue() * 0.05f;
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            isDragging = true;
            deltaInput = Touchscreen.current.primaryTouch.delta.ReadValue() * 0.05f;
        }

        if (isDragging)
        {
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;

            xRotation += deltaInput.x * rotationSpeed * (currentDistance * 0.1f);
            yRotation -= deltaInput.y * rotationSpeed * (currentDistance * 0.1f);
            yRotation = ClampAngle(yRotation, yMinLimit, yMaxLimit);
        }

        Quaternion rotation = Quaternion.Euler(yRotation, xRotation, 0);
        Vector3 position = rotation * new Vector3(0.0f, 0.0f, -currentDistance) + currentCenterPoint;

        transform.rotation = rotation;
        transform.position = position;
    }

    private float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360F) angle += 360F;
        if (angle > 360F) angle -= 360F;
        return Mathf.Clamp(angle, min, max);
    }

    public void PindahKeLahan(Transform pivotBaru)
    {
        targetPivot = pivotBaru;
        targetDistance = defaultDistance; 
    }

    public void SnapKeLahan(Transform pivotBaru)
    {
        targetPivot = pivotBaru;
        targetDistance = defaultDistance;
        currentCenterPoint = pivotBaru.position;
    }

    public void FokusKeHewan(Transform pivotHewan, float zoomDist)
    {
        targetPivot = pivotHewan;
        targetDistance = zoomDist; 
    }
}