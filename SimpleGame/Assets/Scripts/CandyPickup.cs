using UnityEngine;

public class CandyPickup : MonoBehaviour
{
    [Header("Điểm thưởng")]
    public int bonusPoints = 1;

    [Header("Âm thanh")]
    public AudioClip pickupSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ScoreManager sm = FindFirstObjectByType<ScoreManager>(); 

            if (sm != null)
            {
                sm.AddScore(bonusPoints);
            }

            AudioSource playerAudio = other.GetComponent<AudioSource>();

            if (playerAudio != null && pickupSound != null)
            {
                playerAudio.PlayOneShot(pickupSound);
            }

            Destroy(gameObject);
        }
    }
}