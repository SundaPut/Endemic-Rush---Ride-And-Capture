using System;
using System.Collections.Generic; // Dibutuhkan untuk List
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.EventSystems; // Dibutuhkan untuk UI Raycast
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TouchInputHandler : MonoBehaviour
{
    public static event Action OnSwipeLeft;
    public static event Action OnSwipeRight;
    public static event Action OnSwipeUp;
    public static event Action OnSwipeDown;
    public static event Action OnDoubleTap;

    [Header("Settings")]
    [Tooltip("Jarak minimal jari bergeser agar dihitung sebagai swipe")]
    [SerializeField] private float swipeThreshold = 50f;
    [SerializeField] private float doubleTapTime = 0.3f;
    
    [Header("Anti-Glitch Protections")]
    [Tooltip("Cegah Unity membaca 1 ketukan jadi 2 ketukan (Glitch frame)")]
    [SerializeField] private float minTapDelay = 0.05f; 
    [Tooltip("Kunci input sementara setelah restart agar klik UI tidak bocor")]
    [SerializeField] private float inputCooldownOnStart = 0.5f; 

    private Vector2 startPos;
    private float lastTapTime = -999f; 
    private bool isSwiping = false;
    private bool isInputAllowed = false;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();

        Touch.onFingerDown += OnFingerDown;
        Touch.onFingerUp += OnFingerUp;

        isInputAllowed = false;
        Invoke(nameof(UnlockInput), inputCooldownOnStart);
    }

    private void UnlockInput()
    {
        isInputAllowed = true;
        lastTapTime = -999f; 
    }

    private void OnDisable()
    {
        Touch.onFingerDown -= OnFingerDown;
        Touch.onFingerUp -= OnFingerUp;

        EnhancedTouchSupport.Disable();
    }

    private void OnFingerDown(Finger finger)
    {
        if (!isInputAllowed || finger.index != 0) return;

        // --- FIX UTAMA: Gunakan fungsi aman untuk mendeteksi UI ---
        if (IsFingerOverUI(finger)) return;
        // ----------------------------------------------------------

        startPos = finger.screenPosition;
        isSwiping = true;

        float timeSinceLastTap = Time.unscaledTime - lastTapTime;

        if (timeSinceLastTap > minTapDelay && timeSinceLastTap < doubleTapTime)
        {
            Debug.Log("[Input] Double Tap Detected");
            OnDoubleTap?.Invoke();
            isSwiping = false; 
            lastTapTime = -999f; 
        }
        else
        {
            lastTapTime = Time.unscaledTime;
        }
    }

    private void OnFingerUp(Finger finger)
    {
        if (!isInputAllowed || finger.index != 0 || !isSwiping) return;

        Vector2 endPos = finger.screenPosition;
        DetectSwipe(startPos, endPos);
        isSwiping = false;
    }

    private void DetectSwipe(Vector2 start, Vector2 end)
    {
        Vector2 distance = end - start;

        if (distance.magnitude < swipeThreshold) return;

        if (Mathf.Abs(distance.x) > Mathf.Abs(distance.y))
        {
            if (distance.x > 0) OnSwipeRight?.Invoke();
            else OnSwipeLeft?.Invoke();
        }
        else
        {
            if (distance.y > 0) OnSwipeUp?.Invoke();
            else OnSwipeDown?.Invoke();
        }
    }

    // --- FUNGSI BARU: Deteksi UI Tanpa Warning ---
    private bool IsFingerOverUI(Finger finger)
    {
        if (EventSystem.current == null) return false;

        // Buat data pointer bohongan di posisi jari
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = finger.screenPosition
        };

        // Tembakkan raycast ke UI
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        // Jika hasilnya lebih dari 0, berarti jari mengenai elemen UI (tombol dll)
        return results.Count > 0;
    }
}