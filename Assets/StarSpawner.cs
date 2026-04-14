using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public int spawnBatch = 5;
    public float minDistanceFromPlayer = 2.5f;
    public float minDistanceFromEnemy = 1.5f;
    public float margin = 0.8f;

    private GameObject template;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (scene.name != "SampleScene") return;
        if (GameController.Lives <= 0) GameController.Init();
        if (FindFirstObjectByType<StarSpawner>() != null) return;
        GameObject go = new GameObject("StarSpawner");
        go.AddComponent<StarSpawner>();
    }

    void Start()
    {
        var existing = GameObject.FindGameObjectWithTag("Coletavel");
        if (existing != null)
        {
            template = Instantiate(existing);
            template.name = "StarTemplate";
            template.SetActive(false);
        }
    }

    void Update()
    {
        if (template == null || GameController.GameOver) return;
        var stars = GameObject.FindGameObjectsWithTag("Coletavel");
        int active = 0;
        foreach (var s in stars) if (s.activeInHierarchy && s != template) active++;
        if (active == 0)
        {
            Debug.Log("[StarSpawner] Respawning stars");
            SpawnBatch();
        }
    }

    void SpawnBatch()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        float h = cam.orthographicSize - margin;
        float w = h * cam.aspect;
        Vector2 center = cam.transform.position;

        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        var enemies = GameObject.FindGameObjectsWithTag("Enemy");

        int spawned = 0;
        int attempts = 0;
        while (spawned < spawnBatch && attempts < spawnBatch * 20)
        {
            attempts++;
            Vector2 pos = center + new Vector2(Random.Range(-w, w), Random.Range(-h, h));
            if (playerGO != null && Vector2.Distance(pos, playerGO.transform.position) < minDistanceFromPlayer) continue;
            bool tooClose = false;
            foreach (var e in enemies)
            {
                if (e == null) continue;
                if (Vector2.Distance(pos, e.transform.position) < minDistanceFromEnemy) { tooClose = true; break; }
            }
            if (tooClose) continue;

            GameObject star = Instantiate(template);
            star.name = "Triangle";
            star.transform.position = new Vector3(pos.x, pos.y, template.transform.position.z);
            star.SetActive(true);
            spawned++;
        }
    }
}
