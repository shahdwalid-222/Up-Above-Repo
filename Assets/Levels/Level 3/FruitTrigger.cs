using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitTrigger : MonoBehaviour
{
    public GameObject fruitPrefab;   // your Fruit prefab
    public int fruitCount = 1;       // how many fruits fall
    public float spread = 2.1f;      // how far left/right of Carl they can fall
    public float heightAboveCamera = 2f;
    public bool onlyOnce = true;

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (onlyOnce && triggered) return;
            triggered = true;

            Camera cam = Camera.main;
            float topY = cam.transform.position.y + cam.orthographicSize + heightAboveCamera;

            for (int i = 0; i < fruitCount; i++)
            {
                Vector3 pos = new Vector3(
                    other.transform.position.x + Random.Range(-spread, spread),
                    topY + i * 0.8f,        // staggered so they don't fall together
                    0f);
                GameObject f = Instantiate(fruitPrefab, pos, Quaternion.identity);
                    f.SetActive(true);
                Debug.Log("Fruit spawned at " + pos);           
                }
        }
    }
}