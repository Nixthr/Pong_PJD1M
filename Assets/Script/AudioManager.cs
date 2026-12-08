using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("Audio Clip")]
    public AudioClip musicOst;
    public AudioClip musicOst2;
    public AudioClip musicOst3;
    public AudioClip musicOst4;
    public AudioClip musicOst5;
    public AudioClip musicOst6;

    private void Start()
    {
        musicSource.clip = musicOst;
        musicSource.Play();

    }



}