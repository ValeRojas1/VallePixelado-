using System.Collections;
using UnityEngine;

public class PredatorSpawner : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    public GameObject predatorPrefab;
    public int maxPredators = 2; // Límite por ronda
    
    [Tooltip("Tiempo de espera al iniciar la ronda antes del primer enemigo")]
    public float firstSpawnDelay = 15f; 
    
    [Tooltip("Tiempo entre enemigos subsiguientes")]
    public float spawnInterval = 20f; 

    [Header("Área de Spawn")]
    public Vector2 minSpawnBounds = new Vector2(-10f, -10f);
    public Vector2 maxSpawnBounds = new Vector2(10f, 10f);

    private int spawnedCount = 0;
    private Coroutine spawnCoroutine;

    // Esta función la llamará el GameManager al iniciar CUALQUIER ronda
    public void BeginRoundSpawning()
    {
        // 1. Limpieza preventiva
        StopSpawning(); 
        
        // 2. Resetear contadores
        spawnedCount = 0;

        // 3. Iniciar la rutina de tiempos
        spawnCoroutine = StartCoroutine(SpawnRoutine());
        
        Debug.Log($"[Spawner] Iniciado. Esperando {firstSpawnDelay}s para el primer enemigo.");
    }

    // Esta función detiene todo (útil para Game Over o Fin de Ronda)
    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
        Debug.Log("[Spawner] Detenido.");
    }

    // La Corrutina maneja los tiempos con precisión absoluta
    IEnumerator SpawnRoutine()
    {
        // PASO 1: Esperar el delay inicial (15s)
        yield return new WaitForSeconds(firstSpawnDelay);

        // PASO 2: Spawnear el primero
        SpawnPredator();

        // PASO 3: Bucle para los siguientes
        while (spawnedCount < maxPredators)
        {
            // Esperar el intervalo (20s)
            yield return new WaitForSeconds(spawnInterval);
            
            // Spawnear
            SpawnPredator();
        }
    }

    void SpawnPredator()
    {
        // Doble chequeo de seguridad
        if (spawnedCount >= maxPredators) return;

        Vector2 spawnPos = new Vector2(
            Random.Range(minSpawnBounds.x, maxSpawnBounds.x),
            Random.Range(minSpawnBounds.y, maxSpawnBounds.y)
        );

        GameObject predator = Instantiate(predatorPrefab, spawnPos, Quaternion.identity);
        predator.tag = "Predator";
        
        spawnedCount++;
        Debug.Log($"[Spawner] Enemigo {spawnedCount}/{maxPredators} generado en {spawnPos}");
    }
}