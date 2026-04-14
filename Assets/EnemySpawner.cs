using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float spawnInterval = 10f;
    public float minDistanceFromPlayer = 4f;
    public float margin = 0.8f;

    private GameObject template;
    private float nextSpawnTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (scene.name != "SampleScene") return;
        if (FindFirstObjectByType<EnemySpawner>() != null) return;
        GameObject go = new GameObject("EnemySpawner");
        go.AddComponent<EnemySpawner>();
    }

    void Start()
    {
        var existing = GameObject.FindGameObjectWithTag("Enemy");
        if (existing != null && existing.GetComponent<EnemyAI>() != null)
        {
            template = Instantiate(existing);
            template.name = "EnemyTemplate";
            template.SetActive(false);
        }
        nextSpawnTime = Time.time + spawnInterval;
    }

    void Update()
    {
        if (template == null || GameController.GameOver) return;
        if (Time.time >= nextSpawnTime)
        {
            SpawnOne();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnOne()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        float h = cam.orthographicSize - margin;
        float w = h * cam.aspect;
        Vector2 center = cam.transform.position;

        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        Vector2 pos = Vector2.zero;
        for (int i = 0; i < 25; i++)
        {
            pos = center + new Vector2(Random.Range(-w, w), Random.Range(-h, h));
            if (playerGO == null || Vector2.Distance(pos, playerGO.transform.position) >= minDistanceFromPlayer) break;
        }

        GameObject enemy = Instantiate(template);
        enemy.name = "Enemy_Spawned";
        enemy.transform.position = new Vector3(pos.x, pos.y, template.transform.position.z);
        enemy.SetActive(true);
        Debug.Log("[EnemySpawner] Spawned enemy at " + pos);
    }
}
