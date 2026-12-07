using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AircraftController : MonoBehaviour
{

    private Animator anim;
    public GameObject Fireball;
    public Transform shootingPoint,house;
    public float distance,speed,fireballSpeed,attackInterval,delay;
    private float attacktimer;
    private Vector2 velocity;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<AircraftStats>().health <= 0){
                return;
            }
        Vector2 targetPosition = new Vector2(house.position.x + distance,house.position.y);

        transform.position = Vector2.SmoothDamp(transform.position,targetPosition,ref velocity,delay,speed);


        attacktimer+=Time.deltaTime;
        if(attacktimer>=attackInterval){
            anim.SetTrigger("Attack");
            attacktimer = 0f;
        }
    }

    public void Attack(){

            GameObject ball = Instantiate(Fireball,shootingPoint.position,shootingPoint.rotation);

            ball.GetComponent<Rigidbody2D>().velocity = new Vector2(-fireballSpeed, 0);

            Destroy(ball, 10f);
    }
}
