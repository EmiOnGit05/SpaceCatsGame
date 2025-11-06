using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float minHorizontalSpeed = 5f;
    public float maxHorizontalSpeed = 8f;
    public float minVerticalSpeed = 0.1f;
    public float maxVerticalSpeed = 0.5f;

    public GameObject explosionPrefab;

    public GameObject bulletPrefab;
    public float minShootDelay = 2f;
    public float maxShootDelay = 5f;

    private int direction = 1;
    private float moveSpeed;
    private float downwardSpeed;
    private float shootTimer;

    private float screenLeft;
    private float screenRight;
    private float spriteWidth;
    
    void Start()
    {
        this.moveSpeed = Random.Range(minHorizontalSpeed, maxHorizontalSpeed);
        this.downwardSpeed = Random.Range(minVerticalSpeed, maxVerticalSpeed);

        Camera cam = Camera.main;
        this.screenLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
        this.screenRight = cam.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;

        this.spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x / 2;
        
        this.shootTimer = Random.Range(minShootDelay, maxShootDelay);
    }

   
    void Update()
    {
        transform.position += Vector3.right * moveSpeed * direction * Time.deltaTime;

        if (transform.position.x - this.spriteWidth < this.screenLeft || transform.position.x + this.spriteWidth > this.screenRight)
        {
            direction *= -1;
        }
        transform.position += Vector3.down * this.downwardSpeed * Time.deltaTime;

        this.shootTimer -= Time.deltaTime;
        if (this.shootTimer <= 0f)
        {
            this.Shoot();
            this.shootTimer = Random.Range(minShootDelay, maxShootDelay);
        }
    }

    void Shoot()
    {
        if (this.bulletPrefab != null)
        {
            Instantiate(this.bulletPrefab, transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            if (this.explosionPrefab != null)
            {
                Instantiate(this.explosionPrefab, transform.position, Quaternion.identity);
            }
            gameObject.SetActive(false);
            collision.gameObject.SetActive(false);
        }
    }
}
