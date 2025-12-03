using UnityEngine;

public class SpriteDraggable : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject animalPrefab;
    public int placementCost = 10;
    public int maxPerRound = 2;
    
    [Header("Límites del Mapa")]
    public Vector2 minBounds = new Vector2(-50f, -50f);
    public Vector2 maxBounds = new Vector2(50f, 50f);
    
    private Vector3 originalPosition;
    private bool isDragging = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private int placedThisRound = 0;
    
    void Start()
    {
        originalPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }
    
    void OnMouseDown()
    {
        isDragging = true;
        Color tempColor = spriteRenderer.color;
        tempColor.a = 0.6f;
        spriteRenderer.color = tempColor;
    }
    
    void OnMouseDrag()
    {
        if (isDragging)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0f;
            transform.position = mousePosition;
        }
    }
    
    void OnMouseUp()
    {
        if (isDragging)
        {
            isDragging = false;
            spriteRenderer.color = originalColor;
            
            Vector3 dropPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            dropPosition.z = 0f;
            
            if (IsValidPosition(dropPosition))
            {
                if (placedThisRound >= maxPerRound)
                {
                    Debug.Log($"Límite alcanzado: {placedThisRound}/{maxPerRound}");
                    transform.position = originalPosition;
                    return;
                }
                
                if (GameEconomy.Instance != null && GameEconomy.Instance.CanAfford(placementCost))
                {
                    GameEconomy.Instance.SpendCoins(placementCost);
                }
                else if (GameEconomy.Instance != null)
                {
                    Debug.Log($"No tienes suficientes monedas");
                    transform.position = originalPosition;
                    return;
                }
                
                GameObject newObject = Instantiate(animalPrefab, dropPosition, Quaternion.identity);
                
                // ASIGNAR TAGS Y LAYERS A CLONES
                if (animalPrefab.name.Contains("Cerdo"))
                {
                    newObject.tag = "Animal";
                    newObject.layer = LayerMask.NameToLayer("Animal");
                }
                else if (animalPrefab.name.Contains("Dog") || animalPrefab.name.Contains("Guardian"))
                {
                    newObject.tag = "Dog";
                    newObject.layer = LayerMask.NameToLayer("Animal");
                }
                else if (animalPrefab.name.Contains("Fence"))
                {
                    newObject.tag = "Fence";
                    newObject.layer = LayerMask.NameToLayer("Fence");
                }
                
                // ⭐ REGISTRAR EN UNDO MANAGER
                if (UndoManager.Instance != null)
                {
                    UndoManager.Instance.RegisterPlacedObject(newObject);
                }
                
                placedThisRound++;
                Debug.Log($"Objeto colocado: {placedThisRound}/{maxPerRound}");
            }
            
            transform.position = originalPosition;
        }
    }
    
    bool IsValidPosition(Vector3 worldPos)
    {
        return worldPos.x >= minBounds.x && worldPos.x <= maxBounds.x &&
               worldPos.y >= minBounds.y && worldPos.y <= maxBounds.y;
    }
    
    public void ResetForNewRound()
    {
        placedThisRound = 0;
        Debug.Log($"Límite reiniciado: 0/{maxPerRound}");
    }
}
