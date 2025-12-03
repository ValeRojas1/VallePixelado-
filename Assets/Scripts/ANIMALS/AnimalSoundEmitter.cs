using UnityEngine;

public class AnimalSoundEmitter : MonoBehaviour
{
    [Header("Configuración de Sonido")]
    public AudioClip animalSound;
    public float soundInterval = 3f; // Cada 3 segundos
    public float volume = 0.6f;
    
    [Header("Variación (Opcional)")]
    public bool randomizePitch = true;
    public float minPitch = 0.9f;
    public float maxPitch = 1.1f;
    
    private AudioSource audioSource;
    private float timer;
    
    void Start()
    {
        // Crear AudioSource si no existe
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Configurar AudioSource
        audioSource.clip = animalSound;
        audioSource.volume = volume;
        audioSource.loop = false;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound (se escucha igual en toda la pantalla)
        
        // Iniciar con delay aleatorio para no sincronizar todos
        timer = Random.Range(0f, soundInterval);
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= soundInterval)
        {
            PlaySound();
            timer = 0f;
        }
    }
    
    void PlaySound()
    {
        if (audioSource != null && animalSound != null)
        {
            // Variar tono para más realismo
            if (randomizePitch)
            {
                audioSource.pitch = Random.Range(minPitch, maxPitch);
            }
            
            audioSource.PlayOneShot(animalSound);
        }
    }
    
    void OnDestroy()
    {
        // Limpiar cuando el animal muere
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
