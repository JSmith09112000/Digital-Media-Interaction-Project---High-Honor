
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    [Header("Level Music")]
    public AudioClip level1Music;
    public AudioClip level2Music;
    public AudioClip level3Music;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = true;
    }

    private void Start()
    {
        PlayLevelMusic();
    }

    private void PlayLevelMusic()
    {
        AudioClip selectedMusic = null;

        switch (UnityEngine.SceneManagement.SceneManager
            .GetActiveScene().buildIndex)
        {
            case 1:
                selectedMusic = level1Music;
                break;

            case 2:
                selectedMusic = level2Music;
                break;

            case 3:
                selectedMusic = level3Music;
                break;
        }

        if (selectedMusic != null)
        {
            audioSource.clip = selectedMusic;
            audioSource.Play();
        }
    }
}
