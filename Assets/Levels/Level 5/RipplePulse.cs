using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RipplePulse : MonoBehaviour
{
     public float duration = 1.2f;
    public Vector3 startScale = new Vector3(1f, 0.2f, 1f);
    public Vector3 endScale = new Vector3(2f, 0.2f, 1f);

    private SpriteRenderer sr;

    // Start is called before the first frame update
    void Start()
    {
       sr = GetComponent<SpriteRenderer>();
        StartCoroutine(AnimateRipple()); 
    }
   IEnumerator AnimateRipple()
    {
        while (true)
        {
            float t = 0f;

            transform.localScale = startScale;

            Color c = sr.color;
            c.a = 0.5f;
            sr.color = c;

            while (t < duration)
            {
                t += Time.deltaTime;
                float progress = Mathf.Clamp01(t / duration);

                transform.localScale =
                    Vector3.Lerp(startScale, endScale, progress);

                c.a = Mathf.Lerp(0.5f, 0f, progress);
                sr.color = c;

                yield return null;
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
