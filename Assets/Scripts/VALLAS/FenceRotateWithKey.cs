using UnityEngine;

public class FenceRotateWithKey : MonoBehaviour
{
    private float currentRotation = 0f;
    private SpriteRenderer sr;
    
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        // Detectar si el mouse está sobre esta cerca
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(mousePos);
        
        if (hit != null && hit.gameObject == this.gameObject)
        {
            // Resaltar la cerca
            sr.color = Color.yellow;
            
            // Si presionan R, rotar
            if (Input.GetKeyDown(KeyCode.R))
            {
                currentRotation += 90f;
                if (currentRotation >= 360f) currentRotation = 0f;
                
                transform.rotation = Quaternion.Euler(0, 0, currentRotation);
                Debug.Log($"Cerca rotada a {currentRotation}°");
            }
        }
        else
        {
            // Color normal
            sr.color = Color.white;
        }
    }
}
