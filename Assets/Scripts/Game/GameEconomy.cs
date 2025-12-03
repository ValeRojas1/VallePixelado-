using UnityEngine;

public class GameEconomy : MonoBehaviour
{
    public static GameEconomy Instance { get; private set; }
    
    [Header("Recursos")]
    public int coins = 50; // Monedas iniciales
    
    [Header("Costos")]
    public int pigCost = 10;
    public int dogCost = 20;
    public int fenceCost = 5;
    
    [Header("Recompensas por Ronda")]
    public int coinsPerRoundWon = 30;
    public int coinsPerPigSurvived = 5;
    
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
    
    public bool CanAfford(int cost)
    {
        return coins >= cost;
    }
    
    public bool SpendCoins(int amount)
    {
        if (CanAfford(amount))
        {
            coins -= amount;
            Debug.Log($"Gastado: {amount} monedas. Restantes: {coins}");
            return true;
        }
        
        Debug.Log($"No hay suficientes monedas. Necesitas: {amount}, Tienes: {coins}");
        return false;
    }
    
    public void AddCoins(int amount)
    {
        coins += amount;
        Debug.Log($"Ganado: {amount} monedas. Total: {coins}");
    }
    
    public void RewardForRoundWin()
    {
        // Recompensa base
        int reward = coinsPerRoundWon;
        
        // Bonus por cada cerdo que sobrevivió
        GameObject[] animals = GameObject.FindGameObjectsWithTag("Animal");
        int pigsAlive = 0;
        
        foreach (GameObject animal in animals)
        {
            if (animal.name.Contains("Cerdo"))
            {
                pigsAlive++;
            }
        }
        
        int bonusCoins = pigsAlive * coinsPerPigSurvived;
        reward += bonusCoins;
        
        AddCoins(reward);
        
        Debug.Log($"¡Recompensa! Base: {coinsPerRoundWon} + Bonus ({pigsAlive} cerdos x {coinsPerPigSurvived}): {bonusCoins} = TOTAL: {reward} monedas");
    }
}
