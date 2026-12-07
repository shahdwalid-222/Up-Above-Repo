using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Like SpawnGhost from Lab 6: keeps creating birds on the right side of the screen.
// Put this on an empty object that is a child of the camera, just right of the view.
public class BirdSpawnerL1 : MonoBehaviour
{
    public Transform bird;       // the Bird prefab
    public Transform spawnPoint; // where the birds appear

    public float spawnDelay = 3f; // one bird every 3 seconds = about 15 birds in 45 seconds
    private float spawnTime = 0f;

    public float minY = -4f; // lowest and highest height (from the spawn point)
    public float maxY = 4f;

    public DialogueManagerL1 dialogueManager;

    void Update()
    {
        // No new birds while Russell is talking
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
