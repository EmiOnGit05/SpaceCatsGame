using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 moveInput;
    private Rigidbody2D rb;
    private Animator anim;

    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;

    public GameObject explosionPrefab;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            this.anim.SetTrigger("Shoot");

            if(this.bulletPrefab != null && this.bulletSpawnPoint != null)
            {
                Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
            }
        }
    }

    private void FixedUpdate()
    {
        Vector2 movement = new Vector2(moveInput.x * moveSpeed, 0f);
        rb.linearVelocity = movement;

        Vector3 pos = transform.position;
        float screenLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + 0.5f;
        float screenRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - 0.5f;
        pos.x = Mathf.Clamp(pos.x, screenLeft, screenRight);
        transform.position = pos;
    }

    public void Die()
    {
        if (this.explosionPrefab != null)
        {
            Instantiate(this.explosionPrefab, transform.position, Quaternion.identity);
        }

        var lives = GetComponent<PlayerLives>();
        if (lives != null)
        {
            gameObject.SetActive(false);
            lives.LoseLife();
        }
    }
    }
