using UnityEngine;

public class PredatorSoundEmitter : MonoBehaviour
{
    [Header("Configuración de Sonido")]
    public AudioClip growlSound;
    public AudioClip attackSound; // Opcional: gruñido al atacar
    public float soundInterval = 3f;
    public float volume = 0.8f;
    
    [Header("Variación")]
    public bool randomizePitch = true;
    public float minPitch = 0.8f;
    public float maxPitch = 1.2f;
    
    private AudioSource audioSource;
    private float timer;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        audioSource.clip = growlSound;
        audioSource.volume = volume;
        audioSource.loop = false;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        
        timer = Random.Range(0f, soundInterval);
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= soundInterval)
        {
            PlayGrowl();
            timer = 0f;
        }
    }
    
    void PlayGrowl()
    {
        if (audioSource != null && growlSound != null)
        {
            if (randomizePitch)
            {
                audioSource.pitch = Random.Range(minPitch, maxPitch);
            }
            
            audioSource.PlayOneShot(growlSound);
        }
    }
    
    // Método público para llamar desde PredatorAI (opcional)
    public void PlayAttackSound()
    {
        if (audioSource != null && attackSound != null)
        {
            audioSource.pitch = 0.8f; // Más grave al atacar
            audioSource.PlayOneShot(attackSound);
        }
    }
    
    void OnDestroy()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
