using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;
    public float speedGainPerSecond = 0.01f;
    public float maxSpeedMultiplier = 3f;
    public float separationDistance = 1.1f;
    public float separationStrength = 2.5f;
    public float fireInterval = 2.2f;
    public float fireRange = 9f;
    public float bulletSpeed = 5f;

    private Transform player;
    private Rigidbody2D rb;
    private float nextFireTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        nextFireTime = Time.time + Random.Range(0.5f, fireInterval);
    }

    void Update()
    {
        if (player == null || GameController.GameOver) return;
        if (Time.time >= nextFireTime)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist <= fireRange) Fire();
            nextFireTime = Time.time + fireInterval * Random.Range(0.7f, 1.3f);
        }
    }

    void FixedUpdate()
    {
        if (player == null || GameController.GameOver) return;
        Vector2 toPlayer = ((Vector2)player.position - rb.position).normalized;
        Vector2 sep = ComputeSeparation();
        Vector2 dir = (toPlayer + sep * separationStrength);
        if (dir.sqrMagnitude > 0.001f) dir.Normalize();
        float mult = Mathf.Min(maxSpeedMultiplier, 1f + GameController.ElapsedTime * speedGainPerSecond);
        rb.MovePosition(rb.position + dir * speed * mult * Time.fixedDeltaTime);
    }

    Vector2 ComputeSeparation()
    {
        Vector2 total = Vector2.zero;
        var enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var e in enemies)
        {
            if (e == gameObject) continue;
            if (e.GetComponent<EnemyAI>() == null) continue;
            Vector2 diff = rb.position - (Vector2)e.transform.position;
            float d = diff.magnitude;
            if (d > 0.0001f && d < separationDistance)
                total += diff.normalized * ((separationDistance - d) / separationDistance);
        }
        return total;
    }

    void Fire()
    {
        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        EnemyBullet.Spawn(transform.position, dir * bulletSpeed);
    }
}
