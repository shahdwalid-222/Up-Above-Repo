using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManagerL1 : MonoBehaviour
{
    public static AudioManagerL1 Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip level1Music;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        musicSource.clip = level1Music;
        musicSource.Play();
    }

    public void PlayMusicSFX(AudioClip clip)
    {
        sfxSource.clip = clip;
        sfxSource.Play();
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }
}
