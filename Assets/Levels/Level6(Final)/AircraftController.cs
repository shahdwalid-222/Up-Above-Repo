using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AircraftController : MonoBehaviour
{

    private AircraftStats aircraftStats;
    public bool canTrack,canAttack,canApproach;
    private Animator anim;
    public GameObject Fireball;
    public Transform shootingPoint,house;
    public float distance,speed,fireballSpeed,attackInterval,delay;
    private float attacktimer;
    private Vector2 velocity,approachTarget;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        aircraftStats = GetComponent<AircraftStats>();
    }

    // Update is called once per frame
    void Update()
    {

        if (GetComponent<AircraftStats>().health <= 0){
                StopCombat();
                return;
            }

        if (canApproach){
            transform.position = Vector2.SmoothDamp(transform.position,approachTarget,ref velocity,delay,speed);

            if (Vector2.Distance(transform.position, approachTarget) < 0.3f){
                canApproach = false;
                canTrack = true;
                }
            }



        if (canTrack){
            Vector2 targetPosition = new Vector2(house.position.x + distance,house.position.y);
    
            transform.position = Vector2.SmoothDamp(transform.position,targetPosition,ref velocity,delay,speed);
            }

        if (canAttack){
            attacktimer+=Time.deltaTime;
            if(attacktimer>=attackInterval){
                anim.SetTrigger("Attack");
                attacktimer = 0f;
                }
            }
    }

    public void UpdateDifficulty(){

        if (aircraftStats.health >= 4)
        {
            attackInterval = 4;
            speed = 5;
            fireballSpeed = 12;
        }
        else if (aircraftStats.health >= 2)
        {
            attackInterval = 3;
            speed = 6;
            fireballSpeed = 14;
        }
        else if (aircraftStats.health == 1)
        {
            attackInterval = 2;
            speed = 7;
            fireballSpeed = 16;
        }
    }

    public void Attack(){

            if(!canAttack || GetComponent<AircraftStats>().health <= 0)
                return;

            GameObject ball = Instantiate(Fireball,shootingPoint.position,shootingPoint.rotation);

            ball.GetComponent<Rigidbody2D>().velocity = new Vector2(-fireballSpeed, 0);

            Destroy(ball, 10f);
    }

    public void StartApproach(){

        approachTarget = new Vector2(house.position.x + distance,house.position.y);
        
        canApproach = true;
        canTrack = false;
        canAttack = false;

        velocity = Vector2.zero;
    }

    public void StartCombat(){canAttack = true;}

    public void StopCombat(){
        canApproach = false;
        canTrack = false;
        canAttack = false;

        velocity = Vector2.zero;
    }

}
