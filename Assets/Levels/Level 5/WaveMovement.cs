using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveMovement : MonoBehaviour
{
    public float speed = 1.5f;
    public float movement = 0.08f;
    public float rotationAmount = 2f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    // Start is called before the first frame update
    void Start()
    {
         startPosition = transform.localPosition;
         startRotation = transform.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
      float wave = Mathf.Sin(Time.time * speed);

        transform.localPosition =
            startPosition + Vector3.up * wave * movement;

        transform.localRotation =
            startRotation * Quaternion.Euler(0f, 0f, wave * rotationAmount);
      
    }
}
