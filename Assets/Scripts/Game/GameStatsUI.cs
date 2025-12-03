using UnityEngine;
using TMPro;

public class GameStatsUI : MonoBehaviour
{
    public static GameStatsUI Instance;
    
    [Header("Referencias TextMeshPro")]
    public TMP_Text roundValue;
    public TMP_Text timeValue;
    public TMP_Text scoreValue;
    public TMP_Text resultText; // ⭐ NUEVO
    
    [Header("Configuración")]
    public Color timeNormalColor = Color.white;
    public Color timeWarningColor = Color.yellow;
    public Color timeDangerColor = Color.red;
    
    [Header("Colores Resultado")] // ⭐ NUEVO
    public Color victoryColor = Color.green;
    public Color defeatColor = Color.red;
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    void Start()
    {
        UpdateRound(1);
        UpdateScore(0);
        UpdateTime(30f);
        HideResult(); // ⭐ Ocultar al inicio
    }
    
    public void UpdateRound(int round)
    {
        if (roundValue != null)
            roundValue.text = round.ToString();
    }
    
    public void UpdateTime(float seconds)
    {
        if (timeValue != null)
        {
            timeValue.text = $"{Mathf.CeilToInt(seconds)}s";
            
            if (seconds > 15f)
                timeValue.color = timeNormalColor;
            else if (seconds > 5f)
                timeValue.color = timeWarningColor;
            else
                timeValue.color = timeDangerColor;
        }
    }
    
    public void UpdateScore(int score)
    {
        if (scoreValue != null)
            scoreValue.text = score.ToString();
    }
    
    // ⭐ MOSTRAR VICTORIA
    public void ShowVictory()
    {
        if (resultText != null)
        {
            resultText.text = "¡VICTORIA!";
            resultText.color = victoryColor;
            resultText.gameObject.SetActive(true);
        }
    }
    
    // ⭐ MOSTRAR DERROTA
    public void ShowDefeat()
    {
        if (resultText != null)
        {
            resultText.text = "DERROTA";
            resultText.color = defeatColor;
            resultText.gameObject.SetActive(true);
        }
    }
    
    // ⭐ OCULTAR MENSAJE
    public void HideResult()
    {
        if (resultText != null)
        {
            resultText.text = "";
            resultText.gameObject.SetActive(false);
        }
    }
}
