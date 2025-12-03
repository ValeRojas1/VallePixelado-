using UnityEngine;

public class UndoButton : MonoBehaviour
{
    [Header("Referencias")]
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    
    [Header("Configuración de Sonido")]
    public AudioClip undoSound;
    public float volume = 1f;
    
    [Header("Colores Visuales")]
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(1f, 1f, 0.7f);
    public Color disabledColor = new Color(0.5f, 0.5f, 0.5f);
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
    }
    
    void Update()
    {
        // Actualizar color según estado
        if (UndoManager.Instance != null && !UndoManager.Instance.IsUndoEnabled())
        {
            spriteRenderer.color = disabledColor;
        }
    }
    
    void OnMouseDown()
    {
        if (UndoManager.Instance != null)
        {
            if (UndoManager.Instance.CanUndo())
            {
                // Reproducir sonido
                if (undoSound != null && audioSource != null)
                {
                    audioSource.PlayOneShot(undoSound, volume);
                }
                
                // Ejecutar Undo
                UndoManager.Instance.Undo();
            }
            else
            {
                if (!UndoManager.Instance.IsUndoEnabled())
                    Debug.Log("⏸️ Undo desactivado - Espera al final de la ronda");
                else
                    Debug.Log("❌ No hay acciones para deshacer");
            }
        }
    }
    
    void OnMouseEnter()
    {
        if (spriteRenderer != null && UndoManager.Instance != null)
        {
            if (UndoManager.Instance.IsUndoEnabled())
                spriteRenderer.color = hoverColor;
        }
    }
    
    void OnMouseExit()
    {
        if (spriteRenderer != null && UndoManager.Instance != null)
        {
            if (UndoManager.Instance.IsUndoEnabled())
                spriteRenderer.color = normalColor;
            else
                spriteRenderer.color = disabledColor;
        }
    }
}
