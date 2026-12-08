using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Lab 7 Audio Manager for Level 1.
// No DontDestroyOnLoad here on purpose: the Level 1 music must not keep
// playing inside your teammates' levels.
public class AudioManagerL1 : MonoBehaviour
{
    public static AudioManagerL1 Instance;

    public AudioSource musicSource; // background music (Play On Awake + Loop ticked)
    public AudioSource sfxSource;   // sound effects

    public AudioClip level1Music;   // Unity_Audio_Track.wav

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
