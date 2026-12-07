using UnityEngine;

public class CheckPoint2 : MonoBehaviour
{
    private bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Collided with: " + other.name + " | Tag: " + other.tag);

        if (other.CompareTag("Player") && !activated)
        {
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.CurrentCheckpoint = this.gameObject;
                activated = true;
                Debug.Log("Checkpoint successfully updated to: " + gameObject.name);
            }
            else
            {
                Debug.LogWarning("LevelManager not found in scene!");
            }
        }
    }
}