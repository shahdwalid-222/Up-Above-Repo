using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaneAttack : MonoBehaviour
{
    public GameObject caneHitbox;
    public KeyCode attackKey = KeyCode.E;
    private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(attackKey))
        {
            StartCoroutine(SwingCane());
        }
    }

    IEnumerator SwingCane()
    {
        anim.SetTrigger("Hit");
        caneHitbox.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        caneHitbox.SetActive(false);
    }
}