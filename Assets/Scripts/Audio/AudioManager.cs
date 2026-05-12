using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicPlayer;
    [SerializeField] AudioSource sfxPlayer;
    [SerializeField] AudioClip worldMusic;
    [SerializeField] AudioClip battleMusic;
    [SerializeField] AudioClip catchMusic;
    [SerializeField] AudioClip victoryMusic;



    public static AudioManager i { get; private set; }
    private void Awake()
    {
        if (i != null)
        {
            Destroy(gameObject);
            return;
        }

        i = this;
        DontDestroyOnLoad(gameObject);

       
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null) return;

        musicPlayer.clip = clip;
        musicPlayer.loop = loop;
        musicPlayer.Play();
    }
    

    public void PlayWorldMusic()
    {
        PlayMusic(worldMusic);
    }

    public void PlayBattleMusic()
    {
        PlayMusic(battleMusic);
    }
    private void Start()
    {
        PlayWorldMusic();
    }

    public void PlayCatchMusic()
    {
        PlayMusic(catchMusic);
    }

    public void PlayVictoryMusic()
    {
        PlayMusic(victoryMusic);
    }
}

