
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip collisionSound;
    public AudioClip damageSound;
    public AudioClip deathSound;
    public AudioClip healingSound;
    public AudioClip swordSwingSound;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float volume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.volume = volume;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlaySound(collisionSound);
    }

    public void PlayDamageSound()
    {
        PlaySound(damageSound);
    }

    public void PlayHealingSound()
    {
        PlaySound(healingSound);
    }

    public void PlayDeathSound()
    {
        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(
                deathSound,
                transform.position,
                volume
            );
        }
    }

    public void PlaySwordSwingSound()
    {
        PlaySound(swordSwingSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}
