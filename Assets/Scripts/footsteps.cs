using UnityEngine;

public class footsteps : MonoBehaviour
{
    //https://discussions.unity.com/t/how-to-integrate-sound-in-animation/198424/2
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
