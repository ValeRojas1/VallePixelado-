using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Referencias")]
    public GameObject animalPrefab;
    public Canvas canvas;
    
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector3 originalPosition;
    
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        originalPosition = rectTransform.anchoredPosition;
        
        // Encontrar canvas automáticamente
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
        }
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        rectTransform.anchoredPosition = originalPosition;
        
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0;
        
        if (IsValidPosition(mouseWorldPos))
        {
            Instantiate(animalPrefab, mouseWorldPos, Quaternion.identity);
            Debug.Log($"Animal colocado en: {mouseWorldPos}");
        }
    }
    
    bool IsValidPosition(Vector3 worldPos)
    {
        return worldPos.x >= 0.5f && worldPos.x <= 14.5f &&
               worldPos.y >= 0.5f && worldPos.y <= 14.5f;
    }
}
