using UnityEngine;

public class footsteps : MonoBehaviour
{
    // This script is currently unused, however it was originally written to be combine with the animator to play random footstep sounds. Instead the audio source used a seperate way of displaying audio.
    // The original post that was used to learn how to find the audiosource component can be found there: https://discussions.unity.com/t/how-to-integrate-sound-in-animation/198424/2
    public AudioClip foot1; 
    public AudioClip foot2;
    public AudioClip foot3;
    public AudioClip foot4;
    public AudioClip foot5;
    public AudioClip foot6;
    private AudioSource audioSource;

    private AudioSource AudioSource
    {
        get
        {
            if (audioSource == null)
                audioSource = GetComponent < AudioSource>();
            return audioSource;
        }
    }

    public void Pfoot1()
    {
        AudioSource.PlayOneShot(foot1);
    }

    public void Pfoot2()
    {
        AudioSource.PlayOneShot(foot2);
    }

    public void Pfoot3()
    {
        AudioSource.PlayOneShot(foot3);
    }

    public void Pfoot4()
    {
        AudioSource.PlayOneShot(foot4);
    }

    public void Pfoot5()
    {
        AudioSource.PlayOneShot(foot5);
    }

    public void Pfoot6()
    {
        AudioSource.PlayOneShot(foot6);
    }
}
