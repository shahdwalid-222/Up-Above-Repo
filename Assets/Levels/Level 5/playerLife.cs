using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
 using TMPro;
using UnityEngine.SceneManagement;

public class playerLife : MonoBehaviour
{
    public int health =10;
    public int hearts=1;
    private float flickerTime=0f;
    public float flickerDuration=0.1f;
    private SpriteRenderer sr;
    public bool isImmune=false;
    private float immunityTime=0f;
    public float immunityDuration=1.5f;
    private Animator anim;
    private bool isActive= false;

    public Image FullHeart; 
    void Start()
    {
        sr=GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (FullHeart != null)
            FullHeart.fillAmount = health / 10f;
    }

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
                anim.SetBool("isDamage", false);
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
        if (anim.GetBool("isDamage") || isActive)
        {
            return;
        }
        anim.SetBool("isDamage",true);
        
        if (isImmune == false)
    {
        health = health-damage;
        if (health<0) 
            health=0; 
            FullHeart.fillAmount= this.health/10f;
        if(hearts>0 && health>0)
        {
          //  FindObjectOfType<LevelManager>().RespawnPlayer();
          //  health=10;
            FullHeart.fillAmount= this.health/10f;
            hearts--;
        }
        else if (health==0)
        {
            Debug.Log("GameOver");
            Destroy(this.gameObject);
            NavigationControllerL1.LastLevel = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(2);
        }
        Debug.Log("Player Health:" + health.ToString());
        Debug.Log("Player Hearts:" + hearts.ToString());  
    }
        isImmune=true;
        immunityTime=0f;
    }
public void EndDamage()
    {
        if (anim != null)
        {
            anim.SetBool("isDamage", false);
        }
    }
   
}

