using UnityEngine;

public class PlayerBulletController : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Debug.Log(rb.linearVelocity);
        rb.linearVelocity = Vector2.up * speed;
    }

    private void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // placeholder: damage enemy later
            gameObject.SetActive(false);
        }
    }
}
