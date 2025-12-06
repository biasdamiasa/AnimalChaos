using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioController : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("BGM Clips")]
    public AudioClip mainMenuBGM;
    public AudioClip gamePlayBGM;
    public AudioClip gameOverBGM;

    [Header("SFX Clips")]
    public AudioClip btnClickSound;
    public AudioClip destroyAnimalSound;
    public AudioClip eatSound;
    public AudioClip throwFoodSound;

    public static AudioController instance;
    
    void Awake() 
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable() {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        CheckMusicBasedOnScene(SceneManager.GetActiveScene());
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CheckMusicBasedOnScene(scene);
    }

    void CheckMusicBasedOnScene(Scene scene)
    {
        // Debugging: Muncul di Console biar kita tahu scene apa yang terbaca
        Debug.Log("Scene Loaded: " + scene.name);

        if (scene.name == "MainMenuScene") 
        {
            Debug.Log("Memainkan BGM Menu");
            PlayBGM(mainMenuBGM);
        }
        else if (scene.name == "GamePlayScene") 
        {
            Debug.Log("Memainkan BGM Gameplay");
            PlayBGM(gamePlayBGM);
        }
        else if (scene.name == "GameOverScene") 
        {
            Debug.Log("Memainkan BGM Game Over");
            PlayBGM(gameOverBGM);
        }
        else
        {
            Debug.LogWarning("Nama Scene tidak dikenali! Cek ejaan: " + scene.name);
        }
    }
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;

        if (bgmSource.clip == clip) return;

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlayClickSound()
    {
        sfxSource.PlayOneShot(btnClickSound);
    }

    //sfx waktu peluru mengenai enemy
    public void PlayDestroyAnimalSound()
    {
        sfxSource.PlayOneShot(destroyAnimalSound);
    }

    //sfx waktu enemy masuk area player
    public void PlayEatSound()
    {
        sfxSource.PlayOneShot(eatSound);
    }

    //sfx waktu tembak peluru
    public void PlayThrowFoodSound()
    {
        sfxSource.PlayOneShot(throwFoodSound);
    }
}
