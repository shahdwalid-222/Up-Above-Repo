using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HouseControllerLvL6 : MonoBehaviour
{

        private Rigidbody2D rb;
        private HouseStatsLvL6 houseStats;

        private Animator anim;
        public Transform Aircraft;

        public bool canControl = true,combatMode;
        public KeyCode W,A,S,D,Sh;
        public float speed,height,shieldDuration,minimumDistance = 6;
        private float shieldTimer;
        public Image shieldDurationUI;

        public GameObject shield;
    // Start is called before the first frame update
    void Start()
    {
        houseStats = GetComponent<HouseStatsLvL6>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        shield.SetActive(false);
    }


    public void SetControl(bool state){
        canControl = state;

        if (!canControl){
            rb.velocity = Vector2.zero;
            }
    }
    // Update is called once per frame
    void Update()
    {
        
        if(canControl){
        // up
        if(Input.GetKey(W)){
            rb.velocity = new Vector2(rb.velocity.x,height);
        }

        // left
        if(Input.GetKey(A)){
            rb.velocity = new Vector2(-speed,rb.velocity.y);
        }

        // down
        if(Input.GetKey(S)){
            rb.velocity = new Vector2(rb.velocity.x,-height);
        }

        // right
        if(Input.GetKey(D)){
            rb.velocity = new Vector2(speed,rb.velocity.y);
        }

        // sheild ability
        if (Input.GetKeyDown(Sh)){
            if (houseStats.shields > 0 && !shield.activeSelf){
                    houseStats.shields--;
                    shield.SetActive(true);
                    shield.GetComponent<Collider2D>().enabled = true;
                    shieldTimer = 0;
                }
            }
        }

        // shield duration
        if (shield.activeSelf && shieldTimer < shieldDuration){
                shieldTimer += Time.deltaTime;
                if (shieldTimer >= shieldDuration){
                    shield.GetComponent<SheildController>().EndShield();
                }
            }
    
        // shield duration UI
        if (shield.activeSelf){
                shieldDurationUI.fillAmount =
                1 - (shieldTimer / shieldDuration);
            }
        else{
                shieldDurationUI.fillAmount = 0;
            }
        
        anim.SetFloat("MoveX",rb.velocity.x/speed);
        anim.SetFloat("MoveY",rb.velocity.y/height);
    
    }

    void FixedUpdate(){
        if (combatMode && Aircraft != null)
        {
            if (rb.position.x >= Aircraft.position.x - minimumDistance)
            {
                rb.position = new Vector2(
                Aircraft.position.x - minimumDistance,
                rb.position.y
                );

            if (rb.velocity.x > 0)
                rb.velocity = new Vector2(0, rb.velocity.y);
            }
        }
    }
}
