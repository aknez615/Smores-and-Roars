using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Timeline;

public class BackgroundMusic : MonoBehaviour
{
    public AudioClip[] musicPlaylist;
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    
    private static BackgroundMusic instance;
    private AudioSource audioSource;
    private int currentTrackIndex = 0;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.volume = musicVolume;
    }

    private void Start()
    {
        if (musicPlaylist.Length > 0)
        {
            PlayTrack(currentTrackIndex);
        }
    }

    private void Update()
    {
        if (!audioSource.isPlaying)
        {
            PlayNextTrack();
        }
    }

    private void PlayTrack(int index)
    {
        audioSource.clip = musicPlaylist[index];
        audioSource.Play();
    }

    private void PlayNextTrack()
    {
        currentTrackIndex = (currentTrackIndex + 1) % musicPlaylist.Length;
        PlayTrack(currentTrackIndex);
    }
}
