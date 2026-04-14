using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float lifetime = 4f;
    private float dieAt;
    private static Sprite cachedSprite;

    public static EnemyBullet Spawn(Vector3 position, Vector2 velocity)
    {
        GameObject go = new GameObject("EnemyBullet");
        go.tag = "Enemy";
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.25f, 0.25f, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetSprite();
        sr.color = new Color(1f, 0.3f, 0.2f, 1f);
        sr.sortingOrder = 5;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = velocity;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;

        var eb = go.AddComponent<EnemyBullet>();
        eb.dieAt = Time.time + eb.lifetime;
        return eb;
    }

    void Update()
    {
        if (Time.time >= dieAt || GameController.GameOver) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Destroy(gameObject);
    }

    static Sprite GetSprite()
    {
        if (cachedSprite != null) return cachedSprite;
        int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
        float r = size * 0.5f - 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                tex.SetPixel(x, y, d <= r ? Color.white : new Color(0, 0, 0, 0));
            }
        tex.Apply();
        cachedSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return cachedSprite;
    }
}
