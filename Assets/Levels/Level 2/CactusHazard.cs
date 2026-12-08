using UnityEngine;

public class CactusHazard : MonoBehaviour
{
    public int damage = 1;
    public AudioClip damageSound;
    private AudioSource audioSource;
    private float nextDamageTime = 0f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            collision.gameObject.GetComponent<PlayerStats>()?.TakeDamage(damage);
            if (audioSource != null && damageSound != null)
            {
                audioSource.PlayOneShot(damageSound);
            }
            nextDamageTime = Time.time + 1f;
        }
    }
}