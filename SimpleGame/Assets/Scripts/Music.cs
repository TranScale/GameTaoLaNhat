using UnityEngine;

public class Music : MonoBehaviour
{
    public static Music instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeMusic(AudioClip newClip)
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource.clip != newClip)
        {
            audioSource.Stop(); 
            audioSource.clip = newClip;
            audioSource.Play(); 
        }
    }
}