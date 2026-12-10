using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class PlayerStats : MonoBehaviour
{
    private Animator anim;
    private bool isActive= false;
    private bool grounded ;
    public float speed;
    private int health=10;
    private int hearts=1;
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
        sr=GetComponent<SpriteRenderer>();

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
            flickerTime=0;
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
        else if (hearts==0 && health==0)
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

    public void FallDamage()
    {
        health = health-1;
        if (health<0)
            health=0;
        FullHeart.fillAmount= this.health/10f;
        if(hearts>0 && health==0)
        {
            health=2;
            FullHeart.fillAmount= this.health/10f;
            hearts--;
        }
        else if (hearts==0 && health==0)
        {
            Debug.Log("GameOver");
            Destroy(this.gameObject);
            NavigationControllerL1.LastLevel = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(2);
            return;
        }
        FindObjectOfType<LevelManager>().RespawnPlayer();
        isImmune=true;
        immunityTime=0f;
    }

    public void EndDamage()
    {
        anim.SetBool("isDamage" , false);
    }
}