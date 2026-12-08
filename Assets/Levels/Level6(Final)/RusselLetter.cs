using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RusselLetter : MonoBehaviour
{
    public Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
    }

    // Update is called once per frame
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

            // Debug.Log("Russell's letter collected");
        }
    }
}
