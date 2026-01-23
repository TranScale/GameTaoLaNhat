using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Nhạc để đổi")]
    public AudioClip foxMusic;
    public AudioClip butterflyMusic;
    public AudioClip dogMusic;

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnClickDog()
    {
        if(Music.instance != null)
        {
            Music.instance.ChangeMusic(dogMusic);
            Music.instance.levelBGM = dogMusic;
        }
    }

    public void OnClickFox()
    {
        if (Music.instance != null)
        {
            Music.instance.ChangeMusic(foxMusic);
            Music.instance.levelBGM = foxMusic;
        }
    }

    public void OnClickButterfly()
    {
        if (Music.instance != null)
        {
            Music.instance.ChangeMusic(butterflyMusic);
            Music.instance.levelBGM = butterflyMusic;
        }
    }
}