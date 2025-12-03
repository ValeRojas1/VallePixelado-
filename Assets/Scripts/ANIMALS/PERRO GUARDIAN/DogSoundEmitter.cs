using UnityEngine;

public class DogSoundEmitter : MonoBehaviour
{
    [Header("Configuración de Sonido")]
    public AudioClip barkSound;
    public AudioClip attackSound; // Opcional: ladrido agresivo al atacar
    public float soundInterval = 3f;
    public float volume = 0.7f;
    
    [Header("Variación")]
    public bool randomizePitch = true;
    public float minPitch = 0.85f;
    public float maxPitch = 1.15f;
    
    private AudioSource audioSource;
    private float timer;
    private DogGuardianAI dogAI;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        audioSource.clip = barkSound;
        audioSource.volume = volume;
        audioSource.loop = false;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        
        dogAI = GetComponent<DogGuardianAI>();
        
        timer = Random.Range(0f, soundInterval);
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= soundInterval)
        {
            PlayBark();
            timer = 0f;
        }
    }
    
    void PlayBark()
    {
        if (audioSource != null && barkSound != null)
        {
            if (randomizePitch)
            {
                audioSource.pitch = Random.Range(minPitch, maxPitch);
            }
            
            audioSource.PlayOneShot(barkSound);
        }
    }
    
    // Método público para llamar desde DogGuardianAI (opcional)
    public void PlayAttackSound()
    {
        if (audioSource != null && attackSound != null)
        {
            audioSource.pitch = 1.2f; // Más agudo al atacar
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
