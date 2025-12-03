using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    
    [Header("Música de Fondo")]
    public AudioClip backgroundMusic;
    public float musicVolume = 0.5f;
    
    [Header("Efectos de Sonido Globales")]
    public AudioClip victorySound;
    public AudioClip defeatSound;
    public float sfxVolume = 0.7f;
    
    private AudioSource musicSource;
    private AudioSource sfxSource;
    
    void Awake()
    {
        // Singleton persistente entre escenas
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAudioSources();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void SetupAudioSources()
    {
        // AudioSource para música (loop continuo)
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = backgroundMusic;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.playOnAwake = true;
        musicSource.priority = 0; // Máxima prioridad
        
        // AudioSource para SFX (one-shots)
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.volume = sfxVolume;
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.priority = 128; // Prioridad normal
    }
    
    void Start()
    {
        PlayMusic();
    }
    
    public void PlayMusic()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }
    
    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
    
    public void PlayVictory()
    {
        if (sfxSource != null && victorySound != null)
        {
            sfxSource.PlayOneShot(victorySound);
        }
    }
    
    public void PlayDefeat()
    {
        if (sfxSource != null && defeatSound != null)
        {
            sfxSource.PlayOneShot(defeatSound);
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
}
