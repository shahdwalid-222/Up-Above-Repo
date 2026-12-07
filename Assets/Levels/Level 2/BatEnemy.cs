using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatEnemy : MonoBehaviour
{
    public float speed = 3f;
    public float verticalRange = 1f;
    public float verticalSpeed = 3f;
    public AudioClip Damagesound;

    private bool movingRight = true;
    private float startY;
    private SpriteRenderer sr;

    // Start is called before the first frame update
    void Start()
    {
        startY = transform.position.y;
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = (movingRight ? 1f : -1f) * speed * Time.deltaTime;
        float newY = startY + Mathf.Sin(Time.time * verticalSpeed) * verticalRange;

        transform.position = new Vector3(transform.position.x + moveX, newY, transform.position.z);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Wall")
        {
            movingRight = !movingRight;
            sr.flipX = !movingRight;
        }

        if (other.tag == "Cane")
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (AudioScript.Instance != null && Damagesound != null)
            {
                AudioScript.Instance.PlayMusicSFX(Damagesound);
            }

            FindObjectOfType<PlayerStats>().TakeDamage(1);

            ScreenDisturbance screenEffect = FindObjectOfType<ScreenDisturbance>();
            if (screenEffect != null)
            {
                screenEffect.TriggerDisturbance();
            }
        }
    }
}