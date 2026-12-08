using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RusselLetter : MonoBehaviour
{
    public Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
    }

    void Update()
    {
        
    }

    public void DropLetter(){rb.gravityScale = 0.5f;}

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<LevelManagerLvL6>().LetterCollected();

            gameObject.SetActive(false);

        }
    }
}
