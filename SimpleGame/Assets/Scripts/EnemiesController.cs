using UnityEngine;

public class EnemiesController : MonoBehaviour
{
    [Header("Tốc độ chạy sang trái")]
    public float speed = 5f;
    Animator animator;
    Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }


    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}