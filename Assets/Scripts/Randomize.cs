using UnityEngine;

public static class Randomize
{
    private const float MinPercent = 0.0f;
    private const float MaxPercent = 100.0f;
    private const int MinCubeCount = 2;
    private const int MaxCubeCount = 6;

    public static bool IsChanceSuccessful(float percent) => Random.Range(MinPercent, MaxPercent) <= percent;
    public static int GetRandomCubeCount() => Random.Range(MinCubeCount,MaxCubeCount);
}

