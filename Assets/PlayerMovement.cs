using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;

    public float speed = 5f;
    public AudioClip collectSfx;
    public AudioClip damageSfx;

    public float invincibilityTime = 1.2f;
    private float invincibleUntil = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (spriteRenderer != null)
        {
            bool invincible = Time.time < invincibleUntil;
            float a = invincible ? (Mathf.Sin(Time.time * 30f) * 0.5f + 0.5f) : 1f;
            Color c = spriteRenderer.color;
            c.a = a;
            spriteRenderer.color = c;
        }
    }

    void FixedUpdate()
    {
        if (GameController.GameOver) return;

        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");
        Vector2 movement = new Vector2(moveHorizontal, moveVertical);
        rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);

        if (movement.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg - 90f;
            rb.MoveRotation(angle);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coletavel"))
        {
            if (collectSfx != null && audioSource != null) audioSource.PlayOneShot(collectSfx);
            else if (audioSource != null) audioSource.Play();
            GameController.Collect();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Enemy")) TakeDamage();
    }

    void TakeDamage()
    {
        if (Time.time < invincibleUntil) return;
        invincibleUntil = Time.time + invincibilityTime;
        GameController.TakeDamage();
        if (damageSfx != null && audioSource != null) audioSource.PlayOneShot(damageSfx);
    }
}
