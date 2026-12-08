using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarlControl : MonoBehaviour
{
    private Animator anim;
    private bool isActive= false;
    public KeyCode R,L,sb,roll,H,T,C;
    public bool isRolling = false;
    public float speed ,height;
    public Transform groundcheck;
    public float Groundcheckradius;
    public LayerMask WhatIsGround;
    private bool grounded ;
    public AudioClip Throwsound;
    public AudioClip Hitsound;
    public GameObject tennisball;
    public Transform ShootingPoint;
    public float tennisballSpeed;
    private bool hasThrownInCurrentAction = false;


    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }   
    
    public void throwTennis()
{
    if (hasThrownInCurrentAction) return;
    if (tennisball == null || ShootingPoint == null) return;

    hasThrownInCurrentAction = true;

    GameObject Ball = Instantiate(tennisball, ShootingPoint.position, ShootingPoint.rotation);

    SpriteRenderer sr = GetComponent<SpriteRenderer>();
    float dir = (sr != null && sr.flipX) ? 1f : -1f;

    Rigidbody2D rb = Ball.GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.velocity = new Vector2(dir * tennisballSpeed, 0f);
    }

    Destroy(Ball, 10f);
}
     


    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(sb) && grounded){
            GetComponent<Rigidbody2D>().velocity = new Vector2( GetComponent<Rigidbody2D>().velocity.x,height);
        }

        
        if(Input.GetKey(L)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(-speed, GetComponent<Rigidbody2D>().velocity.y);
            
            if(GetComponent<SpriteRenderer>() != null)
        {
             GetComponent<SpriteRenderer>().flipX = false;
        }    
        }

        
      
        if(Input.GetKey(R)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(speed, GetComponent<Rigidbody2D>().velocity.y);
        if(GetComponent<SpriteRenderer>() != null)
        {
        GetComponent<SpriteRenderer>().flipX = true;
        }    
        }

            anim.SetFloat("Height", GetComponent<Rigidbody2D>().velocity.y);
            anim.SetFloat("Speed", Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));
            anim.SetBool("Grounded", grounded);   
        if (Input.GetKeyDown(roll) && !isActive && !anim.GetBool("isDamage"))
        {
            isActive = true;
            isRolling = true;
            anim.SetTrigger("Roll");
        }

        if(Input.GetKeyDown(H) && !isActive){
            isActive = true;
            anim.SetTrigger("Hit");
            AudioScript.Instance.PlayMusicSFX(Hitsound);
        }

        if (Input.GetKeyDown(T) && !isActive && !anim.GetBool("isDamage") && PlayerStats.score1 > 0)
        {
        isActive = true;
        hasThrownInCurrentAction = false;
        anim.SetTrigger("Throw");
        if (Throwsound && AudioScript.Instance)
        {
        AudioScript.Instance.PlayMusicSFX(Throwsound);
        }
        PlayerStats.score1--;
        throwTennis();
        }   

        bool crouching = Input.GetKey(C) && grounded && !anim.GetBool("isDamage");
        anim.SetBool("Crouch", crouching);
        anim.SetBool("Crawl", crouching && (Input.GetKey(L) || Input.GetKey(R)));

        if (crouching)
        {
            if(Input.GetKey(L)){
                anim.SetBool("Crawl",true);
                GetComponent<Rigidbody2D>().velocity = new Vector2(-speed * 0.4f, GetComponent<Rigidbody2D>().velocity.y);
            if(GetComponent<SpriteRenderer>() != null){
             GetComponent<SpriteRenderer>().flipX = false;} 
            }
            else if(Input.GetKey(R)){
                anim.SetBool("Crawl",true);
                GetComponent<Rigidbody2D>().velocity = new Vector2(speed * 0.4f, GetComponent<Rigidbody2D>().velocity.y);
            if(GetComponent<SpriteRenderer>() != null){
             GetComponent<SpriteRenderer>().flipX = true;} 
            }
        }

     }
       void FixedUpdate(){
          grounded = Physics2D.OverlapCircle(groundcheck.position, Groundcheckradius, WhatIsGround ); 
    }
     public void end(){
        isActive = false;
        isRolling = false;
        hasThrownInCurrentAction = false;
    }
}