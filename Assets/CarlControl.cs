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
    public float caneRange = 0.8f;
    public float caneRadius = 0.8f;
    public int caneDamage = 1;

    void CaneHit()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float dir = (sr != null && sr.flipX) ? 1f : -1f;
        Vector2 hitPoint = new Vector2(transform.position.x + dir * caneRange, transform.position.y);

        Collider2D[] hits = Physics2D.OverlapCircleAll(hitPoint, caneRadius);
        List<GameObject> alreadyHit = new List<GameObject>();

        foreach (Collider2D h in hits)
        {
            BlackDogBoss boss = h.GetComponentInParent<BlackDogBoss>();
            if (boss != null && !alreadyHit.Contains(boss.gameObject))
            {
                alreadyHit.Add(boss.gameObject);
                boss.EnemyTakeDamage(caneDamage);
                continue;
            }

            EnemyController4 enemy = h.GetComponentInParent<EnemyController4>();
            if (enemy != null && !alreadyHit.Contains(enemy.gameObject))
            {
                alreadyHit.Add(enemy.gameObject);
                enemy.EnemyTakeDamage(caneDamage);
            }
        }
    }


    void Start()
    {
        anim = GetComponent<Animator>();
    }   
    
    public void throwTennis()
{
    if (hasThrownInCurrentAction) return;
    if (tennisball == null) return;

    hasThrownInCurrentAction = true;

    SpriteRenderer sr = GetComponent<SpriteRenderer>();
    float dir = (sr != null && sr.flipX) ? 1f : -1f;

    Vector3 spawnPos = transform.position + new Vector3(dir * 0.76f, 0f, 0f);
    if (ShootingPoint != null)
    {
        spawnPos = ShootingPoint.position;
    }

    GameObject Ball = Instantiate(tennisball, spawnPos, Quaternion.identity);

    Rigidbody2D rb = Ball.GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.velocity = new Vector2(dir * tennisballSpeed, 0f);
    }

    Destroy(Ball, 10f);
}
     


    void Update()
    {
        if (anim.GetBool("isDamage"))
        {
            end();
            anim.ResetTrigger("Hit");
            anim.ResetTrigger("Throw");
            anim.ResetTrigger("Roll");
        }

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

        if(Input.GetKeyDown(H) && !isActive && !anim.GetBool("isDamage")){
            isActive = true;
            anim.SetTrigger("Hit");
            AudioScript.Instance.PlayMusicSFX(Hitsound);
            CaneHit();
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