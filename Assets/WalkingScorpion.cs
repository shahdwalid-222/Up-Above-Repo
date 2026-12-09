using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkingScorpion : EnemyController4
{

void Start()
{
    sr= GetComponent<SpriteRenderer>();
    sr.flipX =false;
}
void FixedUpdate(){
    if(sr.flipX ==true){
        this.GetComponent<Rigidbody2D>().velocity=
        new Vector2(maxSpeed,GetComponent<Rigidbody2D>().velocity.y);
    }
    else
    {
        this.GetComponent<Rigidbody2D>().velocity=
        new Vector2(-maxSpeed,GetComponent<Rigidbody2D>().velocity.y);
    }
}
}