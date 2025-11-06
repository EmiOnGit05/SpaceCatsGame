using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float scrollSpeed = 2f;
    private Vector2 startPos;
    private float spriteHeight;

    void Start()
    {
        startPos = transform.position;
        spriteHeight = GetComponent<SpriteRenderer>().bounds.size.y;
    }

    void Update()
    {
        transform.Translate(Vector2.down * scrollSpeed * Time.deltaTime);

        if (transform.position.y < startPos.y - spriteHeight)
        {
            transform.position = new Vector2(startPos.x, startPos.y);
        }
    }
}
