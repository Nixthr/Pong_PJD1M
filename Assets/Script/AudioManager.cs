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

    private void Awake()
    {
        int randomMusic = Random.Range(0, 6);
        if (randomMusic == 0)
        {
            musicSource.clip = musicOst;
            musicSource.Play();
        }
        else if (randomMusic == 1)
        {
            musicSource.clip = musicOst2; 
            musicSource.Play();
        }
        else if (randomMusic == 2)
        {
            musicSource.clip = musicOst3;
            musicSource.Play();
        }
        else if (randomMusic == 3)
        {
            musicSource.clip = musicOst4;
            musicSource.Play();
        }
        else if (randomMusic == 4)
        {
            musicSource.clip = musicOst5;
            musicSource.Play();
        }
        else if (randomMusic == 5)
        {
            musicSource.clip = musicOst6;
            musicSource.Play();
        }
    }
}