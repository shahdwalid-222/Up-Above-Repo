using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using TMPro;

public class PlayerStatsL3 : MonoBehaviour
{
    private Animator anim;
    private bool isActive= false;
    private bool grounded ;
    public float speed;
    private float health=10f;
    private float hearts=5f;
    public static int score =0; 
    public static int score1 =0; 
    public Image FullHeart;
    private float flickerTime =0f;
    private float flickerDuration =0.1f; 
    private SpriteRenderer sr; 
    public bool isImmune = false;
    private float immunityTime =0f; 
    private float immunityDuration = 1f;
    public TextMeshProUGUI BallonscoreUI,BallsscoreUI;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        if (FullHeart == null)
        {
            GameObject bar = GameObject.Find("GreenBar");
            if (bar != null) FullHeart = bar.GetComponent<Image>();
        }
    }

    void Update()
    {
        if (isImmune==true)
        {
            spriteFlicker();
            immunityTime = immunityTime + Time.deltaTime;
            if (immunityTime >=immunityDuration)
            {
                isImmune=false;
                sr.enabled=true;
                if (FullHeart != null) FullHeart.enabled = true;

                sr.enabled=true;
            }
        }
        if (BallonscoreUI != null){
            BallonscoreUI.text = " " + score;
        }
        if (BallsscoreUI != null){
            BallsscoreUI.text = " " + score1;
        }
    }

    void spriteFlicker()
    {
        if (flickerTime < flickerDuration)
        {
            flickerTime = flickerTime+ Time.deltaTime;
        }
        else if (flickerTime>=flickerDuration)
        {
            sr.enabled = !(sr.enabled);
            sr.enabled = !(sr.enabled);

            if (FullHeart != null) FullHeart.enabled = sr.enabled;

            flickerTime=0;
        }
    }

    public void TakeDamage(float damage, bool respawn = true)
    {
        if (anim.GetBool("isDamage") || isActive)
        {
            return;
        }

        anim.SetBool("isDamage", true);

        if (isImmune == false)
        {
            float oldHealth = health; 

            health = health - damage;
            if (health < 0) health = 0;
            hearts = (health + 1) / 2;
            if (FullHeart != null) FullHeart.fillAmount = health / 10f;

            if (health == 0)
            {
                SceneManager.LoadScene(6); //Game Over (use your number from Build Settings)
            }
            else if (oldHealth > 5 && health <= 5 && respawn) //just lost half of the hearts
            {
                LevelManager lm = FindObjectOfType<LevelManager>();
                if (lm != null) lm.RespawnPlayer(); //back to the checkpoint
            }
        }
    }

    public void FallDamage()
    {
        health = health - 1;
        if (health < 0) health = 0;
        hearts = (health + 1) / 2;
        if (FullHeart != null) FullHeart.fillAmount = health / 10f;

        if (health == 0)
        {
            SceneManager.LoadScene(6); 
            return;
        }

        LevelManager lm = FindObjectOfType<LevelManager>();
        if (lm != null) lm.RespawnPlayer(); //falling still returns to the checkpoint

        isImmune = true; 
        immunityTime = 0f;
    }

    public void EndDamage()
    {
        anim.SetBool("isDamage" , false);
    }
}