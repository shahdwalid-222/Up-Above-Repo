using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
 using TMPro;

public class playerLife : MonoBehaviour
{
    public int health =10;
    public int hearts=5;
    private float flickerTime=0f;
    public float flickerDuration=0.1f;
    private SpriteRenderer sr;
    public bool isImmune=false;
    private float immunityTime=0f;
    public float immunityDuration=1.5f;
    private Animator anim;
    private bool isActive= false;

    public Image FullHeart; 
    // Start is called before the first frame update
    void Start()
    {
        sr=GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (FullHeart != null)
            FullHeart.fillAmount = health / 10f;
    }

    // Update is called once per frame
    void Update()
    {
        if (isImmune)
        {
            SpriteFlicker();
            immunityTime += Time.deltaTime;

            if (immunityTime >= immunityDuration)
            {
                isImmune = false;
                sr.enabled = true;
            }
        }
    }
    
    void SpriteFlicker()
    {
     if (flickerTime < flickerDuration)
        {
            flickerTime += Time.deltaTime;
        }
        else
        {
            sr.enabled = !sr.enabled;
            flickerTime = 0;
        }

    }
    public void TakeDamage(int damage)
    {
        if (isImmune || isActive)
        {
            return;
        }

        if (anim != null)
        {
            anim.SetBool("isDamage", true);
        }

        health -= damage;
        if (health < 0)
        {
            health = 0;
        }

        if (FullHeart != null)
            FullHeart.fillAmount = health / 10f;

        if (health == 0)
        {
            hearts--;

            if (hearts > 0)
            {
                // Lost a heart: respawn with full health
                FindObjectOfType<LevelManager>().RespawnPlayer();
                health = 10;

                if (FullHeart != null)
                    FullHeart.fillAmount = health / 10f;
            }
            else
            {
                Debug.Log("GameOver");
                Destroy(this.gameObject);
                return;
            }
        }

        Debug.Log("Player Health:" + health.ToString());
        Debug.Log("Player Hearts:" + hearts.ToString());

        isImmune = true;
        immunityTime = 0f;
    
}
public void EndDamage()
    {
        if (anim != null)
        {
            anim.SetBool("isDamage", false);
        }
    }
   
}

