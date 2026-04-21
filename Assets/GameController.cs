using UnityEngine;

public static class GameController
{
    private const int totalCollectables = 10;
    private static int collectableCount;
    private static bool timeUp = false;
    private static bool playerCaught = false;

    public static bool gameOver
    {
        get { return collectableCount <= 0 || timeUp || playerCaught; }
    }

    public static bool playerWon
    {
        get { return collectableCount <= 0 && !timeUp && !playerCaught; }
    }

    public static bool playerLost
    {
        get { return timeUp || playerCaught; }
    }

    public static int CollectedCount
    {
        get { return totalCollectables - collectableCount; }
    }

    public static int TotalCollectables
    {
        get { return totalCollectables; }
    }

    public static void Init()
    {
        collectableCount = totalCollectables;
        timeUp = false;
        playerCaught = false;
    }

    public static void Collect()
    {
        if (collectableCount > 0)
            collectableCount--;
    }

    public static void TimeUp()
    {
        timeUp = true;
    }

    public static void PlayerCaught()
    {
        playerCaught = true;
    }
}