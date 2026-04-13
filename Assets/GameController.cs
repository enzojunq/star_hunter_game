public static class GameController
{
    private static int collectableCount;
    public static int Score { get; private set; }
    public static float ElapsedTime { get; private set; }
    public static int Lives { get; private set; }
    public static bool Won { get; private set; }

    public static int TotalCollectables = 5;
    public static int MaxLives = 3;

    public static bool GameOver
    {
        get { return Lives <= 0 || collectableCount <= 0; }
    }

    public static int FinalScore
    {
        get
        {
            float t = UnityEngine.Mathf.Max(1f, ElapsedTime);
            return (int)(Score * (60f / t));
        }
    }

    public static void Init()
    {
        collectableCount = TotalCollectables;
        Score = 0;
        ElapsedTime = 0f;
        Lives = MaxLives;
        Won = false;
    }

    public static void Tick(float dt)
    {
        if (!GameOver) ElapsedTime += dt;
    }

    public static void Collect()
    {
        collectableCount--;
        int speedBonus = System.Math.Max(0, 100 - (int)(ElapsedTime * 2f));
        Score += 100 + speedBonus;
        if (collectableCount <= 0) Won = true;
    }

    public static void TakeDamage()
    {
        if (Lives > 0) Lives--;
        int penalty = 100 + System.Math.Max(0, 100 - (int)(ElapsedTime * 2f));
        Score -= penalty;
    }
}
