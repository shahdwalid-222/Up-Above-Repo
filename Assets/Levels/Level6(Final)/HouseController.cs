using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseController : MonoBehaviour
{

        private Animator anim;


        public KeyCode W,A,S,D,Sheild;
        public float speed,height;

        public GameObject shield;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        shield.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // up
        if(Input.GetKey(W)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x,height);
        }

        // left
        if(Input.GetKey(A)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(-speed,GetComponent<Rigidbody2D>().velocity.y);
        }

        // down
        if(Input.GetKey(S)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x,-height);
        }

        // right
        if(Input.GetKey(D)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(speed,GetComponent<Rigidbody2D>().velocity.y);
        }

        // sheild ability
        if (Input.GetKey(Sheild)){
            shield.SetActive(true);
            }
        else{
            shield.SetActive(false);
            }
        

        anim.SetFloat("MoveX",GetComponent<Rigidbody2D>().velocity.x/speed);
        anim.SetFloat("MoveY",GetComponent<Rigidbody2D>().velocity.y/height);
    }
}
