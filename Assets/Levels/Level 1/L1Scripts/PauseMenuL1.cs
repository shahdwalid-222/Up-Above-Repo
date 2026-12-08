using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenuL1 : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject pauseButton;
    public TextMeshProUGUI muteText;
    public int introScene = 0;

    void Start()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        UpdateMuteText();
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        pauseButton.SetActive(true);
        Time.timeScale = 1f;
    }

    public void QuitToIntro()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(introScene);
    }

    public void ToggleMute()
    {
        if (AudioListener.volume == 0f)
        {
            AudioListener.volume = 1f;
        }
        else
        {
            AudioListener.volume = 0f;
        }
        UpdateMuteText();
    }

    void UpdateMuteText()
    {
        if (AudioListener.volume == 0f)
        {
            muteText.text = "Unmute";
        }
        else
        {
            muteText.text = "Mute";
        }
    }
}
