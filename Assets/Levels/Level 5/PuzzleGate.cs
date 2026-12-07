using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleGate : MonoBehaviour
{
    public float fadeTime = 1.5f;   

    private SpriteRenderer sprite;
    private Collider2D[] cols;
    private bool opened = false;
    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        cols = GetComponents<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!opened) return;

        // fade the waterfall out
        if (sprite != null && sprite.color.a > 0f)
        {
            Color col = sprite.color;
            col.a = Mathf.MoveTowards(col.a, 0f, Time.deltaTime / fadeTime);
            sprite.color = col;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || opened) return;

        if (PuzzleManager.instance.AllCollected())
        {
            OpenGate();
        }

        
        PuzzleManager.instance.TryOpenPuzzle();
    }

    public void OpenGate()
    {
        opened = true;

        
        foreach (Collider2D c in cols)
        {
            if (!c.isTrigger) c.enabled = false;
        }
    }
}
