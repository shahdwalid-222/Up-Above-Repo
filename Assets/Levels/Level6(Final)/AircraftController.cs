using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AircraftController : MonoBehaviour
{

    private Animator anim;
    public Transform house;
    public float distance,speed,attackInterval,delay;
    private float timer = 0f;
    private Vector2 velocity;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 targetPosition = new Vector2(house.position.x + distance,house.position.y);

        transform.position = Vector2.SmoothDamp(transform.position,targetPosition,ref velocity,delay,speed);


        timer+=Time.deltaTime;
        if(timer>=attackInterval){
            anim.SetTrigger("Attack");
            timer = 0f;
        }
    }
}
