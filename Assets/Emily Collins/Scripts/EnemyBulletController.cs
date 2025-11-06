using UnityEngine;

public class EnemyBulletController : MonoBehaviour
{
    public float speed = 6f;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        this.rb.linearVelocity = Vector2.down * speed;
    }

    private void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            var pc = collision.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.Die();
            }
            gameObject.SetActive(false);
        }
    }
    
    void Update()
    {
        transform.Translate(Vector2.down * this.speed * Time.deltaTime);
        if (transform.position.y < -6f)
        {
            this.OnBecameInvisible();
        }
    }
}
