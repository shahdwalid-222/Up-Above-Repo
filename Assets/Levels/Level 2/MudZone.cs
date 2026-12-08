using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MudZone : MonoBehaviour
{
    [Header("Mud Slowdown")]
    [Range(0.1f, 0.9f)]
    public float slowMultiplier = 0.35f;

    [Header("10-Second Escape Timer")]
    public float maxMudTime = 10f;
    public TextMeshProUGUI timerText;

    private float originalSpeed;
    private float timeRemaining;
    private bool inMud = false;
    private bool isSlowed = false;
    private CarlControl player;
    private BoxCollider2D mudCollider;

    void Start()
    {
        mudCollider = GetComponent<BoxCollider2D>();
        if (timerText != null)
        {
            timerText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!inMud) return;

        timeRemaining -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text = "Escape Mud: " + Mathf.CeilToInt(timeRemaining).ToString() + "s";
        }

        if (timeRemaining <= 0f)
        {
            HandleTimeExpired();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.GetComponent<CarlControl>();

            if (player != null && !isSlowed)
            {
                originalSpeed = player.speed;
                player.speed = originalSpeed * slowMultiplier;
                isSlowed = true;
            }

            if (!inMud)
            {
                inMud = true;
                timeRemaining = maxMudTime;

                if (timerText != null)
                {
                    timerText.gameObject.SetActive(true);
                }
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && inMud)
        {
            if (player != null && isSlowed)
            {
                player.speed = originalSpeed;
                isSlowed = false;
            }

            if (mudCollider != null)
            {
                float playerX = other.transform.position.x;
                if (playerX <= mudCollider.bounds.min.x || playerX >= mudCollider.bounds.max.x)
                {
                    ResetMudState();
                }
            }
        }
    }

    void HandleTimeExpired()
    {
        if (player != null)
        {
            PlayerStats stats = player.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.TakeDamage(1);
            }
        }

        ResetMudState();
    }

    void ResetMudState()
    {
        if (player != null && isSlowed)
        {
            player.speed = originalSpeed;
            isSlowed = false;
        }

        inMud = false;

        if (timerText != null)
        {
            timerText.gameObject.SetActive(false);
        }
    }
}