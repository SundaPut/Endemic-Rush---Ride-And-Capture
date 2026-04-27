using System;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.EventSystems;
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
    private float lastTapTime = -999f; // Mulai dari minus agar aman di detik pertama
    private bool isSwiping = false;
    private bool isInputAllowed = false;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();

        Touch.onFingerDown += OnFingerDown;
        Touch.onFingerUp += OnFingerUp;

        // KUNCI LAYAR: Matikan input sentuh selama beberapa mili-detik pertama
        isInputAllowed = false;
        Invoke(nameof(UnlockInput), inputCooldownOnStart);
    }

    private void UnlockInput()
    {
        isInputAllowed = true;
        lastTapTime = -999f; // Reset memori tap saat input dibuka
    }

    private void OnDisable()
    {
        Touch.onFingerDown -= OnFingerDown;
        Touch.onFingerUp -= OnFingerUp;

        EnhancedTouchSupport.Disable();
    }

    private void OnFingerDown(Finger finger)
    {
        // Jika gembok masih terkunci, abaikan semua sentuhan
        if (!isInputAllowed || finger.index != 0) return;

        // Blokir sentuhan yang mengenai UI
        if (EventSystem.current != null)
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            if (finger.currentTouch.valid && EventSystem.current.IsPointerOverGameObject(finger.currentTouch.touchId)) return;
        }

        startPos = finger.screenPosition;
        isSwiping = true;

        float timeSinceLastTap = Time.unscaledTime - lastTapTime;

        // FIX UTAMA: Harus lebih dari 0.05 detik (Filter Glitch Mesin) 
        // DAN kurang dari 0.3 detik (Maksimal Double Tap Manusia)
        if (timeSinceLastTap > minTapDelay && timeSinceLastTap < doubleTapTime)
        {
            Debug.Log("[Input] Double Tap Detected");
            OnDoubleTap?.Invoke();
            isSwiping = false; 
            
            // Reset waktu agar tidak jadi "Triple Tap" kalau mencet lagi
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

        // Jika geseran terlalu pendek, abaikan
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
}