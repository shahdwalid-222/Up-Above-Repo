using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BlackDogBoss : MonoBehaviour
{
    public int nextScene = 11;
    public int completedScene = 4;
    public Transform player;
    public float moveSpeed = 2.5f;
    public float dashSpeed = 7f;
    public float dashDuration = 0.35f;
    public float attackCooldown = 2.5f;
    public int contactDamage = 1;
    public int maxHealth = 10;
    public int health = 10;
    public float deathDestroyDelay = 1.5f;
    public AudioClip attackSound;

    public Slider healthSlider;
    public Image healthFillImage;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    private float attackTimer, dashTimer;
    private bool isDashing, isDead;
    private Vector2 dashDir;

void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (maxHealth <= 0) maxHealth = 10;
        health = maxHealth;

        if (healthFillImage == null && healthSlider != null && healthSlider.fillRect != null)
            healthFillImage = healthSlider.fillRect.GetComponent<Image>();

        if (healthFillImage != null)
            healthFillImage.color = Color.green;

        if (healthSlider != null && healthSlider.targetGraphic != null)
            healthSlider.targetGraphic.color = Color.red;

        if (!player)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }

        UpdateBar();
    }

    void UpdateBar()
    {
        float ratio = Mathf.Clamp01((float)health / maxHealth);

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = 1f;
            healthSlider.value = ratio;
        }

        if (healthFillImage != null)
            healthFillImage.color = Color.green;
    }
    void Update()
    {
        if (isDead || !player) return;

        if (!isDashing)
        {
            if (sr) sr.flipX = !(player.position.x < transform.position.x);
            if (anim) anim.SetFloat("Speed", moveSpeed);

            attackTimer += Time.deltaTime;
            if (attackTimer >= attackCooldown)
            {
                attackTimer = 0f;
                isDashing = true;
                dashTimer = 0f;
                dashDir = new Vector2(Mathf.Sign(player.position.x - transform.position.x), 0f);
                if (anim) anim.SetTrigger("Attack");
                if (attackSound && AudioScript.Instance) AudioScript.Instance.PlayMusicSFX(attackSound);
            }
        }
        else if ((dashTimer += Time.deltaTime) >= dashDuration)
        {
            isDashing = false;
        }
    }

    void FixedUpdate()
    {
        if (isDead || !player || !rb) return;
        float dirX = isDashing ? dashDir.x : Mathf.Sign(player.position.x - transform.position.x);
        float spd = isDashing ? dashSpeed : moveSpeed;
        rb.velocity = new Vector2(dirX * spd, rb.velocity.y);
    }

    public void EnemyTakeDamage(int damage)
    {
        if (isDead) return;

        health = Mathf.Max(0, health - damage);
        UpdateBar();

        if (health <= 0)
        {
            isDead = true;
            isDashing = false;
            if (rb) rb.velocity = Vector2.zero;
            if (healthSlider) healthSlider.gameObject.SetActive(false);
            if (anim)
            {
                anim.SetFloat("Speed", 0f);
                anim.SetTrigger("Die");
            }
            Invoke("BossDefeated", deathDestroyDelay);
        }
        else if (anim)
        {
            anim.SetTrigger("Damage");
        }
    }

    void BossDefeated()
    {
        if (AudioScript.Instance != null)
        {
            AudioScript.Instance.musicSource.Stop();
        }
        NavigationControllerL1.nextLevel = nextScene;
        SceneManager.LoadScene(completedScene);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (isDead || !col.gameObject.CompareTag("Player")) return;

        CarlControl carl = col.gameObject.GetComponent<CarlControl>();
        if (carl && carl.isRolling) return;

        PlayerStats stats = col.gameObject.GetComponent<PlayerStats>();
        if (stats && !stats.isImmune) stats.TakeDamage(contactDamage);
    }
}