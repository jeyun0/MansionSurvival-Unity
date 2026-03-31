using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManagerScript : MonoBehaviour
{
    public static AudioClip enter, exit, round1, round2, round3, alone;
    static AudioSource audioSrc;
    void Start()
    {
        DontDestroyOnLoad(this);
        enter = Resources.Load<AudioClip>("Audio/SE/clap00");
        exit = Resources.Load<AudioClip>("Audio/SE/clap01");
        round1 = Resources.Load<AudioClip>("Audio/BGM/round1");
        round2 = Resources.Load<AudioClip>("Audio/BGM/round2");
        round3 = Resources.Load<AudioClip>("Audio/BGM/round3");
        alone = Resources.Load<AudioClip>("Audio/BGM/alone");

        audioSrc = GetComponent<AudioSource>();
    }

    public static void PlaySE(string clip)
    {
        switch (clip)
        {
            case "enter":
                audioSrc.PlayOneShot(enter);
                break;
            case "exit":
                audioSrc.PlayOneShot(exit);
                break;
        }
    }

    public static void PlayBGM(string clip)
    {
        audioSrc.Stop();
        switch (clip)
        {
            case "round1":
                audioSrc.clip = round1; break;
            case "round2":
                audioSrc.clip = round2; break;
            case "round3":
                audioSrc.clip = round3; break;
            case "alone":
                audioSrc.clip = alone; break;
        }
        audioSrc.loop = true;
        audioSrc.Play();

    }

    public static void StopBGM()
    {
        audioSrc.Stop();
    }
}
