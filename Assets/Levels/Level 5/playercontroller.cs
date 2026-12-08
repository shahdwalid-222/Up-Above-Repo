using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playercontroller : MonoBehaviour
{

    public float moveSpeed;
    public float jumpHeight;
    public KeyCode Spacebar;
    public KeyCode L;
    public KeyCode R;
    public KeyCode crouchKey = KeyCode.S;
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask WhatisGround;
    private bool grounded;
    private Animator anim;
    private Rigidbody2D rb;

    public int maxJumps = 2;
    private int jumpsLeft;

   

    public GameObject ballPrefab;
    public KeyCode shootKey = KeyCode.T;
    public Vector2 ballOffset = new Vector2(0.8f, 0.3f);

   public bool spriteFacesRight = true;
   private bool facingRight = true;

    // Start is called before the first frame update
    void Start()
    {
         anim = GetComponent<Animator>();
         rb = GetComponent<Rigidbody2D>();
        facingRight = (transform.localScale.x > 0f) == spriteFacesRight;
    }

    // Update is called once per frame
    void Update()
    {
        if (grounded && rb.velocity.y <= 0.01f)
        {
            jumpsLeft = maxJumps;
        }

        if (Input.GetKeyDown(Spacebar) && jumpsLeft > 0)
        {
            Jump();
            jumpsLeft--;
        }

        if (Input.GetKey(L))
        {
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
             SetFacing(false);
        }

        if (Input.GetKey(R))
        {
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
           SetFacing(true);
        }

        if (!Input.GetKey(L) && !Input.GetKey(R))
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }


        bool crouching = Input.GetKey(crouchKey) && grounded;
        anim.SetBool("Crouch", crouching);

       
        if (Input.GetKeyDown(shootKey))
        {
           Shoot();
        }


        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        anim.SetFloat("VelocityY", rb.velocity.y);
        anim.SetBool("Grounded", grounded);

     
     if (Input.anyKey || Mathf.Abs(rb.velocity.x) > 0.05f)
    Debug.Log("anyKey: " + Input.anyKey + "  velocityX: " + rb.velocity.x);



    

    }

    void SetFacing(bool right)
    {
       facingRight = right;

      bool positiveScale = (right == spriteFacesRight);

      Vector3 s = transform.localScale;
      s.x = Mathf.Abs(s.x) * (positiveScale ? 1f : -1f);
      transform.localScale = s;
    }

    void Jump()
    {
         rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
    }

    void Shoot()
    {
       anim.SetTrigger("Throw");

    
    float dir = facingRight ? 1f : -1f;

    Vector3 spawnPos = transform.position + new Vector3(dir * ballOffset.x, ballOffset.y, 0f);
    GameObject ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
    ball.GetComponent<Ball>().direction = dir;
    }

    void FixedUpdate()
    {
        grounded=Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius, WhatisGround);
    }
}
