using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("BGM Settings")]
    public AudioSource bgmSource;
    public AudioClip bgmClip;
    [Header("SFX")]
    public AudioSource sfxSource;
    public AudioClip pickupClip;
    public float bgmVolume = 1f;
    public bool playBgmOnAwake = true;
    public AudioClip victoryClip;
    public AudioClip loseClip;
    public AudioClip[] footstepClips;

    void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Ensure we have an AudioSource
        if (bgmSource == null)
            bgmSource = gameObject.AddComponent<AudioSource>();

        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;

        // SFX setup
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    void Start()
    {
        if (playBgmOnAwake && bgmClip != null)
            PlayBgm();
    }

    public void PlayBgm()
    {
        if (bgmClip == null) return;
        if (bgmSource.clip != bgmClip)
            bgmSource.clip = bgmClip;
        if (!bgmSource.isPlaying)
            bgmSource.Play();
    }

    public void StopBgm()
    {
        bgmSource.Stop();
    }

    public void SetBgmVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume;
    }

    public float GetBgmVolume()
    {
        return bgmSource.volume;
    }

    public void PlayPickupSfx()
    {
        if (pickupClip == null) return;
        sfxSource.PlayOneShot(pickupClip);
    }

    public void PlayVictorySfx()
    {
        if (victoryClip == null) return;
        sfxSource.PlayOneShot(victoryClip);
    }

    public void PlayLoseSfx()
    {
        if (loseClip == null) return;
        sfxSource.PlayOneShot(loseClip);
    }
    
    public void PlayFootstepSfx()
    {
        if (footstepClips == null || footstepClips.Length == 0) return;

        int index = Random.Range(0, footstepClips.Length);
        sfxSource.PlayOneShot(footstepClips[index]);
    }
}
