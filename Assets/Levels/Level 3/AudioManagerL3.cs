using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class AudioManagerL3 : MonoBehaviour
{
    public static AudioManagerL3 Instance;

    public AudioSource musicSource; 
    public AudioSource sfxSource; 
    public AudioClip overworldMusic; 
    public AudioClip caveMusic; 

    public AudioClip[] variousSFX; 



    // Start is called before the first frame update

    void Start()
    {
        musicSource.clip = overworldMusic;
        musicSource.Play();
        
    }



    void Awake()
{
    if (Instance == null) {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    } else Destroy(gameObject);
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


public void PlayRandomSFX(params AudioClip[] clips)
{
    variousSFX = clips;

    int index = Random.Range(0, variousSFX.Length);
    sfxSource.PlayOneShot(variousSFX[index]);
}

    // Update is called once per frame

 void Update()
    {
        
    }


}
