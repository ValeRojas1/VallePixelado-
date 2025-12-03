using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Sistema de Rondas")]
    public int currentRound = 0;
    public float roundDuration = 60f;
    
    [Header("Estado del Juego")]
    public bool gameStarted = false;
    public float roundTimer = 0f;
    
    [Header("Sistema de Puntos")]
    public int playerScore = 0;
    public int pointsPerWolfKilled = 50;
    
    private PredatorSpawner spawner;
    public UnityEvent OnNewRoundStarted;
    
    void Awake()
    {
        if (Instance == null) 
            Instance = this;
        else 
            Destroy(gameObject);
        
        spawner = FindObjectOfType<PredatorSpawner>();
    }
    
    void Start()
    {
        // Inicializar UI
        if (GameStatsUI.Instance != null)
        {
            GameStatsUI.Instance.UpdateRound(0);
            GameStatsUI.Instance.UpdateScore(0);
            GameStatsUI.Instance.UpdateTime(roundDuration);
            GameStatsUI.Instance.HideResult();
        }
        
        StartNewRound();
    }
    
    void Update()
    {
        if (!gameStarted) return;
        
        roundTimer += Time.deltaTime;
        
        // Actualizar UI del timer cada frame
        float timeRemaining = GetRoundTimeRemaining();
        if (GameStatsUI.Instance != null)
        {
            GameStatsUI.Instance.UpdateTime(timeRemaining);
        }
        
        if (roundTimer >= roundDuration)
        {
            EndRound();
        }
    }
    
    public void StartNewRound()
    {
        currentRound++;
        roundTimer = 0f;
        gameStarted = true;
        
        Debug.Log($"========== RONDA {currentRound} INICIADA ==========");
        
        // ⭐ ACTIVAR UNDO AL INICIO DE RONDA
        if (UndoManager.Instance != null)
        {
            UndoManager.Instance.EnableUndo();
        }
        
        if (GameStatsUI.Instance != null)
        {
            GameStatsUI.Instance.HideResult();
            GameStatsUI.Instance.UpdateRound(currentRound);
        }
        
        ResetAllDraggables();
        
        if (spawner != null)
        {
            spawner.BeginRoundSpawning();
        }
        else
        {
            Debug.LogError("¡No se encontró el PredatorSpawner en la escena!");
        }
        
        OnNewRoundStarted?.Invoke();
    }

    void EndRound()
    {
        gameStarted = false;
        
        if (spawner != null) spawner.StopSpawning();
        
        Debug.Log($"========== RONDA {currentRound} TERMINADA ==========");
        
        // ⭐ LIMPIAR HISTORIAL UNDO AL TERMINAR RONDA
        if (UndoManager.Instance != null)
        {
            UndoManager.Instance.ClearHistory();
        }
        
        if (CheckVictoryCondition())
        {
            Debug.Log("¡RONDA GANADA!");
            
            if (GameStatsUI.Instance != null)
            {
                GameStatsUI.Instance.ShowVictory();
            }
            
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayVictory();
            }
            
            Invoke(nameof(StartNewRound), 3f);
        }
        else
        {
            Debug.Log("DERROTA - Fin del juego");
            
            if (GameStatsUI.Instance != null)
            {
                GameStatsUI.Instance.ShowDefeat();
            }
            
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDefeat();
            }
        }
    }


    
    void ResetAllDraggables()
    {
        SpriteDraggable[] draggables = FindObjectsOfType<SpriteDraggable>();
        foreach (SpriteDraggable draggable in draggables)
        {
            draggable.ResetForNewRound();
        }
    }
    
    bool CheckVictoryCondition()
    {
        GameObject[] animals = GameObject.FindGameObjectsWithTag("Animal");
        int pigsAlive = 0;
        
        foreach (GameObject animal in animals)
        {
            if (animal.name.Contains("Cerdo")) 
                pigsAlive++;
        }
        
        return pigsAlive > 0;
    }
    
    void CheckImmediateDefeat()
    {
        GameObject[] animals = GameObject.FindGameObjectsWithTag("Animal");
        int pigsAlive = 0;
        
        foreach (GameObject animal in animals)
        {
            if (animal.name.Contains("Cerdo")) 
                pigsAlive++;
        }
        
        // Si NO quedan cerditos, derrota inmediata
        if (pigsAlive <= 0)
        {
            Debug.LogError("[GameManager] ¡TODOS LOS CERDITOS MURIERON!");
            EndRound(); // Terminar ronda inmediatamente
        }
    }
    
    public float GetRoundTimeRemaining()
    {
        return Mathf.Max(0, roundDuration - roundTimer);
    }
    
    // Método público: Dar puntos cuando perro mata lobo
    public void AddScore(int points)
    {
        playerScore += points;
        
        if (GameStatsUI.Instance != null)
        {
            GameStatsUI.Instance.UpdateScore(playerScore);
        }
        
        Debug.Log($"[GameManager] +{points} puntos. Total: {playerScore}");
    }
    
    // Método público: Notificar cuando lobo mata cerdito
    public void OnPigKilled(string pigName)
    {
        Debug.LogWarning($"[GameManager] ¡{pigName} fue eliminado!");
        
        // Verificar si fue el último cerdito
        CheckImmediateDefeat();
    }
}
