using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class BalloonStatsL1 : MonoBehaviour
{
    public int balloons = 10;
    public int maxBalloons = 10;
    public int lives = 3;
    public int gameOverScene = 2;

    public TextMeshProUGUI balloonUI;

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

    public void LoseBalloon(int damage)
    {
        balloons = balloons - damage;

        if (balloons < 0)
            balloons = 0;

        if (lives > 0 && balloons == 0)
        {
            FindObjectOfType<LevelManagerL1>().RespawnPlayer();
            balloons = maxBalloons;
            lives--;
            Debug.Log("Respawns left: " + lives);
        }
        else if (lives == 0 && balloons == 0)
        {
            NavigationControllerL1.LastLevel = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(gameOverScene);
        }
    }

    public void AddBalloon()
    {
        if (balloons < maxBalloons)
        {
            balloons++;
        }
    }
}
