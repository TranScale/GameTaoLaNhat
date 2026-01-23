using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt")]
    [SerializeField] private float jumpForce;

    [Header("Input (Chỉ cần nút Nhảy)")]
    [SerializeField] private InputActionReference jumpAction;

    [Header("Âm thanh")]
    [SerializeField] private AudioSource audioSource; 
    [SerializeField] private AudioClip[] jumpSounds;

    [Header("Kiểm tra mặt đất")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Cài đặt Tốc độ (Tự chạy)")]
    [SerializeField] public float currentSpeed = 5f; 
    [SerializeField] private float maxSpeed = 20f;   
    [SerializeField] private float acceleration = 0.1f;

    [Header("Cài đặt Game Over")] 
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private LayerMask trapLayer;

    [SerializeField] private ScoreManager scoreManager; 
    [SerializeField] private TextMeshProUGUI finalScoreText; 
    [SerializeField] private TextMeshProUGUI finalBonusText;
    [SerializeField] private TextMeshProUGUI finalTotalText;

    private Rigidbody2D rb;
    private bool _jumpPressed = false;
    private bool _isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        jumpAction.action.Disable();
    }
    private void Update()
    {
        if (_isDead) return;

        if (jumpAction.action.IsPressed() && IsGrounded())
        {
            _jumpPressed = true;
        }
    }

    private void FixedUpdate()
    {

        if (_isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (_jumpPressed)
        {
            if (audioSource != null && jumpSounds != null && jumpSounds.Length > 0)
            {
                int randomIndex = Random.Range(0, jumpSounds.Length);
                audioSource.PlayOneShot(jumpSounds[randomIndex]);
            }

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            _jumpPressed = false;
        }

        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);

        if (currentSpeed < maxSpeed)
        {
            currentSpeed += acceleration * Time.fixedDeltaTime;
        }

    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Trap"))
        {
            Die();
        }
    }

    private void Die()
    {
        if (_isDead) return;

        Debug.Log("Game Over!");
        _isDead = true;

        if (scoreManager != null)
        {
            int score = Mathf.FloorToInt(scoreManager.currentScore); 
            int candy = Mathf.FloorToInt(scoreManager.bonusScore);   
            int candyPoints = candy * 10;
            int total = score + candyPoints;

            if (finalScoreText) finalScoreText.text = "SCORE: " + score;
            if (finalBonusText) finalBonusText.text = "CANDY: " + candy; 
            if (finalTotalText) finalTotalText.text = "TOTAL: " + total;
        }


        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}