using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenDisturbance : MonoBehaviour
{
    public Image blurOverlay;
    public float shakeDuration = 0.4f;
    public float shakeMagnitude = 0.25f;

    public void TriggerDisturbance()
    {
        StartCoroutine(ShakeAndBlur());
    }

    IEnumerator ShakeAndBlur()
    {
        float elapsed = 0f;

        if (blurOverlay != null)
        {
            blurOverlay.gameObject.SetActive(true);
        }

        while (elapsed < shakeDuration)
        {
            float offsetX = Random.Range(-1f, 1f) * shakeMagnitude;
            float offsetY = Random.Range(-1f, 1f) * shakeMagnitude;

            transform.position += new Vector3(offsetX, offsetY, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (blurOverlay != null)
        {
            blurOverlay.gameObject.SetActive(false);
        }
    }
}