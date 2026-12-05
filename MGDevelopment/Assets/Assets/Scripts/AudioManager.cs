using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip buttonClickClip;
    public AudioClip crashClip;

    public void PlayButtonClick() {
        sfxSource.PlayOneShot(buttonClickClip);
    }

    public void PlayCrash() {
        sfxSource.PlayOneShot(crashClip);
    }
}
