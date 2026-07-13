using System;
using System.Collections.Generic;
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
    [SerializeField] private float swipeThreshold = 50f;
    [SerializeField] private float swipeDownThreshold = 100f; 
    
    [SerializeField] private float doubleTapTime = 0.3f;
    
    [Header("Anti-Glitch Protections")]
    [SerializeField] private float minTapDelay = 0.05f; 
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
        Touch.onFingerMove += OnFingerMove; 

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
        Touch.onFingerMove -= OnFingerMove; 

        EnhancedTouchSupport.Disable();
    }

    private void OnFingerDown(Finger finger)
    {
        if (Time.timeScale < 0.1f) return;
        if (!isInputAllowed || finger.index != 0) return;

        if (IsFingerOverUI(finger)) return;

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

    private void OnFingerMove(Finger finger)
    {
        if (Time.timeScale < 0.1f) return;

        if (!isInputAllowed || finger.index != 0 || !isSwiping) return;

        Vector2 endPos = finger.screenPosition;
        
        bool isThisASwipe = DetectSwipe(startPos, endPos);
        
        if (isThisASwipe)
        {
            lastTapTime = -999f; 
            isSwiping = false; 
        }
    }

    private void OnFingerUp(Finger finger)
    {
        if (Time.timeScale < 0.1f) return;

        if (!isInputAllowed || finger.index != 0 || !isSwiping) return;

        Vector2 endPos = finger.screenPosition;
        
        bool isThisASwipe = DetectSwipe(startPos, endPos);
        
        if (isThisASwipe)
        {
            lastTapTime = -999f; 
        }

        isSwiping = false;
    }

    private bool DetectSwipe(Vector2 start, Vector2 end)
    {
        Vector2 distance = end - start;

        if (Mathf.Abs(distance.x) > Mathf.Abs(distance.y))
        {
            if (distance.magnitude < swipeThreshold) return false; 

            if (distance.x > 0) OnSwipeRight?.Invoke();
            else OnSwipeLeft?.Invoke();
        }
        else
        {
            if (distance.y > 0) 
            {
                if (distance.magnitude < swipeThreshold) return false; 
                OnSwipeUp?.Invoke();
            }
            else 
            {
                if (distance.magnitude < swipeDownThreshold) return false; 
                OnSwipeDown?.Invoke();
            }
        }

        return true; 
    }

    private bool IsFingerOverUI(Finger finger)
    {
        if (EventSystem.current == null) return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = finger.screenPosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        return results.Count > 0;
    }
}