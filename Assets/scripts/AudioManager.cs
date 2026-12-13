using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public static AudioManager Get()
    {
        return instance;
    }

    private void Awake()
    {
        instance = this;
        nameAudioDict = new Dictionary<string, AudioClip>();
        foreach(AudioClip clip in audioClips)
        {
            nameAudioDict.Add(clip.name, clip);
        }
    }

    public AudioSource sfxSource;
    private Dictionary<string, AudioClip> nameAudioDict;
    public List<AudioClip> audioClips;

    public void PlaySound(string audioName)
    {
        sfxSource.PlayOneShot(nameAudioDict[audioName]);
    }
}
