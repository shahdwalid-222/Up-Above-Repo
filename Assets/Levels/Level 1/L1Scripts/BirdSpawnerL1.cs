using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdSpawnerL1 : MonoBehaviour
{
    public Transform bird;
    public Transform spawnPoint;

    public float spawnDelay = 3f;
    private float spawnTime = 0f;

    public float minY = -4f;
    public float maxY = 4f;

    public DialogueManagerL1 dialogueManager;

    void Update()
    {
        if (dialogueManager.isTalking == false)
        {
            spawnTime = spawnTime + Time.deltaTime;
            if (spawnTime >= spawnDelay)
            {
                spawnTime = 0f;
                Vector3 position = new Vector3(spawnPoint.position.x, spawnPoint.position.y + Random.Range(minY, maxY), 0f);
                Instantiate(bird, position, spawnPoint.rotation);
            }
        }
    }
}
