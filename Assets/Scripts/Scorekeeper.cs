using UnityEngine;

public static class Scorekeeper
{
    private static int score = 0;
    
    public static void Add(int amount)
    {
        score = score + amount;
    }

    public static int GetScore()
    {
        return score;
    }

    public static void Reset()
    {
        score = 0;
    }
}
