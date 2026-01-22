using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Nhạc để đổi")]
    public AudioClip foxMusic;
    public AudioClip butterflyMusic;

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    // Nút The Fox
    public void OnClickFox()
    {
        if (Music.instance != null)
        {
            Music.instance.ChangeMusic(foxMusic);
        }
    }

    // Nút Butterfly
    public void OnClickButterfly()
    {
        if (Music.instance != null)
        {
            Music.instance.ChangeMusic(butterflyMusic);
        }
    }
}