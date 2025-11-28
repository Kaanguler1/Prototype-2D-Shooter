
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AudioClips
{
    public AudioClip clip;
    public float volume;
    public float pitch;
}
public class SoundManager : MonoBehaviour
{
    public List<AudioClips> clipList;
    public static SoundManager Instance { get; private set; }

    private List<AudioSource> audioList;
    private int maximumAudioCount = 50;
    private void Awake()
    {
        Instance = this;
        audioList = new List<AudioSource>(maximumAudioCount);
        CreateSoundSources();
    }
    private void CreateSoundSources()
    {
        for (int i = 0; i < maximumAudioCount; i++)
        {
            GameObject audiobj = new GameObject("AudioSource" + i);
            audiobj.transform.parent = transform;
            AudioSource audioSource = audiobj.AddComponent<AudioSource>();
            audioSource.loop = false;
            audioList.Add(audioSource);
        }
    }
    public void PlaySounds(int index)
    {
        foreach (var source in audioList)
        {
            if (!source.isPlaying)
            {
                source.clip = clipList[index].clip;
                source.volume = clipList[index].volume;
                source.pitch = clipList[index].pitch;
                source.Play();
                return;
            }
        }
    }
}
