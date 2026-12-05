using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Like PlayerStats from Labs 6 and 8: the balloons are the house's health
public class BalloonStatsL1 : MonoBehaviour
{
    public int balloons = 10;     // current balloons (health)
    public int maxBalloons = 10;  // the counter can never go above this
    public int lives = 3;         // how many times we can go back to a checkpoint
    public int gameOverScene = 1; // scene number of L1GameOver in Build Settings

    public TextMeshProUGUI balloonUI; // the number on the balloon counter

    // Flash the counter red when balloons are low
    public int lowBalloons = 3;
    public float flickerTime = 0f;
    public float flickerDuration = 0.25f;
    private bool isRed = false;

    void Update()
    {
        balloonUI.text = "" + balloons;

        if (balloons <= lowBalloons)
        {
            flickerTime = flickerTime + Time.deltaTime;
            if (flickerTime >= flickerDuration)
            {
                flickerTime = 0f;
                isRed = !isRed;
            }
        }
        else
        {
            isRed = false;
        }

        if (isRed == true)
        {
            balloonUI.color = Color.red;
        }
        else
        {
            balloonUI.color = Color.black;
        }
    }

    // Called by a bird that pops the balloons
    public void LoseBalloon(int damage)
    {
        balloons = balloons - damage;

        if (balloons < 0)
            balloons = 0;

        if (lives > 0 && balloons == 0)
        {
            FindObjectOfType<LevelManagerL1>().RespawnPlayer();
            balloons = maxBalloons; // counter goes back to 10
            lives--;
            Debug.Log("Respawns left: " + lives);
        }
        else if (lives == 0 && balloons == 0)
        {
            SceneManager.LoadScene(gameOverScene); // 4th time = Game Over
        }
    }

    // Called by a collectible balloon bunch
    public void AddBalloon()
    {
        if (balloons < maxBalloons)
        {
            balloons++;
        }
    }
}
