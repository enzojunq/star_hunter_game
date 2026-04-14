public static class GameController
{
    public static int Score { get; private set; }
    public static int StarsCollected { get; private set; }
    public static float ElapsedTime { get; private set; }
    public static int Lives { get; private set; }
    public static bool Won { get; private set; }

    public static int MaxLives = 3;
    public static int PointsPerStar = 100;
    public static float PointsPerSecond = 5f;
    public static int DamagePenalty = 50;

    private static float timeAccumulator;

    public static bool GameOver
    {
        get { return Lives <= 0; }
    }

    public static int FinalScore
    {
        get { return Score; }
    }

    public static void Init()
    {
        Score = 0;
        StarsCollected = 0;
        ElapsedTime = 0f;
        Lives = MaxLives;
        Won = false;
        timeAccumulator = 0f;
    }

    public static void Tick(float dt)
    {
        if (GameOver) return;
        ElapsedTime += dt;
        timeAccumulator += dt * PointsPerSecond;
        if (timeAccumulator >= 1f)
        {
            int gained = (int)timeAccumulator;
            Score += gained;
            timeAccumulator -= gained;
        }
    }

    public static void Collect()
    {
        StarsCollected++;
        Score += PointsPerStar;
    }

    public static void TakeDamage()
    {
        if (Lives > 0) Lives--;
        Score = System.Math.Max(0, Score - DamagePenalty);
    }
}
