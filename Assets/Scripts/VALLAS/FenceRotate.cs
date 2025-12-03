using UnityEngine;

public class FenceRotate : MonoBehaviour
{
    private float currentRotation = 0f;
    private bool canRotate = true;
    
    void Start()
    {
        // Esperar un frame para evitar conflictos con Instantiate
        Invoke(nameof(EnableRotation), 0.1f);
    }
    
    void EnableRotation()
    {
        canRotate = true;
    }
    
    void OnMouseDown()
    {
        if (!canRotate) return;
        
        // SOLO rotar si el objeto YA ESTÁ en el mapa
        // No hacer nada si es un ícono del panel
        if (transform.position.x < -20f || transform.position.x > 20f ||
            transform.position.y < -20f || transform.position.y > 20f)
        {
            // Está fuera del mapa, es un ícono
            return;
        }
        
        // Rotar 90 grados
        currentRotation += 90f;
        if (currentRotation >= 360f) currentRotation = 0f;
        
        transform.rotation = Quaternion.Euler(0, 0, currentRotation);
        
        Debug.Log($"Cerca rotada a {currentRotation}°");
    }
}
