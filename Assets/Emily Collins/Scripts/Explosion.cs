using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float riseSpeed = 0.6f;
    public float fadeDuration = 0.5f;

    private SpriteRenderer sr;
    private float timer;

    
    void Start()
    {
        this.sr = GetComponent<SpriteRenderer>();
        if (this.sr == null)
        {
            enabled = false;
            return;
        }
    }

  
    void Update()
    {
        transform.position += Vector3.up * this.riseSpeed * Time.deltaTime;

        this.timer += Time.deltaTime;
        float t = Mathf.Clamp01(this.timer / this.fadeDuration);
        Color c = this.sr.color;
        c.a = Mathf.Lerp(1f, 0f, t);
        this.sr.color = c;
        if (t >= 1f)
        {
            gameObject.SetActive(false);
        }
    }
}
