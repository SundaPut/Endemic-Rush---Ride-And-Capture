using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; 

public class LevelScrollMenu : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [Header("Scroll Setup")]
    public ScrollRect scrollRect;
    public float snapSpeed = 10f;
    public float swipeThreshold = 50f; 
    
    [HideInInspector] public int currentPage = 0; 

    private int itemCount;
    private float[] pagePositions;
    private float targetPosition;
    private bool isDragging = false;

    void Start()
    {
        if (scrollRect != null) scrollRect.inertia = false;

        itemCount = scrollRect.content.childCount;
        if (itemCount <= 1) return;

        pagePositions = new float[itemCount];
        float distance = 1f / (itemCount - 1f);
        
        for (int i = 0; i < itemCount; i++)
        {
            pagePositions[i] = distance * i;
        }
        
        targetPosition = pagePositions[0];
    }

    void Update()
    {
        if (itemCount > 1 && !isDragging)
        {
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(
                scrollRect.horizontalNormalizedPosition, 
                targetPosition, 
                snapSpeed * Time.deltaTime
            );
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        
        float swipeDelta = eventData.position.x - eventData.pressPosition.x;
        
        if (Mathf.Abs(swipeDelta) > swipeThreshold) 
        {
            if (swipeDelta < 0 && currentPage < itemCount - 1)
            {
                currentPage++;
            }
            else if (swipeDelta > 0 && currentPage > 0)
            {
                currentPage--;
            }
        }
        else
        {
            float currentPos = scrollRect.horizontalNormalizedPosition;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < itemCount; i++)
            {
                float dist = Mathf.Abs(pagePositions[i] - currentPos);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    currentPage = i;
                }
            }
        }

        targetPosition = pagePositions[currentPage];
        Debug.Log("Snap ke Stage Index: " + currentPage);
    }
}