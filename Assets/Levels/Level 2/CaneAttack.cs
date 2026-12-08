using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaneAttack : MonoBehaviour
{
    public GameObject caneHitbox;
    public KeyCode attackKey = KeyCode.H;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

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
        yield return new WaitForSeconds(0.4f);
        caneHitbox.SetActive(false);
    }
}