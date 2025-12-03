using System.Collections.Generic;
using UnityEngine;

public class UndoManager : MonoBehaviour
{
    public static UndoManager Instance { get; private set; }
    
    private List<GameObject> undoStack = new List<GameObject>();
    
    [Header("Configuración")]
    public int maxHistorySize = 50;
    
    // Estado del sistema
    private bool undoEnabled = true;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Registrar un objeto colocado
    /// </summary>
    public void RegisterPlacedObject(GameObject obj)
    {
        if (obj == null) return;
        
        undoStack.Add(obj);
        
        // Limitar tamaño
        if (undoStack.Count > maxHistorySize)
        {
            undoStack.RemoveAt(0);
        }
        
        Debug.Log($"[UndoManager] Registrado: {obj.name}. Total: {undoStack.Count}");
    }
    
    /// <summary>
    /// Deshacer última acción
    /// </summary>
    public void Undo()
    {
        if (!CanUndo())
        {
            if (!undoEnabled)
                Debug.Log("[UndoManager] Undo desactivado durante combate");
            else
                Debug.Log("[UndoManager] No hay acciones para deshacer");
            return;
        }
        
        // Obtener el último objeto
        GameObject lastObject = undoStack[undoStack.Count - 1];
        undoStack.RemoveAt(undoStack.Count - 1);
        
        // Destruir el objeto
        if (lastObject != null)
        {
            Debug.Log($"[UndoManager] Deshaciendo: {lastObject.name}");
            Destroy(lastObject);
        }
        else
        {
            Debug.LogWarning("[UndoManager] El objeto ya fue destruido");
        }
    }
    
    /// <summary>
    /// Verificar si se puede deshacer
    /// </summary>
    public bool CanUndo()
    {
        return undoEnabled && undoStack.Count > 0;
    }
    
    /// <summary>
    /// Activar sistema de Undo
    /// </summary>
    public void EnableUndo()
    {
        undoEnabled = true;
        Debug.Log("[UndoManager] ✅ UNDO ACTIVADO - Puedes deshacer colocaciones");
    }
    
    /// <summary>
    /// Desactivar sistema de Undo (cuando spawnen enemigos)
    /// </summary>
    public void DisableUndo()
    {
        undoEnabled = false;
        Debug.Log("[UndoManager] ❌ UNDO DESACTIVADO - Combate iniciado");
    }
    
    /// <summary>
    /// Limpiar historial (al terminar ronda)
    /// </summary>
    public void ClearHistory()
    {
        undoStack.Clear();
        undoEnabled = true; // Reactivar para nueva ronda
        Debug.Log("[UndoManager] Historial limpiado");
    }
    
    /// <summary>
    /// Obtener estado actual
    /// </summary>
    public bool IsUndoEnabled()
    {
        return undoEnabled;
    }
}
